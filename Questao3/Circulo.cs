using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao3
{
    public class Circulo : Forma
    {
        private double Raio;
        public void TransporValorCirculo(double raio)
        {
            Raio += raio;
        }
        public override void CalcularArea()
        {
            double resultCirculo = 3.14 * Math.Pow(Raio, 2);
            Console.WriteLine($"A área do seu círculo é: {resultCirculo}m^2");
        }
        public override void CalcularPerimetro()
        {
            double resFinalCirculo = 2 * 3.14 * Raio;
            Console.WriteLine($"O perímetro do seu círculo é: {resFinalCirculo}m");
        }
    }
}
