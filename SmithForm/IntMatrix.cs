namespace SmithForm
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

        public void RowOp(int dest, int source, int a) // row dest += a * row source
        {
            if (dest == source) return;
            for (int j = 0; j < cols; j++)
                matrix[dest, j] += a * matrix[source, j];
        }

        public void ColOp(int dest, int source, int a) // col dest += a * col source
        {
            if (dest == source) return;
            for (int i = 0; i < rows; i++)
                matrix[i, dest] += a * matrix[i, source];
        }

        public void RowSwap(int row1, int row2)
        {
            if (row1 == row2) return;
            for (int j = 0; j < cols; j++)
            {
                int temp = matrix[row1, j];
                matrix[row1, j] = matrix[row2, j];
                matrix[row2, j] = temp;
            }
        }

        public void ColSwap(int col1, int col2)
        {
            if (col1 == col2) return;
            for (int i = 0; i < rows; i++)
            {
                int temp = matrix[i, col1];
                matrix[i, col1] = matrix[i, col2];
                matrix[i, col2] = temp;
            }
        }

        public void RowScale(int row, int a)
        {
            for (int j = 0; j < cols; j++)
                matrix[row, j] *= a;
        }

        public void ColScale(int col, int a)
        {
            for (int i = 0; i < rows; i++)
                matrix[i, col] *= a;
        }

        public (IntMatrix, IntMatrix, IntMatrix, IntMatrix) SmithForm() // returns change-of-basis matrices S and T and their inverses
        {
            var S = IntMatrix.Identity(rows);
            var T = IntMatrix.Identity(cols);
            var Si = IntMatrix.Identity(rows);
            var Ti = IntMatrix.Identity(cols);
            int rnk = 0;

            void SmithRowOp(int dest, int source, int a)
            {
                RowOp(dest, source, a);
                S.ColOp(source, dest, -a);
                Si.RowOp(dest, source, a);
            }

            void SmithColOp(int dest, int source, int a)
            {
                ColOp(dest, source, a);
                T.RowOp(source, dest, -a);
                Ti.ColOp(dest, source, a);
            }

            void SmithRowSwap(int row1, int row2)
            {
                RowSwap(row1, row2);
                S.ColSwap(row1, row2);
                Si.RowSwap(row1, row2);
            }

            void SmithColSwap(int col1, int col2)
            {
                ColSwap(col1, col2);
                T.RowSwap(col1, col2);
                Ti.ColSwap(col1, col2);
            }

            void SmithRowFlip(int row1) // flips the sign of the given row
            {
                RowScale(row1, -1);
                S.ColScale(row1, -1);
                Si.RowScale(row1, -1);
            }

            // diagonalize the matrix
            for (; rnk < cols; rnk++)
            {
                // the first rnk rows and rnk columns are guaranteed to be 0 except for the diagonal
                // get element with minimum non-0 absolute value in the lower-rigth block
                int min = 0, mini = rnk, minj = rnk;
                for (int i = rnk; i < rows; i++)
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

                // if the block contains only 0's, the matrix is already diagonal
                if (min == 0) break;

                // create element that divides all elements in its row and column
                bool repeat;
                do
                {
                    repeat = false;

                    // check if min divides everything in its column
                    for (int i = rnk; i < rows; i++)
                    {
                        int el = matrix[i, minj];
                        int mod = el % min;
                        if (mod != 0)
                        {
                            // if min does not divide element, its mod becomes the new min
                            SmithRowOp(i, mini, -el / min);
                            min = mod;
                            mini = i;
                            repeat = true;
                            break;
                        }
                    }
                    if (repeat) continue;

                    // check if min divides everything in its row
                    for (int j = rnk; j < cols; j++)
                    {
                        int el = matrix[mini, j];
                        int mod = el % min;
                        if (mod != 0)
                        {
                            // if min does not divide element, its mod becomes the new min
                            SmithColOp(j, minj, -el / min);
                            min = mod;
                            minj = j;
                            repeat = true;
                            break;
                        }
                    }
                } while (repeat);

                // put element in position (rnk, rnk), becoming pivot
                SmithRowSwap(mini, rnk);
                SmithColSwap(minj, rnk);

                // use pivot to zero-out column rnk
                for (int i = rnk + 1; i < rows; i++)
                    SmithRowOp(i, rnk, -matrix[i, rnk] / min);

                // use pivot to zero-out row rnk
                for (int j = rnk + 1; j < cols; j++)
                    SmithColOp(j, rnk, -matrix[rnk, j] / min);

                // make pivot positive
                if (min < 0) SmithRowFlip(rnk);
            }

            // the matrix is now diagonal
            // ensure that every diagonal element divides the next
            for (int i = 0; i < rnk - 1; i++)
            {
                for (int j = i + 1; j < rnk; j++)
                {
                    int a = matrix[i, i];
                    int b = matrix[j, j];

                    if (b % a == 0) continue;

                    (int x, int y) = Bezout(a, b);

                    SmithColOp(j, i, x);
                    SmithRowOp(i, j, y);

                    // now matrix[i,j] = gcd(a,b)

                    int gcd = matrix[i, j];

                    SmithColOp(i, j, -a / gcd);

                    // now matrix[i,i] = 0 and matrix[j,i] = -lcm(a,b)

                    SmithRowOp(j, i, -b / gcd);

                    // now matrix[j,j] = 0 and matrix[j,i] = -lcm(a,b)

                    SmithRowFlip(j);
                    SmithColSwap(i, j);
                }
            }

            return (S, T, Si, Ti);
        }

        private (int, int) Bezout(int a, int b) // returns x, y such that xa + yb = gcd(a,b)
        {
            int x0 = 1, y0 = 0; // coefficients for a
            int x1 = 0, y1 = 1; // coefficients for b

            while (b != 0)
            {
                int q = a / b;
                int r = a % b;

                a = b;
                b = r;

                int x2 = x0 - q * x1;
                int y2 = y0 - q * y1;

                x0 = x1;
                y0 = y1;
                x1 = x2;
                y1 = y2;
            }

            // now a = gcd, and x0, y0 are the Bezout coefficients
            return (x0, y0);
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
