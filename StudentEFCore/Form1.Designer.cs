namespace StudentEFCore
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            dataGridView1 = new DataGridView();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GradientInactiveCaption;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(19, 115);
            label1.Name = "label1";
            label1.Size = new Size(218, 40);
            label1.TabIndex = 0;
            label1.Text = "Enter Roll No: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.GradientInactiveCaption;
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold | FontStyle.Italic);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(19, 171);
            label2.Name = "label2";
            label2.Size = new Size(199, 40);
            label2.TabIndex = 1;
            label2.Text = "Enter Name: ";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.GradientActiveCaption;
            textBox1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold | FontStyle.Italic);
            textBox1.ForeColor = Color.Navy;
            textBox1.Location = new Point(252, 115);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(420, 45);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.GradientActiveCaption;
            textBox2.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold | FontStyle.Italic);
            textBox2.ForeColor = Color.Navy;
            textBox2.Location = new Point(252, 166);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(420, 45);
            textBox2.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = Color.Navy;
            button1.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold | FontStyle.Italic);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(694, 115);
            button1.Name = "button1";
            button1.Size = new Size(202, 81);
            button1.TabIndex = 4;
            button1.Text = " Insert ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Navy;
            button2.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold | FontStyle.Italic);
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Location = new Point(694, 209);
            button2.Name = "button2";
            button2.Size = new Size(202, 81);
            button2.TabIndex = 5;
            button2.Text = " Update ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Navy;
            button3.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold | FontStyle.Italic);
            button3.ForeColor = SystemColors.ButtonHighlight;
            button3.Location = new Point(694, 302);
            button3.Name = "button3";
            button3.Size = new Size(202, 81);
            button3.TabIndex = 6;
            button3.Text = " Delete ";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Navy;
            button4.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold | FontStyle.Italic);
            button4.ForeColor = SystemColors.ButtonHighlight;
            button4.Location = new Point(694, 398);
            button4.Name = "button4";
            button4.Size = new Size(202, 81);
            button4.TabIndex = 7;
            button4.Text = " Search ";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.LightSkyBlue;
            button5.Font = new Font("Segoe UI Black", 16F, FontStyle.Bold | FontStyle.Italic);
            button5.ForeColor = Color.Navy;
            button5.Location = new Point(694, 493);
            button5.Name = "button5";
            button5.Size = new Size(202, 81);
            button5.TabIndex = 8;
            button5.Text = " View All ";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.InactiveCaption;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.GridColor = Color.Navy;
            dataGridView1.Location = new Point(19, 227);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(653, 347);
            dataGridView1.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.GradientInactiveCaption;
            label3.BorderStyle = BorderStyle.Fixed3D;
            label3.Font = new Font("Segoe UI Black", 22F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(280, 25);
            label3.Name = "label3";
            label3.Size = new Size(367, 62);
            label3.TabIndex = 10;
            label3.Text = " Student Portal ";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(916, 592);
            Controls.Add(label3);
            Controls.Add(dataGridView1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private DataGridView dataGridView1;
        private Label label3;
    }
}
