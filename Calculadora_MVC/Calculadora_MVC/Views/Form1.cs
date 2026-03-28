using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculadoraMVC.Controllers;

namespace Calculadora_MVC
{
    public partial class Form1 : Form
    {
        private CalculadoraController controller = new CalculadoraController();

        private double ObtenerNumero(TextBox txt)
        {
            double.TryParse(txt.Text, out double num);
            return num;
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            double resultado = controller.Sumar(
            ObtenerNumero(txtNumero1),
            ObtenerNumero(txtNumero2));
            lblResultado.Text = resultado.ToString();
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            double resultado = controller.Restar(
            ObtenerNumero(txtNumero1),
            ObtenerNumero(txtNumero2));
            lblResultado.Text = resultado.ToString();
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            double resultado = controller.Multiplicar(
            ObtenerNumero(txtNumero1),
            ObtenerNumero(txtNumero2));
            lblResultado.Text = resultado.ToString();
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            double resultado = controller.Dividir(
            ObtenerNumero(txtNumero1),
            ObtenerNumero(txtNumero2));
            lblResultado.Text = resultado.ToString();
        }
    }
}
