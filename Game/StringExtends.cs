// Decompiled with JetBrains decompiler
// Type: StringExtends
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public static class StringExtends
{
  public static string[] SplitExtend(this string value, string startSign, string endSign)
  {
    List<string> stringList = new List<string>();
    string str = value;
    for (int index = str.IndexOf(startSign); index != -1; index = str.IndexOf(startSign))
    {
      int startIndex = index + startSign.Length;
      int num = str.IndexOf(endSign, startIndex);
      if (num != -1)
      {
        stringList.Add(str.Substring(startIndex, num - startIndex));
        str = str.Remove(0, num + endSign.Length);
      }
      else
        break;
    }
    return stringList.ToArray();
  }
}
