using System.Threading;

namespace DESAFIOsUPREMO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o nome do seu herói: ");
            string nomeHeroi = Console.ReadLine();

            Console.WriteLine("Escolha a classe do seu herói:");
            Console.WriteLine("1 - Guerreiro");
            Console.WriteLine("2 - Mago");
            Console.WriteLine("3 - Arqueiro");
            Console.Write("Opção: ");
            TipoClasse classeHeroi = Console.ReadLine() switch
            {
                "1" => TipoClasse.Guerreiro,
                "2" => TipoClasse.Mago,
                "3" => TipoClasse.Arqueiro,
                _ => TipoClasse.Guerreiro
            };

            Heroi heroi = new Heroi(nomeHeroi, classeHeroi);
            Monstros monstro = new Monstros("Orc", 80, 10);

            Console.WriteLine($"\nA batalha começa! {heroi.Nome} vs {monstro.Nome}\n");

            while (heroi.PontosDeVida > 0 && monstro.PontosDeVida > 0)
            {
                Console.WriteLine($"\n{heroi.Nome} - Vida: {heroi.PontosDeVida}");
                Console.WriteLine($"{monstro.Nome} - Vida: {monstro.PontosDeVida}");

                Console.WriteLine("\nEscolha uma ação:");
                Console.WriteLine("1 - Atacar");
                Console.WriteLine("2 - Usar Poção");
                Console.Write("Opção: ");
                string acao = Console.ReadLine();

                switch (acao)
                {
                    case "1":
                        heroi.Atacar(monstro);
                        break;
                    case "2":
                        heroi.UsarPocao();
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        continue;
                }

                if (monstro.PontosDeVida > 0)
                {
                    monstro.Atacar(heroi);
                }
            }

            if (heroi.PontosDeVida > 0)
                Console.WriteLine($"\nParabéns! {heroi.Nome} venceu a batalha!");
            else
                Console.WriteLine($"\n{heroi.Nome} foi derrotado. Fim de jogo.");

            Console.WriteLine("\nFIM");
            Console.ReadKey();
        }
    }
}
