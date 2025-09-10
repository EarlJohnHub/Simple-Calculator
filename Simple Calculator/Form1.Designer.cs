namespace Simple_Calculator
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
            textBox1 = new TextBox();
            btn_percent = new Button();
            btn_clear = new Button();
            btn_delete = new Button();
            btn_divide = new Button();
            btn_mul = new Button();
            btn_nine = new Button();
            btn_seven = new Button();
            btn_eight = new Button();
            btn_min = new Button();
            btn_six = new Button();
            btn_four = new Button();
            btn_five = new Button();
            btn_plus = new Button();
            btn_three = new Button();
            btn_one = new Button();
            btn_two = new Button();
            btn_zero = new Button();
            btn_equal = new Button();
            btn_dot = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Candara", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(23, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(394, 82);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btn_percent
            // 
            btn_percent.BackColor = Color.Azure;
            btn_percent.Location = new Point(121, 100);
            btn_percent.Name = "btn_percent";
            btn_percent.Size = new Size(94, 98);
            btn_percent.TabIndex = 2;
            btn_percent.Text = "%";
            btn_percent.UseVisualStyleBackColor = false;
            btn_percent.Click += btn_percent_Click;
            // 
            // btn_clear
            // 
            btn_clear.BackColor = Color.Azure;
            btn_clear.Location = new Point(21, 100);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(94, 98);
            btn_clear.TabIndex = 3;
            btn_clear.Text = "C";
            btn_clear.UseVisualStyleBackColor = false;
            btn_clear.Click += btn_clear_Click;
            // 
            // btn_delete
            // 
            btn_delete.BackColor = Color.Azure;
            btn_delete.Location = new Point(221, 100);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(94, 98);
            btn_delete.TabIndex = 4;
            btn_delete.Text = "DEL";
            btn_delete.UseVisualStyleBackColor = false;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_divide
            // 
            btn_divide.BackColor = Color.Azure;
            btn_divide.Location = new Point(321, 100);
            btn_divide.Name = "btn_divide";
            btn_divide.Size = new Size(94, 98);
            btn_divide.TabIndex = 5;
            btn_divide.Text = "/";
            btn_divide.UseVisualStyleBackColor = false;
            btn_divide.Click += btn_divide_Click;
            // 
            // btn_mul
            // 
            btn_mul.BackColor = Color.Azure;
            btn_mul.Location = new Point(323, 205);
            btn_mul.Name = "btn_mul";
            btn_mul.Size = new Size(94, 98);
            btn_mul.TabIndex = 9;
            btn_mul.Text = "*";
            btn_mul.UseVisualStyleBackColor = false;
            btn_mul.Click += btn_mul_Click;
            // 
            // btn_nine
            // 
            btn_nine.BackColor = Color.LightSkyBlue;
            btn_nine.Location = new Point(223, 205);
            btn_nine.Name = "btn_nine";
            btn_nine.Size = new Size(94, 98);
            btn_nine.TabIndex = 8;
            btn_nine.Text = "9";
            btn_nine.UseVisualStyleBackColor = false;
            btn_nine.Click += btn_nine_Click;
            // 
            // btn_seven
            // 
            btn_seven.BackColor = Color.LightSkyBlue;
            btn_seven.Location = new Point(23, 205);
            btn_seven.Name = "btn_seven";
            btn_seven.Size = new Size(94, 98);
            btn_seven.TabIndex = 7;
            btn_seven.Text = "7";
            btn_seven.UseVisualStyleBackColor = false;
            btn_seven.Click += btn_seven_Click;
            // 
            // btn_eight
            // 
            btn_eight.BackColor = Color.LightSkyBlue;
            btn_eight.Location = new Point(123, 205);
            btn_eight.Name = "btn_eight";
            btn_eight.Size = new Size(94, 98);
            btn_eight.TabIndex = 6;
            btn_eight.Text = "8";
            btn_eight.UseVisualStyleBackColor = false;
            btn_eight.Click += btn_eight_Click;
            // 
            // btn_min
            // 
            btn_min.BackColor = Color.Azure;
            btn_min.Location = new Point(321, 309);
            btn_min.Name = "btn_min";
            btn_min.Size = new Size(94, 98);
            btn_min.TabIndex = 13;
            btn_min.Text = "-";
            btn_min.UseVisualStyleBackColor = false;
            btn_min.Click += btn_min_Click;
            // 
            // btn_six
            // 
            btn_six.BackColor = Color.LightSkyBlue;
            btn_six.Location = new Point(221, 309);
            btn_six.Name = "btn_six";
            btn_six.Size = new Size(94, 98);
            btn_six.TabIndex = 12;
            btn_six.Text = "6";
            btn_six.UseVisualStyleBackColor = false;
            btn_six.Click += btn_six_Click;
            // 
            // btn_four
            // 
            btn_four.BackColor = Color.LightSkyBlue;
            btn_four.Location = new Point(21, 309);
            btn_four.Name = "btn_four";
            btn_four.Size = new Size(94, 98);
            btn_four.TabIndex = 11;
            btn_four.Text = "4";
            btn_four.UseVisualStyleBackColor = false;
            btn_four.Click += btn_four_Click;
            // 
            // btn_five
            // 
            btn_five.BackColor = Color.LightSkyBlue;
            btn_five.Location = new Point(121, 309);
            btn_five.Name = "btn_five";
            btn_five.Size = new Size(94, 98);
            btn_five.TabIndex = 10;
            btn_five.Text = "5";
            btn_five.UseVisualStyleBackColor = false;
            btn_five.Click += btn_five_Click;
            // 
            // btn_plus
            // 
            btn_plus.BackColor = Color.Azure;
            btn_plus.Location = new Point(323, 413);
            btn_plus.Name = "btn_plus";
            btn_plus.Size = new Size(94, 98);
            btn_plus.TabIndex = 17;
            btn_plus.Text = "+";
            btn_plus.UseVisualStyleBackColor = false;
            btn_plus.Click += btn_plus_Click;
            // 
            // btn_three
            // 
            btn_three.BackColor = Color.LightSkyBlue;
            btn_three.Location = new Point(223, 413);
            btn_three.Name = "btn_three";
            btn_three.Size = new Size(94, 98);
            btn_three.TabIndex = 16;
            btn_three.Text = "3";
            btn_three.UseVisualStyleBackColor = false;
            btn_three.Click += btn_three_Click;
            // 
            // btn_one
            // 
            btn_one.BackColor = Color.LightSkyBlue;
            btn_one.Location = new Point(23, 413);
            btn_one.Name = "btn_one";
            btn_one.Size = new Size(94, 98);
            btn_one.TabIndex = 15;
            btn_one.Text = "1";
            btn_one.UseVisualStyleBackColor = false;
            btn_one.Click += btn_one_Click;
            // 
            // btn_two
            // 
            btn_two.BackColor = Color.LightSkyBlue;
            btn_two.Location = new Point(123, 413);
            btn_two.Name = "btn_two";
            btn_two.Size = new Size(94, 98);
            btn_two.TabIndex = 14;
            btn_two.Text = "2";
            btn_two.UseVisualStyleBackColor = false;
            btn_two.Click += btn_two_Click;
            // 
            // btn_zero
            // 
            btn_zero.BackColor = Color.LightSkyBlue;
            btn_zero.Location = new Point(123, 518);
            btn_zero.Name = "btn_zero";
            btn_zero.Size = new Size(94, 98);
            btn_zero.TabIndex = 18;
            btn_zero.Text = "0";
            btn_zero.UseVisualStyleBackColor = false;
            btn_zero.Click += btn_zero_Click;
            // 
            // btn_equal
            // 
            btn_equal.BackColor = Color.Azure;
            btn_equal.Location = new Point(323, 518);
            btn_equal.Name = "btn_equal";
            btn_equal.Size = new Size(94, 98);
            btn_equal.TabIndex = 21;
            btn_equal.Text = "=";
            btn_equal.UseVisualStyleBackColor = false;
            btn_equal.Click += btn_equal_Click;
            // 
            // btn_dot
            // 
            btn_dot.BackColor = Color.Azure;
            btn_dot.Location = new Point(223, 518);
            btn_dot.Name = "btn_dot";
            btn_dot.Size = new Size(94, 98);
            btn_dot.TabIndex = 22;
            btn_dot.Text = ".";
            btn_dot.UseVisualStyleBackColor = false;
            btn_dot.Click += btn_dot_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(436, 626);
            Controls.Add(btn_dot);
            Controls.Add(btn_equal);
            Controls.Add(btn_zero);
            Controls.Add(btn_plus);
            Controls.Add(btn_three);
            Controls.Add(btn_one);
            Controls.Add(btn_two);
            Controls.Add(btn_min);
            Controls.Add(btn_six);
            Controls.Add(btn_four);
            Controls.Add(btn_five);
            Controls.Add(btn_mul);
            Controls.Add(btn_nine);
            Controls.Add(btn_seven);
            Controls.Add(btn_eight);
            Controls.Add(btn_divide);
            Controls.Add(btn_delete);
            Controls.Add(btn_clear);
            Controls.Add(btn_percent);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btn_percent;
        private Button btn_clear;
        private Button btn_delete;
        private Button btn_divide;
        private Button btn_mul;
        private Button btn_nine;
        private Button btn_seven;
        private Button btn_eight;
        private Button btn_min;
        private Button btn_six;
        private Button btn_four;
        private Button btn_five;
        private Button btn_plus;
        private Button btn_three;
        private Button btn_one;
        private Button btn_two;
        private Button btn_zero;
        private Button btn_equal;
        private Button btn_dot;
    }
}
