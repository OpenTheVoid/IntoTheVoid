// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.StringExt
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Ink.Runtime;

public static class StringExt
{
  public static string Join<T>(string separator, List<T> objects)
  {
    StringBuilder stringBuilder = new StringBuilder();
    bool flag = true;
    foreach (T obj in objects)
    {
      if (!flag)
        stringBuilder.Append(separator);
      stringBuilder.Append(obj.ToString());
      flag = false;
    }
    return stringBuilder.ToString();
  }
}
