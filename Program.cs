using System;
using System.Globalization;

namespace SchoolManager
{
    class Program
    {
        public static void Main(string[] args)
        {
            List<Estudante> estudantes = new List<Estudante>();

            System.Console.Write("Numero de estudantes");
            int n = int.Parse(Console.ReadLine()!);

            for (int i = 0; i < n; i++)
            {
                System.Console.Write("Entre com o nome do estudante:");
                string nome = Console.ReadLine()!;
                System.Console.Write("Entre com o ID:");
                int id = int.Parse(Console.ReadLine()!);
                System.Console.WriteLine("Entre com as notas do estudante:");
                int p1 = int.Parse(Console.ReadLine()!);
                int p2 = int.Parse(Console.ReadLine()!);



                Estudante estudante = new Estudante(nome,id,p1,p2);

                estudante.P1 = 0;
                estudante.P2 = 0;
                estudantes.Add(estudante);
                System.Console.WriteLine(estudante);
            }
        }
    }
}