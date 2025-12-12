namespace AT_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Exercício 6: Cadastro de Alunos
             Enunciado:

        Crie uma classe Aluno que contenha:

        Nome
        Matrícula
        Curso
        Média das Notas
        ✔ Métodos:

                    ExibirDados(): Exibe os dados do aluno.
                    VerificarAprovacao(): Retorna "Aprovado" se a média for ≥ 7, senão "Reprovado".
                    ✔ No Main(), crie um objeto com seus próprios dados e exiba as informações.

                    Critérios de Avaliação:

        ✔ Implementação correta da classe e métodos.
                    ✔ Teste funcional no método Main().
                    ✔ Código organizado e comentado.*/


            // Criando um aluno com meus dados
            Aluno aluno1 = new Aluno();
            aluno1.Nome = "Raul Frota";
            aluno1.Matricula = "2025001";
            aluno1.Curso = "Análise e Desenvolvimento de Sistemas";
            aluno1.Media = 8.5;

            // Exibindo as informações
            aluno1.ExibirDados();

            // Exibindo o resultado da aprovação
            Console.WriteLine("\nSituação: " + aluno1.VerificarAprovacao());

        }
    }
}
