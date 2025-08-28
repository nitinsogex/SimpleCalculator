namespace SimpleCalculator
{
    partial class Calculator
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
            this.Clear = new System.Windows.Forms.Button();
            this.ClearEntry = new System.Windows.Forms.Button();
            this.Div = new System.Windows.Forms.Button();
            this.Mul = new System.Windows.Forms.Button();
            this.Seven = new System.Windows.Forms.Button();
            this.Eight = new System.Windows.Forms.Button();
            this.Nine = new System.Windows.Forms.Button();
            this.Four = new System.Windows.Forms.Button();
            this.Five = new System.Windows.Forms.Button();
            this.Six = new System.Windows.Forms.Button();
            this.One = new System.Windows.Forms.Button();
            this.Two = new System.Windows.Forms.Button();
            this.Three = new System.Windows.Forms.Button();
            this.Sign = new System.Windows.Forms.Button();
            this.Zero = new System.Windows.Forms.Button();
            this.Point = new System.Windows.Forms.Button();
            this.Sub = new System.Windows.Forms.Button();
            this.Add = new System.Windows.Forms.Button();
            this.Equal = new System.Windows.Forms.Button();
            this.resulttext = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Clear
            // 
            this.Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.Clear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Clear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Clear.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Clear.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Clear.Location = new System.Drawing.Point(4, 175);
            this.Clear.Margin = new System.Windows.Forms.Padding(0);
            this.Clear.Name = "Clear";
            this.Clear.Size = new System.Drawing.Size(100, 60);
            this.Clear.TabIndex = 0;
            this.Clear.TabStop = false;
            this.Clear.Text = "C";
            this.Clear.UseVisualStyleBackColor = false;
            this.Clear.Click += new System.EventHandler(this.Clear_Click);
            // 
            // ClearEntry
            // 
            this.ClearEntry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.ClearEntry.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ClearEntry.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ClearEntry.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearEntry.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClearEntry.Location = new System.Drawing.Point(106, 175);
            this.ClearEntry.Margin = new System.Windows.Forms.Padding(0);
            this.ClearEntry.Name = "ClearEntry";
            this.ClearEntry.Size = new System.Drawing.Size(100, 60);
            this.ClearEntry.TabIndex = 1;
            this.ClearEntry.TabStop = false;
            this.ClearEntry.Text = "CE";
            this.ClearEntry.UseVisualStyleBackColor = false;
            this.ClearEntry.Click += new System.EventHandler(this.ClearEntry_Click);
            // 
            // Div
            // 
            this.Div.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.Div.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Div.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Div.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Div.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Div.Location = new System.Drawing.Point(208, 175);
            this.Div.Margin = new System.Windows.Forms.Padding(0);
            this.Div.Name = "Div";
            this.Div.Size = new System.Drawing.Size(100, 60);
            this.Div.TabIndex = 2;
            this.Div.TabStop = false;
            this.Div.Text = "/";
            this.Div.UseVisualStyleBackColor = false;
            this.Div.Click += new System.EventHandler(this.OperatorClick);
            // 
            // Mul
            // 
            this.Mul.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.Mul.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Mul.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Mul.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mul.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Mul.Location = new System.Drawing.Point(310, 175);
            this.Mul.Margin = new System.Windows.Forms.Padding(0);
            this.Mul.Name = "Mul";
            this.Mul.Size = new System.Drawing.Size(100, 60);
            this.Mul.TabIndex = 3;
            this.Mul.TabStop = false;
            this.Mul.Text = "x";
            this.Mul.UseVisualStyleBackColor = false;
            this.Mul.Click += new System.EventHandler(this.OperatorClick);
            // 
            // Seven
            // 
            this.Seven.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Seven.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Seven.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Seven.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Seven.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Seven.Location = new System.Drawing.Point(4, 237);
            this.Seven.Margin = new System.Windows.Forms.Padding(0);
            this.Seven.Name = "Seven";
            this.Seven.Size = new System.Drawing.Size(100, 60);
            this.Seven.TabIndex = 4;
            this.Seven.TabStop = false;
            this.Seven.Text = "7";
            this.Seven.UseVisualStyleBackColor = false;
            this.Seven.Click += new System.EventHandler(this.NumClick);
            // 
            // Eight
            // 
            this.Eight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Eight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Eight.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Eight.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Eight.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Eight.Location = new System.Drawing.Point(106, 237);
            this.Eight.Margin = new System.Windows.Forms.Padding(0);
            this.Eight.Name = "Eight";
            this.Eight.Size = new System.Drawing.Size(100, 60);
            this.Eight.TabIndex = 5;
            this.Eight.TabStop = false;
            this.Eight.Text = "8";
            this.Eight.UseVisualStyleBackColor = false;
            this.Eight.Click += new System.EventHandler(this.NumClick);
            // 
            // Nine
            // 
            this.Nine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Nine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Nine.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Nine.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nine.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Nine.Location = new System.Drawing.Point(208, 237);
            this.Nine.Margin = new System.Windows.Forms.Padding(0);
            this.Nine.Name = "Nine";
            this.Nine.Size = new System.Drawing.Size(100, 60);
            this.Nine.TabIndex = 6;
            this.Nine.TabStop = false;
            this.Nine.Text = "9";
            this.Nine.UseVisualStyleBackColor = false;
            this.Nine.Click += new System.EventHandler(this.NumClick);
            // 
            // Four
            // 
            this.Four.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Four.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Four.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Four.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Four.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Four.Location = new System.Drawing.Point(4, 299);
            this.Four.Margin = new System.Windows.Forms.Padding(0);
            this.Four.Name = "Four";
            this.Four.Size = new System.Drawing.Size(100, 60);
            this.Four.TabIndex = 7;
            this.Four.TabStop = false;
            this.Four.Text = "4";
            this.Four.UseVisualStyleBackColor = false;
            this.Four.Click += new System.EventHandler(this.NumClick);
            // 
            // Five
            // 
            this.Five.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Five.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Five.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Five.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Five.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Five.Location = new System.Drawing.Point(106, 299);
            this.Five.Margin = new System.Windows.Forms.Padding(0);
            this.Five.Name = "Five";
            this.Five.Size = new System.Drawing.Size(100, 60);
            this.Five.TabIndex = 8;
            this.Five.TabStop = false;
            this.Five.Text = "5";
            this.Five.UseVisualStyleBackColor = false;
            this.Five.Click += new System.EventHandler(this.NumClick);
            // 
            // Six
            // 
            this.Six.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Six.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Six.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Six.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Six.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Six.Location = new System.Drawing.Point(208, 299);
            this.Six.Margin = new System.Windows.Forms.Padding(0);
            this.Six.Name = "Six";
            this.Six.Size = new System.Drawing.Size(100, 60);
            this.Six.TabIndex = 9;
            this.Six.TabStop = false;
            this.Six.Text = "6";
            this.Six.UseVisualStyleBackColor = false;
            this.Six.Click += new System.EventHandler(this.NumClick);
            // 
            // One
            // 
            this.One.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.One.Cursor = System.Windows.Forms.Cursors.Hand;
            this.One.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.One.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.One.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.One.Location = new System.Drawing.Point(4, 361);
            this.One.Margin = new System.Windows.Forms.Padding(0);
            this.One.Name = "One";
            this.One.Size = new System.Drawing.Size(100, 60);
            this.One.TabIndex = 10;
            this.One.TabStop = false;
            this.One.Text = "1";
            this.One.UseVisualStyleBackColor = false;
            this.One.Click += new System.EventHandler(this.NumClick);
            // 
            // Two
            // 
            this.Two.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Two.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Two.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Two.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Two.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Two.Location = new System.Drawing.Point(106, 361);
            this.Two.Margin = new System.Windows.Forms.Padding(0);
            this.Two.Name = "Two";
            this.Two.Size = new System.Drawing.Size(100, 60);
            this.Two.TabIndex = 11;
            this.Two.TabStop = false;
            this.Two.Text = "2";
            this.Two.UseVisualStyleBackColor = false;
            this.Two.Click += new System.EventHandler(this.NumClick);
            // 
            // Three
            // 
            this.Three.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Three.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Three.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Three.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Three.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Three.Location = new System.Drawing.Point(208, 361);
            this.Three.Margin = new System.Windows.Forms.Padding(0);
            this.Three.Name = "Three";
            this.Three.Size = new System.Drawing.Size(100, 60);
            this.Three.TabIndex = 12;
            this.Three.TabStop = false;
            this.Three.Text = "3";
            this.Three.UseVisualStyleBackColor = false;
            this.Three.Click += new System.EventHandler(this.NumClick);
            // 
            // Sign
            // 
            this.Sign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Sign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Sign.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Sign.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Sign.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Sign.Location = new System.Drawing.Point(4, 423);
            this.Sign.Margin = new System.Windows.Forms.Padding(0);
            this.Sign.Name = "Sign";
            this.Sign.Size = new System.Drawing.Size(100, 60);
            this.Sign.TabIndex = 13;
            this.Sign.TabStop = false;
            this.Sign.Text = "+/-";
            this.Sign.UseVisualStyleBackColor = false;
            this.Sign.Click += new System.EventHandler(this.Sign_Click);
            // 
            // Zero
            // 
            this.Zero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Zero.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Zero.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Zero.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Zero.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Zero.Location = new System.Drawing.Point(106, 423);
            this.Zero.Margin = new System.Windows.Forms.Padding(0);
            this.Zero.Name = "Zero";
            this.Zero.Size = new System.Drawing.Size(100, 60);
            this.Zero.TabIndex = 14;
            this.Zero.TabStop = false;
            this.Zero.Text = "0";
            this.Zero.UseVisualStyleBackColor = false;
            this.Zero.Click += new System.EventHandler(this.NumClick);
            // 
            // Point
            // 
            this.Point.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.Point.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Point.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Point.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Point.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Point.Location = new System.Drawing.Point(208, 423);
            this.Point.Margin = new System.Windows.Forms.Padding(0);
            this.Point.Name = "Point";
            this.Point.Size = new System.Drawing.Size(100, 60);
            this.Point.TabIndex = 15;
            this.Point.TabStop = false;
            this.Point.Text = ".";
            this.Point.UseVisualStyleBackColor = false;
            this.Point.Click += new System.EventHandler(this.Point_Click);
            // 
            // Sub
            // 
            this.Sub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.Sub.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Sub.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Sub.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Sub.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Sub.Location = new System.Drawing.Point(310, 237);
            this.Sub.Margin = new System.Windows.Forms.Padding(0);
            this.Sub.Name = "Sub";
            this.Sub.Size = new System.Drawing.Size(100, 60);
            this.Sub.TabIndex = 16;
            this.Sub.TabStop = false;
            this.Sub.Text = "-";
            this.Sub.UseVisualStyleBackColor = false;
            this.Sub.Click += new System.EventHandler(this.OperatorClick);
            // 
            // Add
            // 
            this.Add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.Add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Add.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Add.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Add.Location = new System.Drawing.Point(310, 299);
            this.Add.Margin = new System.Windows.Forms.Padding(0);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(100, 60);
            this.Add.TabIndex = 17;
            this.Add.TabStop = false;
            this.Add.Text = "+";
            this.Add.UseVisualStyleBackColor = false;
            this.Add.Click += new System.EventHandler(this.OperatorClick);
            // 
            // Equal
            // 
            this.Equal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(141)))), ((int)(((byte)(255)))));
            this.Equal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Equal.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Equal.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Equal.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Equal.Location = new System.Drawing.Point(310, 361);
            this.Equal.Margin = new System.Windows.Forms.Padding(0);
            this.Equal.Name = "Equal";
            this.Equal.Size = new System.Drawing.Size(100, 122);
            this.Equal.TabIndex = 18;
            this.Equal.TabStop = false;
            this.Equal.Text = "=";
            this.Equal.UseVisualStyleBackColor = false;
            this.Equal.Click += new System.EventHandler(this.Equal_Click);
            // 
            // resulttext
            // 
            this.resulttext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.resulttext.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.resulttext.Font = new System.Drawing.Font("Segoe UI", 40F, System.Drawing.FontStyle.Bold);
            this.resulttext.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.resulttext.Location = new System.Drawing.Point(7, 83);
            this.resulttext.Name = "resulttext";
            this.resulttext.Size = new System.Drawing.Size(393, 89);
            this.resulttext.TabIndex = 19;
            this.resulttext.TabStop = false;
            this.resulttext.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.textBox1.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.textBox1.Location = new System.Drawing.Point(7, 49);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(393, 36);
            this.textBox1.TabIndex = 20;
            this.textBox1.TabStop = false;
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label1.Location = new System.Drawing.Point(1, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 37);
            this.label1.TabIndex = 21;
            this.label1.Text = "Simple Calculator";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Calculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(412, 478);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.resulttext);
            this.Controls.Add(this.Equal);
            this.Controls.Add(this.Add);
            this.Controls.Add(this.Sub);
            this.Controls.Add(this.Point);
            this.Controls.Add(this.Zero);
            this.Controls.Add(this.Sign);
            this.Controls.Add(this.Three);
            this.Controls.Add(this.Two);
            this.Controls.Add(this.One);
            this.Controls.Add(this.Six);
            this.Controls.Add(this.Five);
            this.Controls.Add(this.Four);
            this.Controls.Add(this.Nine);
            this.Controls.Add(this.Eight);
            this.Controls.Add(this.Seven);
            this.Controls.Add(this.Mul);
            this.Controls.Add(this.Div);
            this.Controls.Add(this.ClearEntry);
            this.Controls.Add(this.Clear);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(430, 525);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(430, 525);
            this.Name = "Calculator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Simple Calculator";
            this.Load += new System.EventHandler(this.Calculator_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Clear;
        private System.Windows.Forms.Button ClearEntry;
        private System.Windows.Forms.Button Div;
        private System.Windows.Forms.Button Mul;
        private System.Windows.Forms.Button Seven;
        private System.Windows.Forms.Button Eight;
        private System.Windows.Forms.Button Nine;
        private System.Windows.Forms.Button Four;
        private System.Windows.Forms.Button Five;
        private System.Windows.Forms.Button Six;
        private System.Windows.Forms.Button One;
        private System.Windows.Forms.Button Two;
        private System.Windows.Forms.Button Three;
        private System.Windows.Forms.Button Sign;
        private System.Windows.Forms.Button Zero;
        private System.Windows.Forms.Button Point;
        private System.Windows.Forms.Button Sub;
        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.Button Equal;
        private System.Windows.Forms.TextBox resulttext;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
    }
}

