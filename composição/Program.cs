using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace composição
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Processador processador = new Processador();
            processador.Ligarpc();


        }
        public class Computador
        {
            public void inciar()
            {
                Console.WriteLine("Processador Iniciado");
            }
        }
        public class Processador
        {
            public Computador computador;

            public Processador()
            {
                computador = new Computador();
            }
            public void Ligarpc()
            {
                computador.inciar();
            }

        }
    }
}

