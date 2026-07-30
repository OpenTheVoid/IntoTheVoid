// Decompiled with JetBrains decompiler
// Type: BestHTTP.JSON.Json
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

#nullable disable
namespace BestHTTP.JSON;

public class Json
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

  public static object Decode(string json)
  {
    bool success = true;
    return Json.Decode(json, ref success);
  }

  public static object Decode(string json, ref bool success)
  {
    success = true;
    if (json == null)
      return (object) null;
    char[] charArray = json.ToCharArray();
    int num = 0;
    ref int local1 = ref num;
    ref bool local2 = ref success;
    return Json.ParseValue(charArray, ref local1, ref local2);
  }

  public static string Encode(object json)
  {
    StringBuilder builder = new StringBuilder(2000);
    return !Json.SerializeValue(json, builder) ? (string) null : builder.ToString();
  }

  protected static Dictionary<string, object> ParseObject(
    char[] json,
    ref int index,
    ref bool success)
  {
    Dictionary<string, object> dictionary = new Dictionary<string, object>();
    Json.NextToken(json, ref index);
    bool flag = false;
    while (!flag)
    {
      switch (Json.LookAhead(json, index))
      {
        case 0:
          success = false;
          return (Dictionary<string, object>) null;
        case 2:
          Json.NextToken(json, ref index);
          return dictionary;
        case 6:
          Json.NextToken(json, ref index);
          continue;
        default:
          string key = Json.ParseString(json, ref index, ref success);
          if (!success)
          {
            success = false;
            return (Dictionary<string, object>) null;
          }
          if (Json.NextToken(json, ref index) != 5)
          {
            success = false;
            return (Dictionary<string, object>) null;
          }
          object obj = Json.ParseValue(json, ref index, ref success);
          if (!success)
          {
            success = false;
            return (Dictionary<string, object>) null;
          }
          dictionary[key] = obj;
          continue;
      }
    }
    return dictionary;
  }

  protected static List<object> ParseArray(char[] json, ref int index, ref bool success)
  {
    List<object> array = new List<object>();
    Json.NextToken(json, ref index);
    bool flag = false;
    while (!flag)
    {
      switch (Json.LookAhead(json, index))
      {
        case 0:
          success = false;
          return (List<object>) null;
        case 4:
          Json.NextToken(json, ref index);
          goto label_9;
        case 6:
          Json.NextToken(json, ref index);
          continue;
        default:
          object obj = Json.ParseValue(json, ref index, ref success);
          if (!success)
            return (List<object>) null;
          array.Add(obj);
          continue;
      }
    }
label_9:
    return array;
  }

  protected static object ParseValue(char[] json, ref int index, ref bool success)
  {
    switch (Json.LookAhead(json, index))
    {
      case 1:
        return (object) Json.ParseObject(json, ref index, ref success);
      case 3:
        return (object) Json.ParseArray(json, ref index, ref success);
      case 7:
        return (object) Json.ParseString(json, ref index, ref success);
      case 8:
        return (object) Json.ParseNumber(json, ref index, ref success);
      case 9:
        Json.NextToken(json, ref index);
        return (object) true;
      case 10:
        Json.NextToken(json, ref index);
        return (object) false;
      case 11:
        Json.NextToken(json, ref index);
        return (object) null;
      default:
        success = false;
        return (object) null;
    }
  }

  protected static string ParseString(char[] json, ref int index, ref bool success)
  {
    StringBuilder stringBuilder = new StringBuilder(2000);
    Json.EatWhitespace(json, ref index);
    char ch1 = json[index++];
    bool flag = false;
    while (!flag && index != json.Length)
    {
      char ch2 = json[index++];
      switch (ch2)
      {
        case '"':
          flag = true;
          goto label_19;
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
                  uint result;
                  if (!(success = uint.TryParse(new string(json, index, 4), NumberStyles.HexNumber, (IFormatProvider) CultureInfo.InvariantCulture, out result)))
                    return "";
                  stringBuilder.Append(char.ConvertFromUtf32((int) result));
                  index += 4;
                  continue;
                }
                goto label_19;
              default:
                continue;
            }
          }
          else
            goto label_19;
        default:
          stringBuilder.Append(ch2);
          continue;
      }
    }
label_19:
    if (flag)
      return stringBuilder.ToString();
    success = false;
    return (string) null;
  }

  protected static double ParseNumber(char[] json, ref int index, ref bool success)
  {
    Json.EatWhitespace(json, ref index);
    int lastIndexOfNumber = Json.GetLastIndexOfNumber(json, index);
    int length = lastIndexOfNumber - index + 1;
    double result;
    success = double.TryParse(new string(json, index, length), NumberStyles.Any, (IFormatProvider) CultureInfo.InvariantCulture, out result);
    index = lastIndexOfNumber + 1;
    return result;
  }

  protected static int GetLastIndexOfNumber(char[] json, int index)
  {
    int index1 = index;
    while (index1 < json.Length && "0123456789+-.eE".IndexOf(json[index1]) != -1)
      ++index1;
    return index1 - 1;
  }

  protected static void EatWhitespace(char[] json, ref int index)
  {
    while (index < json.Length && " \t\n\r".IndexOf(json[index]) != -1)
      ++index;
  }

  protected static int LookAhead(char[] json, int index)
  {
    int index1 = index;
    return Json.NextToken(json, ref index1);
  }

  protected static int NextToken(char[] json, ref int index)
  {
    Json.EatWhitespace(json, ref index);
    if (index == json.Length)
      return 0;
    char ch = json[index];
    ++index;
    switch (ch)
    {
      case '"':
        return 7;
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
      case '[':
        return 3;
      case ']':
        return 4;
      case '{':
        return 1;
      case '}':
        return 2;
      default:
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

  protected static bool SerializeValue(object value, StringBuilder builder)
  {
    bool flag1 = true;
    switch (value)
    {
      case string _:
        flag1 = Json.SerializeString((string) value, builder);
        break;
      case IDictionary _:
        flag1 = Json.SerializeObject((IDictionary) value, builder);
        break;
      case IList _:
        flag1 = Json.SerializeArray(value as IList, builder);
        break;
      case bool flag2 when flag2:
        builder.Append("true");
        break;
      case bool flag3 when !flag3:
        builder.Append("false");
        break;
      case ValueType _:
        flag1 = Json.SerializeNumber(Convert.ToDouble(value), builder);
        break;
      case null:
        builder.Append("null");
        break;
      default:
        flag1 = false;
        break;
    }
    return flag1;
  }

  protected static bool SerializeObject(IDictionary anObject, StringBuilder builder)
  {
    builder.Append("{");
    IDictionaryEnumerator enumerator = anObject.GetEnumerator();
    bool flag = true;
    while (enumerator.MoveNext())
    {
      string aString = enumerator.Key.ToString();
      object obj = enumerator.Value;
      if (!flag)
        builder.Append(", ");
      Json.SerializeString(aString, builder);
      builder.Append(":");
      StringBuilder builder1 = builder;
      if (!Json.SerializeValue(obj, builder1))
        return false;
      flag = false;
    }
    builder.Append("}");
    return true;
  }

  protected static bool SerializeArray(IList anArray, StringBuilder builder)
  {
    builder.Append("[");
    bool flag = true;
    for (int index = 0; index < anArray.Count; ++index)
    {
      object an = anArray[index];
      if (!flag)
        builder.Append(", ");
      StringBuilder builder1 = builder;
      if (!Json.SerializeValue(an, builder1))
        return false;
      flag = false;
    }
    builder.Append("]");
    return true;
  }

  protected static bool SerializeString(string aString, StringBuilder builder)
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
          int int32 = Convert.ToInt32(ch);
          if (int32 >= 32 /*0x20*/ && int32 <= 126)
          {
            builder.Append(ch);
            break;
          }
          builder.Append("\\u" + Convert.ToString(int32, 16 /*0x10*/).PadLeft(4, '0'));
          break;
      }
    }
    builder.Append("\"");
    return true;
  }

  protected static bool SerializeNumber(double number, StringBuilder builder)
  {
    builder.Append(Convert.ToString(number, (IFormatProvider) CultureInfo.InvariantCulture));
    return true;
  }
}
