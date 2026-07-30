// Decompiled with JetBrains decompiler
// Type: Ink.InkStringConversionExtensions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink;

public static class InkStringConversionExtensions
{
  public static string[] ToStringsArray<T>(this List<T> list)
  {
    int count = list.Count;
    string[] stringsArray = new string[count];
    for (int index = 0; index < count; ++index)
      stringsArray[index] = list[index].ToString();
    return stringsArray;
  }
}
