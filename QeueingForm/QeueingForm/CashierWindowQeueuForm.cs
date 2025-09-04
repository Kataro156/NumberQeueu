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
    public partial class CashierWindowQeueuForm : Form
    {
        Timer timer;
       
        public CashierWindowQeueuForm()
        {
            InitializeComponent();

            timer = new Timer();
            timer.Interval = 1000; 
            timer.Tick += new EventHandler(timer1_Tick);
            timer.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue); 
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {
            if (CashierClass.CashierQueue.Count > 0)
            {
                CashierClass.CashierQueue.Dequeue();
                DisplayCashierQueue(CashierClass.CashierQueue); 
            }
            else
            {
                MessageBox.Show("No more students in the queue.");
            }


        }

        private void DisplayCashierQueue(Queue<string> queue)
        {
            ListCashierView.Items.Clear();

            foreach (Object obj in queue)
            {
                ListCashierView.Items.Add(obj.ToString());
            }
        }
    }
}
