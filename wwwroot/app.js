// URL base da API
const API_BASE = 'http://localhost:5000/api';

// Histórico de ordens criadas
let historicoOrdens = [];

// Event Listeners
document.getElementById('criarOdemForm').addEventListener('submit', criarOdem);

// Função para criar uma nova ordem
async function criarOdem(e) {
    e.preventDefault();

    const mensagem = document.getElementById('criarOdemMensagem');
    mensagem.className = 'message';

    try {
        const symbol = document.getElementById('symbol').value;
        const lado = parseInt(document.getElementById('lado').value);
        const quantidade = parseFloat(document.getElementById('quantidade').value);
        const preco = parseFloat(document.getElementById('preco').value);

        const requisicao = {
            symbol: symbol,
            side: lado,
            quantity: quantidade,
            price: preco
        };

        const response = await fetch(`${API_BASE}/orders/create`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(requisicao)
        });

        if (!response.ok) {
            const erro = await response.json();
            console.error('Resposta de erro do servidor:', erro);
            throw new Error(erro.error || 'Erro ao criar ordem');
        }

        const ordem = await response.json();

        // Mostrar mensagem de sucesso
        mensagem.textContent = `✓ Ordem criada com sucesso! ID: ${ordem.orderId}`;
        mensagem.className = 'message success';

        // Adicionar ao histórico
        adicionarAoHistorico(ordem, lado);

        // Limpar formulário
        document.getElementById('criarOdemForm').reset();

        // Limpar mensagem após 5 segundos
        setTimeout(() => {
            mensagem.className = 'message';
        }, 5000);

    } catch (erro) {
        console.error('Erro capturado:', erro);
        mensagem.textContent = `✗ Erro: ${erro.message}`;
        mensagem.className = 'message error';
    }
}

// Função para obter exposição de um símbolo específico
async function obterExposicao() {
    const symbol = document.getElementById('symbolExposure').value;
    const resultado = document.getElementById('exposicaoResultado');

    if (!symbol) {
        resultado.innerHTML = '<div class="message info">Selecione um símbolo</div>';
        return;
    }

    try {
        const response = await fetch(`${API_BASE}/orders/exposure/${symbol}`);

        if (!response.ok) {
            throw new Error('Símbolo não encontrado');
        }

        const exposure = await response.json();

        resultado.innerHTML = `
            <div class="card">
                <div class="card-title">📊 Exposição de ${exposure.symbol}</div>
                <div class="card-content">
                    <div class="card-item">
                        <span class="card-label">Exposição de Compra</span>
                        <span class="card-value positive">R$ ${exposure.buyExposure.toFixed(2)}</span>
                    </div>
                    <div class="card-item">
                        <span class="card-label">Exposição de Venda</span>
                        <span class="card-value negative">R$ ${exposure.sellExposure.toFixed(2)}</span>
                    </div>
                    <div class="card-item">
                        <span class="card-label">Exposição Líquida</span>
                        <span class="card-value ${exposure.netExposure >= 0 ? 'positive' : 'negative'}">
                            R$ ${exposure.netExposure.toFixed(2)}
                        </span>
                    </div>
                </div>
            </div>
        `;

    } catch (erro) {
        resultado.innerHTML = `<div class="message error">✗ Erro: ${erro.message}</div>`;
    }
}

// Função para obter todas as exposições
async function obterTodasAsExposicoes() {
    const resultado = document.getElementById('todasExposicoes');
    resultado.innerHTML = '<div class="message info">Carregando...</div>';

    try {
        const response = await fetch(`${API_BASE}/orders/exposure`);

        if (!response.ok) {
            throw new Error('Erro ao carregar exposições');
        }

        const exposicoes = await response.json();

        if (!exposicoes || exposicoes.length === 0) {
            resultado.innerHTML = '<div class="message info">Nenhuma ordem criada ainda</div>';
            return;
        }

        let html = '';
        exposicoes.forEach(exposure => {
            html += `
                <div class="card">
                    <div class="card-title">📊 ${exposure.symbol}</div>
                    <div class="card-content">
                        <div class="card-item">
                            <span class="card-label">Exposição de Compra</span>
                            <span class="card-value positive">R$ ${exposure.buyExposure.toFixed(2)}</span>
                        </div>
                        <div class="card-item">
                            <span class="card-label">Exposição de Venda</span>
                            <span class="card-value negative">R$ ${exposure.sellExposure.toFixed(2)}</span>
                        </div>
                        <div class="card-item">
                            <span class="card-label">Exposição Líquida</span>
                            <span class="card-value ${exposure.netExposure >= 0 ? 'positive' : 'negative'}">
                                R$ ${exposure.netExposure.toFixed(2)}
                            </span>
                        </div>
                    </div>
                </div>
            `;
        });

        resultado.innerHTML = html;

    } catch (erro) {
        resultado.innerHTML = `<div class="message error">✗ Erro: ${erro.message}</div>`;
    }
}

// Função para adicionar item ao histórico
function adicionarAoHistorico(ordem, lado) {
    const ladoTexto = lado === 0 ? 'COMPRA' : 'VENDA';
    const ladoClass = lado === 0 ? 'buy' : 'sell';
    const timestamp = new Date().toLocaleString('pt-BR');

    const item = `
        <div class="historico-item ${ladoClass}">
            <strong>${ordem.symbol}</strong> - ${ladoTexto}
            <br/>
            Qtd: <strong>${ordem.quantity}</strong> | Preço: <strong>R$ ${ordem.price.toFixed(2)}</strong>
            <br/>
            <span class="historico-timestamp">📅 ${timestamp}</span>
        </div>
    `;

    const historico = document.getElementById('historico');
    historico.insertAdjacentHTML('afterbegin', item);

    // Manter apenas os últimos 50 itens
    if (historico.children.length > 50) {
        historico.removeChild(historico.lastChild);
    }
}

// Função para formatar valores monetários
function formatarMoeda(valor) {
    return new Intl.NumberFormat('pt-BR', {
        style: 'currency',
        currency: 'BRL'
    }).format(valor);
}

// Inicializar
document.addEventListener('DOMContentLoaded', () => {
    console.log('✓ App carregado com sucesso');
    console.log(`API Base: ${API_BASE}`);
});
