using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao2
{
    public class Gerente : Funcionario
    {
        public override void CalcularBonus()
        {
            Console.WriteLine("Bônus para gerente é de: 200%");
        }
    }
}