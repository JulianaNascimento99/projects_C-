using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timer
{
    public partial class Form1 : Form
    {
        int time = 0;
        int minutes = 0;
        int seconds = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;    
            time = Convert.ToInt16(textBox1.Text);
            if (time >= 60)
            {
                minutes = time / 60;
                seconds = time % 60;
            }
            else 
            {
                minutes = 0;
                seconds = time;
            }

            label2.Text = "0" + minutes + ":" + seconds;
            timer1.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds--; // Decrement seconds//
            if (minutes > 0) 
            {
                if (seconds < 0) 
                {
                    seconds = 59;
                    minutes--;
                }                            
            }
            label2.Text = "0" + minutes + ":" + seconds;
            if (minutes == 0 && seconds == 0) 
            {
                timer1.Enabled = false;
                pictureBox1.Visible = true;
            }
        }
    }
}
