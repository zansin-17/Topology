namespace PersistentHomology
{
    internal class Point2D
    {
        public double x, y;

        public Point2D(double x, double y)
        {
            this.x = x; this.y = y;
        }

        public PointF ToPointF() => new PointF((float)x, (float)y);

        public double SqDist(Point2D p)
        {
            return (x - p.x) * (x - p.x) + (y - p.y) * (y - p.y);
        }

        public double Dist(Point2D p) => Math.Sqrt(SqDist(p));

        public static double SqRadius(Point2D p1, Point2D p2) => p1.SqDist(p2) * 0.25;

        public static double Radius(Point2D p1, Point2D p2) => p1.Dist(p2) * 0.5;

        public static double SqRadius(Point2D p1, Point2D p2, Point2D p3)
        {
            double sqSide1 = p2.SqDist(p3);
            double sqSide2 = p3.SqDist(p1);
            double sqSide3 = p1.SqDist(p2);
            if (sqSide2 + sqSide3 <= sqSide1) return sqSide1 * 0.25;
            if (sqSide3 + sqSide1 <= sqSide2) return sqSide2 * 0.25;
            if (sqSide1 + sqSide2 <= sqSide3) return sqSide3 * 0.25;
            double crossProd = (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
            return sqSide1 * sqSide2 * sqSide3 / (crossProd * crossProd * 4); // law of sines
        }

        public static double Radius(Point2D p1, Point2D p2, Point2D p3) => Math.Sqrt(SqRadius(p1, p2, p3));

        public override string ToString()
        {
            return "(" + x + ", " + y + ")";
        }
    }

    internal class Simplex
    {
        public int index = -1;
        public double radius;
        public Simplex[] Facets { get; private set; }

        public Simplex(double radius, params Simplex[] facets)
        {
            this.radius = radius;
            if (facets.Length < 1)
            {
                Facets = new Simplex[1];
                Facets[0] = this;
            }
            else Facets = facets;
        }

        public int Dimension => Facets.Length - 1;

        public int GetVertexIndex(int index)
        {
            switch (Dimension)
            {
                case 0: return this.index;
                case 1: return Facets[index].index;
                default:
                    if (index < 2) return Facets[index].Facets[0].index;
                    else return Facets[index].Facets[1].index;
            }
        }
    }

    internal class SimplexComparer : IComparer<Simplex>
    {
        public int Compare(Simplex? x, Simplex? y)
        {
            if (x!.radius != y!.radius)
                return x!.radius.CompareTo(y!.radius);
            else return x!.index.CompareTo(y!.index);
        }
    }

    internal struct PersistencePair
    {
        public int dimension, positive, negative;
        public double start, end;

        public PersistencePair(int dimension, int positive, int negative, double start, double end)
        {
            this.dimension = dimension;
            this.positive = positive;
            this.negative = negative;
            this.start = start;
            this.end = end;
        }

        public PersistencePair(int dimension, int positive, double start) : this(dimension, positive, -1, start, -1) { }

        public override string ToString()
        {
            return "Dim: " + dimension + " (" + start + ", " + end + ")";
        }
    }

    internal class PointCloud
    {
        public List<Point2D> points = new List<Point2D>();
        public List<Simplex> filtration = new List<Simplex>();
        public byte[,] boundaryMatrix = new byte[0, 0];
        public int[] low = new int[0];
        public List<PersistencePair> persistencePairs = new List<PersistencePair>();

        public void Add(double x, double y) => points.Add(new Point2D(x, y));

        public void Remove(int i) => points.RemoveAt(i);

        public void Modify(int i, double x, double y)
        {
            points[i].x = x; points[i].y = y;
        }

        public Point2D GetVertex(Simplex s, int index) => points[s.GetVertexIndex(index)];

        public void ComputePersistentHomology(int includeTriangles) // 0: no; 1: Vietoris-Rips filtration; 2: Cech filtration
        {
            BuildFiltration(includeTriangles);
            BuildBoundaryMatrix();
            ReduceBoundaryMatrix();
            ExtractPersistencePairs();
        }

        private void BuildFiltration(int includeTriangles) // 0: no; 1: Vietoris-Rips filtration; 2: Cech filtration
        {
            filtration = new List<Simplex>();

            for (int i = 0; i < points.Count; i++)
                filtration.Add(new Simplex(0));

            int[,] edges = new int[filtration.Count, filtration.Count];

            for (int i = 0; i < points.Count; i++)
                for (int j = i + 1; j < points.Count; j++)
                {
                    filtration.Add(new Simplex(Point2D.Radius(points[i], points[j]), filtration[i], filtration[j]));
                    edges[i, j] = filtration.Count - 1;
                }

            if (includeTriangles > 0)
                for (int i = 0; i < points.Count; i++)
                    for (int j = i + 1; j < points.Count; j++)
                        for (int k = j + 1; k < points.Count; k++)
                        {
                            Point2D p1 = points[i];
                            Point2D p2 = points[j];
                            Point2D p3 = points[k];
                            double radius;
                            if (includeTriangles == 1)
                                radius = Math.Sqrt(Math.Max(Math.Max(
                                    Point2D.SqRadius(p1, p2),
                                    Point2D.SqRadius(p1, p3)),
                                    Point2D.SqRadius(p2, p3)));
                            else
                                radius = Point2D.Radius(p1, p2, p3);
                            Simplex edge1 = filtration[edges[i, j]];
                            Simplex edge2 = filtration[edges[j, k]];
                            Simplex edge3 = filtration[edges[i, k]];
                            filtration.Add(new Simplex(radius, edge1, edge2, edge3));
                        }

            for (int i = 0; i < filtration.Count; i++)
                filtration[i].index = i;

            filtration.Sort(new SimplexComparer());

            for (int i = 0; i < filtration.Count; i++)
                filtration[i].index = i;
        }

        private void BuildBoundaryMatrix()
        {
            boundaryMatrix = new byte[filtration.Count, filtration.Count];
            low = new int[filtration.Count];

            for (int i = 0; i < filtration.Count; i++)
            {
                low[i] = -1;
                Simplex s = filtration[i];
                if (s.Dimension != 0)
                    foreach (Simplex t in s.Facets)
                    {
                        int j = t.index;
                        boundaryMatrix[i, j] = 1;
                        low[i] = Math.Max(low[i], j);
                    }
            }
        }

        private void ReduceBoundaryMatrix()
        {
            var invLow = new int[filtration.Count];
            for (int i = 0; i < filtration.Count; i++)
            {
                invLow[i] = -1;
                int l = low[i];
                int j = i;
                while (l != -1 && j != -1)
                {
                    j = invLow[l];
                    if (j != -1)
                    {
                        int newL = -1;
                        for (int k = 0; k <= l; k++)
                        {
                            byte b = (byte)(boundaryMatrix[i, k] ^ boundaryMatrix[j, k]);
                            if (b != 0) newL = k;
                            boundaryMatrix[i, k] = b;
                        }
                        l = newL;
                    }
                }
                low[i] = l;
                if (l != -1) invLow[l] = i;
            }
        }
         
        private void ExtractPersistencePairs()
        {
            persistencePairs = new List<PersistencePair>();
            for (int j = filtration.Count - 1; j >= 0; j--)
            {
                int i = low[j];
                if (i != -2)
                {
                    if (i == -1)
                    {
                        int dimension = filtration[j].Dimension;
                        double radius = filtration[j].radius;
                        persistencePairs.Add(new PersistencePair(dimension, j, radius)); // homology class that never dies
                    }
                    else
                    {
                        low[i] = -2; // already paired
                        int dimension = filtration[i].Dimension;
                        double radius1 = filtration[i].radius;
                        double radius2 = filtration[j].radius;
                        if (radius1 < radius2)
                            persistencePairs.Add(new PersistencePair(dimension, i, j, radius1, radius2)); // homology class that dies
                    }
                }
            }
            persistencePairs.Sort((x, y) => x.positive.CompareTo(y.positive));
        }

        public string BoundaryMatrix()
        {
            var result = string.Empty;
            for (int i = 0; i < boundaryMatrix.GetLength(0); i++)
            {
                result += "[";
                for (int j = 0; j < boundaryMatrix.GetLength(1); j++)
                {
                    if (boundaryMatrix[i, j] == 0) result += " ";
                    else result += String.Format("{0,1}", boundaryMatrix[i, j]);
                }
                result += "]\n";
            }
            return result;
        }

        public string PersistencePairs()
        {
            var result = string.Empty;
            for (int i = 0; i < persistencePairs.Count; i++)
                result += persistencePairs[i].ToString() + "\n";
            return result;
        }
    }
}
