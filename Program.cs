using ProjetoHospedagem.Models;

class Program
{
    static void Main(string[] args)
    {
        // Criar hospedes
        var hospedes = new List<Pessoa>()
        {
            new Pessoa("João", 30),
            new Pessoa("Maria", 28)
        };

        // Criar suíte
        Suite suite = new Suite("Luxo", 2, 100);

        // Criar reserva
        Reserva reserva = new Reserva(12);
        reserva.CadastrarSuite(suite);
        reserva.CadastrarHospedes(hospedes);

        Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
        Console.WriteLine($"Valor da reserva: {reserva.CalcularValorDiaria()}");
    }
}
