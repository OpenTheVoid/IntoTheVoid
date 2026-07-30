// Decompiled with JetBrains decompiler
// Type: SharpJson.Lexer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Globalization;
using System.Text;

#nullable disable
namespace SharpJson;

internal class Lexer
{
  private char[] json;
  private int index;
  private bool success = true;
  private char[] stringBuffer = new char[4096 /*0x1000*/];

  public bool hasError => !this.success;

  public int lineNumber { get; private set; }

  public bool parseNumbersAsFloat { get; set; }

  public Lexer(string text)
  {
    this.Reset();
    this.json = text.ToCharArray();
    this.parseNumbersAsFloat = false;
  }

  public void Reset()
  {
    this.index = 0;
    this.lineNumber = 1;
    this.success = true;
  }

  public string ParseString()
  {
    int num = 0;
    StringBuilder stringBuilder = (StringBuilder) null;
    this.SkipWhiteSpaces();
    char ch1 = this.json[this.index++];
    bool flag1 = false;
    bool flag2 = false;
    while (!flag2 && !flag1 && this.index != this.json.Length)
    {
      char ch2 = this.json[this.index++];
      switch (ch2)
      {
        case '"':
          flag2 = true;
          goto label_22;
        case '\\':
          if (this.index != this.json.Length)
          {
            switch (this.json[this.index++])
            {
              case '"':
                this.stringBuffer[num++] = '"';
                break;
              case '/':
                this.stringBuffer[num++] = '/';
                break;
              case '\\':
                this.stringBuffer[num++] = '\\';
                break;
              case 'b':
                this.stringBuffer[num++] = '\b';
                break;
              case 'f':
                this.stringBuffer[num++] = '\f';
                break;
              case 'n':
                this.stringBuffer[num++] = '\n';
                break;
              case 'r':
                this.stringBuffer[num++] = '\r';
                break;
              case 't':
                this.stringBuffer[num++] = '\t';
                break;
              case 'u':
                if (this.json.Length - this.index >= 4)
                {
                  string str = new string(this.json, this.index, 4);
                  this.stringBuffer[num++] = (char) Convert.ToInt32(str, 16 /*0x10*/);
                  this.index += 4;
                  break;
                }
                flag1 = true;
                break;
            }
          }
          else
            goto label_22;
          break;
        default:
          this.stringBuffer[num++] = ch2;
          break;
      }
      if (num >= this.stringBuffer.Length)
      {
        if (stringBuilder == null)
          stringBuilder = new StringBuilder();
        stringBuilder.Append(this.stringBuffer, 0, num);
        num = 0;
      }
    }
label_22:
    if (!flag2)
    {
      this.success = false;
      return (string) null;
    }
    return stringBuilder != null ? stringBuilder.ToString() : new string(this.stringBuffer, 0, num);
  }

  private string GetNumberString()
  {
    this.SkipWhiteSpaces();
    int lastIndexOfNumber = this.GetLastIndexOfNumber(this.index);
    string numberString = new string(this.json, this.index, lastIndexOfNumber - this.index + 1);
    this.index = lastIndexOfNumber + 1;
    return numberString;
  }

  public float ParseFloatNumber()
  {
    float result;
    return !float.TryParse(this.GetNumberString(), NumberStyles.Float, (IFormatProvider) CultureInfo.InvariantCulture, out result) ? 0.0f : result;
  }

  public double ParseDoubleNumber()
  {
    double result;
    return !double.TryParse(this.GetNumberString(), NumberStyles.Any, (IFormatProvider) CultureInfo.InvariantCulture, out result) ? 0.0 : result;
  }

  private int GetLastIndexOfNumber(int index)
  {
    int index1;
    for (index1 = index; index1 < this.json.Length; ++index1)
    {
      char ch = this.json[index1];
      if ((ch < '0' || ch > '9') && ch != '+' && ch != '-' && ch != '.' && ch != 'e' && ch != 'E')
        break;
    }
    return index1 - 1;
  }

  private void SkipWhiteSpaces()
  {
    for (; this.index < this.json.Length; ++this.index)
    {
      if (this.json[this.index] == '\n')
        ++this.lineNumber;
      if (!char.IsWhiteSpace(this.json[this.index]))
        break;
    }
  }

  public Lexer.Token LookAhead()
  {
    this.SkipWhiteSpaces();
    int index = this.index;
    return Lexer.NextToken(this.json, ref index);
  }

  public Lexer.Token NextToken()
  {
    this.SkipWhiteSpaces();
    return Lexer.NextToken(this.json, ref this.index);
  }

  private static Lexer.Token NextToken(char[] json, ref int index)
  {
    if (index == json.Length)
      return Lexer.Token.None;
    switch (json[index++])
    {
      case '"':
        return Lexer.Token.String;
      case ',':
        return Lexer.Token.Comma;
      case '-':
      case '0':
      case '1':
      case '2':
      case '3':
      case '4':
      case '5':
      case '6':
      case '7':
      case '8':
      case '9':
        return Lexer.Token.Number;
      case ':':
        return Lexer.Token.Colon;
      case '[':
        return Lexer.Token.SquaredOpen;
      case ']':
        return Lexer.Token.SquaredClose;
      case '{':
        return Lexer.Token.CurlyOpen;
      case '}':
        return Lexer.Token.CurlyClose;
      default:
        --index;
        int num = json.Length - index;
        if (num >= 5 && json[index] == 'f' && json[index + 1] == 'a' && json[index + 2] == 'l' && json[index + 3] == 's' && json[index + 4] == 'e')
        {
          index += 5;
          return Lexer.Token.False;
        }
        if (num >= 4 && json[index] == 't' && json[index + 1] == 'r' && json[index + 2] == 'u' && json[index + 3] == 'e')
        {
          index += 4;
          return Lexer.Token.True;
        }
        if (num < 4 || json[index] != 'n' || json[index + 1] != 'u' || json[index + 2] != 'l' || json[index + 3] != 'l')
          return Lexer.Token.None;
        index += 4;
        return Lexer.Token.Null;
    }
  }

  public enum Token
  {
    None,
    Null,
    True,
    False,
    Colon,
    Comma,
    String,
    Number,
    CurlyOpen,
    CurlyClose,
    SquaredOpen,
    SquaredClose,
  }
}
