namespace ExemploPOO.Models
{
    public class Professor : Pessoa
    {
        public int Salario { get; set; }
        public override void Apresentar()
        {
            Console.WriteLine($"Olá! Meu nome é {Nome}, sou um professor e ganho um salário de R${Salario}.");
        }
    }
}