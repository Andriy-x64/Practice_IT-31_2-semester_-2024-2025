namespace WinForms10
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
            mainpanel1 = new Panel();
            textBoxName = new TextBox();
            label1 = new Label();
            buttonGreet = new Button();
            mainpanel1.SuspendLayout();
            SuspendLayout();
            // 
            // mainpanel1
            // 
            mainpanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            mainpanel1.BackColor = SystemColors.ControlDark;
            mainpanel1.BorderStyle = BorderStyle.FixedSingle;
            mainpanel1.Controls.Add(textBoxName);
            mainpanel1.Controls.Add(label1);
            mainpanel1.Location = new Point(12, 46);
            mainpanel1.Margin = new Padding(3, 2, 3, 2);
            mainpanel1.Name = "mainpanel1";
            mainpanel1.Size = new Size(431, 88);
            mainpanel1.TabIndex = 0;
            // 
            // textBoxName
            // 
            textBoxName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            textBoxName.Location = new Point(211, 22);
            textBoxName.Margin = new Padding(3, 2, 3, 2);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(193, 29);
            textBoxName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(18, 22);
            label1.Name = "label1";
            label1.Size = new Size(129, 21);
            label1.TabIndex = 0;
            label1.Text = "Введіть своє ім'я";
            // 
            // buttonGreet
            // 
            buttonGreet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonGreet.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            buttonGreet.Location = new Point(339, 160);
            buttonGreet.Margin = new Padding(2);
            buttonGreet.Name = "buttonGreet";
            buttonGreet.Size = new Size(101, 26);
            buttonGreet.TabIndex = 1;
            buttonGreet.Text = "Привітати";
            buttonGreet.UseVisualStyleBackColor = true;
            buttonGreet.Click += buttonGreet_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 194);
            Controls.Add(buttonGreet);
            Controls.Add(mainpanel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            RightToLeftLayout = true;
            Text = "Form1";
            Load += Form1_Load;
            mainpanel1.ResumeLayout(false);
            mainpanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel mainpanel1;
        private Label label1;
        private TextBox textBoxName;
        private Button buttonGreet;
    }
}
