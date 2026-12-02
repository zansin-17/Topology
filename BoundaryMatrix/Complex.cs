namespace Homology
{
    internal abstract class Complex
    {
        protected IntMatrix[] boundary;
        protected int[] nullity;
        protected int[] rank;
        protected int euler;
        protected int[] betti;
        protected List<int>[] torsion;
        protected List<List<int>>[] freeCycles;
        protected List<List<int>>[] torsionCycles;

        public abstract int Dimension { get; }
        public abstract int Count(int dim);
        public abstract IntMatrix CreateBoundaryMatrix(int dim);
        protected abstract string ComplexElementToString(int dim, int index);

        protected virtual string CycleElementToString(int dim, int index) => ComplexElementToString(dim, index);

        protected List<int> CreateCycleFromBasis(IntMatrix basis, int col)
        {
            var result = new List<int>();
            for (int row = 0; row < basis.Rows; row++)
            {
                int el = basis.GetElementAt(row, col);
                if (el > 0) for (int i = 0; i < el; i++) result.Add(row + 1);
                else if (el < 0) for (int i = 0; i < -el; i++) result.Add(-row - 1);
            }
            return result;
        }

        protected void ComputeHomology()
        {
            int N = Dimension + 2;

            boundary = new IntMatrix[N];
            for (int i = 0; i < boundary.Length; i++)
                boundary[i] = CreateBoundaryMatrix(i);
            for (int i = 0; i < boundary.Length - 1; i++) // consistency check
                if (!(boundary[i] * boundary[i + 1]).IsZero())
                    throw new Exception();
            nullity = new int[N];
            rank = new int[N];
            euler = 0;
            betti = new int[N - 1];
            torsion = new List<int>[N - 1];
            freeCycles = new List<List<int>>[N - 1];
            torsionCycles = new List<List<int>>[N - 1];

            nullity[0] = boundary[0].Cols;
            rank[0] = 0;

            IntMatrix nextBasis = IntMatrix.Identity(boundary[0].Cols);
            IntMatrix nextBasisI = IntMatrix.Identity(boundary[0].Cols);

            for (int i = 0; i < N - 1; i++)
            {
                // assuming the last null[i] columns of M[i] are 0 (i.e., the kernel is exposed), and nextBasis and nextBasisI are change-of-basis matrices for the domain C[i]
                boundary[i + 1] = nextBasisI * boundary[i + 1]; // express M[i+1] in the basis that exposes the kernel of M[i]; its first rank[i] rows must become zero because M[i]M[i+1]=0
                // note that (M[i] invT) (T M[i+1]) = M[i]M[i+1] = 0, so these two are the same boundary matrices expressed in the basis of C[i] that exposes the kernel of M[i]
                IntMatrix basis = nextBasis; // the columns of this matrix are the basis of C[i] that exposes the kernel of M[i], expressed wrt the canonical basis of C[i]

                (var S, nextBasisI, nextBasis) = boundary[i + 1].SmithForm(rank[i]); // diagonalize the last rows of M[i+1] without touching its first rank[i] rows (which are 0)
                // nextBasis and its inverse will be used in the next iteration to transform M[i+2]

                basis = basis * S; // update the basis of C[i] to match this transformation of M[i+1]. this is the basis of C[i] that exposes how Im(M[i+1]) sits in Ker(M[i])
                // now the last columns of basis are a basis of the homology group H[i]

                // alternatively, in SmithForm we can perform the operations on S directly on basis and the operations on T directly on M[i+2], and just save Ti as nextBasis
                // however, I think multiplying by the change-of-basis matrices is clearer, albeit slower

                torsion[i] = new List<int>();
                freeCycles[i] = new List<List<int>>();
                torsionCycles[i] = new List<List<int>>();

                // compute the rank and nullity of M[i+1] and extract information about what columns of basis contain free cycles and torsion cycles of H[i]
                rank[i + 1] = 0;
                for (int j = 0; j + rank[i] < boundary[i + 1].Rows && j < boundary[i + 1].Cols; j++)
                {
                    int el = boundary[i + 1].GetElementAt(j + rank[i], j);
                    if (el == 0) break;
                    rank[i + 1]++;
                    if (el != 1)
                    {
                        torsion[i].Add(el);
                        torsionCycles[i].Add(CreateCycleFromBasis(basis, j + rank[i]));
                    }
                }
                nullity[i + 1] = boundary[i + 1].Cols - rank[i + 1];
                betti[i] = nullity[i] - rank[i + 1];
                if ((i & 1) == 0) euler += betti[i];
                else euler -= betti[i];
                for (int j = betti[i] - 1; j >= 0; j--)
                    freeCycles[i].Add(CreateCycleFromBasis(basis, basis.Rows - j - 1));
            }
        }

        private string ArrayToString(int[] array)
        {
            string s = string.Empty;
            for (int i = 0; i < array.Length; i++)
            {
                s += array[i].ToString();
                if (i < array.Length - 1) s += ", ";
            }
            return s;
        }

        private string CycleToString(List<int> cycle, int dim)
        {
            string s = "(";
            for (int i = 0; i < cycle.Count; i++)
            {
                int index = cycle[i];
                if (index < 0) s += "-";
                else if (i > 0) s += "+";
                s += CycleElementToString(dim, Math.Abs(cycle[i]) - 1);
            }
            s += ")";
            return s;
        }

        public override string ToString()
        {
            string s = string.Empty;
            for (int i = 0; i <= Dimension; i++)
            {
                s += "Dimension " + i + ": { ";
                for (int j = 0; j < Count(i); j++)
                    s += ComplexElementToString(i, j) + " ";
                s += "}\n";
            }
            //for (int i = 0; i < boundary.Length; i++)
            //s += "\ndelta_" + i + " (" + boundary[i].Rows + " x " + boundary[i].Cols + ")\n" + boundary[i];
            //s += "\nNullity: " + ArrayToString(nullity);
            //s += "\nRank:    " + ArrayToString(rank);
            s += "\nEuler characteristic: " + euler;
            s += "\nBetti numbers: " + ArrayToString(betti);
            bool first = true;
            for (int i = 0; i < betti.Length; i++)
                if (betti[i] > 0)
                {
                    if (first) s += "\n";
                    first = false;
                    s += "\nFree cycle basis " + i + ": ";
                    for (int j = 0; j < freeCycles[i].Count; j++)
                    {
                        s += CycleToString(freeCycles[i][j], i);
                        if (j < freeCycles[i].Count - 1) s += " ";
                    }
                }
            first = true;
            for (int i = 0; i < torsion.Length; i++)
                if (torsion[i].Count > 0)
                {
                    if (first) s += "\n";
                    first = false;
                    if (i == 0) s += "\n";
                    s += "\nTorsion cycle basis " + i + ": ";
                    for (int j = 0; j < torsion[i].Count; j++)
                    {
                        s += torsion[i][j] + "-fold ";
                        s += CycleToString(torsionCycles[i][j], i);
                        if (j < torsionCycles[i].Count - 1) s += ", ";
                    }
                }
            return s;
        }
    }
}
