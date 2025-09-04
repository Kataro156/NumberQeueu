using System;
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
    public partial class NowServingForm : Form
    {
        Timer timer;
        public NowServingForm()
        {
            InitializeComponent();

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += new EventHandler(timer1_Tick);
            timer.Start();
        }

        private void NowServingForm_Load(object sender, EventArgs e)
        {

        }

        // Added the missing timer1_Tick event handler
        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateNowServing();
        }

        private void UpdateNowServing()
        {
            lblNowServing.Text = CashierClass.GetNowServing();
        }
    }
}
