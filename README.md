# Calculadora de Frete (C#)

Aplicação de console em **C#** que simula o cálculo de frete de pedidos, um problema comum em operações de logística e e-commerce, área em que trabalho atualmente.

## Como funciona

Para cada pedido, o programa pede:

- Nome do cliente
- Peso do pedido em kg
- Distância da entrega em km
- Se a entrega é expressa

O frete é calculado com a seguinte regra:

- Taxa base de R$ 10,00
- \+ R$ 2,50 por quilo
- \+ R$ 0,08 por quilômetro
- Entrega expressa adiciona 50% ao valor

No final, o programa mostra o total de pedidos, o total em fretes e o frete médio por pedido.

## Exemplo

```text
=== Calculadora de Frete ===
Nome do cliente: Maria
Peso do pedido (kg): 5
Distancia da entrega (km): 100
Entrega expressa? (s/n): n
Frete de Maria: R$ 30.50
```

## Como executar

Com o .NET instalado, crie um projeto de console, substitua o `Program.cs` pelo arquivo deste repositório e execute:

```bash
dotnet run
```

## O que pratiquei neste projeto

- Classes, propriedades e métodos em C#
- Listas com `List<T>` e laço `foreach`
- Entrada e saída no console
- Conversão de tipos e formatação de valores em moeda

## Autor

Vinicius Guerino de Almeida — [LinkedIn](https://www.linkedin.com/in/vinicius-guerino-de-almeida-4355ab24a)
