using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aviao aviao = new Aviao();
            aviao.Voar();
        }
        public class PilotoAutomatico
        {
            public void AtivarPiloto()
            {
                Console.WriteLine("Piloto automático ativado!");
            }
        }
        public class Aviao
        {
            public PilotoAutomatico pilotoAutomatico;
            public Aviao()
            {
                pilotoAutomatico = new PilotoAutomatico();
            }
            public void Voar()
            {
                pilotoAutomatico.AtivarPiloto();
            }
        }
    }
}
