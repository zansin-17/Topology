using System.Collections;
using System.Collections.Specialized;

namespace Homology
{
    internal class Simplex
    {
        private readonly int[] indices;
        private readonly int hash;

        public Simplex(params int[] indices) // indices must be in strictly increasing order
        {
            this.indices = indices;
            hash = indices.Sum();
        }

        public int Dimension => indices.Length - 1;

        public int GetElement(int i) => indices[i];

        public override int GetHashCode() => hash;

        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (!obj.GetType().Equals(GetType())) return false;
            Simplex s = (Simplex)obj;
            if (Dimension != s.Dimension) return false;
            for (int i = 0; i <= Dimension; i++)
                if (indices[i] != s.indices[i]) return false;
            return true;
        }

        public Simplex GetFacet(int i)
        {
            int[] newIndices = new int[Dimension];
            if (i > 0) Array.Copy(indices, 0, newIndices, 0, i);
            if (i < Dimension) Array.Copy(indices, i + 1, newIndices, i, Dimension - i);
            return new Simplex(newIndices);
        }

        public override string ToString()
        {
            return "[" + string.Join(",", indices) + "]";
        }
    }

    internal class SimplicialComplex : Complex
    {
        public static int[][] Disk = new int[][] { new int[] { 1, 2, 3 } };

        public static int[][] Ball = new int[][] { new int[] { 1, 2, 3, 4 } };

        public static int[][] Figure_eight = new int[][] { new int[] { 1, 2 }, new int[] { 2, 3 }, new int[] { 1, 3 }, new int[] { 1, 4 }, new int[] { 4, 5 }, new int[] { 1, 5 } };

        public static int[][] Sphere = new int[][] { new int[] { 1, 2, 3 }, new int[] { 1, 2, 4 }, new int[] { 1, 3, 4 }, new int[] { 2, 3, 4 } };

        public static int[][] Band = new int[][] { new int[] { 1, 2, 3 }, new int[] { 2, 3, 4 }, new int[] { 3, 4, 5 },
                new int[] { 4, 5, 6 }, new int[] { 1, 5, 6 }, new int[] { 1, 2, 6 } };

        public static int[][] Moebius_band = new int[][] { new int[] { 1, 2, 3 }, new int[] { 2, 3, 4 }, new int[] { 3, 4, 5 },
                new int[] { 1, 4, 5 }, new int[] { 1, 2, 5 } };

        public static int[][] Torus = new int[][] { new int[] { 1, 3, 7 }, new int[] { 1, 2, 3 }, new int[] { 2, 3, 6 }, new int[] { 3, 4, 6 }, new int[] { 4, 6, 7 }, new int[] { 1, 6, 7 },
                new int[] { 2, 5, 6 }, new int[] { 1, 5, 6 }, new int[] { 2, 5, 7 }, new int[] { 3, 5, 7 }, new int[] { 3, 4, 5 }, new int[] { 1, 4, 5 },
                new int[] { 1, 2, 4 }, new int[] { 2, 4, 7 } };

        public static int[][] Klein_bottle = new int[][] { new int[] { 2, 3, 7 }, new int[] { 1, 2, 3 }, new int[] { 1, 3, 5 }, new int[] { 1, 5, 7 }, new int[] { 1, 4, 7 }, new int[] { 2, 4, 6 },
                new int[] { 1, 2, 6 }, new int[] { 1, 6, 8 }, new int[] { 1, 4, 8 }, new int[] { 2, 4, 8 }, new int[] { 3, 4, 7 }, new int[] { 3, 4, 6 },
                new int[] { 3, 5, 6 }, new int[] { 5, 6, 8 }, new int[] { 2, 5, 8 }, new int[] { 2, 5, 7 } };

        public static int[][] Projective_plane = new int[][] { new int[] { 1, 3, 4 }, new int[] { 1, 4, 5 }, new int[] { 1, 2, 5 }, new int[] { 2, 3, 4 }, new int[] { 2, 4, 6 },
                new int[] { 4, 5, 6 }, new int[] { 3, 5, 6 }, new int[] { 2, 3, 5 }, new int[] { 1, 2, 6 }, new int[] { 1, 3, 6 } };

        public static int[][] Dunce_hat = new int[][] { new int[] { 1, 2, 4 }, new int[] { 1, 3, 4 }, new int[] { 3, 4, 8 }, new int[] { 2, 3, 8 }, new int[] { 1, 2, 8 }, new int[] { 1, 7, 8 },
                new int[] { 1, 2, 7 }, new int[] { 2, 3, 5 }, new int[] { 2, 4, 5 }, new int[] { 4, 5, 6 }, new int[] { 4, 6, 8 }, new int[] { 6, 7, 8 },
                new int[] { 1, 3, 5 }, new int[] { 1, 5, 6 }, new int[] { 1, 3, 6 }, new int[] { 3, 6, 7 }, new int[] { 2, 3, 7 } };

        public static int[][] Dunce_hat_3_fold = new int[][] { new int[] { 1, 2, 4 }, new int[] { 1, 3, 4 }, new int[] { 3, 4, 8 }, new int[] { 2, 3, 8 }, new int[] { 1, 2, 8 }, new int[] { 1, 7, 8 },
                new int[] { 1, 3, 7 }, new int[] { 2, 3, 5 }, new int[] { 2, 4, 5 }, new int[] { 4, 5, 6 }, new int[] { 4, 6, 8 }, new int[] { 6, 7, 8 },
                new int[] { 1, 3, 5 }, new int[] { 1, 5, 6 }, new int[] { 1, 2, 6 }, new int[] { 2, 6, 7 }, new int[] { 2, 3, 7 } };

        private readonly List<OrderedDictionary> simplices = new List<OrderedDictionary>();

        public SimplicialComplex(int[][] indices)
        {
            for (int i = 0; i < indices.GetLength(0); i++)
                AddSimplex(new Simplex(indices[i]));
            ComputeHomology();
        }

        public override int Dimension => simplices.Count - 1;

        public override int Count(int dim) => simplices[dim].Count;

        private void AddSimplex(Simplex simplex)
        {
            int dim = simplex.Dimension;
            while (Dimension < dim) simplices.Add(new OrderedDictionary());
            try { simplices[dim].Add(simplex, simplices[dim].Count); }
            catch (ArgumentException) { return; }
            if (dim == 0) return;
            for (int i = dim; i >= 0; i--)
                AddSimplex(simplex.GetFacet(i));
        }

        private int GetIndex(Simplex simplex)
        {
            int dim = simplex.Dimension;
            if (dim > Dimension) return -1;
            OrderedDictionary dictionary = simplices[dim];
            var ret = dictionary[simplex];
            if (ret == null) return -1;
            return (int)ret;
        }

        private Simplex? GetSimplex(int dim, int index)
        {
            try
            {
                OrderedDictionary dictionary = simplices[dim];
                return (Simplex)dictionary.Cast<DictionaryEntry>().ElementAt(index).Key;
            }
            catch (ArgumentException) { return null; }
        }

        public override IntMatrix CreateBoundaryMatrix(int dim)
        {
            if (dim < 0 || dim > Dimension + 1) return new IntMatrix(0, 0);
            if (dim == 0) return new IntMatrix(0, simplices[0].Count);
            if (dim == Dimension + 1) return new IntMatrix(simplices[Dimension].Count, 0);
            var matrix = new IntMatrix(simplices[dim - 1].Count, simplices[dim].Count);
            foreach (DictionaryEntry item in simplices[dim])
            {
                Simplex s1 = (Simplex)item.Key;
                int j = (int)item.Value;
                for (int k = 0; k <= s1.Dimension; k++)
                {
                    Simplex s2 = s1.GetFacet(k);
                    int i = GetIndex(s2);
                    matrix.SetElementAt(i, j, (k & 1) == 0 ? 1 : -1);
                }
            }
            return matrix;
        }

        protected override string ComplexElementToString(int dim, int index)
        {
            return GetSimplex(dim, index).ToString();
        }
    }
}
