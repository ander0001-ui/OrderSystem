#!/bin/bash

# Script simples para testar conexão ao servidor FIX
echo "Testando conexão ao servidor FIX na porta 8888..."

# Envia uma mensagem Logon simples
{
    sleep 0.5
    echo "8=FIX.4.4|35=A|49=CLIENT|56=SERVER|52=20240115T120000|34=1^123"
    sleep 1
    echo "8=FIX.4.4|35=D|11=ORD001|55=PETR4|54=1|38=100|44=25.50^456"
    sleep 2
} | nc localhost 8888

echo ""
echo "✓ Teste concluído"
