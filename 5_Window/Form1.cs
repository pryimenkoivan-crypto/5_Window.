using System;
using System.Windows.Forms;

namespace _5_Window
{
    public partial class Form1 : Form
    {
        double price = 350;

        public Form1()
        {
            InitializeComponent();
        }

        private void rbt1_CheckedChanged(object sender, EventArgs e)
        {
            if (rbt1.Checked)
            {
                price = 350;
                lblPrice.Text = "350 грн.";
            }
        }

        private void rbt2_CheckedChanged(object sender, EventArgs e)
        {
            if (rbt2.Checked)
            {
                price = 400;
                lblPrice.Text = "400 грн.";
            }
        }

        private void rbt3_CheckedChanged(object sender, EventArgs e)
        {
            if (rbt3.Checked)
            {
                price = 450;
                lblPrice.Text = "450 грн.";
            }
        }

        private void btCalc_Click(object sender, EventArgs e)
        {
            if (txtW.Text == "" || txtH.Text == "")
            {
                MessageBox.Show("¬вед≥ть ширину та висоту в≥кна!");
                return;
            }

            double widthCm, heightCm;
            double widthM, heightM;
            double area;
            double sum;

            widthCm = double.Parse(txtW.Text);
            heightCm = double.Parse(txtH.Text);

            widthM = widthCm / 100;
            heightM = heightCm / 100;

            area = widthM * heightM;

            sum = area * price;

            if (chkPod.Checked)
            {
                sum = sum + widthM * 200;
            }

            if (chkShip.Checked)
            {
                sum = sum + 100;
            }

            lblSum.Text = sum.ToString("0.00") + " грн.";
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}