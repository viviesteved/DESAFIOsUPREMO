using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DESAFIOsUPREMO
{
    public interface ICombate
    {
        string Nome { get; }
        int PontosDeVida { get; }
        void Atacar(ICombate alvo);
        void ReceberDano(int dano);
    }
}
