// Decompiled with JetBrains decompiler
// Type: Framework.SimpleJsonTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;

#nullable disable
namespace Framework;

[GeneratedCode("simple-json", "1.0.0")]
public static class SimpleJsonTool
{
  private const int TOKEN_NONE = 0;
  private const int TOKEN_CURLY_OPEN = 1;
  private const int TOKEN_CURLY_CLOSE = 2;
  private const int TOKEN_SQUARED_OPEN = 3;
  private const int TOKEN_SQUARED_CLOSE = 4;
  private const int TOKEN_COLON = 5;
  private const int TOKEN_COMMA = 6;
  private const int TOKEN_STRING = 7;
  private const int TOKEN_NUMBER = 8;
  private const int TOKEN_TRUE = 9;
  private const int TOKEN_FALSE = 10;
  private const int TOKEN_NULL = 11;
  private const int BUILDER_CAPACITY = 2000;
  private static IJsonSerializerStrategy _currentJsonSerializerStrategy;
  private static PocoJsonSerializerStrategy _pocoJsonSerializerStrategy;
  private static Queue<StringBuilder> stringBuilders = new Queue<StringBuilder>();

  public static IJsonSerializerStrategy CurrentJsonSerializerStrategy
  {
    get
    {
      IJsonSerializerStrategy serializerStrategy;
      if ((serializerStrategy = SimpleJsonTool._currentJsonSerializerStrategy) == null)
        serializerStrategy = SimpleJsonTool._currentJsonSerializerStrategy = (IJsonSerializerStrategy) SimpleJsonTool.PocoJsonSerializerStrategy;
      return serializerStrategy;
    }
    set => SimpleJsonTool._currentJsonSerializerStrategy = value;
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  public static PocoJsonSerializerStrategy PocoJsonSerializerStrategy
  {
    get
    {
      PocoJsonSerializerStrategy serializerStrategy;
      if ((serializerStrategy = SimpleJsonTool._pocoJsonSerializerStrategy) == null)
        serializerStrategy = SimpleJsonTool._pocoJsonSerializerStrategy = new PocoJsonSerializerStrategy();
      return serializerStrategy;
    }
  }

  public static object DeserializeObject(string json)
  {
    object obj;
    if (SimpleJsonTool.TryDeserializeObject(json, out obj))
      return obj;
    throw new SerializationException("Invalid JSON string");
  }

  public static bool TryDeserializeObject(string json, out object obj)
  {
    bool success = true;
    if (json != null)
    {
      char[] charArray = json.ToCharArray();
      int index = 0;
      obj = SimpleJsonTool.ParseValue(charArray, ref index, ref success);
    }
    else
      obj = (object) null;
    return success;
  }

  public static object DeserializeObject(
    string json,
    Type type,
    IJsonSerializerStrategy jsonSerializerStrategy)
  {
    object obj = SimpleJsonTool.DeserializeObject(json);
    return !(type != (Type) null) || obj != null && ReflectionsUtils.IsAssignableFrom(obj.GetType(), type) ? obj : (jsonSerializerStrategy ?? SimpleJsonTool.CurrentJsonSerializerStrategy).DeserializeObject(obj, type);
  }

  public static object DeserializeObject(object obj, Type type)
  {
    return SimpleJsonTool.CurrentJsonSerializerStrategy.DeserializeObject(obj, type);
  }

  public static object DeserializeObject(string json, Type type)
  {
    return SimpleJsonTool.DeserializeObject(json, type, (IJsonSerializerStrategy) null);
  }

  public static T DeserializeObject<T>(string json, IJsonSerializerStrategy jsonSerializerStrategy)
  {
    return (T) SimpleJsonTool.DeserializeObject(json, typeof (T), jsonSerializerStrategy);
  }

  public static T DeserializeObject<T>(string json)
  {
    return (T) SimpleJsonTool.DeserializeObject(json, typeof (T), (IJsonSerializerStrategy) null);
  }

  public static string SerializeObject(object json, IJsonSerializerStrategy jsonSerializerStrategy)
  {
    StringBuilder stringBuilder = SimpleJsonTool.GetStringBuilder();
    string str = !SimpleJsonTool.SerializeValue(jsonSerializerStrategy, json, stringBuilder) ? (string) null : stringBuilder.ToString();
    SimpleJsonTool.RecycleStringBuilder(stringBuilder);
    return str;
  }

  public static string SerializeObject(object json)
  {
    return SimpleJsonTool.SerializeObject(json, SimpleJsonTool.CurrentJsonSerializerStrategy);
  }

  public static string EscapeToJavascriptString(string jsonString)
  {
    string javascriptString;
    if (string.IsNullOrEmpty(jsonString))
    {
      javascriptString = jsonString;
    }
    else
    {
      StringBuilder stringBuilder = SimpleJsonTool.GetStringBuilder();
      int index = 0;
      while (index < jsonString.Length)
      {
        char ch = jsonString[index++];
        if (ch == '\\')
        {
          if (jsonString.Length - index >= 2)
          {
            switch (jsonString[index])
            {
              case '"':
                stringBuilder.Append("\"");
                ++index;
                continue;
              case '\\':
                stringBuilder.Append('\\');
                ++index;
                continue;
              case 'b':
                stringBuilder.Append('\b');
                ++index;
                continue;
              case 'n':
                stringBuilder.Append('\n');
                ++index;
                continue;
              case 'r':
                stringBuilder.Append('\r');
                ++index;
                continue;
              case 't':
                stringBuilder.Append('\t');
                ++index;
                continue;
              default:
                continue;
            }
          }
        }
        else
          stringBuilder.Append(ch);
      }
      javascriptString = stringBuilder.ToString();
      SimpleJsonTool.RecycleStringBuilder(stringBuilder);
    }
    return javascriptString;
  }

  private static IDictionary<object, object> ParseObject(
    char[] json,
    ref int index,
    ref bool success)
  {
    IDictionary<object, object> dictionary = (IDictionary<object, object>) new Dictionary<object, object>();
    SimpleJsonTool.NextToken(json, ref index);
    bool flag = false;
    while (!flag)
    {
      switch (SimpleJsonTool.LookAhead(json, index))
      {
        case 0:
          success = false;
          return (IDictionary<object, object>) null;
        case 2:
          SimpleJsonTool.NextToken(json, ref index);
          return dictionary;
        case 6:
          SimpleJsonTool.NextToken(json, ref index);
          continue;
        default:
          object key = SimpleJsonTool.ParseValue(json, ref index, ref success);
          if (!success)
          {
            success = false;
            return (IDictionary<object, object>) null;
          }
          if (SimpleJsonTool.NextToken(json, ref index) != 5)
          {
            success = false;
            return (IDictionary<object, object>) null;
          }
          object obj = SimpleJsonTool.ParseValue(json, ref index, ref success);
          if (!success)
          {
            success = false;
            return (IDictionary<object, object>) null;
          }
          dictionary[key] = obj;
          continue;
      }
    }
    return dictionary;
  }

  private static JsonArray ParseArray(char[] json, ref int index, ref bool success)
  {
    JsonArray array = new JsonArray();
    SimpleJsonTool.NextToken(json, ref index);
    bool flag = false;
    while (!flag)
    {
      switch (SimpleJsonTool.LookAhead(json, index))
      {
        case 0:
          success = false;
          return (JsonArray) null;
        case 4:
          SimpleJsonTool.NextToken(json, ref index);
          goto label_9;
        case 6:
          SimpleJsonTool.NextToken(json, ref index);
          continue;
        default:
          object obj = SimpleJsonTool.ParseValue(json, ref index, ref success);
          if (!success)
            return (JsonArray) null;
          array.Add(obj);
          continue;
      }
    }
label_9:
    return array;
  }

  private static object ParseValue(char[] json, ref int index, ref bool success)
  {
    switch (SimpleJsonTool.LookAhead(json, index))
    {
      case 1:
        return (object) SimpleJsonTool.ParseObject(json, ref index, ref success);
      case 3:
        return (object) SimpleJsonTool.ParseArray(json, ref index, ref success);
      case 7:
        return (object) SimpleJsonTool.ParseString(json, ref index, ref success);
      case 8:
        return SimpleJsonTool.ParseNumber(json, ref index, ref success);
      case 9:
        SimpleJsonTool.NextToken(json, ref index);
        return (object) true;
      case 10:
        SimpleJsonTool.NextToken(json, ref index);
        return (object) false;
      case 11:
        SimpleJsonTool.NextToken(json, ref index);
        return (object) null;
      default:
        success = false;
        return (object) null;
    }
  }

  private static string ParseString(char[] json, ref int index, ref bool success)
  {
    StringBuilder stringBuilder = SimpleJsonTool.GetStringBuilder();
    SimpleJsonTool.EatWhitespace(json, ref index);
    char ch1 = json[index++];
    bool flag = false;
    while (!flag && index != json.Length)
    {
      char ch2 = json[index++];
      switch (ch2)
      {
        case '"':
          flag = true;
          goto label_24;
        case '\\':
          if (index != json.Length)
          {
            switch (json[index++])
            {
              case '"':
                stringBuilder.Append('"');
                continue;
              case '/':
                stringBuilder.Append('/');
                continue;
              case '\\':
                stringBuilder.Append('\\');
                continue;
              case 'b':
                stringBuilder.Append('\b');
                continue;
              case 'f':
                stringBuilder.Append('\f');
                continue;
              case 'n':
                stringBuilder.Append('\n');
                continue;
              case 'r':
                stringBuilder.Append('\r');
                continue;
              case 't':
                stringBuilder.Append('\t');
                continue;
              case 'u':
                if (json.Length - index >= 4)
                {
                  uint result1;
                  string str;
                  if (!(success = uint.TryParse(new string(json, index, 4), NumberStyles.HexNumber, (IFormatProvider) CultureInfo.InvariantCulture, out result1)))
                  {
                    str = "";
                  }
                  else
                  {
                    if (55296U > result1 || result1 > 56319U)
                    {
                      stringBuilder.Append(SimpleJsonTool.ConvertFromUtf32((int) result1));
                      index += 4;
                      continue;
                    }
                    index += 4;
                    uint result2;
                    if (json.Length - index >= 6 && new string(json, index, 2) == "\\u" && uint.TryParse(new string(json, index + 2, 4), NumberStyles.HexNumber, (IFormatProvider) CultureInfo.InvariantCulture, out result2) && 56320U <= result2 && result2 <= 57343U /*0xDFFF*/)
                    {
                      stringBuilder.Append((char) result1);
                      stringBuilder.Append((char) result2);
                      index += 6;
                      continue;
                    }
                    success = false;
                    str = "";
                  }
                  return str;
                }
                goto label_24;
              default:
                continue;
            }
          }
          else
            goto label_24;
        default:
          stringBuilder.Append(ch2);
          continue;
      }
    }
label_24:
    if (!flag)
    {
      success = false;
      return (string) null;
    }
    string str1 = stringBuilder.ToString();
    SimpleJsonTool.RecycleStringBuilder(stringBuilder);
    return str1;
  }

  private static string ConvertFromUtf32(int utf32)
  {
    if (utf32 < 0 || utf32 > 1114111)
      throw new ArgumentOutOfRangeException(nameof (utf32), "The argument must be from 0 to 0x10FFFF.");
    if (55296 <= utf32 && utf32 <= 57343 /*0xDFFF*/)
      throw new ArgumentOutOfRangeException(nameof (utf32), "The argument must not be in surrogate pair range.");
    string str;
    if (utf32 < 65536 /*0x010000*/)
    {
      str = new string((char) utf32, 1);
    }
    else
    {
      utf32 -= 65536 /*0x010000*/;
      str = new string(new char[2]
      {
        (char) ((utf32 >> 10) + 55296),
        (char) (utf32 % 1024 /*0x0400*/ + 56320)
      });
    }
    return str;
  }

  private static object ParseNumber(char[] json, ref int index, ref bool success)
  {
    SimpleJsonTool.EatWhitespace(json, ref index);
    int lastIndexOfNumber = SimpleJsonTool.GetLastIndexOfNumber(json, index);
    int length = lastIndexOfNumber - index + 1;
    string str = new string(json, index, length);
    object number;
    if (str.IndexOf(".", StringComparison.OrdinalIgnoreCase) != -1 || str.IndexOf("e", StringComparison.OrdinalIgnoreCase) != -1)
    {
      double result;
      success = double.TryParse(new string(json, index, length), NumberStyles.Any, (IFormatProvider) CultureInfo.InvariantCulture, out result);
      number = (object) result;
    }
    else
    {
      long result;
      success = long.TryParse(new string(json, index, length), NumberStyles.Any, (IFormatProvider) CultureInfo.InvariantCulture, out result);
      number = (object) result;
    }
    index = lastIndexOfNumber + 1;
    return number;
  }

  private static int GetLastIndexOfNumber(char[] json, int index)
  {
    int index1 = index;
    while (index1 < json.Length && "0123456789+-.eE".IndexOf(json[index1]) != -1)
      ++index1;
    return index1 - 1;
  }

  private static void EatWhitespace(char[] json, ref int index)
  {
    while (index < json.Length && " \t\n\r\b\f".IndexOf(json[index]) != -1)
      ++index;
  }

  private static int LookAhead(char[] json, int index)
  {
    int index1 = index;
    return SimpleJsonTool.NextToken(json, ref index1);
  }

  private static int NextToken(char[] json, ref int index)
  {
    SimpleJsonTool.EatWhitespace(json, ref index);
    if (index == json.Length)
      return 0;
    char ch = json[index];
    ++index;
    switch (ch)
    {
      case ',':
        return 6;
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
        return 8;
      case ':':
        return 5;
      default:
        switch (ch)
        {
          case '[':
            return 3;
          case ']':
            return 4;
          default:
            switch (ch)
            {
              case '{':
                return 1;
              case '}':
                return 2;
              default:
                if (ch == '"')
                  return 7;
                --index;
                int num = json.Length - index;
                if (num >= 5 && json[index] == 'f' && json[index + 1] == 'a' && json[index + 2] == 'l' && json[index + 3] == 's' && json[index + 4] == 'e')
                {
                  index += 5;
                  return 10;
                }
                if (num >= 4 && json[index] == 't' && json[index + 1] == 'r' && json[index + 2] == 'u' && json[index + 3] == 'e')
                {
                  index += 4;
                  return 9;
                }
                if (num < 4 || json[index] != 'n' || json[index + 1] != 'u' || json[index + 2] != 'l' || json[index + 3] != 'l')
                  return 0;
                index += 4;
                return 11;
            }
        }
    }
  }

  private static bool SerializeValue(
    IJsonSerializerStrategy jsonSerializerStrategy,
    object value,
    StringBuilder builder)
  {
    bool flag1 = true;
    switch (value)
    {
      case string aString:
        flag1 = SimpleJsonTool.SerializeString(aString, builder);
        break;
      case IDictionary<object, object> dictionary:
        flag1 = SimpleJsonTool.SerializeObject(jsonSerializerStrategy, (IEnumerable) dictionary.Keys, (IEnumerable) dictionary.Values, builder);
        break;
      case IEnumerable anArray:
        flag1 = SimpleJsonTool.SerializeArray(jsonSerializerStrategy, anArray, builder);
        break;
      default:
        if (SimpleJsonTool.IsNumeric(value))
        {
          flag1 = SimpleJsonTool.SerializeNumber(value, builder);
          break;
        }
        if (value is bool flag2)
        {
          builder.Append(!flag2 ? "false" : "true");
          break;
        }
        if (value == null)
        {
          builder.Append("null");
          break;
        }
        object output;
        flag1 = jsonSerializerStrategy.TrySerializeNonPrimitiveObject(value, out output);
        if (flag1)
        {
          SimpleJsonTool.SerializeValue(jsonSerializerStrategy, output, builder);
          break;
        }
        break;
    }
    return flag1;
  }

  private static bool SerializeObject(
    IJsonSerializerStrategy jsonSerializerStrategy,
    IEnumerable keys,
    IEnumerable values,
    StringBuilder builder)
  {
    builder.Append("{");
    IEnumerator enumerator1 = keys.GetEnumerator();
    IEnumerator enumerator2 = values.GetEnumerator();
    bool flag = true;
    while (enumerator1.MoveNext() && enumerator2.MoveNext())
    {
      object current1 = enumerator1.Current;
      object current2 = enumerator2.Current;
      if (!flag)
        builder.Append(",");
      if (!SimpleJsonTool.SerializeValue(jsonSerializerStrategy, current1, builder) && !SimpleJsonTool.SerializeValue(jsonSerializerStrategy, current2, builder))
        return false;
      builder.Append(":");
      if (!SimpleJsonTool.SerializeValue(jsonSerializerStrategy, current2, builder))
        return false;
      flag = false;
    }
    builder.Append("}");
    return true;
  }

  private static bool SerializeArray(
    IJsonSerializerStrategy jsonSerializerStrategy,
    IEnumerable anArray,
    StringBuilder builder)
  {
    builder.Append("[");
    bool flag = true;
    foreach (object an in anArray)
    {
      if (!flag)
        builder.Append(",");
      if (!SimpleJsonTool.SerializeValue(jsonSerializerStrategy, an, builder))
        return false;
      flag = false;
    }
    builder.Append("]");
    return true;
  }

  private static bool SerializeString(string aString, StringBuilder builder)
  {
    builder.Append("\"");
    foreach (char ch in aString.ToCharArray())
    {
      switch (ch)
      {
        case '\b':
          builder.Append("\\b");
          break;
        case '\t':
          builder.Append("\\t");
          break;
        case '\n':
          builder.Append("\\n");
          break;
        case '\f':
          builder.Append("\\f");
          break;
        case '\r':
          builder.Append("\\r");
          break;
        case '"':
          builder.Append("\\\"");
          break;
        case '\\':
          builder.Append("\\\\");
          break;
        default:
          builder.Append(ch);
          break;
      }
    }
    builder.Append("\"");
    return true;
  }

  private static bool SerializeNumber(object number, StringBuilder builder)
  {
    switch (number)
    {
      case long num1:
        builder.Append(num1.ToString((IFormatProvider) CultureInfo.InvariantCulture));
        break;
      case ulong num2:
        builder.Append(num2.ToString((IFormatProvider) CultureInfo.InvariantCulture));
        break;
      case int num3:
        builder.Append(num3.ToString((IFormatProvider) CultureInfo.InvariantCulture));
        break;
      case uint num4:
        builder.Append(num4.ToString((IFormatProvider) CultureInfo.InvariantCulture));
        break;
      case Decimal num5:
        builder.Append(num5.ToString((IFormatProvider) CultureInfo.InvariantCulture));
        break;
      case float num6:
        builder.Append(num6.ToString((IFormatProvider) CultureInfo.InvariantCulture));
        break;
      default:
        builder.Append(Convert.ToDouble(number, (IFormatProvider) CultureInfo.InvariantCulture).ToString("r", (IFormatProvider) CultureInfo.InvariantCulture));
        break;
    }
    return true;
  }

  private static bool IsNumeric(object value)
  {
    switch (value)
    {
      case sbyte _:
      case byte _:
      case short _:
      case ushort _:
      case int _:
      case uint _:
      case long _:
      case ulong _:
      case float _:
      case double _:
        return true;
      default:
        return value is Decimal;
    }
  }

  private static StringBuilder GetStringBuilder()
  {
    StringBuilder stringBuilder;
    if (SimpleJsonTool.stringBuilders.Count <= 0)
    {
      stringBuilder = new StringBuilder(2000);
    }
    else
    {
      stringBuilder = SimpleJsonTool.stringBuilders.Dequeue();
      if (stringBuilder.Length > 0)
        stringBuilder.Remove(0, stringBuilder.Length);
    }
    return stringBuilder;
  }

  private static void RecycleStringBuilder(StringBuilder builder)
  {
    SimpleJsonTool.stringBuilders.Enqueue(builder);
  }
}
