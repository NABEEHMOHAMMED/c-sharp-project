using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dclinic__system
{
    public partial class Splash : Form
    {
        private int progressValue = 0;
        
        public Splash()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // زيادة قيمة التقدم
            progressValue += 2;
            
            // تحديث ProgressBar
            if (progressValue <= 100)
            {
                Myprogress.Value = progressValue;
            }
            
            // عند الوصول لـ 100%
            if (progressValue >= 100)
            {
                timer1.Stop();
                
                // الانتقال لشاشة Login
                Login log = new Login();
                log.Show();
                this.Hide();
            }
        }

        private void Splash_Load(object sender, EventArgs e)
        {
            // إعداد ProgressBar
            Myprogress.Minimum = 0;
            Myprogress.Maximum = 100;
            Myprogress.Value = 0;
            
            // إعداد Timer
            timer1.Interval = 30; // 30 ميلي ثانية (سريع وسلس)
            timer1.Start();
        }

        private void Myprogress_Click(object sender, EventArgs e)
        {

        }
    }
}
