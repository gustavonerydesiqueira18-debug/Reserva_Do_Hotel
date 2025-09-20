using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.Tarefa
{
    public class Reserva(int diasReservados)
    {
        public List<Pessoa> Hospedes { get; set; } = new List<Pessoa>();
        public required Suite Suite{ get; set; }
        public int DiasReservados { get; set; } = diasReservados;

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            if (Suite == null)
            {
                throw new Exception("Você deve cadastrar uma suíte antes de adicionar hóspedes.");
            }

            if (hospedes.Count > Suite.Capacidade)
            {
                throw new Exception("A capacidade da suíte é menor que o número de hóspedes.");
            }

            Hospedes = hospedes;
        }

        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            return Hospedes.Count;
        }

        public decimal CalcularValorDiaria()
        {
            decimal valor = DiasReservados * Suite.ValorDiaria;

            // Desconto de 10% para estadias iguais ou superiores a 10 dias
            if (DiasReservados >= 10)
            {
                valor *= 0.90M;
            }

            return valor;
        }
    }
}

