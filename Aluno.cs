using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AT_6
{
    internal class Aluno
    {
        // Atributos
        public string Nome;
        public string Matricula;
        public string Curso;
        public double Media;

        // Método pra exibir os dados       
        public void ExibirDados()
        {
            Console.WriteLine("Dados do Aluno");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Matrícula: {Matricula}");
            Console.WriteLine($"Curso: {Curso}");
            Console.WriteLine($"Média: {Media}");
        }

        // Método pra verificar se o aluno foi aprovado
        public string VerificarAprovacao()
        {
            if (Media >= 7)
                return "Aprovado";
            else
                return "Reprovado";
        }
    }
}
