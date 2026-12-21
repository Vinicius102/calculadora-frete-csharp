using System;
using System.Collections.Generic;
using System.Globalization;

// Calculadora de Frete
// Projeto de console em C# que simula o calculo de frete de pedidos,
// um problema comum em operacoes de logistica e e-commerce.

class Pedido
{
    public string Cliente { get; set; }
    public double PesoKg { get; set; }
    public double DistanciaKm { get; set; }
    public bool EntregaExpressa { get; set; }

    // Regra de preco:
    // - taxa base de R$ 10,00
    // - R$ 2,50 por quilo
    // - R$ 0,08 por quilometro
    // - entrega expressa adiciona 50% ao valor
    public double CalcularFrete()
    {
        double frete = 10.00 + (PesoKg * 2.50) + (DistanciaKm * 0.08);

        if (EntregaExpressa)
        {
            frete = frete * 1.5;
        }

        return frete;
    }
}

class Program
{
    static void Main()
    {
        List<Pedido> pedidos = new List<Pedido>();

        Console.WriteLine("=== Calculadora de Frete ===");
        Console.WriteLine("Cadastre os pedidos. Digite 'sair' no nome do cliente para encerrar.");
        Console.WriteLine();

        while (true)
        {
            Console.Write("Nome do cliente: ");
            string cliente = Console.ReadLine();

            if (cliente.ToLower() == "sair")
            {
                break;
            }

            Console.Write("Peso do pedido (kg): ");
            double peso = double.Parse(Console.ReadLine().Replace(",", "."), CultureInfo.InvariantCulture);

            Console.Write("Distancia da entrega (km): ");
            double distancia = double.Parse(Console.ReadLine().Replace(",", "."), CultureInfo.InvariantCulture);

            Console.Write("Entrega expressa? (s/n): ");
            bool expressa = Console.ReadLine().ToLower() == "s";

            Pedido pedido = new Pedido
            {
                Cliente = cliente,
                PesoKg = peso,
                DistanciaKm = distancia,
                EntregaExpressa = expressa
            };

            pedidos.Add(pedido);

            Console.WriteLine("Frete de " + cliente + ": R$ " + pedido.CalcularFrete().ToString("F2"));
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("=== Resumo ===");
        Console.WriteLine("Total de pedidos: " + pedidos.Count);

        double totalFretes = 0;
        foreach (Pedido pedido in pedidos)
        {
            totalFretes += pedido.CalcularFrete();
        }

        Console.WriteLine("Total em fretes: R$ " + totalFretes.ToString("F2"));

        if (pedidos.Count > 0)
        {
            double media = totalFretes / pedidos.Count;
            Console.WriteLine("Frete medio por pedido: R$ " + media.ToString("F2"));
        }
    }
}
