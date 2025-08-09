
using System.Reflection.Metadata.Ecma335;

namespace SchoolManager
{
    class Estudante : Pessoa
    {
        public int P1;
        public int P2;

        public Estudante(string nome, int id, int p1, int p2) : base(nome, id)
        {
            P1 = p1;
            P2 = p2;
        }
        public double Media()
        {
            return (double)(P1 + P2) / 2;
        }
        public string Avaliacao()
        {
            if (Media() < 6)
            {
                return "Reprovado";
            }
            else
            {
                return "Aprovado";
            }
        }
          public override string ToString()
        {
            return $"Estudante: {Nome}, {Id},{Avaliacao()}";
        }
    }
}