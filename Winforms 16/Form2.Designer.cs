namespace WinForms_Calculator
{
    partial class ConfirmClearForm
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
            label1 = new Label();
            buttonYes = new Button();
            buttonNo = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(44, 32);
            label1.Name = "label1";
            label1.Size = new Size(364, 27);
            label1.TabIndex = 0;
            label1.Text = "Ви дійсно хочете очистити вміст ?";
            // 
            // buttonYes
            // 
            buttonYes.DialogResult = DialogResult.Yes;
            buttonYes.Location = new Point(219, 147);
            buttonYes.Name = "buttonYes";
            buttonYes.Size = new Size(96, 30);
            buttonYes.TabIndex = 1;
            buttonYes.Text = "Так";
            buttonYes.UseVisualStyleBackColor = true;
            buttonYes.Click += buttonYes_Click;
            // 
            // buttonNo
            // 
            buttonNo.DialogResult = DialogResult.No;
            buttonNo.Location = new Point(358, 147);
            buttonNo.Name = "buttonNo";
            buttonNo.Size = new Size(96, 30);
            buttonNo.TabIndex = 2;
            buttonNo.Text = "Ні";
            buttonNo.UseVisualStyleBackColor = true;
            buttonNo.Click += buttonNo_Click;
            // 
            // ConfirmClearForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(466, 214);
            Controls.Add(buttonNo);
            Controls.Add(buttonYes);
            Controls.Add(label1);
            Name = "ConfirmClearForm";
            Text = "ConfirmClearForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button buttonYes;
        private Button buttonNo;
    }
}