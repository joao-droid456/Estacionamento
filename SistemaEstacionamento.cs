using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Estacionamento
{
   public class SistemaEstacionamento
{
    List<Veiculo> veiculos = new List<Veiculo>();

    List<Veiculo> historico = new List<Veiculo>();

    int totalVagas = 10;

    decimal faturamento = 0;

    public void EntradaVeiculo()
    {
        if (veiculos.Count >= totalVagas)
        {
            Console.WriteLine("Estacionamento lotado.");
            return;
        }

        Console.Write("Placa: ");
        string placa = Console.ReadLine()!;

        foreach (Veiculo item in veiculos)
        {
            if (item.Placa == placa)
            {
                Console.WriteLine("Placa já cadastrada.");
                return;
            }
        }

        Console.Write("Modelo: ");
        string modelo = Console.ReadLine()!;

        Console.Write("Hora de entrada: ");
        int horaEntrada = int.Parse(Console.ReadLine()!);

        Veiculo veiculo = new Veiculo();

        veiculo.Placa = placa;
        veiculo.Modelo = modelo;
        veiculo.HoraEntrada = horaEntrada;

        veiculos.Add(veiculo);

        Console.WriteLine("Veículo cadastrado com sucesso.");
    }

    public void SaidaVeiculo()
    {
        Console.Write("Digite a placa: ");

        string placa = Console.ReadLine()!;

        Veiculo encontrado = null;

        foreach (Veiculo item in veiculos)
        {
            if (item.Placa == placa)
            {
                encontrado = item;
                break;
            }
        }

        if (encontrado == null)
        {
            Console.WriteLine("Veículo não encontrado.");
            return;
        }

        Console.Write("Hora de saída: ");

        int horaSaida = int.Parse(Console.ReadLine()!);

        int horas = horaSaida - encontrado.HoraEntrada;

        decimal valor;

        if (horas <= 1)
        {
            valor = 10;
        }
        else if (horas <= 3)
        {
            valor = 20;
        }
        else
        {
            valor = 35;
        }

        faturamento += valor;

        Console.WriteLine();
        Console.WriteLine("===== TICKET =====");
        Console.WriteLine($"Placa: {encontrado.Placa}");
        Console.WriteLine($"Modelo: {encontrado.Modelo}");
        Console.WriteLine($"Tempo estacionado: {horas} horas");
        Console.WriteLine($"Valor: R$ {valor}");
        Console.WriteLine("==================");

        historico.Add(encontrado);

        veiculos.Remove(encontrado);
    }

    public void ListarVeiculos()
    {
        if (veiculos.Count == 0)
        {
            Console.WriteLine("Nenhum veículo estacionado.");
            return;
        }

        foreach (Veiculo item in veiculos)
        {
            Console.WriteLine($"Placa: {item.Placa}");
            Console.WriteLine($"Modelo: {item.Modelo}");
            Console.WriteLine($"Hora Entrada: {item.HoraEntrada}");
            Console.WriteLine();
        }
    }

    public void MostrarVagas()
    {
        Console.WriteLine($"Total de vagas: {totalVagas}");
        Console.WriteLine($"Ocupadas: {veiculos.Count}");
        Console.WriteLine($"Livres: {totalVagas - veiculos.Count}");
    }

    public void PesquisarVeiculo()
    {
        Console.Write("Digite a placa: ");

        string placa = Console.ReadLine()!;

        foreach (Veiculo item in veiculos)
        {
            if (item.Placa == placa)
            {
                Console.WriteLine($"Placa: {item.Placa}");
                Console.WriteLine($"Modelo: {item.Modelo}");
                Console.WriteLine($"Hora Entrada: {item.HoraEntrada}");
                return;
            }
        }

        Console.WriteLine("Veículo não encontrado.");
    }

    public void MostrarFaturamento()
    {
        Console.WriteLine($"Faturamento total: R$ {faturamento}");
    }
}
}