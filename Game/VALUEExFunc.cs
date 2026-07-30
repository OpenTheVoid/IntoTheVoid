// Decompiled with JetBrains decompiler
// Type: VALUEExFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public static class VALUEExFunc
{
  public static void SafeSetReferenceID(this List<VALUE> list, int uid)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Count; ++index)
      list[index]?.SafeSetReferenceID(uid);
  }

  public static List<VALUE> Copy(this List<VALUE> list)
  {
    if (list == null)
      return (List<VALUE>) null;
    List<VALUE> objList = new List<VALUE>();
    for (int index = 0; index < list.Count; ++index)
      objList.Add(list[index]?.Copy());
    return objList;
  }

  public static void Release(this List<VALUE> list)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Count; ++index)
    {
      VALUE reference = list[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}
