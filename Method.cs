using System;

namespace lab12_add
{
    class Method
    {
        // ---------- Метод Гауса для розв'язання системи A * X = B ----------
        public static bool Gauss(double[,] A, double[] B, int n, ref double[] X)
        {
            X = new double[n];

            // прямий хід з частковим вибором головного елемента
            for (int k = 0; k < n; k++)
            {
                double max = Math.Abs(A[k, k]);
                int pivot = k;

                for (int i = k + 1; i < n; i++)
                {
                    double v = Math.Abs(A[i, k]);
                    if (v > max)
                    {
                        max = v;
                        pivot = i;
                    }
                }

                if (max < 1e-12)
                    return false;   // вироджена система

                if (pivot != k)
                {
                    for (int j = k; j < n; j++)
                    {
                        double tmp = A[k, j];
                        A[k, j] = A[pivot, j];
                        A[pivot, j] = tmp;
                    }
                    double tmpB = B[k];
                    B[k] = B[pivot];
                    B[pivot] = tmpB;
                }

                for (int i = k + 1; i < n; i++)
                {
                    double factor = A[i, k] / A[k, k];
                    A[i, k] = 0;
                    for (int j = k + 1; j < n; j++)
                        A[i, j] -= factor * A[k, j];
                    B[i] -= factor * B[k];
                }
            }

            // зворотний хід
            for (int i = n - 1; i >= 0; i--)
            {
                double s = B[i];
                for (int j = i + 1; j < n; j++)
                    s -= A[i, j] * X[j];

                if (Math.Abs(A[i, i]) < 1e-12)
                    return false;

                X[i] = s / A[i, i];
            }

            return true;
        }

        // ---------- Sum ----------
        static double Sum(int n, double[] y)
        {
            double s = 0;
            for (int i = 0; i < n; i++)
                s += y[i];
            return s;
        }

        // ---------- Step ----------
        static void Step(int n, double[] y, ref double[] x)
        {
            for (int i = 0; i < n; i++)
                x[i] *= y[i];
        }

        // ---------- Побудова системи (12.2.5) та знаходження коефіцієнтів k ----------
        public static bool Aprox(double[] xe, double[] ye, int ne, ref double[] k, int m)
        {
            int mp1 = m + 1;
            double[] xs = new double[ne];
            double[] b = new double[mp1];
            double[,] a = new double[mp1, mp1];

            int i, j, l;

            // xs = 1
            for (i = 0; i < ne; i++)
                xs[i] = 1;

            // перший рядок A
            for (j = 0; j < mp1; j++)
            {
                a[0, j] = Sum(ne, xs);
                Step(ne, xe, ref xs);
            }

            // останній стовпець A
            for (i = 1; i < mp1; i++)
            {
                a[i, mp1 - 1] = Sum(ne, xs);
                Step(ne, xe, ref xs);
            }

            // розсилання першого рядка
            for (j = 1; j < m; j++)
            {
                l = 1;
                for (i = j - 1; i >= 0; i--)
                {
                    a[l, i] = a[0, j];
                    l++;
                }
            }

            // розсилання останнього стовпця
            for (i = 0; i < m; i++)
            {
                l = m;
                for (j = i + 1; j < mp1; j++)
                {
                    a[j, l - 1] = a[i, mp1 - 1];
                    l--;
                }
            }

            // вектор правих частин b
            for (i = 0; i < ne; i++)
                xs[i] = ye[i];

            for (j = 0; j < mp1; j++)
            {
                b[j] = Sum(ne, xs);
                Step(ne, xe, ref xs);
            }

            if (!Gauss(a, b, mp1, ref k))
                return false;

            return true;
        }

        // ---------- Табулювання апроксимуючого полінома ----------
        public static void AprTab(
            double al, double bl,
            double[] k, int m,
            int ngr,
            ref double[] xg, ref double[] yg)
        {
            double h = (bl - al) / (ngr - 1);
            double g = al;
            double r;
            int i, j;
            double[] x = new double[m + 1];

            for (i = 0; i < ngr; i++)
            {
                r = k[0];
                x[0] = 1;

                for (j = 1; j <= m; j++)
                {
                    x[j] = x[j - 1] * g;
                    r += k[j] * x[j];
                }

                xg[i] = g;
                yg[i] = r;
                g += h;
            }
        }
    }
}
