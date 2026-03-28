using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CalculadoraMVC.Models;

namespace CalculadoraMVC.Controllers
{
    public class CalculadoraController
    {
        private CalculadoraModel modelo = new CalculadoraModel();

        public double Sumar(double a, double b) => modelo.Sumar(a, b);
        public double Restar(double a, double b) => modelo.Restar(a, b);
        public double Multiplicar(double a, double b) => modelo.Multiplicar(a, b);
        public double Dividir(double a, double b) => modelo.Dividir(a, b);
    }
}
