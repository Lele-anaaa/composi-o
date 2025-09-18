using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro carro = new Carro();
            carro.ligarMotorCarro();

        }
        public class Motor
        {
            public void ligarMotor()
            {
                Console.WriteLine("Motor ligado!");
            }
        }
        public class Carro
        {
            private Motor motor;

            public Carro()
            {
                motor = new Motor();
            }
            public void ligarMotorCarro()
            {
                motor.ligarMotor();
            }
        }
    }
}
