using System;
using System.Collections.Generic;

class GameStartedEventArgs : EventArgs
{
    public int Min { get; private set; }
    public int Max { get; private set; }

    public GameStartedEventArgs(int min, int max)
    {
        Min = min;
        Max = max;
    }
}
class GuessMadeEventArgs : EventArgs
{
    public int Attempt { get; private set; }
    public int Guess { get; private set; }
    public int Comparison { get; private set; }
    public int Low { get; private set; }
    public int High { get; private set; }

    public GuessMadeEventArgs(int attempt, int guess, int comparison, int low, int high)
    {
        Attempt = attempt;
        Guess = guess;
        Comparison = comparison;
        Low = low;
        High = high;
    }
}

class NumberGuessedEventArgs : EventArgs
{
    public int Number { get; private set; }
    public int Attempts { get; private set; }

    public NumberGuessedEventArgs(int number, int attempts)
    {
        Number = number;
        Attempts = attempts;
    }
}

class GameOverEventArgs : EventArgs
{
    public int Number { get; private set; }
    public int Attempts { get; private set; }

    public GameOverEventArgs(int number, int attempts)
    {
        Number = number;
        Attempts = attempts;
    }
}

class GuessGame
{
    public const int Min = 1;
    public const int Max = 100;

    public event EventHandler<GameStartedEventArgs> GameStarted;
    public event EventHandler<GuessMadeEventArgs> GuessMade;
    public event EventHandler<NumberGuessedEventArgs> NumberGuessed;
    public event EventHandler<GameOverEventArgs> GameOver;

    public void Play(int secret)
    {
        int low = Min;
        int high = Max;
        int attempts = 0;

        if (GameStarted != null)
            GameStarted(this, new GameStartedEventArgs(Min, Max));

        while (low <= high)
        {
         
            int guess = (low + high) / 2;
            attempts++;

            int comparison = secret.CompareTo(guess);

            if (GuessMade != null)
                GuessMade(this, new GuessMadeEventArgs(attempts, guess, comparison, low, high));

            if (comparison == 0)
            {
                if (NumberGuessed != null)
                    NumberGuessed(this, new NumberGuessedEventArgs(guess, attempts));
                break;
            }

            if (comparison > 0)
                low = guess + 1;
            else
                high = guess - 1;
        }

        if (GameOver != null)
            GameOver(this, new GameOverEventArgs(secret, attempts));
    }
}


class StatisticsPrinter
{
    private int gamesPlayed;
    private int totalAttempts;
    private int bestResult = int.MaxValue;

    public void Attach(GuessGame game)
    {
        game.NumberGuessed += OnNumberGuessed;
        game.GameOver += OnGameOver;
    }

    public void Detach(GuessGame game)
    {
        game.NumberGuessed -= OnNumberGuessed;
        game.GameOver -= OnGameOver;
    }

    private void OnNumberGuessed(object sender, NumberGuessedEventArgs e)
    {
        gamesPlayed++;
        totalAttempts += e.Attempts;
        if (e.Attempts < bestResult)
            bestResult = e.Attempts;

        Console.WriteLine("Число " + e.Number + " угадано за попыток: " + e.Attempts);
    }

    private void OnGameOver(object sender, GameOverEventArgs e)
    {
        Console.WriteLine("Статистика");
        Console.WriteLine("  Сыграно игр: " + gamesPlayed);
        Console.WriteLine("  Лучший результат: " + bestResult);
        Console.WriteLine("  Среднее число попыток: " + ((double)totalAttempts / gamesPlayed).ToString("0.##"));
    }
}

class GameLogger
{
    private readonly List<string> lines = new List<string>();

    public void Attach(GuessGame game)
    {
        game.GameStarted += OnGameStarted;
        game.GuessMade += OnGuessMade;
        game.NumberGuessed += OnNumberGuessed;
        game.GameOver += OnGameOver;
    }

    public void Detach(GuessGame game)
    {
        game.GameStarted -= OnGameStarted;
        game.GuessMade -= OnGuessMade;
        game.NumberGuessed -= OnNumberGuessed;
        game.GameOver -= OnGameOver;
    }

    private void OnGameStarted(object sender, GameStartedEventArgs e)
    {
        lines.Clear();
        lines.Add("Игра началась диапазон от " + e.Min + " до " + e.Max);
    }

    private void OnGuessMade(object sender, GuessMadeEventArgs e)
    {
        string answer = e.Comparison == 0 ? "угадал" : (e.Comparison > 0 ? "загаданное больше" : "загаданное меньше");
        lines.Add("Попытка " + e.Attempt + " предположение " + e.Guess + " ответ " + answer);
    }

    private void OnNumberGuessed(object sender, NumberGuessedEventArgs e)
    {
        lines.Add("Число " + e.Number + " угадано за попыток " + e.Attempts);
    }

    private void OnGameOver(object sender, GameOverEventArgs e)
    {
        lines.Add("Игра окончена");
        Console.WriteLine("Журнал игры");
        foreach (string line in lines)
            Console.WriteLine("  " + line);
    }
}

class HintGiver
{
    public void Attach(GuessGame game)
    {
        game.GuessMade += OnGuessMade;
    }

    public void Detach(GuessGame game)
    {
        game.GuessMade -= OnGuessMade;
    }

    private void OnGuessMade(object sender, GuessMadeEventArgs e)
    {
        if (e.Comparison == 0)
        {
            Console.WriteLine("Подсказка компьютер попал в число");
            return;
        }

        int remaining = e.Comparison > 0 ? e.High - e.Guess : e.Guess - e.Low;
        string direction = e.Comparison > 0 ? "больше" : "меньше";
        Console.WriteLine("Подсказка загаданное число " + direction + " чем " + e.Guess + " осталось вариантов " + remaining);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Игра Угадай число");
        Console.WriteLine("Вы загадываете число а компьютер его угадывает");
        Console.WriteLine();

        GuessGame game = new GuessGame();
        StatisticsPrinter statistics = new StatisticsPrinter();
        GameLogger logger = new GameLogger();
        HintGiver hints = new HintGiver();

        game.GameStarted += (sender, e) =>
            Console.WriteLine("Игра началась Компьютер угадывает число от " + e.Min + " до " + e.Max);
        statistics.Attach(game);
        logger.Attach(game);

        while (true)
        {
            Console.Write("Введите загаданное число от " + GuessGame.Min + " до " + GuessGame.Max +
                " или пустую строку для выхода: ");
            string line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                break;

            int secret;
            if (!int.TryParse(line.Trim(), out secret) || secret < GuessGame.Min || secret > GuessGame.Max)
            {
                Console.WriteLine("Нужно число из допустимого диапазона");
                continue;
            }

            Console.Write("Показывать подсказки (д или н): ");
            string answer = Console.ReadLine();
            bool showHints = answer != null && answer.Trim().ToLower() == "д";

            if (showHints)
                hints.Attach(game);

            Console.WriteLine();
            game.Play(secret);
            Console.WriteLine();

            if (showHints)
                hints.Detach(game);
        }
    }
}