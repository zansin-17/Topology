namespace Homology
{
    internal class IntMatrix
    {
        private readonly int rows, cols;
        private readonly int[,] matrix;

        public IntMatrix(int rows, int cols)
        {
            matrix = new int[rows, cols];
            this.rows = rows;
            this.cols = cols;
        }

        public IntMatrix(int[,] matrix)
        {
            this.matrix = matrix;
            rows = matrix.GetLength(0);
            cols = matrix.GetLength(1);
        }

        public static IntMatrix Identity(int dim)
        {
            var result = new IntMatrix(dim, dim);
            for (int i = 0; i < dim; i++) result.matrix[i, i] = 1;
            return result;
        }

        public int Rows => rows;

        public int Cols => cols;

        public int MinDim => Math.Min(rows, cols);

        public int MaxDim => Math.Max(rows, cols);

        public int GetElementAt(int row, int col) => matrix[row, col];

        public void SetElementAt(int row, int col, int value) => matrix[row, col] = value;

        public IntMatrix Clone() => new IntMatrix((int[,])matrix.Clone());

        public override bool Equals(object? m)
        {
            if (m == null) return false;
            if (!(m is IntMatrix)) return false;
            var mat = m as IntMatrix;
            if (rows != mat.rows || cols != mat.cols) return false;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (matrix[i, j] != mat.matrix[i, j]) return false;
            return true;
        }

        public bool IsZero()
        {
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (matrix[i, j] != 0) return false;
            return true;
        }

        public bool IsDiagonal()
        {
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (matrix[i, j] != 0 && i != j) return false;
            return true;
        }

        public bool IsIdentity()
        {
            if (rows != cols) return false;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (i != j) { if (matrix[i, j] != 0) return false; }
                    else if (matrix[i, j] != 1) return false;
            return true;
        }

        public IntMatrix Transpose()
        {
            var result = new IntMatrix(cols, rows);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result.matrix[j, i] = matrix[i, j];
            return result;
        }

        public static IntMatrix? operator +(IntMatrix mat) => mat;

        public static IntMatrix? operator -(IntMatrix mat)
        {
            if (mat == null) return null;
            int rows = mat.rows;
            int cols = mat.cols;
            IntMatrix result = new IntMatrix(rows, cols);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result.matrix[i, j] = -mat.matrix[i, j];
            return result;
        }

        public static IntMatrix? operator +(IntMatrix mat1, IntMatrix mat2)
        {
            if (mat1 == null || mat2 == null) return null;
            int rows = mat1.rows;
            int cols = mat1.cols;
            if (rows != mat2.rows || cols != mat2.cols) return null;
            IntMatrix result = new IntMatrix(rows, cols);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result.matrix[i, j] = mat1.matrix[i, j] + mat2.matrix[i, j];
            return result;
        }

        public static IntMatrix? operator -(IntMatrix mat1, IntMatrix mat2)
        {
            if (mat1 == null || mat2 == null) return null;
            int rows = mat1.rows;
            int cols = mat1.cols;
            if (rows != mat2.rows || cols != mat2.cols) return null;
            IntMatrix result = new IntMatrix(rows, cols);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result.matrix[i, j] = mat1.matrix[i, j] - mat2.matrix[i, j];
            return result;
        }

        public static IntMatrix? operator *(IntMatrix mat1, IntMatrix mat2)
        {
            if (mat1 == null || mat2 == null) return null;
            if (mat1.cols != mat2.rows) return null;
            int rows = mat1.rows;
            int cols = mat2.cols;
            int inter = mat1.cols;
            IntMatrix result = new IntMatrix(rows, cols);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                {
                    int dotProduct = 0;
                    for (int k = 0; k < inter; k++)
                        dotProduct += mat1.matrix[i, k] * mat2.matrix[k, j];
                    result.matrix[i, j] = dotProduct;
                }
            return result;
        }

        public void RowOp(int dest, int source, int a, int k = 0) // row dest += a * row source (skip first k columns)
        {
            if (dest == source) return;
            for (int j = k; j < cols; j++)
                matrix[dest, j] += a * matrix[source, j];
        }

        public void ColOp(int dest, int source, int a, int k = 0) // col dest += a * col source (skip first k rows)
        {
            if (dest == source) return;
            for (int i = k; i < rows; i++)
                matrix[i, dest] += a * matrix[i, source];
        }

        public void RowSwap(int row1, int row2, int k = 0)
        {
            if (row1 == row2) return;
            for (int j = k; j < cols; j++)
            {
                int temp = matrix[row1, j];
                matrix[row1, j] = matrix[row2, j];
                matrix[row2, j] = temp;
            }
        }

        public void ColSwap(int col1, int col2, int k = 0)
        {
            if (col1 == col2) return;
            for (int i = k; i < rows; i++)
            {
                int temp = matrix[i, col1];
                matrix[i, col1] = matrix[i, col2];
                matrix[i, col2] = temp;
            }
        }

        public void RowScale(int row, int a, int k = 0)
        {
            for (int j = k; j < cols; j++)
                matrix[row, j] *= a;
        }

        public void ColScale(int col, int a, int k = 0)
        {
            for (int i = k; i < rows; i++)
                matrix[i, col] *= a;
        }

        public (IntMatrix, IntMatrix, IntMatrix) SmithForm(int ofs = 0) // returns change-of-basis matrices S and T and the inverses of T
        {
            var S = IntMatrix.Identity(rows);
            var T = IntMatrix.Identity(cols);
            var TI = IntMatrix.Identity(cols);
            int rnk = 0;

            // the first rnk + ofs rows and rnk columns are guaranteed to be 0 except for the diagonal

            void SmithRowOp(int dest, int source, int a)
            {
                RowOp(dest, source, a, rnk);
                S.ColOp(source, dest, -a);
            }

            void SmithColOp(int dest, int source, int a)
            {
                ColOp(dest, source, a, rnk + ofs);
                T.RowOp(source, dest, -a);
                TI.ColOp(dest, source, a);
            }

            void SmithRowSwap(int row1, int row2)
            {
                RowSwap(row1, row2, rnk);
                S.ColSwap(row1, row2);
            }

            void SmithColSwap(int col1, int col2)
            {
                ColSwap(col1, col2, rnk + ofs);
                T.RowSwap(col1, col2);
                TI.ColSwap(col1, col2);
            }

            for (; rnk < cols; rnk++)
            {
                // get element with minimum non-0 absolute value in the block
                int min = 0, mini = rnk + ofs, minj = rnk;
                for (int i = rnk + ofs; i < rows; i++)
                    for (int j = rnk; j < cols; j++)
                    {
                        int val = matrix[i, j];
                        if (val != 0 && (min == 0 || Math.Abs(val) < Math.Abs(min)))
                        {
                            min = val;
                            mini = i;
                            minj = j;
                        }
                    }

                // if the block contains only 0's, the matrix is already in the correct form
                if (min == 0) return (S, T, TI);

                // create element that divides all elements in its row and column
                bool repeat;
                do
                {
                    repeat = false;

                    // check if min divides everything in its column
                    for (int i = rnk + ofs; i < rows; i++)
                    {
                        if (i == mini) continue;
                        int el = matrix[i, minj];
                        if (el == 0) continue;
                        int mod = el % min;
                        if (mod != 0)
                        {
                            // if min does not divide element, its mod becomes the new min
                            SmithRowOp(i, mini, -el / min);
                            min = mod;
                            mini = i;
                            repeat = true;

                            if (mod != matrix[mini, minj]) throw new Exception();
                            break;
                        }
                    }
                    if (repeat) continue;

                    // check if min divides everything in its row
                    for (int j = rnk; j < cols; j++)
                    {
                        if (j == minj) continue;
                        int el = matrix[mini, j];
                        if (el == 0) continue;
                        int mod = el % min;
                        if (mod != 0)
                        {
                            // if min does not divide element, its mod becomes the new min
                            SmithColOp(j, minj, -el / min);
                            min = mod;
                            minj = j;
                            repeat = true;

                            if (mod != matrix[mini, minj]) throw new Exception();
                            break;
                        }
                    }
                } while (repeat);

                // put element in position (rnk + ofs, rnk), making it a pivot
                SmithRowSwap(mini, rnk + ofs);
                SmithColSwap(minj, rnk);

                // use pivot to zero out column rnk
                for (int i = rnk + ofs + 1; i < rows; i++)
                    if (matrix[i, rnk] != 0) SmithRowOp(i, rnk + ofs, -matrix[i, rnk] / min);

                // use pivot to zero out row rnk + ofs
                for (int j = rnk + 1; j < cols; j++)
                    if (matrix[rnk + ofs, j] != 0) SmithColOp(j, rnk, -matrix[rnk + ofs, j] / min);

                // make pivot positive
                if (min < 0)
                {
                    matrix[rnk + ofs, rnk] = -min;
                    if (rows > cols) S.ColScale(rnk + ofs, -1);
                    else { T.RowScale(rnk, -1); TI.ColScale(rnk, -1); }
                }
            }
            return (S, T, TI);
        }

        public override string ToString()
        {
            var result = string.Empty;
            for (int i = 0; i < rows; i++)
            {
                result += "[";
                for (int j = 0; j < cols; j++)
                {
                    result += String.Format("{0,3}", matrix[i, j]);
                }
                result += " ]\n";
            }
            return result;
        }

        public override int GetHashCode()
        {
            throw new NotImplementedException();
        }
    }
}
