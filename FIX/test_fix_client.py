#!/usr/bin/env python3
"""
Cliente FIX Python para testar o servidor FIX
Usage: python3 fix_client.py
"""

import socket
import time

class FIXClient:
    def __init__(self, host='localhost', port=8888):
        self.host = host
        self.port = port
        self.socket = None
        
    def connect(self):
        """Conecta ao servidor FIX"""
        self.socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.socket.connect((self.host, self.port))
        print(f"✓ Conectado ao servidor FIX em {self.host}:{self.port}")
        
        # Receber Logon
        response = self.socket.recv(1024).decode('ascii')
        print(f"📥 Recebido: {response.strip()}")
        
    def send_order(self, symbol, side, quantity, price):
        """Envia uma ordem NewOrderSingle"""
        clord_id = f"ORD{int(time.time() * 1000) % 1000000}"
        
        # Formatar mensagem FIX
        # Simples (sem checksum correto para teste rápido)
        message = f"8=FIX.4.4|35=D|52={time.strftime('%Y%m%d%H%M%S')}|11={clord_id}|55={symbol}|54={side}|38={quantity}|44={price:g}^000"
        
        print(f"📤 Enviando ordem FIX: {symbol} {side} {quantity}@{price}")
        print(f"   Mensagem: {message}")
        
        self.socket.sendall((message + '\n').encode('ascii'))
        
        # Receber resposta
        time.sleep(0.5)
        try:
            response = self.socket.recv(1024).decode('ascii')
            print(f"📥 Resposta: {response.strip()}\n")
        except:
            print("(Sem resposta)\n")
            
    def close(self):
        """Desconecta do servidor"""
        if self.socket:
            self.socket.close()
        print("Desconectado do servidor FIX")

if __name__ == '__main__':
    client = FIXClient()
    
    try:
        client.connect()
        
        # Enviar algumas ordens de teste
        print("=== Enviando Ordem de Compra PETR4 ===")
        client.send_order('PETR4', '1', 100, 25.50)
        
        print("=== Enviando Ordem de Venda VALE3 ===")
        client.send_order('VALE3', '2', 50, 55.75)
        
        print("=== Enviando Ordem de Compra VIA4 ===")
        client.send_order('VIA4', '1', 200, 10.00)
        
        print("✓ Teste concluído")
        
    except Exception as e:
        print(f"❌ Erro: {e}")
    finally:
        client.close()
