using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Telefone telefone = new Telefone();
            telefone.Ligar();

        }
        public class Chip
        {
            public void ativar()
            {
                Console.WriteLine("Chip Ativado!");
            }
        }
        public class Telefone
        {
            public Chip chip;

            public Telefone()
            {
                chip = new Chip();

            }
            public void Ligar()
            {
                chip.ativar();
            }
        }
    }
}
