using lab12_add;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab12_add_2
{
    public partial class Form1 : Form
    {
        int Ne = 0;
        int Ngr = 0;
        int M = 2;

        double[] xe;
        double[] ye;
        double[] xg;
        double[] yg;

        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            InitGrid();
        }

        private void InitGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Xe", "Xe");
            dataGridView1.Columns.Add("Ye", "Ye");
            dataGridView1.Columns[0].Width = 70;
            dataGridView1.Columns[1].Width = 70;
        }

        // ----------- кнопка "Введи (згенерувати)" -----------
        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxNe.Text, out Ne) || Ne < 2)
            {
                MessageBox.Show("Ne має бути цілим числом ≥ 2.");
                return;
            }

            if (!int.TryParse(textBoxNgr.Text, out Ngr) || Ngr < 10)
            {
                MessageBox.Show("Ngr має бути ≥ 10.");
                return;
            }

            if (!int.TryParse(textBoxM.Text, out M) || M < 2 || M > 5)
            {
                MessageBox.Show("Степінь поліному m задайте в межах 2..5.");
                return;
            }

            xe = new double[Ne];
            ye = new double[Ne];

            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add(Ne);

            // генеруємо параболічні дані y = x^2 + шум
            double xMin = 0.0;
            double xMax = 4.0;
            double h = (xMax - xMin) / (Ne - 1);

            for (int i = 0; i < Ne; i++)
            {
                double x = xMin + i * h;
                double noise = 0.5 * (2 * rnd.NextDouble() - 1);   // шум [-0.5;0.5]
                double y = x * x + noise;

                xe[i] = x;
                ye[i] = y;

                dataGridView1.Rows[i].Cells[0].Value = x.ToString("0.##");
                dataGridView1.Rows[i].Cells[1].Value = y.ToString("0.##");
            }

            // Користувач може вручну підправити значення у DataGridView
        }

        // ----------- кнопка "Апроксимуй" -----------
        private void buttonApprox_Click(object sender, EventArgs e)
        {
            if (xe == null || ye == null)
            {
                MessageBox.Show("Спочатку згенеруйте або введіть дані.");
                return;
            }

            // читаємо (можливо змінені) значення з DataGridView
            for (int i = 0; i < Ne; i++)
            {
                if (!double.TryParse(Convert.ToString(
                        dataGridView1.Rows[i].Cells[0].Value), out xe[i]) ||
                    !double.TryParse(Convert.ToString(
                        dataGridView1.Rows[i].Cells[1].Value), out ye[i]))
                {
                    MessageBox.Show("Некоректні значення в таблиці Xe/Ye.");
                    return;
                }
            }

            // знаходження коефіцієнтів полінома
            double[] k = new double[M + 1];
            if (!lab12_add.Method.Aprox(xe, ye, Ne, ref k, M))
            {
                MessageBox.Show("Не вдалось розв'язати систему МНК.");
                return;
            }

            // межі по X для табулювання – по експериментальних даних
            double minx = xe[0];
            double maxx = xe[0];
            for (int i = 1; i < Ne; i++)
            {
                if (xe[i] < minx) minx = xe[i];
                if (xe[i] > maxx) maxx = xe[i];
            }

            xg = new double[Ngr];
            yg = new double[Ngr];

            Method.AprTab(minx, maxx, k, M, Ngr, ref xg, ref yg);

            // малювання
            Draw d = new Draw();
            d.Build(xe, ye, Ne, xg, yg, Ngr, pictureBox1);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
