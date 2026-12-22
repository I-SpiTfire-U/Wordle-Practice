using System;

public readonly struct Word
{
  private readonly string _Word;
  private readonly LetterResult[] _LetterResults;

  public int Length => _Word.Length;

  public Word(string word)
  {
    _Word = word;
    _LetterResults = new LetterResult[word.Length];
    Array.Fill(_LetterResults, LetterResult.Excluded);
  }

  public readonly void UpdateResults(char[] letters)
  {
    if (letters.Length != Length)
    {
      return;
    }

    bool[] usedAnswerPositions = new bool[Length];

    for (int i = 0; i < Length; i++)
    {
      _LetterResults[i] = LetterResult.Excluded;
      if (letters[i] == _Word[i])
      {
        usedAnswerPositions[i] = true;
        _LetterResults[i] = LetterResult.Correct;
      }
    }

    for (int i = 0; i < Length; i++)
    {
      if (_LetterResults[i] == LetterResult.Correct)
      {
        continue;
      }

      for (int j = 0; j < Length; j++)
      {
        if (letters[i] == _Word[j] && !usedAnswerPositions[j])
        {
          usedAnswerPositions[j] = true;
          _LetterResults[i] = LetterResult.Misplaced;
          break;
        }
      }
    }
  }

  public LetterResult GetLetterResult(int index) =>
    _LetterResults[index];

  public bool IsWordCorrect()
  {
    for (int i = 0; i < Length; i++)
    {
      if (_LetterResults[i] != LetterResult.Correct)
      {
        return false;
      }
    }
    return true;
  }

  public override string ToString() =>
    _Word;
}