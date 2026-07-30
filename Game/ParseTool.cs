// Decompiled with JetBrains decompiler
// Type: ParseTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public static class ParseTool
{
  private static string[] c_NullStringArray = new string[0];

  public static float[] String2FloatArray(string value)
  {
    string[] strArray = ParseTool.String2StringArray(value);
    float[] numArray = new float[strArray.Length];
    for (int index = 0; index < strArray.Length; ++index)
    {
      float num = float.Parse(strArray[index]);
      numArray[index] = num;
    }
    return numArray;
  }

  public static bool[] String2BoolArray(string value)
  {
    string[] strArray = ParseTool.String2StringArray(value);
    bool[] flagArray = new bool[strArray.Length];
    for (int index = 0; index < strArray.Length; ++index)
    {
      bool flag = bool.Parse(strArray[index]);
      flagArray[index] = flag;
    }
    return flagArray;
  }

  public static Vector2 String2Vector2(string value)
  {
    try
    {
      string[] strArray = value.Split(',', StringSplitOptions.None);
      return new Vector2(float.Parse(strArray[0]), float.Parse(strArray[1]));
    }
    catch (Exception ex)
    {
      throw new Exception($"ParseVector2: Don't convert value to Vector2 value:{value}\n{ex.ToString()}");
    }
  }

  public static Vector2[] String2Vector2Array(string value)
  {
    string[] strArray1 = ParseTool.String2StringArray(value);
    Vector2[] vector2Array = new Vector2[strArray1.Length];
    for (int index = 0; index < strArray1.Length; ++index)
    {
      string[] strArray2 = strArray1[index].Split(',', StringSplitOptions.None);
      float x = float.Parse(strArray2[0]);
      float y = float.Parse(strArray2[1]);
      vector2Array[index] = new Vector2(x, y);
    }
    return vector2Array;
  }

  public static Vector3 String2Vector3(string value)
  {
    try
    {
      string[] strArray = value.Split(',', StringSplitOptions.None);
      return new Vector3(float.Parse(strArray[0]), float.Parse(strArray[1]), float.Parse(strArray[2]));
    }
    catch (Exception ex)
    {
      throw new Exception($"ParseVector3: Don't convert value to Vector3 value:{value}\n{ex.ToString()}");
    }
  }

  public static Vector3[] String2Vector3Array(string value)
  {
    string[] strArray1 = ParseTool.String2StringArray(value);
    Vector3[] vector3Array = new Vector3[strArray1.Length];
    for (int index = 0; index < strArray1.Length; ++index)
    {
      string[] strArray2 = strArray1[index].Split(',', StringSplitOptions.None);
      float x = float.Parse(strArray2[0]);
      float y = float.Parse(strArray2[1]);
      float z = float.Parse(strArray2[2]);
      vector3Array[index] = new Vector3(x, y, z);
    }
    return vector3Array;
  }

  public static Color String2Color(string value)
  {
    try
    {
      string[] strArray = value.Split(',', StringSplitOptions.None);
      float r = float.Parse(strArray[0]);
      float g = float.Parse(strArray[1]);
      float b = float.Parse(strArray[2]);
      float a = 1f;
      if (strArray.Length > 3)
        a = float.Parse(strArray[3]);
      return new Color(r, g, b, a);
    }
    catch (Exception ex)
    {
      throw new Exception($"ParseColor: Don't convert value to Color value:{value}\n{ex.ToString()}");
    }
  }

  public static string[] String2StringArray(string value)
  {
    return value != null && value != "" && value != "null" && value != "Null" && value != "NULL" && value != "None" ? value.Split(',', StringSplitOptions.None) : ParseTool.c_NullStringArray;
  }

  public static int[] String2IntArray(string value)
  {
    return !string.IsNullOrEmpty(value) ? Array.ConvertAll<string, int>(value.Split(',', StringSplitOptions.None), (Converter<string, int>) (s => int.Parse(s))) : new int[0];
  }

  public static string ArrayObject2String(object value, char[] arraySplitFormat)
  {
    if (value == null)
      return "null";
    List<char> charList = new List<char>();
    charList.Add(',');
    charList.AddRange((IEnumerable<char>) arraySplitFormat);
    return ParseTool.Array2String(value, charList.ToArray(), 0);
  }

  public static Dictionary<int, int> String2DictionaryIntInt(string result)
  {
    return ((IEnumerable<string>) result.Split(',', StringSplitOptions.None)).Select<string, string[]>((Func<string, string[]>) (p => p.Trim().Split(':', StringSplitOptions.None))).ToDictionary<string[], int, int>((Func<string[], int>) (p => int.Parse(p[0])), (Func<string[], int>) (p => int.Parse(p[1])));
  }

  public static Dictionary<int, string> String2DictionaryIntString(string result)
  {
    return ((IEnumerable<string>) result.Split(',', StringSplitOptions.None)).Select<string, string[]>((Func<string, string[]>) (p => p.Trim().Split(':', StringSplitOptions.None))).ToDictionary<string[], int, string>((Func<string[], int>) (p => int.Parse(p[0])), (Func<string[], string>) (p => p[1]));
  }

  private static string Array2String(object value, char[] arraySplitFormat, int charTagIndex)
  {
    Array array = (Array) value;
    string str = "";
    char ch;
    try
    {
      ch = arraySplitFormat[charTagIndex];
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"charTagIndex:{charTagIndex.ToString()} arraySplitFormat:{arraySplitFormat.Length.ToString()} value:{value.GetType()?.ToString()}\n{ex?.ToString()}");
      return str;
    }
    ++charTagIndex;
    for (int index = 0; index < array.Length; ++index)
    {
      object obj = array.GetValue(index);
      if (obj != null)
      {
        str = !obj.GetType().IsArray ? str + ParseTool.SingleData2String(obj) : str + ParseTool.Array2String(obj, arraySplitFormat, charTagIndex);
        if (index < array.Length - 1)
          str += ch.ToString();
      }
    }
    return str;
  }

  private static string SingleData2String(object value)
  {
    System.Type type = value.GetType();
    if (type == typeof (Vector2))
    {
      Vector2 vector2 = (Vector2) value;
      return $"{vector2.x.ToString()},{vector2.y.ToString()}";
    }
    if (type == typeof (Vector3))
    {
      Vector3 vector3 = (Vector3) value;
      return $"{vector3.x.ToString()},{vector3.y.ToString()},{vector3.z.ToString()}";
    }
    if (!(type == typeof (Color)))
      return value.ToString();
    Color color = (Color) value;
    return $"{color.r.ToString()},{color.g.ToString()},{color.b.ToString()},{color.a.ToString()}";
  }

  public static Array String2Array(FieldType fieldValueType, string value, char[] arraySplitFormat)
  {
    if (string.IsNullOrEmpty(value))
      value = "";
    if (value.ToLower().Equals("null"))
      value = "";
    System.Type elementType = ParseTool.ConfigFieldValueType2ArrayElementType(fieldValueType);
    List<char> charList = new List<char>();
    charList.Add(',');
    charList.AddRange((IEnumerable<char>) arraySplitFormat);
    return (Array) ParseTool.CreateInterleavedArray(value, elementType, charList.Count, charList.ToArray(), 0);
  }

  private static object CreateInterleavedArray(
    string value,
    System.Type elementType,
    int num,
    char[] arraySplitFormat,
    int charTagIndex)
  {
    string[] strArray = value.Split(arraySplitFormat[charTagIndex], StringSplitOptions.None);
    System.Type interleavedType = ParseTool.CreateInterleavedType(elementType, num);
    ++charTagIndex;
    int arrayRank = interleavedType.GetArrayRank();
    object[] objArray = new object[arrayRank];
    int length = string.IsNullOrEmpty(value) ? 0 : strArray.Length;
    if (arrayRank > 0)
      objArray[0] = (object) length;
    Array instance = (Array) Activator.CreateInstance(interleavedType, objArray);
    for (int index = 0; index < length; ++index)
    {
      string str = strArray[index];
      object obj = charTagIndex >= arraySplitFormat.Length ? ParseTool.String2SingleObject(elementType, str) : ParseTool.CreateInterleavedArray(str, elementType, arraySplitFormat.Length - charTagIndex, arraySplitFormat, charTagIndex);
      try
      {
        instance.SetValue(obj, index);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"{instance.GetType()?.ToString()} instance.Length:{instance.Length.ToString()} childValue.GetType():{obj.GetType()?.ToString()}\n{ex?.ToString()}");
      }
    }
    return (object) instance;
  }

  public static object String2SingleObject(System.Type type, string value)
  {
    if (type == typeof (int))
      return (object) ParseTool.GetInt(value);
    if (type == typeof (float))
      return (object) ParseTool.GetFloat(value);
    if (type == typeof (bool))
      return (object) ParseTool.GetBool(value);
    if (type == typeof (string))
      return (object) ParseTool.GetString(value);
    if (type == typeof (Vector2))
      return (object) ParseTool.String2Vector2(value);
    if (type == typeof (Vector3))
      return (object) ParseTool.String2Vector3(value);
    Debug.LogError((object) $"不支持的数据类型：{type.FullName} value:{value}");
    return (object) null;
  }

  public static int GetInt(string content) => int.Parse(content);

  public static float GetFloat(string content) => float.Parse(content);

  public static bool GetBool(string content) => bool.Parse(content);

  public static string GetString(string content)
  {
    return content == null || content.ToLower().Equals("null") ? (string) null : content;
  }

  public static System.Type CreateInterleavedType(System.Type elementType, int num)
  {
    System.Type interleavedType = elementType;
    for (int index = 0; index < num; ++index)
      interleavedType = interleavedType.MakeArrayType();
    return interleavedType;
  }

  public static System.Type ConfigFieldValueType2ArrayElementType(FieldType fieldValueType)
  {
    System.Type type = (System.Type) null;
    switch (fieldValueType)
    {
      case FieldType.StringArray:
        type = typeof (string);
        break;
      case FieldType.IntArray:
        type = typeof (int);
        break;
      case FieldType.FloatArray:
        type = typeof (float);
        break;
      case FieldType.BoolArray:
        type = typeof (bool);
        break;
      case FieldType.Vector2Array:
        type = typeof (Vector2);
        break;
      case FieldType.Vector3Array:
        type = typeof (Vector3);
        break;
    }
    return type;
  }
}
