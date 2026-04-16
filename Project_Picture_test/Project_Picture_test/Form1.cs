using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Picture_test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string resım;
        private void BtnResımsec_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            resım= openFileDialog1.FileName;

        }
        Color renk;
        private void BtnRenksec_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            renk=colorDialog1.Color;
        }
        Bitmap bmp;
        private void BtnYazdır_Click(object sender, EventArgs e)
        {
            bmp = new Bitmap(resım);
            Graphics gr = Graphics.FromImage(bmp);
            gr.DrawString(txtMetın.Text,new Font ("segoe UI",Convert.ToInt16(TxtBoyut.Text),FontStyle.Bold),new SolidBrush(renk),20,30);
            pictureBox1.Image = bmp;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Resim |* .png";
            saveFileDialog1.ShowDialog();
            bmp.Save(saveFileDialog1.FileName);
        }
    }
}
