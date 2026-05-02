using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MANAPSAL_IT201WM_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        
        private void button2_Click(object sender, EventArgs e)
        {
            textBox3.Text = "A1";
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MarkSlotOccupied(string slotName)
        {
            foreach (Control c in groupBox3.Controls)
            {
                if (c is Button btn && btn.Tag != null && btn.Tag.ToString() == slotName)
                {
                    btn.BackColor = Color.Red;
                    btn.Enabled = false;
                }
            }
        }
        private void button26_Click(object sender, EventArgs e)
        {
            currentSlot = textBox3.Text;
            new ReservationClass(textBox1.Text, textBox2.Text, textBox3.Text, comboBox1.SelectedItem.ToString())
                .ShowCurrentTransaction(platenumbertxt, vehicleinfotxt, durationtxt, slottxt, standardfeetxt, servicechargetxt, totaltxt, overtimefeetxt);

            MarkSlotOccupied(textBox3.Text);
        }


        private void MarkSlotAvailable(string slotName)
        {
            foreach (Control c in groupBox3.Controls)
            {
                FindAndRelease(c, slotName);
            }
        }

        private void FindAndRelease(Control parent, string slotName)
        {
            if (parent is Button btn)
            {
                if (btn.Tag != null && btn.Tag.ToString() == slotName)
                {
                    if (btn.BackColor == Color.Red)
                    {
                        btn.BackColor = Color.FromArgb(128, 255, 128);
                        btn.Enabled = true;
                    }
                    return;
                }
            }

            foreach (Control child in parent.Controls)
            {
                FindAndRelease(child, slotName);
            }
        }

        string currentSlot = "";


        private void button6_Click(object sender, EventArgs e)
        {
            textBox3.Text = "B5";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox3.Text = "D5";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox3.Text = "A2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox3.Text = "A3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox3.Text = "A4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox3.Text = "A5";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox3.Text = "B1";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox3.Text = "B2";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox3.Text = "B3";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox3.Text = "B4";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox3.Text = "C1";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox3.Text = "C2";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox3.Text = "C3";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox3.Text = "C4";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox3.Text = "C5";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            textBox3.Text = "D1";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            textBox3.Text = "D2";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            textBox3.Text = "D3";
        }

        private void button17_Click(object sender, EventArgs e)
        {
            textBox3.Text = "D4";
        }

        private void button25_Click(object sender, EventArgs e)
        {
            textBox3.Text = "E1";
        }

        private void button23_Click(object sender, EventArgs e)
        {
            textBox3.Text = "E2";
        }

        private void button24_Click(object sender, EventArgs e)
        {
            textBox3.Text = "E3";
        }

        private void button22_Click(object sender, EventArgs e)
        {
            textBox3.Text = "E4";
        }

        private void button21_Click(object sender, EventArgs e)
        {
            textBox3.Text = "E5";
        }

        private void button32_Click(object sender, EventArgs e)
        {
            MarkSlotAvailable(textBox3.Text);

            platenumbertxt.Text = "";
            vehicleinfotxt.Text = "";
            durationtxt.Text = "";
            slottxt.Text = "";
            standardfeetxt.Text = "";
            servicechargetxt.Text = "";
            totaltxt.Text = "";
            overtimefeetxt.Text = "";
        }

        private void button27_Click(object sender, EventArgs e)
        {
            string newSlot = textBox3.Text;


            MarkSlotAvailable(currentSlot);

            MarkSlotOccupied(newSlot);

            currentSlot = newSlot;
        }

        private void button30_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            payamounttxt.Clear();

            platenumbertxt.Text = "";
            vehicleinfotxt.Text = "";
            durationtxt.Text = "";
            slottxt.Text = "";
            standardfeetxt.Text = "";
            servicechargetxt.Text = "";
            totaltxt.Text = "";
            overtimefeetxt.Text = "";
            lblchange.Text = "";

            comboBox2.SelectedIndex = -1;
            listBox1.Items.Clear();
        }

        private double finalTotal = 0;
        private double discountAmount = 0;
        private void button29_Click(object sender, EventArgs e)
        {
            
            double total = Convert.ToDouble(totaltxt.Text);
            double payment = Convert.ToDouble(payamounttxt.Text);

            discountAmount = 0;

            if (comboBox2.SelectedItem != null)
            {
                string discount = comboBox2.SelectedItem.ToString();

                if (discount == "Senior")
                    discountAmount = total * 0.20;
                else if (discount == "Employee")
                    discountAmount = total * 0.10;
            }

            finalTotal = total - discountAmount;

            double change = payment - finalTotal;

            lblchange.Text = change.ToString("0.00");
        }

        private void button28_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            listBox1.Items.Add("=== PARKING RECEIPT ===");
            listBox1.Items.Add("Plate: " + platenumbertxt.Text);
            listBox1.Items.Add("Vehicle: " + vehicleinfotxt.Text);
            listBox1.Items.Add("Hours: " + durationtxt.Text);
            listBox1.Items.Add("Slot: " + slottxt.Text);
            listBox1.Items.Add("----------------------");
            listBox1.Items.Add("Standard Fee: 300");
            listBox1.Items.Add("Service Fee: 20");
            listBox1.Items.Add("Discount: " + discountAmount.ToString("0.00"));
            listBox1.Items.Add("TOTAL: " + finalTotal.ToString("0.00"));
            listBox1.Items.Add("Payment: " + payamounttxt.Text);
            listBox1.Items.Add("Change: " + lblchange.Text);
        }
    }
}
