using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

namespace lab12_add
{
    class Draw
    {
        int L = 20;  // відступ

        private void GetMinMax(int n, double[] arr, out double min, out double max)
        {
            min = arr[0];
            max = arr[0];
            for (int i = 1; i < n; i++)
            {
                if (arr[i] < min) min = arr[i];
                if (arr[i] > max) max = arr[i];
            }
        }

        public void Build(
            double[] xe, double[] ye, int ne,
            double[] xg, double[] yg, int ngr,
            PictureBox pb)
        {
            Graphics g = pb.CreateGraphics();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            // 1. min/max
            GetMinMax(ne, xe, out double minx, out double maxx);
            GetMinMax(ne, ye, out double miny, out double maxy);

            if (ngr > 0)
            {
                GetMinMax(ngr, xg, out double minxg, out double maxxg);
                GetMinMax(ngr, yg, out double minyg, out double maxyg);

                if (minxg < minx) minx = minxg;
                if (maxxg > maxx) maxx = maxxg;
                if (minyg < miny) miny = minyg;
                if (maxyg > maxy) maxy = maxyg;
            }

            // невеликий запас
            double dx = (maxx - minx) * 0.05;
            double dy = (maxy - miny) * 0.05;
            minx -= dx; maxx += dx;
            miny -= dy; maxy += dy;

            double kx = (pb.Width - 2 * L) / (maxx - minx);
            double ky = (pb.Height - 2 * L) / (miny - maxy);

            double zx = (pb.Width * minx - L * (minx + maxx)) / (minx - maxx);
            double zy = (pb.Height * maxy - L * (miny + maxy)) / (maxy - miny);

            // координати (0,0)
            int cx = (int)Math.Round(kx * 0 + zx);
            int cy = (int)Math.Round(ky * 0 + zy);

            // 2. ґратка
            int krokx = (pb.Width - 2 * L) / 10;
            int kroky = (pb.Height - 2 * L) / 10;

            using (Pen gridPen = new Pen(Color.LightGray, 1))
            {
                gridPen.DashStyle = DashStyle.Dot;

                for (int i = 0; i <= 10; i++)
                {
                    g.DrawLine(gridPen, L, cy - i * kroky, pb.Width - L, cy - i * kroky);
                    g.DrawLine(gridPen, L, cy + i * kroky, pb.Width - L, cy + i * kroky);
                    g.DrawLine(gridPen, cx + i * krokx, L, cx + i * krokx, pb.Height - L);
                    g.DrawLine(gridPen, cx - i * krokx, L, cx - i * krokx, pb.Height - L);
                }
            }

            // 3. осі
            using (Pen axisPen = new Pen(Color.Black, 2))
            {
                g.DrawLine(axisPen, L, cy, pb.Width - L, cy);      // Ox
                g.DrawLine(axisPen, cx, L, cx, pb.Height - L);     // Oy
            }

            // 4. підписи (простенько)
            using (Font f = new Font("Segoe UI", 8))
            {
                Brush br = Brushes.Black;   // НЕ в using!
                g.DrawString("x", f, br, pb.Width - L - 15, cy - 15);
                g.DrawString("y", f, br, cx + 5, L + 5);
                g.DrawString("0", f, br, cx + 3, cy + 3);
            }

            // 5. апроксимаційна крива (поліном)
            if (ngr > 1)
            {
                using (Pen polyPen = new Pen(Color.Red, 2))
                {
                    for (int i = 1; i < ngr; i++)
                    {
                        Thread.Sleep(1);
                        int x1 = (int)Math.Round(kx * xg[i - 1] + zx);
                        int y1 = (int)Math.Round(ky * yg[i - 1] + zy);
                        int x2 = (int)Math.Round(kx * xg[i] + zx);
                        int y2 = (int)Math.Round(ky * yg[i] + zy);
                        g.DrawLine(polyPen, x1, y1, x2, y2);
                    }
                }
            }

            // 6. експериментальні точки (червоні квадратики)
            using (Pen p = new Pen(Color.Red, 1))
            {
                for (int i = 0; i < ne; i++)
                {
                    int px = (int)Math.Round(kx * xe[i] + zx);
                    int py = (int)Math.Round(ky * ye[i] + zy);
                    g.DrawRectangle(p, px - 3, py - 3, 6, 6);
                }
            }
        }
    }
}
