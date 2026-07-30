// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.SimpleJson
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

#nullable disable
namespace Ink.Runtime;

public static class SimpleJson
{
  public static Dictionary<string, object> TextToDictionary(string text)
  {
    return new SimpleJson.Reader(text).ToDictionary();
  }

  public static List<object> TextToArray(string text) => new SimpleJson.Reader(text).ToArray();

  private class Reader
  {
    private string _text;
    private int _offset;
    private object _rootObject;

    public Reader(string text)
    {
      this._text = text;
      this._offset = 0;
      this.SkipWhitespace();
      this._rootObject = this.ReadObject();
    }

    public Dictionary<string, object> ToDictionary()
    {
      return (Dictionary<string, object>) this._rootObject;
    }

    public List<object> ToArray() => (List<object>) this._rootObject;

    private bool IsNumberChar(char c)
    {
      return c >= '0' && c <= '9' || c == '.' || c == '-' || c == '+' || c == 'E' || c == 'e';
    }

    private bool IsFirstNumberChar(char c) => c >= '0' && c <= '9' || c == '-' || c == '+';

    private object ReadObject()
    {
      char c = this._text[this._offset];
      switch (c)
      {
        case '"':
          return (object) this.ReadString();
        case '[':
          return (object) this.ReadArray();
        case '{':
          return (object) this.ReadDictionary();
        default:
          if (this.IsFirstNumberChar(c))
            return this.ReadNumber();
          if (this.TryRead("true"))
            return (object) true;
          if (this.TryRead("false"))
            return (object) false;
          if (this.TryRead("null"))
            return (object) null;
          throw new Exception("Unhandled object type in JSON: " + this._text.Substring(this._offset, 30));
      }
    }

    private Dictionary<string, object> ReadDictionary()
    {
      Dictionary<string, object> dictionary = new Dictionary<string, object>();
      this.Expect("{");
      this.SkipWhitespace();
      if (this.TryRead("}"))
        return dictionary;
      do
      {
        this.SkipWhitespace();
        string key = this.ReadString();
        this.Expect(key != null, "dictionary key");
        this.SkipWhitespace();
        this.Expect(":");
        this.SkipWhitespace();
        object obj = this.ReadObject();
        this.Expect(obj != null, "dictionary value");
        dictionary[key] = obj;
        this.SkipWhitespace();
      }
      while (this.TryRead(","));
      this.Expect("}");
      return dictionary;
    }

    private List<object> ReadArray()
    {
      List<object> objectList = new List<object>();
      this.Expect("[");
      this.SkipWhitespace();
      if (this.TryRead("]"))
        return objectList;
      do
      {
        this.SkipWhitespace();
        object obj = this.ReadObject();
        objectList.Add(obj);
        this.SkipWhitespace();
      }
      while (this.TryRead(","));
      this.Expect("]");
      return objectList;
    }

    private string ReadString()
    {
      this.Expect("\"");
      StringBuilder stringBuilder = new StringBuilder();
      for (; this._offset < this._text.Length; ++this._offset)
      {
        char ch1 = this._text[this._offset];
        switch (ch1)
        {
          case '"':
            goto label_17;
          case '\\':
            ++this._offset;
            if (this._offset >= this._text.Length)
              throw new Exception("Unexpected EOF while reading string");
            char ch2 = this._text[this._offset];
            switch (ch2)
            {
              case '"':
              case '/':
              case '\\':
                stringBuilder.Append(ch2);
                continue;
              case 'b':
              case 'f':
              case 'r':
                continue;
              case 'n':
                stringBuilder.Append('\n');
                continue;
              case 't':
                stringBuilder.Append('\t');
                continue;
              case 'u':
                if (this._offset + 4 >= this._text.Length)
                  throw new Exception("Unexpected EOF while reading string");
                int result;
                if (!int.TryParse(this._text.Substring(this._offset + 1, 4), NumberStyles.AllowHexSpecifier, (IFormatProvider) CultureInfo.InvariantCulture, out result))
                  throw new Exception("Invalid Unicode escape character at offset " + (this._offset - 1).ToString());
                stringBuilder.Append((char) result);
                this._offset += 4;
                continue;
              default:
                throw new Exception("Invalid Unicode escape character at offset " + (this._offset - 1).ToString());
            }
          default:
            stringBuilder.Append(ch1);
            break;
        }
      }
label_17:
      this.Expect("\"");
      return stringBuilder.ToString();
    }

    private object ReadNumber()
    {
      int offset = this._offset;
      bool flag = false;
      for (; this._offset < this._text.Length; ++this._offset)
      {
        char c = this._text[this._offset];
        switch (c)
        {
          case '.':
          case 'E':
          case 'e':
            flag = true;
            break;
        }
        if (!this.IsNumberChar(c))
          break;
      }
      string s = this._text.Substring(offset, this._offset - offset);
      if (flag)
      {
        float result;
        if (float.TryParse(s, NumberStyles.Float, (IFormatProvider) CultureInfo.InvariantCulture, out result))
          return (object) result;
      }
      else
      {
        int result;
        if (int.TryParse(s, out result))
          return (object) result;
      }
      throw new Exception("Failed to parse number value: " + s);
    }

    private bool TryRead(string textToRead)
    {
      if (this._offset + textToRead.Length > this._text.Length)
        return false;
      for (int index = 0; index < textToRead.Length; ++index)
      {
        if ((int) textToRead[index] != (int) this._text[this._offset + index])
          return false;
      }
      this._offset += textToRead.Length;
      return true;
    }

    private void Expect(string expectedStr)
    {
      if (this.TryRead(expectedStr))
        return;
      this.Expect(false, expectedStr);
    }

    private void Expect(bool condition, string message = null)
    {
      if (!condition)
      {
        message = message != null ? "Expected " + message : "Unexpected token";
        message = $"{message} at offset {this._offset.ToString()}";
        throw new Exception(message);
      }
    }

    private void SkipWhitespace()
    {
      for (; this._offset < this._text.Length; ++this._offset)
      {
        switch (this._text[this._offset])
        {
          case '\t':
          case '\n':
          case '\r':
          case ' ':
            continue;
          default:
            return;
        }
      }
    }
  }

  public class Writer
  {
    private Stack<SimpleJson.Writer.StateElement> _stateStack = new Stack<SimpleJson.Writer.StateElement>();
    private TextWriter _writer;

    public Writer() => this._writer = (TextWriter) new StringWriter();

    public Writer(Stream stream)
    {
      this._writer = (TextWriter) new StreamWriter(stream, Encoding.UTF8);
    }

    public void WriteObject(Action<SimpleJson.Writer> inner)
    {
      this.WriteObjectStart();
      inner(this);
      this.WriteObjectEnd();
    }

    public void WriteObjectStart()
    {
      this.StartNewObject(true);
      this._stateStack.Push(new SimpleJson.Writer.StateElement()
      {
        type = SimpleJson.Writer.State.Object
      });
      this._writer.Write("{");
    }

    public void WriteObjectEnd()
    {
      this._writer.Write("}");
      this._stateStack.Pop();
    }

    public void WriteProperty(string name, Action<SimpleJson.Writer> inner)
    {
      this.WriteProperty<string>(name, inner);
    }

    public void WriteProperty(int id, Action<SimpleJson.Writer> inner)
    {
      this.WriteProperty<int>(id, inner);
    }

    public void WriteProperty(string name, string content)
    {
      this.WritePropertyStart(name);
      this.Write(content);
      this.WritePropertyEnd();
    }

    public void WriteProperty(string name, int content)
    {
      this.WritePropertyStart(name);
      this.Write(content);
      this.WritePropertyEnd();
    }

    public void WriteProperty(string name, bool content)
    {
      this.WritePropertyStart(name);
      this.Write(content);
      this.WritePropertyEnd();
    }

    public void WritePropertyStart(string name) => this.WritePropertyStart<string>(name);

    public void WritePropertyStart(int id) => this.WritePropertyStart<int>(id);

    public void WritePropertyEnd() => this._stateStack.Pop();

    public void WritePropertyNameStart()
    {
      if (this.childCount > 0)
        this._writer.Write(",");
      this._writer.Write("\"");
      this.IncrementChildCount();
      this._stateStack.Push(new SimpleJson.Writer.StateElement()
      {
        type = SimpleJson.Writer.State.Property
      });
      this._stateStack.Push(new SimpleJson.Writer.StateElement()
      {
        type = SimpleJson.Writer.State.PropertyName
      });
    }

    public void WritePropertyNameEnd()
    {
      this._writer.Write("\":");
      this._stateStack.Pop();
    }

    public void WritePropertyNameInner(string str) => this._writer.Write(str);

    private void WritePropertyStart<T>(T name)
    {
      if (this.childCount > 0)
        this._writer.Write(",");
      this._writer.Write("\"");
      this._writer.Write((object) name);
      this._writer.Write("\":");
      this.IncrementChildCount();
      this._stateStack.Push(new SimpleJson.Writer.StateElement()
      {
        type = SimpleJson.Writer.State.Property
      });
    }

    private void WriteProperty<T>(T name, Action<SimpleJson.Writer> inner)
    {
      this.WritePropertyStart<T>(name);
      inner(this);
      this.WritePropertyEnd();
    }

    public void WriteArrayStart()
    {
      this.StartNewObject(true);
      this._stateStack.Push(new SimpleJson.Writer.StateElement()
      {
        type = SimpleJson.Writer.State.Array
      });
      this._writer.Write("[");
    }

    public void WriteArrayEnd()
    {
      this._writer.Write("]");
      this._stateStack.Pop();
    }

    public void Write(int i)
    {
      this.StartNewObject(false);
      this._writer.Write(i);
    }

    public void Write(float f)
    {
      this.StartNewObject(false);
      string str = f.ToString((IFormatProvider) CultureInfo.InvariantCulture);
      switch (str)
      {
        case "Infinity":
          this._writer.Write("3.4E+38");
          break;
        case "-Infinity":
          this._writer.Write("-3.4E+38");
          break;
        case "NaN":
          this._writer.Write("0.0");
          break;
        default:
          this._writer.Write(str);
          if (str.Contains(".") || str.Contains("E"))
            break;
          this._writer.Write(".0");
          break;
      }
    }

    public void Write(string str, bool escape = true)
    {
      this.StartNewObject(false);
      this._writer.Write("\"");
      if (escape)
        this.WriteEscapedString(str);
      else
        this._writer.Write(str);
      this._writer.Write("\"");
    }

    public void Write(bool b)
    {
      this.StartNewObject(false);
      this._writer.Write(b ? "true" : "false");
    }

    public void WriteNull()
    {
      this.StartNewObject(false);
      this._writer.Write("null");
    }

    public void WriteStringStart()
    {
      this.StartNewObject(false);
      this._stateStack.Push(new SimpleJson.Writer.StateElement()
      {
        type = SimpleJson.Writer.State.String
      });
      this._writer.Write("\"");
    }

    public void WriteStringEnd()
    {
      this._writer.Write("\"");
      this._stateStack.Pop();
    }

    public void WriteStringInner(string str, bool escape = true)
    {
      if (escape)
        this.WriteEscapedString(str);
      else
        this._writer.Write(str);
    }

    private void WriteEscapedString(string str)
    {
      foreach (char ch in str)
      {
        if (ch < ' ')
        {
          switch (ch)
          {
            case '\t':
              this._writer.Write("\\t");
              continue;
            case '\n':
              this._writer.Write("\\n");
              continue;
            default:
              continue;
          }
        }
        else if (ch == '"' || ch == '\\')
        {
          this._writer.Write("\\");
          this._writer.Write(ch);
        }
        else
          this._writer.Write(ch);
      }
    }

    private void StartNewObject(bool container)
    {
      int num = container ? 1 : 0;
      if (this.state == SimpleJson.Writer.State.Array && this.childCount > 0)
        this._writer.Write(",");
      int state = (int) this.state;
      if (this.state != SimpleJson.Writer.State.Array && this.state != SimpleJson.Writer.State.Property)
        return;
      this.IncrementChildCount();
    }

    private SimpleJson.Writer.State state
    {
      get
      {
        return this._stateStack.Count > 0 ? this._stateStack.Peek().type : SimpleJson.Writer.State.None;
      }
    }

    private int childCount => this._stateStack.Count > 0 ? this._stateStack.Peek().childCount : 0;

    private void IncrementChildCount()
    {
      SimpleJson.Writer.StateElement stateElement = this._stateStack.Pop();
      ++stateElement.childCount;
      this._stateStack.Push(stateElement);
    }

    [Conditional("DEBUG")]
    private void Assert(bool condition)
    {
      if (!condition)
        throw new Exception("Assert failed while writing JSON");
    }

    public override string ToString() => this._writer.ToString();

    private enum State
    {
      None,
      Object,
      Array,
      Property,
      PropertyName,
      String,
    }

    private struct StateElement
    {
      public SimpleJson.Writer.State type;
      public int childCount;
    }
  }
}
