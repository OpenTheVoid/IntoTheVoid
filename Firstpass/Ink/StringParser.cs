// Decompiled with JetBrains decompiler
// Type: Ink.StringParser
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

#nullable disable
namespace Ink;

public class StringParser
{
  public static StringParser.ParseSuccessStruct ParseSuccess = new StringParser.ParseSuccessStruct();
  public static CharacterSet numbersCharacterSet = new CharacterSet("0123456789");
  private char[] _chars;

  public StringParser(string str)
  {
    str = this.PreProcessInputString(str);
    this.state = new StringParserState();
    this._chars = str == null ? new char[0] : str.ToCharArray();
    this.inputString = str;
  }

  protected StringParser.ErrorHandler errorHandler { get; set; }

  public char currentCharacter
  {
    get => this.index >= 0 && this.remainingLength > 0 ? this._chars[this.index] : char.MinValue;
  }

  public StringParserState state { get; private set; }

  public bool hadError { get; protected set; }

  protected virtual string PreProcessInputString(string str) => str;

  protected int BeginRule() => this.state.Push();

  protected object FailRule(int expectedRuleId)
  {
    this.state.Pop(expectedRuleId);
    return (object) null;
  }

  protected void CancelRule(int expectedRuleId) => this.state.Pop(expectedRuleId);

  protected object SucceedRule(int expectedRuleId, object result = null)
  {
    StringParserState.Element endState = this.state.Peek(expectedRuleId);
    StringParserState.Element startState = this.state.PeekPenultimate();
    this.RuleDidSucceed(result, startState, endState);
    this.state.Squash();
    if (result == null)
      result = (object) StringParser.ParseSuccess;
    return result;
  }

  protected virtual void RuleDidSucceed(
    object result,
    StringParserState.Element startState,
    StringParserState.Element endState)
  {
  }

  protected object Expect(
    StringParser.ParseRule rule,
    string message = null,
    StringParser.ParseRule recoveryRule = null)
  {
    object obj = this.ParseObject(rule);
    if (obj == null)
    {
      if (message == null)
        message = rule.Method.Name;
      string str1 = this.LineRemainder();
      string str2 = str1 == null || str1.Length == 0 ? "end of line" : $"'{str1}'";
      this.Error($"Expected {message} but saw {str2}");
      if (recoveryRule != null)
        obj = recoveryRule();
    }
    return obj;
  }

  protected void Error(string message, bool isWarning = false)
  {
    this.ErrorOnLine(message, this.lineIndex + 1, isWarning);
  }

  protected void ErrorWithParsedObject(string message, Ink.Parsed.Object result, bool isWarning = false)
  {
    this.ErrorOnLine(message, result.debugMetadata.startLineNumber, isWarning);
  }

  protected void ErrorOnLine(string message, int lineNumber, bool isWarning)
  {
    if (!this.state.errorReportedAlreadyInScope)
    {
      string str = isWarning ? "Warning" : "Error";
      if (this.errorHandler == null)
        throw new Exception($"{str} on line {lineNumber.ToString()}: {message}");
      this.errorHandler(message, this.index, lineNumber - 1, isWarning);
      this.state.NoteErrorReported();
    }
    if (isWarning)
      return;
    this.hadError = true;
  }

  protected void Warning(string message) => this.Error(message, true);

  public bool endOfInput => this.index >= this._chars.Length;

  public string remainingString => new string(this._chars, this.index, this.remainingLength);

  public string LineRemainder()
  {
    return (string) this.Peek((StringParser.ParseRule) (() => (object) this.ParseUntilCharactersFromString("\n\r")));
  }

  public int remainingLength => this._chars.Length - this.index;

  public string inputString { get; private set; }

  public int lineIndex
  {
    set => this.state.lineIndex = value;
    get => this.state.lineIndex;
  }

  public int characterInLineIndex
  {
    set => this.state.characterInLineIndex = value;
    get => this.state.characterInLineIndex;
  }

  public int index
  {
    private set => this.state.characterIndex = value;
    get => this.state.characterIndex;
  }

  public void SetFlag(uint flag, bool trueOrFalse)
  {
    if (trueOrFalse)
      this.state.customFlags |= flag;
    else
      this.state.customFlags &= ~flag;
  }

  public bool GetFlag(uint flag) => (this.state.customFlags & flag) > 0U;

  public object ParseObject(StringParser.ParseRule rule)
  {
    int expectedRuleId = this.BeginRule();
    int stackHeight1 = this.state.stackHeight;
    object result = rule();
    int stackHeight2 = this.state.stackHeight;
    if (stackHeight1 != stackHeight2)
      throw new Exception("Mismatched Begin/Fail/Succeed rules");
    if (result == null)
      return this.FailRule(expectedRuleId);
    this.SucceedRule(expectedRuleId, result);
    return result;
  }

  public T Parse<T>(StringParser.SpecificParseRule<T> rule) where T : class
  {
    int expectedRuleId = this.BeginRule();
    T result = rule();
    if ((object) result == null)
    {
      this.FailRule(expectedRuleId);
      return default (T);
    }
    this.SucceedRule(expectedRuleId, (object) result);
    return result;
  }

  public object OneOf(params StringParser.ParseRule[] array)
  {
    foreach (StringParser.ParseRule rule in array)
    {
      object obj = this.ParseObject(rule);
      if (obj != null)
        return obj;
    }
    return (object) null;
  }

  public List<object> OneOrMore(StringParser.ParseRule rule)
  {
    List<object> objectList = new List<object>();
    object obj;
    do
    {
      obj = this.ParseObject(rule);
      if (obj != null)
        objectList.Add(obj);
    }
    while (obj != null);
    return objectList.Count > 0 ? objectList : (List<object>) null;
  }

  public StringParser.ParseRule Optional(StringParser.ParseRule rule)
  {
    return (StringParser.ParseRule) (() => this.ParseObject(rule) ?? (object) StringParser.ParseSuccess);
  }

  public StringParser.ParseRule Exclude(StringParser.ParseRule rule)
  {
    return (StringParser.ParseRule) (() => this.ParseObject(rule) == null ? (object) null : (object) StringParser.ParseSuccess);
  }

  public StringParser.ParseRule OptionalExclude(StringParser.ParseRule rule)
  {
    return (StringParser.ParseRule) (() =>
    {
      this.ParseObject(rule);
      return (object) StringParser.ParseSuccess;
    });
  }

  protected StringParser.ParseRule String(string str)
  {
    return (StringParser.ParseRule) (() => (object) this.ParseString(str));
  }

  private void TryAddResultToList<T>(object result, List<T> list, bool flatten = true)
  {
    if (result == StringParser.ParseSuccess)
      return;
    if (flatten && result is ICollection collection)
    {
      foreach (object obj in (IEnumerable) collection)
        list.Add((T) obj);
    }
    else
      list.Add((T) result);
  }

  public List<T> Interleave<T>(
    StringParser.ParseRule ruleA,
    StringParser.ParseRule ruleB,
    StringParser.ParseRule untilTerminator = null,
    bool flatten = true)
  {
    int expectedRuleId = this.BeginRule();
    List<T> objList = new List<T>();
    object result1 = this.ParseObject(ruleA);
    if (result1 == null)
      return (List<T>) this.FailRule(expectedRuleId);
    this.TryAddResultToList<T>(result1, objList, flatten);
    while (untilTerminator == null || this.Peek(untilTerminator) == null)
    {
      object result2 = this.ParseObject(ruleB);
      if (result2 != null)
      {
        this.TryAddResultToList<T>(result2, objList, flatten);
        object result3 = (object) null;
        if (result2 != null)
        {
          result3 = this.ParseObject(ruleA);
          if (result3 != null)
            this.TryAddResultToList<T>(result3, objList, flatten);
          else
            break;
        }
        if (result2 == null && result3 == null || result2 == StringParser.ParseSuccess && result3 == StringParser.ParseSuccess || this.remainingLength <= 0)
          break;
      }
      else
        break;
    }
    return objList.Count == 0 ? (List<T>) this.FailRule(expectedRuleId) : (List<T>) this.SucceedRule(expectedRuleId, (object) objList);
  }

  public string ParseString(string str)
  {
    if (str.Length > this.remainingLength)
      return (string) null;
    int expectedRuleId = this.BeginRule();
    int index = this.index;
    int num = this.characterInLineIndex;
    int lineIndex = this.lineIndex;
    bool flag = true;
    foreach (char ch in str)
    {
      if ((int) this._chars[index] != (int) ch)
      {
        flag = false;
        break;
      }
      if (ch == '\n')
      {
        ++lineIndex;
        num = -1;
      }
      ++index;
      ++num;
    }
    this.index = index;
    this.characterInLineIndex = num;
    this.lineIndex = lineIndex;
    return flag ? (string) this.SucceedRule(expectedRuleId, (object) str) : (string) this.FailRule(expectedRuleId);
  }

  public char ParseSingleCharacter()
  {
    if (this.remainingLength <= 0)
      return char.MinValue;
    int singleCharacter = (int) this._chars[this.index];
    if (singleCharacter == 10)
    {
      ++this.lineIndex;
      this.characterInLineIndex = -1;
    }
    ++this.index;
    ++this.characterInLineIndex;
    return (char) singleCharacter;
  }

  public string ParseUntilCharactersFromString(string str, int maxCount = -1)
  {
    return this.ParseCharactersFromString(str, false, maxCount);
  }

  public string ParseUntilCharactersFromCharSet(CharacterSet charSet, int maxCount = -1)
  {
    return this.ParseCharactersFromCharSet(charSet, false, maxCount);
  }

  public string ParseCharactersFromString(string str, int maxCount = -1)
  {
    return this.ParseCharactersFromString(str, true, maxCount);
  }

  public string ParseCharactersFromString(string str, bool shouldIncludeStrChars, int maxCount = -1)
  {
    return this.ParseCharactersFromCharSet(new CharacterSet(str), shouldIncludeStrChars);
  }

  public string ParseCharactersFromCharSet(
    CharacterSet charSet,
    bool shouldIncludeChars = true,
    int maxCount = -1)
  {
    if (maxCount == -1)
      maxCount = int.MaxValue;
    int index1 = this.index;
    int index2 = this.index;
    int num = this.characterInLineIndex;
    int lineIndex = this.lineIndex;
    for (int index3 = 0; index2 < this._chars.Length && charSet.Contains(this._chars[index2]) == shouldIncludeChars && index3 < maxCount; ++index3)
    {
      if (this._chars[index2] == '\n')
      {
        ++lineIndex;
        num = -1;
      }
      ++index2;
      ++num;
    }
    this.index = index2;
    this.characterInLineIndex = num;
    this.lineIndex = lineIndex;
    return this.index > index1 ? new string(this._chars, index1, this.index - index1) : (string) null;
  }

  public object Peek(StringParser.ParseRule rule)
  {
    int expectedRuleId = this.BeginRule();
    object obj = rule();
    this.CancelRule(expectedRuleId);
    return obj;
  }

  public string ParseUntil(
    StringParser.ParseRule stopRule,
    CharacterSet pauseCharacters = null,
    CharacterSet endCharacters = null)
  {
    int expectedRuleId = this.BeginRule();
    CharacterSet charSet = new CharacterSet();
    if (pauseCharacters != null)
      charSet.UnionWith((IEnumerable<char>) pauseCharacters);
    if (endCharacters != null)
      charSet.UnionWith((IEnumerable<char>) endCharacters);
    StringBuilder stringBuilder = new StringBuilder();
    while (true)
    {
      string charactersFromCharSet = this.ParseUntilCharactersFromCharSet(charSet);
      if (charactersFromCharSet != null)
        stringBuilder.Append(charactersFromCharSet);
      if (this.Peek(stopRule) == null && !this.endOfInput)
      {
        char currentCharacter = this.currentCharacter;
        if (pauseCharacters != null && pauseCharacters.Contains(currentCharacter))
        {
          stringBuilder.Append(currentCharacter);
          if (currentCharacter == '\n')
          {
            ++this.lineIndex;
            this.characterInLineIndex = -1;
          }
          ++this.index;
          ++this.characterInLineIndex;
        }
        else
          break;
      }
      else
        break;
    }
    return stringBuilder.Length > 0 ? (string) this.SucceedRule(expectedRuleId, (object) stringBuilder.ToString()) : (string) this.FailRule(expectedRuleId);
  }

  public int? ParseInt()
  {
    int index = this.index;
    int characterInLineIndex = this.characterInLineIndex;
    bool flag = this.ParseString("-") != null;
    this.ParseCharactersFromString(" \t");
    string charactersFromCharSet = this.ParseCharactersFromCharSet(StringParser.numbersCharacterSet);
    if (charactersFromCharSet == null)
    {
      this.index = index;
      this.characterInLineIndex = characterInLineIndex;
      return new int?();
    }
    int result;
    if (int.TryParse(charactersFromCharSet, out result))
      return new int?(flag ? -result : result);
    this.Error($"Failed to read integer value: {charactersFromCharSet}. Perhaps it's out of the range of acceptable numbers ink supports? ({int.MinValue.ToString()} to {int.MaxValue.ToString()})");
    return new int?();
  }

  public float? ParseFloat()
  {
    int index = this.index;
    int characterInLineIndex = this.characterInLineIndex;
    int? nullable = this.ParseInt();
    if (nullable.HasValue && this.ParseString(".") != null)
    {
      string charactersFromCharSet = this.ParseCharactersFromCharSet(StringParser.numbersCharacterSet);
      return new float?(float.Parse($"{nullable.ToString()}.{charactersFromCharSet}", (IFormatProvider) CultureInfo.InvariantCulture));
    }
    this.index = index;
    this.characterInLineIndex = characterInLineIndex;
    return new float?();
  }

  protected string ParseNewline()
  {
    int expectedRuleId = this.BeginRule();
    this.ParseString("\r");
    return this.ParseString("\n") == null ? (string) this.FailRule(expectedRuleId) : (string) this.SucceedRule(expectedRuleId, (object) "\n");
  }

  public delegate object ParseRule();

  public delegate T SpecificParseRule<T>() where T : class;

  public delegate void ErrorHandler(string message, int index, int lineIndex, bool isWarning);

  public class ParseSuccessStruct
  {
  }
}
