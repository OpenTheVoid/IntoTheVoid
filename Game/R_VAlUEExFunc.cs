// Decompiled with JetBrains decompiler
// Type: R_VAlUEExFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public static class R_VAlUEExFunc
{
  public static void SafeSetReferenceID(this List<R_VAlUE> list, int uid)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Count; ++index)
      list[index]?.SafeSetReferenceID(uid);
  }

  public static List<R_VAlUE> Copy(this List<R_VAlUE> list)
  {
    if (list == null)
      return (List<R_VAlUE>) null;
    List<R_VAlUE> rValUeList = new List<R_VAlUE>();
    for (int index = 0; index < list.Count; ++index)
      rValUeList.Add(list[index]?.Copy());
    return rValUeList;
  }

  public static void Release(this List<R_VAlUE> list)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Count; ++index)
    {
      R_VAlUE reference = list[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}
