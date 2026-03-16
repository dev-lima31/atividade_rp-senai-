using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Questao2
{
    public class Desenvolvedor : Funcionario
    {
        public override void CalcularBonus()
        {
            Console.WriteLine("Bônus para desenvolvedor é de: 2%");
        }
    }
}
