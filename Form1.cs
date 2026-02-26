using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Симулятор_простого_рестарана_2
{
    public partial class Form1 : Form
    {
        private EmployeeCook cook;
        private EmployeeServer server;
        EggOrder order;
      
        public Form1()
        {
            InitializeComponent();

            cook = new EmployeeCook();
            server = new EmployeeServer(cook);

            comboBox1.Items.Add(MenuRestarana.Tea);
            comboBox1.Items.Add(MenuRestarana.CocaCola);
            comboBox1.Items.Add(MenuRestarana.Fanta);
            comboBox1.Items.Add(MenuRestarana.Water);
            comboBox1.Items.Add(MenuRestarana.NoDrink);

            comboBox1.SelectedIndex = 0;

            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int chiken = Convert.ToInt32(textBox1.Text);
                int egg = Convert.ToInt32(textBox2.Text);

                MenuRestarana napitok = (MenuRestarana)comboBox1.SelectedItem;

                server.PrinimaemZakazOtKlienta(chiken, egg, napitok);

                richTextBox1.AppendText("Zakaz Prinyat\n");
            }
            catch
            {
                MessageBox.Show("Vvodite chislo!");
            }
        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            server.OtpravitPovaru();
            richTextBox1.AppendText("Zakazi peredani povaru.\n");

           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string result = server.RazdaemKlientu();
            richTextBox1.AppendText("\n----Razdacha-----\n");
            richTextBox1.AppendText(result);
        }
    }
}
