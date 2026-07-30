// Decompiled with JetBrains decompiler
// Type: SharpJson.JsonDecoder
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace SharpJson;

public class JsonDecoder
{
  private Lexer lexer;

  public string errorMessage { get; private set; }

  public bool parseNumbersAsFloat { get; set; }

  public JsonDecoder()
  {
    this.errorMessage = (string) null;
    this.parseNumbersAsFloat = false;
  }

  public object Decode(string text)
  {
    this.errorMessage = (string) null;
    this.lexer = new Lexer(text);
    this.lexer.parseNumbersAsFloat = this.parseNumbersAsFloat;
    return this.ParseValue();
  }

  public static object DecodeText(string text) => new JsonDecoder().Decode(text);

  private IDictionary<string, object> ParseObject()
  {
    Dictionary<string, object> dictionary = new Dictionary<string, object>();
    int num1 = (int) this.lexer.NextToken();
    while (true)
    {
      switch (this.lexer.LookAhead())
      {
        case Lexer.Token.None:
          goto label_2;
        case Lexer.Token.Comma:
          int num2 = (int) this.lexer.NextToken();
          continue;
        case Lexer.Token.CurlyClose:
          goto label_4;
        default:
          string key = this.EvalLexer<string>(this.lexer.ParseString());
          if (this.errorMessage == null)
          {
            if (this.lexer.NextToken() == Lexer.Token.Colon)
            {
              object obj = this.ParseValue();
              if (this.errorMessage == null)
              {
                dictionary[key] = obj;
                continue;
              }
              goto label_10;
            }
            goto label_8;
          }
          goto label_6;
      }
    }
label_2:
    this.TriggerError("Invalid token");
    return (IDictionary<string, object>) null;
label_4:
    int num3 = (int) this.lexer.NextToken();
    return (IDictionary<string, object>) dictionary;
label_6:
    return (IDictionary<string, object>) null;
label_8:
    this.TriggerError("Invalid token; expected ':'");
    return (IDictionary<string, object>) null;
label_10:
    return (IDictionary<string, object>) null;
  }

  private IList<object> ParseArray()
  {
    List<object> array = new List<object>();
    int num1 = (int) this.lexer.NextToken();
    while (true)
    {
      switch (this.lexer.LookAhead())
      {
        case Lexer.Token.None:
          goto label_2;
        case Lexer.Token.Comma:
          int num2 = (int) this.lexer.NextToken();
          continue;
        case Lexer.Token.SquaredClose:
          goto label_4;
        default:
          object obj = this.ParseValue();
          if (this.errorMessage == null)
          {
            array.Add(obj);
            continue;
          }
          goto label_6;
      }
    }
label_2:
    this.TriggerError("Invalid token");
    return (IList<object>) null;
label_4:
    int num3 = (int) this.lexer.NextToken();
    return (IList<object>) array;
label_6:
    return (IList<object>) null;
  }

  private object ParseValue()
  {
    switch (this.lexer.LookAhead())
    {
      case Lexer.Token.Null:
        int num1 = (int) this.lexer.NextToken();
        return (object) null;
      case Lexer.Token.True:
        int num2 = (int) this.lexer.NextToken();
        return (object) true;
      case Lexer.Token.False:
        int num3 = (int) this.lexer.NextToken();
        return (object) false;
      case Lexer.Token.String:
        return (object) this.EvalLexer<string>(this.lexer.ParseString());
      case Lexer.Token.Number:
        return this.parseNumbersAsFloat ? (object) this.EvalLexer<float>(this.lexer.ParseFloatNumber()) : (object) this.EvalLexer<double>(this.lexer.ParseDoubleNumber());
      case Lexer.Token.CurlyOpen:
        return (object) this.ParseObject();
      case Lexer.Token.SquaredOpen:
        return (object) this.ParseArray();
      default:
        this.TriggerError("Unable to parse value");
        return (object) null;
    }
  }

  private void TriggerError(string message)
  {
    this.errorMessage = $"Error: '{message}' at line {this.lexer.lineNumber}";
  }

  private T EvalLexer<T>(T value)
  {
    if (this.lexer.hasError)
      this.TriggerError("Lexical error ocurred");
    return value;
  }
}
