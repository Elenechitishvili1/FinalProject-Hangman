List<string> words = new List<string>()
{ "computer", "door", "password", "summer", "phone", "battery",
  "photograph", "coast", "electricity", "music", "light", "frog",
  "bicycle", "hockey", "ipad","follow", "crowd", "tent"
};
Random random = new Random();
string randomWord = words[random.Next(words.Count)];

int attemptsLeft = 10;
List<char> guessedLetter = new List<char>();
Console.WriteLine("Let's play Hangman");

while (attemptsLeft > 0)
{
    bool hasWon = true;
    foreach (char letter in randomWord)
    {
        if (guessedLetter.Contains(letter))
        {
            Console.Write(letter + " ");
        }
        else
        {
            Console.Write("_ ");
            hasWon = false;
        }
    }
    Console.WriteLine();
    Console.WriteLine();

    if (hasWon)
    {
        Console.WriteLine("Congrats,You won!");
        break;
    }
    Console.WriteLine($"attempts left: {attemptsLeft}");
    Console.WriteLine("Guess a letter: ");

    string input = Console.ReadLine();
    if (string.IsNullOrEmpty(input)) continue;

    char playerGuess = char.ToLower(input[0]);
    if (guessedLetter.Contains(playerGuess))
    {
        Console.WriteLine("You already tried that letter");
        continue;
    }
    guessedLetter.Add(playerGuess);

    if (randomWord.Contains(playerGuess.ToString()))
    {
        Console.WriteLine("Correct");
    }
    else
    {
        Console.WriteLine("Wrong");
        attemptsLeft--;
    }

    if (attemptsLeft == 0)
    {
        Console.WriteLine($"You lost, the word was: {randomWord}");
    }
}
