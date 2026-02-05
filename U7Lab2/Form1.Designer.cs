namespace U7Lab2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.datePicker = new System.Windows.Forms.DateTimePicker();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.doneButton = new System.Windows.Forms.Button();
            this.ZodiacSign = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // datePicker
            // 
            this.datePicker.Location = new System.Drawing.Point(161, 122);
            this.datePicker.Name = "datePicker";
            this.datePicker.Size = new System.Drawing.Size(200, 20);
            this.datePicker.TabIndex = 0;
            this.datePicker.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Century Gothic", 16F);
            this.textBox1.Location = new System.Drawing.Point(161, 67);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(206, 34);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "Enter your birthday!";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // doneButton
            // 
            this.doneButton.Location = new System.Drawing.Point(216, 168);
            this.doneButton.Name = "doneButton";
            this.doneButton.Size = new System.Drawing.Size(75, 23);
            this.doneButton.TabIndex = 2;
            this.doneButton.Text = "Done";
            this.doneButton.UseVisualStyleBackColor = true;
            this.doneButton.Click += new System.EventHandler(this.doneButton_Click);
            // 
            // ZodiacSign
            // 
            this.ZodiacSign.AutoSize = true;
            this.ZodiacSign.Font = new System.Drawing.Font("Century Gothic", 14F);
            this.ZodiacSign.Location = new System.Drawing.Point(197, 213);
            this.ZodiacSign.Name = "ZodiacSign";
            this.ZodiacSign.Size = new System.Drawing.Size(109, 22);
            this.ZodiacSign.TabIndex = 3;
            this.ZodiacSign.Text = "ZodiacSign";
            this.ZodiacSign.Click += new System.EventHandler(this.ZodiacSign_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ZodiacSign);
            this.Controls.Add(this.doneButton);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.datePicker);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker datePicker;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button doneButton;
        private System.Windows.Forms.Label ZodiacSign;
    }
}

