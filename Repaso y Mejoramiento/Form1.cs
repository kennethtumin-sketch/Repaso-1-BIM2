using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyectodebimestre
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Error, ingrese un numero en el primer campo");
            }
            if (textBox1.Text == "")
            {
                MessageBox.Show("Error, ingrese un numero en el primer campo");

            }

            // checar si la suma es un numero
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, ingrese un numero en el primer campo");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, ingrese un numero en el segundo campo");
                return;
            }

            double suma = num1 + num2;
            label3.Text = suma.ToString();
        }

        void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // checar si la suma es un numero
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, ingrese un numero en el primer campo");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, ingrese un numero en el segundo campo");
                return;
            }

            double resta = num1 - num2;
            label4.Text = resta.ToString();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // checar si la suma es un numero
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, ingrese un numero en el primer campo");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, ingrese un numero en el segundo campo");
                return;
            }

            double multiplicacion = num1 * num2;
            label5.Text = multiplicacion.ToString();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            // checar si la suma es un numero
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("Error, ingrese un numero en el primer campo");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Error, ingrese un numero en el segundo campo");
                return;
            }

            double division = num1 / num2;
            label6.Text = division.ToString();
        }

        

        
    }
}
