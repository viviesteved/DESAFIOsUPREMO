using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DESAFIOsUPREMO
{
    public abstract class Entidade : ICombate
    {
        public string Nome { get; set; }
        public int PontosDeVida { get; set; }

        public Entidade(string nome, int pontosDeVida)
        {
            Nome = nome;
            PontosDeVida = pontosDeVida;
        }

        public void ReceberDano(int dano)
        {
            PontosDeVida -= dano;
            if (PontosDeVida < 0)
                PontosDeVida = 0;

            Console.WriteLine($"{Nome} recebeu {dano} de dano Vida atual: {PontosDeVida}");
        }

        public abstract void Atacar(ICombate alvo);
    }
}
