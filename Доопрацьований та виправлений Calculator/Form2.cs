using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForms_Calculator
{
    public partial class ConfirmClearForm : Form
    {
        public ConfirmClearForm()
        {
            InitializeComponent();

            buttonYes.Click += buttonYes_Click;
            buttonNo.Click += buttonNo_Click;
        }

        private void buttonYes_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes; // Встановлюємо результат діалогу на Yes
            this.Close(); // Закриваємо форму
        }

        private void buttonNo_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
