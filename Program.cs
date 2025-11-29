using System;

namespace Project {
    public class Program {
        public static void Main(string[] args) {
            Console.WriteLine("Gastos:");
            
            int dividas, gastos, total; 
            
            dividas = 800;
            gastos = int.Parse(Console.ReadLine());
            total = dividas + gastos;

            Console.WriteLine("Total de gastos: " + total);

        }
    }
}