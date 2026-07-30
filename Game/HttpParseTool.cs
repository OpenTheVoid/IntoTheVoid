// Decompiled with JetBrains decompiler
// Type: HttpParseTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class HttpParseTool
{
  public static Dictionary<string, string> ParseString(string datas)
  {
    Dictionary<string, string> dictionary = new Dictionary<string, string>();
    if (string.IsNullOrEmpty(datas))
      return dictionary;
    try
    {
      string[] strArray = datas.Split('&', StringSplitOptions.None);
      if (strArray != null)
      {
        for (int index = 0; index < strArray.Length; ++index)
        {
          int length = strArray[index].IndexOf("=");
          string key = strArray[index].Substring(0, length);
          string str = strArray[index].Substring(length + 1);
          dictionary[key] = str;
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.NetLogError("HTTPParse  Exception: " + ex?.ToString());
    }
    return dictionary;
  }
}
