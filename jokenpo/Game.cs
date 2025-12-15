namespace jokenpo
{
    public class Game
    {
        public void Start()
        {
            while (true)
            {
                Console.WriteLine("Escolha entre \n 1-PEDRA \n 2-PAPEL \n 3-TESOURA \n Se quiser sair digite: Sair");
                string userInput = Console.ReadLine().ToLower();

                if (userInput == "sair")
                {
                    Console.WriteLine("Obrigado por jogar! Até a próxima.");
                    break;
                }

                if (userInput != "pedra" && userInput != "papel" && userInput != "tesoura" && userInput != "1"
                    && userInput != "2" && userInput != "3")
                {
                    Console.WriteLine("Opção inválida! Tente novamente.");
                    continue;
                }
                Random random = new Random();
                int computerChoice = random.Next(0, 3);
                Choice computerMove = (Choice)computerChoice;
                Choice userMove = userInput switch
                {
                    "pedra" => Choice.Pedra,
                    "papel" => Choice.Papel,
                    "tesoura" => Choice.Tesoura,
                    "1" => Choice.Pedra,
                    "2" => Choice.Papel,
                    "3" => Choice.Tesoura,
                    _ => throw new InvalidOperationException()
                };
                if(userMove == computerMove)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Empate! Ambos escolheram {userMove}");
                    Console.ResetColor();
                }
                else if (WinsOver(userMove, computerMove))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Você venceu! {userMove} vence de {computerMove}");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Computador venceu! {computerMove} vence de {userMove}");
                    Console.ResetColor();
                }
            }
        }

        public enum Choice
        {
            Pedra,
            Papel,
            Tesoura
        }

        public static bool WinsOver(Choice self, Choice other)
        {
            return (self == Choice.Pedra && other == Choice.Tesoura) ||
                   (self == Choice.Papel && other == Choice.Pedra) ||
                   (self == Choice.Tesoura && other == Choice.Papel);
        }
    }
}