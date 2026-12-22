using System;

public static class Program
{
  public static void Main(string[] args)
  {
    if (args.Length <= 0)
    {
      Console.WriteLine("Please provide a word file and pass it using './wordle-practice <WORD_FILE>");
      return;
    }
    
    Console.Title = "Wordle Practice";

    string wordFile = args[0];
    int wordLength = args.Length > 1 ? int.Parse(args[1]) : 5;

    WordCollection wordCollection = new(wordFile, wordLength);

    while (true)
    {
      Console.Clear();

      Console.WriteLine("Wordle Practice\n---------------");
      Console.Write("[p] Play\n[e] Exit\n> ");

      char inputChar = Console.ReadKey().KeyChar;

      if (inputChar == 'p')
      {
        Console.Clear();
        Game(wordCollection.GetRandomWord(), wordCollection);
      }
      if (inputChar == 'e')
      {
        break;
      }
    }
  }

  private static void Game(Word word, WordCollection wordCollection)
  {
    const int NumberOfAttempts = 6;
    string title = $"Wordle | {word.Length} Letters";
    Console.WriteLine($"{title}\n{new string('-', title.Length)}");

    bool wordIsFound = false;
    for (int attempt = 0; attempt < NumberOfAttempts; attempt++)
    {
      char[] guess = GetUserGuess(word.Length, wordCollection);
      word.UpdateResults(guess);
      wordIsFound = word.IsWordCorrect();

      Console.CursorLeft = 0;
      for (int index = 0; index < word.Length; index++)
      {
        LetterResult letterResult = word.GetLetterResult(index);
        if (letterResult == LetterResult.Misplaced)
        {
          Console.ForegroundColor = ConsoleColor.DarkYellow;
        }
        if (letterResult == LetterResult.Correct)
        {
          Console.ForegroundColor = ConsoleColor.DarkGreen;
        }
        Console.Write(guess[index]);
        Console.ResetColor();
      }
      Console.WriteLine();

      if (wordIsFound)
      {
        break;
      }
    }

    Console.ForegroundColor = wordIsFound ? ConsoleColor.Cyan : ConsoleColor.Red;
    Console.WriteLine(word);
    Console.ResetColor();

    Console.ReadKey(true);
  }

  private static char[] GetUserGuess(int wordLength, WordCollection wordCollection)
  {
    char[] guess = new char[wordLength];
    int letterIndex = 0;

    while (true)
    {
      ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
      if (consoleKeyInfo.Key == ConsoleKey.Backspace)
      {
        if (letterIndex <= 0)
        {
          continue;
        }

        letterIndex--;
        guess[letterIndex] = ' ';
        Console.CursorLeft--;
        Console.Write(' ');
        Console.CursorLeft--;

        continue;
      }

      if (char.IsLetter(consoleKeyInfo.KeyChar) && letterIndex < wordLength)
      {
        guess[letterIndex] = char.ToLowerInvariant(consoleKeyInfo.KeyChar);
        Console.Write(guess[letterIndex]);
        letterIndex++;
      }

      if (letterIndex == wordLength && wordCollection.Contains(guess))
      {
        return guess;
      }
    }
  }
}