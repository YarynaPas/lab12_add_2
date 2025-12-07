namespace lab12_add_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox textBoxNe;
        private System.Windows.Forms.TextBox textBoxNgr;
        private System.Windows.Forms.TextBox textBoxM;
        private System.Windows.Forms.Label labelNe;
        private System.Windows.Forms.Label labelNgr;
        private System.Windows.Forms.Label labelM;
        private System.Windows.Forms.Button buttonGenerate;
        private System.Windows.Forms.Button buttonApprox;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.textBoxNe = new System.Windows.Forms.TextBox();
            this.textBoxNgr = new System.Windows.Forms.TextBox();
            this.textBoxM = new System.Windows.Forms.TextBox();
            this.labelNe = new System.Windows.Forms.Label();
            this.labelNgr = new System.Windows.Forms.Label();
            this.labelM = new System.Windows.Forms.Label();
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.buttonApprox = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxNe
            // 
            this.textBoxNe.Location = new System.Drawing.Point(167, 20);
            this.textBoxNe.Name = "textBoxNe";
            this.textBoxNe.Size = new System.Drawing.Size(60, 27);
            this.textBoxNe.TabIndex = 0;
            this.textBoxNe.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBoxNgr
            // 
            this.textBoxNgr.Location = new System.Drawing.Point(167, 55);
            this.textBoxNgr.Name = "textBoxNgr";
            this.textBoxNgr.Size = new System.Drawing.Size(60, 27);
            this.textBoxNgr.TabIndex = 1;
            this.textBoxNgr.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBoxM
            // 
            this.textBoxM.Location = new System.Drawing.Point(167, 90);
            this.textBoxM.Name = "textBoxM";
            this.textBoxM.Size = new System.Drawing.Size(60, 27);
            this.textBoxM.TabIndex = 2;
            this.textBoxM.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelNe
            // 
            this.labelNe.AutoSize = true;
            this.labelNe.Location = new System.Drawing.Point(15, 23);
            this.labelNe.Name = "labelNe";
            this.labelNe.Size = new System.Drawing.Size(129, 20);
            this.labelNe.TabIndex = 3;
            this.labelNe.Text = "Ne(експ. точок) =";
            // 
            // labelNgr
            // 
            this.labelNgr.AutoSize = true;
            this.labelNgr.Location = new System.Drawing.Point(15, 58);
            this.labelNgr.Name = "labelNgr";
            this.labelNgr.Size = new System.Drawing.Size(48, 20);
            this.labelNgr.TabIndex = 4;
            this.labelNgr.Text = "Ngr =";
            // 
            // labelM
            // 
            this.labelM.AutoSize = true;
            this.labelM.Location = new System.Drawing.Point(15, 93);
            this.labelM.Name = "labelM";
            this.labelM.Size = new System.Drawing.Size(146, 20);
            this.labelM.TabIndex = 5;
            this.labelM.Text = "Степінь поліному =";
            // 
            // buttonGenerate
            // 
            this.buttonGenerate.Location = new System.Drawing.Point(18, 130);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(177, 30);
            this.buttonGenerate.TabIndex = 3;
            this.buttonGenerate.Text = "Введи (згенерувати)";
            this.buttonGenerate.UseVisualStyleBackColor = true;
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);
            // 
            // buttonApprox
            // 
            this.buttonApprox.Location = new System.Drawing.Point(18, 455);
            this.buttonApprox.Name = "buttonApprox";
            this.buttonApprox.Size = new System.Drawing.Size(177, 30);
            this.buttonApprox.TabIndex = 5;
            this.buttonApprox.Text = "Апроксимуй";
            this.buttonApprox.UseVisualStyleBackColor = true;
            this.buttonApprox.Click += new System.EventHandler(this.buttonApprox_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeight = 29;
            this.dataGridView1.Location = new System.Drawing.Point(18, 180);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(177, 260);
            this.dataGridView1.TabIndex = 4;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(322, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(665, 470);
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Beige;
            this.ClientSize = new System.Drawing.Size(1011, 520);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.buttonApprox);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.labelM);
            this.Controls.Add(this.labelNgr);
            this.Controls.Add(this.labelNe);
            this.Controls.Add(this.textBoxM);
            this.Controls.Add(this.textBoxNgr);
            this.Controls.Add(this.textBoxNe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Апроксимація параболічних залежностей (МНК)";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
