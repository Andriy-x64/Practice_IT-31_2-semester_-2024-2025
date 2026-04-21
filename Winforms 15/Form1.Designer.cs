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
            lblDisplay = new Label();
            tlpButtonsPanel = new TableLayoutPanel();
            btnDivision = new Button();
            btnPercent = new Button();
            btnDelete = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btnClearEntry = new Button();
            btn4 = new Button();
            btn1 = new Button();
            btn0 = new Button();
            btnDot = new Button();
            btn2 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn9 = new Button();
            btnMultiplication = new Button();
            btnMinus = new Button();
            btn3 = new Button();
            btnPlus = new Button();
            btnEqual = new Button();
            pnlDisplay.SuspendLayout();
            tlpButtonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDisplay
            // 
            pnlDisplay.Controls.Add(lblDisplay);
            pnlDisplay.Dock = DockStyle.Top;
            pnlDisplay.Location = new Point(0, 0);
            pnlDisplay.Name = "pnlDisplay";
            pnlDisplay.Padding = new Padding(5);
            pnlDisplay.Size = new Size(385, 80);
            pnlDisplay.TabIndex = 0;
            // 
            // lblDisplay
            // 
            lblDisplay.BackColor = Color.White;
            lblDisplay.Dock = DockStyle.Fill;
            lblDisplay.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            lblDisplay.Location = new Point(5, 5);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new Size(375, 70);
            lblDisplay.TabIndex = 0;
            lblDisplay.Text = "0";
            lblDisplay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tlpButtonsPanel
            // 
            tlpButtonsPanel.ColumnCount = 4;
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.Controls.Add(btnDivision, 3, 0);
            tlpButtonsPanel.Controls.Add(btnPercent, 2, 0);
            tlpButtonsPanel.Controls.Add(btnDelete, 1, 0);
            tlpButtonsPanel.Controls.Add(btn8, 1, 1);
            tlpButtonsPanel.Controls.Add(btn7, 0, 1);
            tlpButtonsPanel.Controls.Add(btnClearEntry, 0, 0);
            tlpButtonsPanel.Controls.Add(btn4, 0, 2);
            tlpButtonsPanel.Controls.Add(btn1, 0, 3);
            tlpButtonsPanel.Controls.Add(btn0, 0, 4);
            tlpButtonsPanel.Controls.Add(btnDot, 1, 4);
            tlpButtonsPanel.Controls.Add(btn2, 1, 3);
            tlpButtonsPanel.Controls.Add(btn5, 1, 2);
            tlpButtonsPanel.Controls.Add(btn6, 2, 2);
            tlpButtonsPanel.Controls.Add(btn9, 2, 1);
            tlpButtonsPanel.Controls.Add(btnMultiplication, 3, 1);
            tlpButtonsPanel.Controls.Add(btnMinus, 3, 2);
            tlpButtonsPanel.Controls.Add(btn3, 2, 3);
            tlpButtonsPanel.Controls.Add(btnPlus, 3, 3);
            tlpButtonsPanel.Controls.Add(btnEqual, 2, 4);
            tlpButtonsPanel.Dock = DockStyle.Fill;
            tlpButtonsPanel.Location = new Point(0, 80);
            tlpButtonsPanel.Name = "tlpButtonsPanel";
            tlpButtonsPanel.RowCount = 5;
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.Size = new Size(385, 439);
            tlpButtonsPanel.TabIndex = 1;
            // 
            // btnDivision
            // 
            btnDivision.BackColor = Color.White;
            btnDivision.Dock = DockStyle.Fill;
            btnDivision.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnDivision.Location = new Point(290, 2);
            btnDivision.Margin = new Padding(2);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(93, 83);
            btnDivision.TabIndex = 0;
            btnDivision.Text = "/";
            btnDivision.UseVisualStyleBackColor = false;
            btnDivision.Click += buttonFunction_Click;
            // 
            // btnPercent
            // 
            btnPercent.BackColor = Color.White;
            btnPercent.Dock = DockStyle.Fill;
            btnPercent.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnPercent.Location = new Point(194, 2);
            btnPercent.Margin = new Padding(2);
            btnPercent.Name = "btnPercent";
            btnPercent.Size = new Size(92, 83);
            btnPercent.TabIndex = 1;
            btnPercent.Text = "%";
            btnPercent.UseVisualStyleBackColor = false;
            btnPercent.Click += percent_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.White;
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Font = new Font("Verdana", 33.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnDelete.Location = new Point(98, 2);
            btnDelete.Margin = new Padding(2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(92, 83);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "←";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += Delete_Click;
            // 
            // btn8
            // 
            btn8.BackColor = Color.White;
            btn8.Dock = DockStyle.Fill;
            btn8.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn8.Location = new Point(98, 89);
            btn8.Margin = new Padding(2);
            btn8.Name = "btn8";
            btn8.Size = new Size(92, 83);
            btn8.TabIndex = 3;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += numberButton_Click;
            // 
            // btn7
            // 
            btn7.BackColor = Color.White;
            btn7.Dock = DockStyle.Fill;
            btn7.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn7.Location = new Point(2, 89);
            btn7.Margin = new Padding(2);
            btn7.Name = "btn7";
            btn7.Size = new Size(92, 83);
            btn7.TabIndex = 4;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += numberButton_Click;
            // 
            // btnClearEntry
            // 
            btnClearEntry.Dock = DockStyle.Fill;
            btnClearEntry.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnClearEntry.ForeColor = Color.OrangeRed;
            btnClearEntry.Location = new Point(2, 2);
            btnClearEntry.Margin = new Padding(2);
            btnClearEntry.Name = "btnClearEntry";
            btnClearEntry.Size = new Size(92, 83);
            btnClearEntry.TabIndex = 5;
            btnClearEntry.Text = "CE";
            btnClearEntry.UseVisualStyleBackColor = true;
            btnClearEntry.Click += ClearEntry_Click;
            // 
            // btn4
            // 
            btn4.BackColor = Color.White;
            btn4.Dock = DockStyle.Fill;
            btn4.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn4.Location = new Point(2, 176);
            btn4.Margin = new Padding(2);
            btn4.Name = "btn4";
            btn4.Size = new Size(92, 83);
            btn4.TabIndex = 6;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += numberButton_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.White;
            btn1.Dock = DockStyle.Fill;
            btn1.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn1.Location = new Point(2, 263);
            btn1.Margin = new Padding(2);
            btn1.Name = "btn1";
            btn1.Size = new Size(92, 83);
            btn1.TabIndex = 7;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += numberButton_Click;
            // 
            // btn0
            // 
            btn0.BackColor = Color.White;
            btn0.Dock = DockStyle.Fill;
            btn0.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn0.Location = new Point(2, 350);
            btn0.Margin = new Padding(2);
            btn0.Name = "btn0";
            btn0.Size = new Size(92, 87);
            btn0.TabIndex = 8;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += numberButton_Click;
            // 
            // btnDot
            // 
            btnDot.BackColor = Color.White;
            btnDot.Dock = DockStyle.Fill;
            btnDot.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnDot.Location = new Point(98, 350);
            btnDot.Margin = new Padding(2);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(92, 87);
            btnDot.TabIndex = 9;
            btnDot.Text = ".";
            btnDot.UseVisualStyleBackColor = false;
            btnDot.Click += numberButton_Click;
            // 
            // btn2
            // 
            btn2.BackColor = Color.White;
            btn2.Dock = DockStyle.Fill;
            btn2.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn2.Location = new Point(98, 263);
            btn2.Margin = new Padding(2);
            btn2.Name = "btn2";
            btn2.Size = new Size(92, 83);
            btn2.TabIndex = 10;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += numberButton_Click;
            // 
            // btn5
            // 
            btn5.BackColor = Color.White;
            btn5.Dock = DockStyle.Fill;
            btn5.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn5.Location = new Point(98, 176);
            btn5.Margin = new Padding(2);
            btn5.Name = "btn5";
            btn5.Size = new Size(92, 83);
            btn5.TabIndex = 11;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += numberButton_Click;
            // 
            // btn6
            // 
            btn6.BackColor = Color.White;
            btn6.Dock = DockStyle.Fill;
            btn6.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn6.Location = new Point(194, 176);
            btn6.Margin = new Padding(2);
            btn6.Name = "btn6";
            btn6.Size = new Size(92, 83);
            btn6.TabIndex = 12;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += numberButton_Click;
            // 
            // btn9
            // 
            btn9.BackColor = Color.White;
            btn9.Dock = DockStyle.Fill;
            btn9.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn9.Location = new Point(194, 89);
            btn9.Margin = new Padding(2);
            btn9.Name = "btn9";
            btn9.Size = new Size(92, 83);
            btn9.TabIndex = 13;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += numberButton_Click;
            // 
            // btnMultiplication
            // 
            btnMultiplication.BackColor = Color.White;
            btnMultiplication.Dock = DockStyle.Fill;
            btnMultiplication.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnMultiplication.Location = new Point(290, 89);
            btnMultiplication.Margin = new Padding(2);
            btnMultiplication.Name = "btnMultiplication";
            btnMultiplication.Size = new Size(93, 83);
            btnMultiplication.TabIndex = 14;
            btnMultiplication.Text = "*";
            btnMultiplication.UseVisualStyleBackColor = false;
            btnMultiplication.Click += buttonFunction_Click;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.White;
            btnMinus.Dock = DockStyle.Fill;
            btnMinus.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnMinus.Location = new Point(290, 176);
            btnMinus.Margin = new Padding(2);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(93, 83);
            btnMinus.TabIndex = 15;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += buttonFunction_Click;
            // 
            // btn3
            // 
            btn3.BackColor = Color.White;
            btn3.Dock = DockStyle.Fill;
            btn3.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn3.Location = new Point(194, 263);
            btn3.Margin = new Padding(2);
            btn3.Name = "btn3";
            btn3.Size = new Size(92, 83);
            btn3.TabIndex = 16;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += numberButton_Click;
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.White;
            btnPlus.Dock = DockStyle.Fill;
            btnPlus.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnPlus.Location = new Point(290, 263);
            btnPlus.Margin = new Padding(2);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(93, 83);
            btnPlus.TabIndex = 17;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = false;
            btnPlus.Click += buttonFunction_Click;
            // 
            // btnEqual
            // 
            btnEqual.BackColor = Color.White;
            tlpButtonsPanel.SetColumnSpan(btnEqual, 2);
            btnEqual.Dock = DockStyle.Fill;
            btnEqual.Font = new Font("Verdana", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btnEqual.Location = new Point(194, 350);
            btnEqual.Margin = new Padding(2);
            btnEqual.Name = "btnEqual";
            btnEqual.Size = new Size(189, 87);
            btnEqual.TabIndex = 18;
            btnEqual.Text = "=";
            btnEqual.UseVisualStyleBackColor = false;
            btnEqual.Click += btnEqual_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(385, 519);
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
        private Label lblDisplay;
        private TableLayoutPanel tlpButtonsPanel;
        private Button btnDivision;
        private Button btnPercent;
        private Button btnDelete;
        private Button btn8;
        private Button btn7;
        private Button btnClearEntry;
        private Button btn4;
        private Button btn1;
        private Button btn0;
        private Button btnDot;
        private Button btn2;
        private Button btn5;
        private Button btn6;
        private Button btn9;
        private Button btnMultiplication;
        private Button btnMinus;
        private Button btn3;
        private Button btnPlus;
        private Button btnEqual;
    }
}