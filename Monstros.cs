using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DESAFIOsUPREMO
{
    public class Monstros : Entidade
    {
        public int DanoBase { get; private set; }

        public Monstros(string nome, int vida, int danoBase) : base(nome, vida)
        {
            DanoBase = danoBase;
        }

        public override void Atacar(ICombate alvo)
        {
            Console.WriteLine($"{Nome} ataca {alvo.Nome} causando {DanoBase} de dano!");
            alvo.ReceberDano(DanoBase);
        }
    }
}
