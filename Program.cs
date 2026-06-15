using Estacionamento;

SistemaEstacionamento sistema = new SistemaEstacionamento();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Entrada de veículo");
    Console.WriteLine("2 - Saída de veículo");
    Console.WriteLine("3 - Listar veículos");
    Console.WriteLine("4 - Mostrar vagas");
    Console.WriteLine("5 - Pesquisar veículo");
    Console.WriteLine("6 - Faturamento");
    Console.WriteLine("0 - Sair");

    Console.Write("Escolha: ");

    int opcao = int.Parse(Console.ReadLine()!);

    switch (opcao)
    {
        case 1:
            sistema.EntradaVeiculo();
            break;

        case 2:
            sistema.SaidaVeiculo();
            break;

        case 3:
            sistema.ListarVeiculos();
            break;

        case 4:
            sistema.MostrarVagas();
            break;

        case 5:
            sistema.PesquisarVeiculo();
            break;

        case 6:
            sistema.MostrarFaturamento();
            break;

        case 0:
            return;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}