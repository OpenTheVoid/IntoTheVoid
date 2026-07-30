// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Registry.TypesConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Registry;

internal static class TypesConverter
{
  internal static bool ToBool(object obj) => (bool) obj;

  internal static bool ToBool(string obj) => bool.Parse(obj);

  internal static object ToObject(int value) => (object) value;

  internal static object CustomVector3StringToObject(string value)
  {
    if (string.IsNullOrEmpty(value))
      return (object) Vector3.zero;
    string[] strArray = value.Substring(1, value.Length - 2).Split(',', StringSplitOptions.None);
    if (strArray == null || strArray.Length != 3)
      return (object) null;
    float result1;
    float result2;
    float result3;
    return float.TryParse(strArray[0], out result1) && float.TryParse(strArray[1], out result2) && float.TryParse(strArray[2], out result3) ? (object) new Vector3(result1, result2, result3) : (object) null;
  }

  internal static object CustomVector2StringToObject(string value)
  {
    if (string.IsNullOrEmpty(value))
      return (object) Vector2.zero;
    string[] strArray = value.Substring(1, value.Length - 2).Split(',', StringSplitOptions.None);
    if (strArray == null || strArray.Length != 2)
      return (object) null;
    float result1;
    float result2;
    return float.TryParse(strArray[0], out result1) && float.TryParse(strArray[1], out result2) ? (object) new Vector2(result1, result2) : (object) null;
  }
}
