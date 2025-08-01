using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DetectKey
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            label1.Text = Convert.ToString(e.KeyValue);

            switch (e.KeyValue)
            {
                case 38:
                    label2.Text = "Up Arrow Key Pressed";
                    break;
                case 40:
                    label2.Text = "Down Arrow Key Pressed";
                    break;
                case 37:
                    label2.Text = "Left Arrow Key Pressed";
                    break;
                case 39:
                    label2.Text = "Right Arrow Key Pressed";
                    break;
                case 13:
                    label2.Text = "Enter Key Pressed";
                    break;
                case 27:
                    label2.Text = "Escape Key Pressed";
                    break;
                case 32:
                    label2.Text = "Space Key Pressed";
                    break;
                default:
                    label2.Text = "Other Key Pressed";
                    break;
            } // end switch//
        } 
    } 
}
