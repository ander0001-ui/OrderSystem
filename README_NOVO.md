# 📊 OrderSystem - Sistema de Gestão de Ordens de Negociação

Um sistema completo de gestão de ordens de negociação desenvolvido em **.NET 10 com ASP.Core**, apresentando uma API REST robusta e um frontend interativo.

## 🎯 Funcionalidades

✅ **Criar Ordens de Negociação**
- Compra (Bid) e Venda (Ask)
- Validação de símbolo, quantidade e preço
- Notificação de ordens criadas

✅ **Gerenciamento de Exposição Financeira**
- Cálculo automático de exposição por símbolo
- Exposição de compra, venda e líquida
- Consulta de exposições em tempo real

✅ **Frontend Interativo**
- Interface moderna e responsiva
- Criação de ordens em tempo real
- Consulta de exposições
- Histórico de ordens criadas

## 🏗️ Arquitetura

### Estrutura do Projeto

```
OrderSystem/
├── Models/
│   └── Order.cs              # Orden, LadoOdem, StatusOdem
├── Services/
│   ├── OrderGenerator.cs     # IGeradorOdem, GeradorOdem, RequisicaoCriacaoOdem
│   ├── OrderAccumulator.cs   # IAcumuladorOdem, AcumuladorOdem, InfoExposicao
│   └── IOrderNotifier.cs     # INotificadorOdem
├── Api/
│   ├── Controllers/
│   │   └── OrdersController.cs  # Endpoints REST
│   └── ConsoleOrderNotifier.cs  # Implementação do notificador
├── wwwroot/
│   ├── index.html           # Interface do usuário
│   ├── styles.css           # Estilos da interface
│   └── app.js               # Lógica do frontend
└── Program.cs               # Configuração principal
```

### Camadas de Negócio

1. **Models** - Entidades do negócio (Ordem, Exposição)
2. **Services** - Lógica de negócio (Geração, Acumulação de ordens)
3. **Controllers** - Endpoints REST API
4. **Frontend** - Interface do usuário em HTML/CSS/JavaScript

## 🚀 Como Executar

### Pré-requisitos
- **.NET 10** (ou superior)
- **macOS/Linux/Windows**

### Instalação e Execução

```bash
# Navegar até o diretório do projeto
cd /Users/andersondamascenodealmeida/Desktop/OrderSystem

# Compilar o projeto
dotnet build OrderSystem.csproj

# Executar o servidor
ASPNETCORE_ENVIRONMENT=Development dotnet run --project OrderSystem.csproj
```

O servidor começará em: **http://localhost:5000**

## 📡 API REST Endpoints

### 1. Criar Nova Ordem
```http
POST /api/orders/create
Content-Type: application/json

{
    "symbol": "PETR4",
    "side": 0,              # 0 = Compra, 1 = Venda
    "quantity": 100,
    "price": 25.50
}
```

**Resposta (201 Created):**
```json
{
    "orderId": "550e8400-e29b-41d4-a716-446655440000",
    "symbol": "PETR4",
    "side": 0,
    "quantity": 100.0,
    "price": 25.50,
    "executedQuantity": 0.0,
    "status": 0,
    "createdAt": "2026-04-13T10:30:00Z"
}
```

### 2. Obter Exposição de um Símbolo
```http
GET /api/orders/exposure/PETR4
```

**Resposta (200 OK):**
```json
{
    "symbol": "PETR4",
    "buyExposure": 2550.00,
    "sellExposure": 1300.00,
    "netExposure": 1250.00
}
```

### 3. Obter Todas as Exposições
```http
GET /api/orders/exposure
```

**Resposta (200 OK):**
```json
[
    {
        "symbol": "PETR4",
        "buyExposure": 2550.00,
        "sellExposure": 1300.00,
        "netExposure": 1250.00
    },
    {
        "symbol": "VALE3",
        "buyExposure": 5200.00,
        "sellExposure": 0.00,
        "netExposure": 5200.00
    }
]
```

## 🎨 Frontend

Acesse o frontend em: **http://localhost:5000**

### Funcionalidades da Interface

#### ➕ Criar Nova Ordem
- Selecione um símbolo (PETR4, VALE3, VIA4)
- Escolha o lado (Compra/Venda)
- Digite quantidade e preço
- Clique em "Criar Ordem"

#### 🔍 Consultar Exposição
- Selecione um símbolo
- Clique em "Consultar"
- Visualize a exposição em tempo real

#### 📈 Todas as Exposições
- Carregue todas as exposições dos símbolos
- Visualize comparativas de compra/venda/líquida

#### 📋 Histórico
- Veja todas as ordens criadas na sessão
- Diferenciação visual entre compra (verde) e venda (vermelho)

## 📝 Enums

### LadoOdem (Side)
```csharp
public enum LadoOdem
{
    Compra = 0,  // Buy
    Venda = 1    // Sell
}
```

### StatusOdem (Status)
```csharp
public enum StatusOdem
{
    Nova = 0,
    ParcialmPreenchida = 1,
    Preenchida = 2,
    Cancelada = 3
}
```

## 🔍 Exemplos de Uso

### Criar Ordem de Compra
```bash
curl -X POST http://localhost:5000/api/orders/create \
  -H "Content-Type: application/json" \
  -d '{
    "symbol": "PETR4",
    "side": 0,
    "quantity": 100,
    "price": 25.50
  }'
```

### Consultar Exposição
```bash
curl http://localhost:5000/api/orders/exposure/PETR4
```

## 🧪 Testes

```bash
# Compilar testes
dotnet build OrderSystem.Tests.csproj

# Executar testes
dotnet test OrderSystem.Tests.csproj
```

## ✏️ Nomes em Português

| Inglês | Português |
|--------|-----------|
| Order | Ordem |
| OrderSide | LadoOdem |
| OrderStatus | StatusOdem |
| OrderGenerator | GeradorOdem |
| OrderAccumulator | AcumuladorOdem |
| OrderNotifier | NotificadorOdem |
| CreateOrderRequest | RequisicaoCriacaoOdem |
| Exposure | InfoExposicao |
| OrdersController | ControladorOrdens |

## 🛠️ Tecnologia Stack

- **.NET 10.0**
- **ASP.Core 10**
- **Swagger/OpenAPI**
- **HTML5, CSS3, JavaScript (Vanilla)**
- **Xunit** (Testes)
- **Moq** (Mock de dependências)

## 📋 Validações

### Símbolo
- Deve estar na lista: PETR4, VALE3, VIA4
- Não pode ser vazio

### Quantidade
- Deve ser positiva
- Máximo de 99.999

### Preço
- Deve ser positivo
- Máximo de 999,99
- Múltiplo de 0,01

## 🔐 Segurança e Performance

✅ Validação de entrada completa
✅ Thread-safe com lock mechanism
✅ CORS habilitado para requisições
✅ Arquivos estáticos servidos via wwwroot
✅ Logging integrado

## 📞 Suporte

Para dúvidas ou problemas, consulte os logs da aplicação ou acesse a documentação Swagger em: **http://localhost:5000/swagger**

---

**Desenvolvido em 2026** 🚀
