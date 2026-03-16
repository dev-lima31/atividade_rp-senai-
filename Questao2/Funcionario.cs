using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao2
{
    public abstract class Funcionario
    {
        private string Nome;
        private double Salario;
        public void Trabalhar()
        {
            Console.WriteLine("Não aguento mais trabalhar, meu senhor");
        }
        public abstract void CalcularBonus();
    }
}