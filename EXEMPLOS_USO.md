// EXEMPLOS DE USO DO SISTEMA DE ORDENS

### 1. Criar uma Ordem de Compra (PETR4)
```
POST http://localhost:5000/api/orders/create
Content-Type: application/json

{
  "symbol": "PETR4",
  "side": 0,
  "quantity": 100,
  "price": 25.50
}

Response (201 Created):
{
  "orderId": "550e8400-e29b-41d4-a716-446655440000",
  "symbol": "PETR4",
  "side": 0,
  "quantity": 100,
  "price": 25.50,
  "executedQuantity": 0,
  "status": 0,
  "createdAt": "2024-04-13T10:30:00Z"
}
```

### 2. Criar uma Ordem de Venda (VALE3)
```
POST http://localhost:5000/api/orders/create
Content-Type: application/json

{
  "symbol": "VALE3",
  "side": 1,
  "quantity": 50,
  "price": 80.00
}
```

### 3. Consultar Exposição de um Símbolo
```
GET http://localhost:5000/api/orders/exposure/PETR4

Response (200 OK):
{
  "symbol": "PETR4",
  "buyExposure": 2550.00,
  "sellExposure": 0.00,
  "netExposure": 2550.00
}
```

### 4. Consultar Exposição de Todos os Símbolos
```
GET http://localhost:5000/api/orders/exposure

Response (200 OK):
[
  {
    "symbol": "PETR4",
    "buyExposure": 2550.00,
    "sellExposure": 1300.00,
    "netExposure": 1250.00
  },
  {
    "symbol": "VALE3",
    "buyExposure": 4000.00,
    "sellExposure": 2000.00,
    "netExposure": 2000.00
  },
  {
    "symbol": "VIA4",
    "buyExposure": 0.00,
    "sellExposure": 0.00,
    "netExposure": 0.00
  }
]
```

---

## VALORES DE ENUMERAÇÕES

### OrderSide (Lado da Ordem)
- 0 = Buy (Compra)
- 1 = Sell (Venda)

### OrderStatus (Status da Ordem)
- 0 = New (Nova)
- 1 = PartiallyFilled (Parcialmente Preenchida)
- 2 = Filled (Preenchida)
- 3 = Canceled (Cancelada)

---

## VALIDAÇÕES E REGRAS

### Símbolo Válido
Apenas: PETR4, VALE3, VIA4

### Quantidade
- Mínimo: 1
- Máximo: 99.999
- Tipo: Inteiro positivo

### Preço
- Mínimo: 0.01
- Máximo: 999.99
- Múltiplo de: 0.01

### Exemplos de Preços Válidos
✓ 25.50
✓ 0.01
✓ 100.00
✓ 999.99

### Exemplos de Preços Inválidos
✗ 25.555 (não é múltiplo de 0.01)
✗ 0.001 (menor que 0.01)
✗ 1000.00 (não é menor que 1.000)

---

## CÁLCULO DE EXPOSIÇÃO

### Fórmula
```
Exposição Financeira = 
  Σ(preço × quantidade executada) de COMPRAS 
  - Σ(preço × quantidade executada) de VENDAS
```

### Exemplo Prático

**Ordens de Compra (Buy):**
- 100 unidades de PETR4 a R$ 25.50 = R$ 2.550,00

**Ordens de Venda (Sell):**
- 50 unidades de PETR4 a R$ 26.00 = R$ 1.300,00

**Exposição Líquida:**
R$ 2.550,00 - R$ 1.300,00 = **R$ 1.250,00**

---

## TRATAMENTO DE ERROS

### Erro 400 - Bad Request

#### Símbolo inválido
```json
{
  "error": "Símbolo deve ser um de: PETR4, VALE3, VIA4"
}
```

#### Quantidade fora do intervalo
```json
{
  "error": "Quantidade deve ser positiva e menor que 100.000."
}
```

#### Preço inválido
```json
{
  "error": "Preço deve ser positivo e menor que 1.000."
}
```

### Erro 500 - Internal Server Error
```json
{
  "error": "Erro ao processar a ordem"
}
```

---

## FLUXO COMPLETO

1. **Cliente faz requisição POST** para criar ordem
2. **OrderGenerator valida** os dados
3. **Order é criada** e armazenada no OrderAccumulator
4. **Notificador imprime** no log
5. **Resposta 201 Created** é enviada ao cliente
6. **Cliente pode consultar** a exposição via GET

---

## USANDO C# CLIENT

```csharp
using HttpClient client = new();
var request = new CreateOrderRequest
{
    Symbol = "PETR4",
    Side = OrderSide.Buy,
    Quantity = 100,
    Price = 25.50m
};

var json = JsonSerializer.Serialize(request);
var content = new StringContent(json, Encoding.UTF8, "application/json");
var response = await client.PostAsync(
    "http://localhost:5000/api/orders/create", 
    content);

var result = await response.Content.ReadAsStringAsync();
Console.WriteLine(result);
```

---

## USANDO cURL

```bash
# Criar ordem
curl -X POST http://localhost:5000/api/orders/create \
  -H "Content-Type: application/json" \
  -d '{
    "symbol": "PETR4",
    "side": 0,
    "quantity": 100,
    "price": 25.50
  }'

# Consultar exposição
curl http://localhost:5000/api/orders/exposure/PETR4

# Consultar todas exposições
curl http://localhost:5000/api/orders/exposure
```
