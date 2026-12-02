namespace Homology
{
    internal class CellComplex : Complex
    {
        public static int[][][] Figure_eight = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 }, new int[] { 1, -1 } } };

        public static int[][][] Sphere = new int[][][] { new int[][] { new int[] { }, new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 2, -3 }, new int[] { 3, -1 } },
                                           new int[][] { new int[] { 1, 2, 3 }, new int[] { 1, 2, 3 } } };

        public static int[][][] Sphere2 = new int[][][] { new int[][] { new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } } };

        public static int[][][] Sphere3 = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1 }, new int[] { 1 } } };

        public static int[][][] Sphere4 = new int[][][] { new int[][] { new int[] { }, new int[] { }, new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -3 }, new int[] { 1, -4 }, new int[] { 2, -3 }, new int[] { 2, -4 }, new int[] { 3, -4 } },
                                           new int[][] { new int[] { 1, 4, -2 }, new int[] { 2, 6, -3 }, new int[] { 1, 5, -3 }, new int[] { 4, 6, -5 } } };

        public static int[][][] Three_sphere = new int[][][] { new int[][] { new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } } };

        public static int[][][] Four_sphere = new int[][][] { new int[][] { new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } } };

        public static int[][][] Four_ball = new int[][][] { new int[][] { new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2 } }};

        public static int[][][] Torus = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 }, new int[] { 1, -1 }, new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 2, -3 }, new int[] { -1, -2, 3 } } };

        public static int[][][] Torus2 = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 }, new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 2, -1, -2 } } };

        public static int[][][] Two_torus = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 }, new int[] { 1, -1 }, new int[] { 1, -1 }, new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 2, 3, 4, -1, -2, -3, -4 } } };

        public static int[][][] Hexagonal_torus1 = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 }, new int[] { 1, -1 }, new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 2, 3, -1, -2, -3 } } }; // Torus with a "pinched" point (not a torus)

        public static int[][][] Hexagonal_torus2 = new int[][][] { new int[][] { new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 2, -1 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, 2, 3, -1, -2, -3 } } }; // Torus

        public static int[][][] Klein_bottle = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 }, new int[] { 1, -1 }, new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 2, -3 }, new int[] { 1, -2, 3 } } };

        public static int[][][] Klein_bottle2 = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 }, new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 2, 1, -2 } } };

        public static int[][][] Projective_plane = new int[][][] { new int[][] { new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 }, new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, -2, -3 }, new int[] { 1, -2, 3 } } };

        public static int[][][] Projective_plane2 = new int[][][] { new int[][] { new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 1, -2 } },
                                           new int[][] { new int[] { 1, -2, 1, -2 } } };

        public static int[][][] Projective_plane3 = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 1 } } };

        public static int[][][] Projective_sphere = new int[][][] { new int[][] { new int[] { }, new int[] { }, new int[] { }, new int[] { } },
                                           new int[][] { new int[] { 1, -2 }, new int[] { 2, -3 }, new int[] { 3, -4 }, new int[] { 4, -1 }, new int[] { 1, -3 }, new int[] { 2, -4 } },
                                           new int[][] { new int[] { 1, 2, 3, 4 }, new int[] { -1, -6, 3, 5 }, new int[] { -4, -5, 2, -6 } },
                                           new int[][] { new int[] { 1, 2, 3, -1, -2, -3 } } };

        public static int[][][] Projective_sphere2 = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 1 } },
                                           new int[][] { new int[] { 1, -1 } } };

        public static int[][][] Projective_four_sphere = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 1 } },
                                           new int[][] { new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 1 } } };

        public static int[][][] Projective_five_sphere = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 1 } },
                                           new int[][] { new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 1 } },
                                           new int[][] { new int[] { 1, -1 } } };

        public static int[][][] Dunce_hat = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 1, -1 } } };

        public static int[][][] Dunce_hat_3_fold = new int[][][] { new int[][] { new int[] { } },
                                           new int[][] { new int[] { 1, -1 } },
                                           new int[][] { new int[] { 1, 1, 1 } } };

        private readonly int[][][] cells;

        public CellComplex(int[][][] cells)
        {
            this.cells = cells;
            ComputeHomology();
        }

        public override int Dimension => cells.Length - 1;

        public override int Count(int dim) => cells[dim].Length;

        public override IntMatrix CreateBoundaryMatrix(int dim)
        {
            if (dim < 0 || dim > Dimension + 1) return new IntMatrix(0, 0);
            if (dim == 0) return new IntMatrix(0, cells[0].Length);
            if (dim == Dimension + 1) return new IntMatrix(cells[Dimension].Length, 0);
            var matrix = new IntMatrix(cells[dim - 1].Length, cells[dim].Length);
            for (int j = 0; j < cells[dim].Length; j++)
            {
                var el = cells[dim][j];
                for (int i = 0; i < cells[dim - 1].Length; i++)
                {
                    int sum = 0;
                    for (int k = 0; k < el.Length; k++)
                        if (el[k] == i + 1) sum++;
                        else if (el[k] == -(i + 1)) sum--;
                    matrix.SetElementAt(i, j, sum);
                }
            }
            return matrix;
        }

        protected override string ComplexElementToString(int dim, int index)
        {
            string s = (index + 1) + ":(";
            int[] cell = cells[dim][index];
            for (int i = 0; i < cell.Length; i++)
            {
                if (cell[i] > 0 && i > 0) s += "+";
                s += cell[i].ToString();
            }
            s += ")";
            return s;
        }

        protected override string CycleElementToString(int dim, int index)
        {
            return (index + 1).ToString();
        }
    }
}
