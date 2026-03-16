using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao3
{
    public class Retangulo : Forma
    {
        private double Largura;
        private double Altura;
        public void TransporValorRetangulo(double largura, double altura)
        {
            Largura+=largura;
            Altura+=altura;
        }
        public override void CalcularArea()
        {
            double resultRetangulo = Largura*Altura;
            Console.WriteLine($"O resultador é: {resultRetangulo}m^2");
        }
        public override void CalcularPerimetro()
        {
            double lados1 = Largura*2;
            double lados2 = Altura*2;
            double resFinalret = lados1+lados2;
            Console.WriteLine($"O perímetro do seu retângulo é: {resFinalret}m");
        }
    }
}