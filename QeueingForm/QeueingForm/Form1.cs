using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QeueingForm
{
    public partial class QeueingForm : Form
    {
        private CashierClass cashier;
        private CashierWindowQeueuForm cashierWindow;
        private NowServingForm nowServingForm = null;

        public QeueingForm()
        {
            InitializeComponent();
            cashier = new CashierClass();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblQeueu.Text = cashier.CashierGeneratedNumber("P - ");
            CashierClass.getNumberInQueue = lblQeueu.Text;
            CashierClass.CashierQueue.Enqueue(CashierClass.getNumberInQueue);

            if (cashierWindow == null || cashierWindow.IsDisposed)
            {
                cashierWindow = new CashierWindowQeueuForm();
                cashierWindow.Show();
            }
            else
            {
                cashierWindow.Activate();
            }

            if (nowServingForm == null || nowServingForm.IsDisposed)
            {
                nowServingForm = new NowServingForm();
                nowServingForm.Show();
            }
            else
            {
                MessageBox.Show("Now Serving form is already open.");
            }
        }
    }
}