using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

public class WordCollection
{
  private readonly HashSet<string> _Words;
  private readonly string[] _WordsArray;

  public WordCollection()
  {
    using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("5-letter-words.txt");
    using StreamReader reader = new(stream);
    HashSet<string> words = new(StringComparer.Ordinal);

    while (reader.ReadLine() is { } line)
    {
      words.Add(line);
    }
    _Words = words;
    _WordsArray = [.. words];
  }

  public WordCollection(string filePath, int wordLength)
  {
    HashSet<string> words = new(StringComparer.Ordinal);
    foreach (string word in File.ReadLines(filePath))
    {
      if (word.Length != wordLength)
      {
        continue;
      }
      bool isWord = true;
      foreach (char c in word)
      {
        if (!char.IsLetter(c))
        {
          isWord = false;
        }
      }
      if (!isWord)
      {
        continue;
      }
      words.Add(word.ToLowerInvariant());
    }

    if (words.Count == 0)
    {
      throw new Exception($"No words of length '{wordLength}' found in word file.");
    }

    _Words = words;
    _WordsArray = [.. words];
  }

  public Word GetRandomWord() =>
    new(_WordsArray[Random.Shared.Next(_WordsArray.Length)]);

  public bool Contains(char[] letters) =>
    _Words.Contains(new(letters));
}
