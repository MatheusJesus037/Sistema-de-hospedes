# 🏨 Sistema de Hospedagem - LAB DIO

Este projeto foi desenvolvido como desafio proposto no **Bootcamp da DIO**.  
O objetivo é implementar um sistema de hospedagem em um hotel, utilizando **POO em C#**.

---

## 🚀 Desafio

Você deve construir um sistema de hospedagem que será usado para realizar reservas em um hotel.  
O sistema deve conter:

- **Classe Pessoa** → Representa o hóspede (nome e idade).
- **Classe Suite** → Representa a suíte (tipo, capacidade e valor da diária).
- **Classe Reserva** → Faz a relação entre hóspedes e suíte, calcula quantidade de hóspedes e valor da diária.

### 🧮 Regras do sistema
- Não permitir que a quantidade de hóspedes seja maior que a capacidade da suíte.  
- Calcular corretamente o valor total da reserva.  
- Conceder **10% de desconto** se a reserva for maior que **10 dias**.  

---

## 📂 Estrutura do Projeto
ProjetoHospedagem/
├── Models/
│ ├── Pessoa.cs
│ ├── Suite.cs
│ └── Reserva.cs
├── Program.cs
└── README.md


---

## ▶️ Como executar o projeto

1. Clone o repositório:
   ```bash
   git clone https://github.com/seu-usuario/ProjetoHospedagem.git


Acesse a pasta do projeto:

cd ProjetoHospedagem


Execute o projeto com o .NET CLI:

dotnet run

📝 Exemplo de Saída
Hóspedes: 2
Valor da reserva: 1080


(Considerando 12 dias, R$100 por diária e desconto de 10% aplicado.)

🛠️ Tecnologias Utilizadas

C#

.NET 6 ou superior

👨‍💻 Autor

Projeto desenvolvido como parte de um desafio de POO proposto pela DIO.
