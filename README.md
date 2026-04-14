# Order System

Sistema de gerenciamento de ordens desenvolvido em C# seguindo as melhores práticas de codificação.

## Descrição

Este projeto implementa um **OrderAccumulator** e **OrderGenerator** que comunicam através de uma API REST para gerenciar ordens de compra e venda, calculando a exposição financeira por símbolo.

## Arquitetura

### Componentes Principais

- **Order** - Modelo de domínio representando uma ordem
- **OrderAccumulator** - Acumula ordens e calcula exposição financeira
- **OrderGenerator** - Cria e valida novas ordens
- **OrdersController** - Endpoint REST para interação com o sistema

## Validações

### Ordem
- **Símbolo**: Deve ser PETR4, VALE3 ou VIA4
- **Lado**: Buy (Compra) ou Sell (Venda)
- **Quantidade**: Inteiro positivo < 100.000
- **Preço**: Decimal positivo, múltiplo de 0.01 e < 1.000

### Exposição Financeira
Calculada por símbolo:
```
Exposição = Σ(preço × quantidade) de compras - Σ(preço × quantidade) de vendas
```

## Endpoints da API

### Criar Ordem
```http
POST /api/orders/create
Content-Type: application/json

{
  "symbol": "PETR4",
  "side": 0,
  "quantity": 100,
  "price": 25.50
}
```

Valores para `side`:
- `0` = Buy (Compra)
- `1` = Sell (Venda)

### Consultar Exposição de um Símbolo
```http
GET /api/orders/exposure/PETR4
```

### Consultar Exposição de Todos os Símbolos
```http
GET /api/orders/exposure
```

## Melhores Práticas Implementadas

✅ **SOLID Principles**
- Single Responsibility: Cada classe tem uma responsabilidade única
- Open/Closed: Extensível através de interfaces
- Dependency Injection: Todas as dependências são injetadas

✅ **Code Quality**
- XML Documentation para todos os métodos públicos
- Validações robustas com informações de erro claras
- Thread safety com locks onde necessário
- Logging com Microsoft.Extensions.Logging

✅ **Design Patterns**
- Repository Pattern (OrderAccumulator)
- Factory Pattern (OrderGenerator)
- Dependency Injection Pattern

✅ **Error Handling**
- Exceções específicas e informativas
- Try-catch em endpoints da API
- Validação de entrada em camadas

✅ **Nullable Reference Types**
- Habilitado para segurança de tipos
- Uso adequado de `?` para valores opcionais

## Estrutura de Pastas

```
OrderSystem/
├── Models/
│   └── Order.cs
├── Services/
│   ├── OrderAccumulator.cs
│   └── OrderGenerator.cs
├── Api/
│   ├── Controllers/
│   │   └── OrdersController.cs
│   └── ConsoleOrderNotifier.cs
├── Program.cs
└── OrderSystem.csproj
```

## Como Executar

```bash
dotnet restore
dotnet run
```

A API estará disponível em `http://localhost:5000`

Swagger UI: `http://localhost:5000/swagger`

## Exemplo de Uso

```csharp
var request = new CreateOrderRequest
{
    Symbol = "PETR4",
    Side = OrderSide.Buy,
    Quantity = 100,
    Price = 25.50m
};

var order = orderGenerator.CreateNewOrder(request);
var exposure = accumulator.GetExposure("PETR4");
```
