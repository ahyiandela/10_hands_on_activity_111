using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace _10_HANDS_ON_ACTIVITY_1
{
    public partial class Form1 : Form
    {
        double totalAmount1 = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            double price = double.Parse(txtPrice.Text);
            int qty = int.Parse(txtQuantity.Text);
            double discountPercent = double.Parse(txtDiscount.Text);

            double subtotal = price * qty;
            double discountAmount = subtotal * (discountPercent / 100);
            totalAmount1 = subtotal - discountAmount;

            TOTALAMOUNT.Text = "TOTAL AMOUNT: " + totalAmount1.ToString("0.00");
        }



        private void lblChange_Click(object sender, EventArgs e)
        {
            try
            {
             
                double payment = double.Parse(txtPayment.Text);

               
                double difference = payment - totalAmount1;

                if (difference >= 0)
                {
            
                    lblChange.Text = "CHANGE: " + difference.ToString("N2");
                }
                else
                {
                   
                    lblChange.Text = "BALANCE DUE: " + Math.Abs(difference).ToString("N2");
                }
            }
            catch
            {
                MessageBox.Show("Please enter a valid payment.");
            }
        }
    }
}

