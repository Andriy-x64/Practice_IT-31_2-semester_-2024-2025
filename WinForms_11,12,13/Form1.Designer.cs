namespace WinForms_11_12_13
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
            pnlDisplay = new Panel();
            label1 = new Label();
            tlpButtonsPanel = new TableLayoutPanel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            pnlDisplay.SuspendLayout();
            tlpButtonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDisplay
            // 
            pnlDisplay.Controls.Add(label1);
            pnlDisplay.Dock = DockStyle.Top;
            pnlDisplay.Location = new Point(0, 0);
            pnlDisplay.Name = "pnlDisplay";
            pnlDisplay.Padding = new Padding(5);
            pnlDisplay.Size = new Size(565, 80);
            pnlDisplay.TabIndex = 0;
            // 
            // label1
            // 
            label1.BackColor = Color.White;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(5, 5);
            label1.Name = "label1";
            label1.Size = new Size(555, 70);
            label1.TabIndex = 0;
            label1.Text = "0";
            label1.TextAlign = ContentAlignment.MiddleRight;
            label1.Click += label1_Click;
            // 
            // tlpButtonsPanel
            // 
            tlpButtonsPanel.ColumnCount = 4;
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.Controls.Add(button1, 3, 0);
            tlpButtonsPanel.Controls.Add(button2, 2, 0);
            tlpButtonsPanel.Controls.Add(button3, 1, 0);
            tlpButtonsPanel.Controls.Add(button4, 1, 1);
            tlpButtonsPanel.Controls.Add(button5, 0, 1);
            tlpButtonsPanel.Controls.Add(button6, 0, 0);
            tlpButtonsPanel.Controls.Add(button7, 0, 2);
            tlpButtonsPanel.Controls.Add(button8, 0, 3);
            tlpButtonsPanel.Controls.Add(button9, 0, 4);
            tlpButtonsPanel.Controls.Add(button10, 1, 4);
            tlpButtonsPanel.Controls.Add(button11, 1, 3);
            tlpButtonsPanel.Controls.Add(button12, 1, 2);
            tlpButtonsPanel.Controls.Add(button13, 2, 2);
            tlpButtonsPanel.Controls.Add(button14, 2, 1);
            tlpButtonsPanel.Controls.Add(button15, 3, 1);
            tlpButtonsPanel.Controls.Add(button16, 3, 2);
            tlpButtonsPanel.Controls.Add(button17, 2, 3);
            tlpButtonsPanel.Controls.Add(button18, 3, 3);
            tlpButtonsPanel.Controls.Add(button19, 2, 4);
            tlpButtonsPanel.Dock = DockStyle.Fill;
            tlpButtonsPanel.Location = new Point(0, 80);
            tlpButtonsPanel.Name = "tlpButtonsPanel";
            tlpButtonsPanel.RowCount = 5;
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.Size = new Size(565, 409);
            tlpButtonsPanel.TabIndex = 1;
            tlpButtonsPanel.Paint += tlpButtonsPanel_Paint;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Dock = DockStyle.Fill;
            button1.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(425, 2);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(138, 77);
            button1.TabIndex = 0;
            button1.Text = "/";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.Dock = DockStyle.Fill;
            button2.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button2.Location = new Point(284, 2);
            button2.Margin = new Padding(2);
            button2.Name = "button2";
            button2.Size = new Size(137, 77);
            button2.TabIndex = 1;
            button2.Text = "%";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.Dock = DockStyle.Fill;
            button3.Font = new Font("Verdana", 33.75F, FontStyle.Regular, GraphicsUnit.Point);
            button3.Location = new Point(143, 2);
            button3.Margin = new Padding(2);
            button3.Name = "button3";
            button3.Size = new Size(137, 77);
            button3.TabIndex = 2;
            button3.Text = "←";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.White;
            button4.Dock = DockStyle.Fill;
            button4.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button4.Location = new Point(143, 83);
            button4.Margin = new Padding(2);
            button4.Name = "button4";
            button4.Size = new Size(137, 77);
            button4.TabIndex = 3;
            button4.Text = "8";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.White;
            button5.Dock = DockStyle.Fill;
            button5.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button5.Location = new Point(2, 83);
            button5.Margin = new Padding(2);
            button5.Name = "button5";
            button5.Size = new Size(137, 77);
            button5.TabIndex = 4;
            button5.Text = "7";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Dock = DockStyle.Fill;
            button6.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button6.ForeColor = Color.OrangeRed;
            button6.Location = new Point(2, 2);
            button6.Margin = new Padding(2);
            button6.Name = "button6";
            button6.Size = new Size(137, 77);
            button6.TabIndex = 5;
            button6.Text = "CE";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.White;
            button7.Dock = DockStyle.Fill;
            button7.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button7.Location = new Point(2, 164);
            button7.Margin = new Padding(2);
            button7.Name = "button7";
            button7.Size = new Size(137, 77);
            button7.TabIndex = 6;
            button7.Text = "4";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.White;
            button8.Dock = DockStyle.Fill;
            button8.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button8.Location = new Point(2, 245);
            button8.Margin = new Padding(2);
            button8.Name = "button8";
            button8.Size = new Size(137, 77);
            button8.TabIndex = 7;
            button8.Text = "1";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.White;
            button9.Dock = DockStyle.Fill;
            button9.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button9.Location = new Point(2, 326);
            button9.Margin = new Padding(2);
            button9.Name = "button9";
            button9.Size = new Size(137, 81);
            button9.TabIndex = 8;
            button9.Text = "0";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.White;
            button10.Dock = DockStyle.Fill;
            button10.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button10.Location = new Point(143, 326);
            button10.Margin = new Padding(2);
            button10.Name = "button10";
            button10.Size = new Size(137, 81);
            button10.TabIndex = 9;
            button10.Text = ".";
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.White;
            button11.Dock = DockStyle.Fill;
            button11.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button11.Location = new Point(143, 245);
            button11.Margin = new Padding(2);
            button11.Name = "button11";
            button11.Size = new Size(137, 77);
            button11.TabIndex = 10;
            button11.Text = "2";
            button11.UseVisualStyleBackColor = false;
            button11.Click += button11_Click;
            // 
            // button12
            // 
            button12.BackColor = Color.White;
            button12.Dock = DockStyle.Fill;
            button12.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button12.Location = new Point(143, 164);
            button12.Margin = new Padding(2);
            button12.Name = "button12";
            button12.Size = new Size(137, 77);
            button12.TabIndex = 11;
            button12.Text = "5";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // button13
            // 
            button13.BackColor = Color.White;
            button13.Dock = DockStyle.Fill;
            button13.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button13.Location = new Point(284, 164);
            button13.Margin = new Padding(2);
            button13.Name = "button13";
            button13.Size = new Size(137, 77);
            button13.TabIndex = 12;
            button13.Text = "6";
            button13.UseVisualStyleBackColor = false;
            button13.Click += button13_Click;
            // 
            // button14
            // 
            button14.BackColor = Color.White;
            button14.Dock = DockStyle.Fill;
            button14.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button14.Location = new Point(284, 83);
            button14.Margin = new Padding(2);
            button14.Name = "button14";
            button14.Size = new Size(137, 77);
            button14.TabIndex = 13;
            button14.Text = "9";
            button14.UseVisualStyleBackColor = false;
            button14.Click += button14_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.White;
            button15.Dock = DockStyle.Fill;
            button15.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button15.Location = new Point(425, 83);
            button15.Margin = new Padding(2);
            button15.Name = "button15";
            button15.Size = new Size(138, 77);
            button15.TabIndex = 14;
            button15.Text = "*";
            button15.UseVisualStyleBackColor = false;
            button15.Click += button15_Click;
            // 
            // button16
            // 
            button16.BackColor = Color.White;
            button16.Dock = DockStyle.Fill;
            button16.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button16.Location = new Point(425, 164);
            button16.Margin = new Padding(2);
            button16.Name = "button16";
            button16.Size = new Size(138, 77);
            button16.TabIndex = 15;
            button16.Text = "-";
            button16.UseVisualStyleBackColor = false;
            button16.Click += button16_Click;
            // 
            // button17
            // 
            button17.BackColor = Color.White;
            button17.Dock = DockStyle.Fill;
            button17.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button17.Location = new Point(284, 245);
            button17.Margin = new Padding(2);
            button17.Name = "button17";
            button17.Size = new Size(137, 77);
            button17.TabIndex = 16;
            button17.Text = "3";
            button17.UseVisualStyleBackColor = false;
            button17.Click += button17_Click;
            // 
            // button18
            // 
            button18.BackColor = Color.White;
            button18.Dock = DockStyle.Fill;
            button18.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button18.Location = new Point(425, 245);
            button18.Margin = new Padding(2);
            button18.Name = "button18";
            button18.Size = new Size(138, 77);
            button18.TabIndex = 17;
            button18.Text = "+";
            button18.UseVisualStyleBackColor = false;
            button18.Click += button18_Click;
            // 
            // button19
            // 
            button19.BackColor = Color.White;
            tlpButtonsPanel.SetColumnSpan(button19, 2);
            button19.Dock = DockStyle.Fill;
            button19.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            button19.Location = new Point(284, 326);
            button19.Margin = new Padding(2);
            button19.Name = "button19";
            button19.Size = new Size(279, 81);
            button19.TabIndex = 18;
            button19.Text = "=";
            button19.UseVisualStyleBackColor = false;
            button19.Click += button19_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(565, 489);
            Controls.Add(tlpButtonsPanel);
            Controls.Add(pnlDisplay);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Канкулятор";
            pnlDisplay.ResumeLayout(false);
            tlpButtonsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDisplay;
        private Label label1;
        private TableLayoutPanel tlpButtonsPanel;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button18;
        private Button button19;
    }
}