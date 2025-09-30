using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DESAFIOsUPREMO
{
    public class Heroi : Entidade
    {
        public TipoClasse Classe { get; set; }
        public int forca { get; private set; }

        public Heroi(string nome, TipoClasse classe) : base(nome, classe switch
        {
            TipoClasse.Guerreiro => 120,
            TipoClasse.Mago => 80,
            TipoClasse.Arqueiro => 100,
            _ => 100
        })
        {
            Classe = classe;
            forca = classe switch
            {
                TipoClasse.Guerreiro => 15,
                TipoClasse.Mago => 25,
                TipoClasse.Arqueiro => 20,
                _ => 10
            };
        }
            public override void Atacar(ICombate alvo)
        {
            Console.WriteLine($"{Nome} ({Classe}) ataca {alvo.Nome} causando {forca} de dano");
            alvo.ReceberDano(forca);
        }
        public void UsarPocao() => UsarPocao(20);
        public void UsarPocao(int pontosDeCura)
        {
            PontosDeVida += pontosDeCura;
            Console.WriteLine($"{Nome} usou uma poção e recuperou {pontosDeCura} pontos de vida! Vida atual: {PontosDeVida}");
        }
        

    }
    }



   

