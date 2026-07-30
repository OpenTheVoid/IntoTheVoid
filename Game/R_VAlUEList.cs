// Decompiled with JetBrains decompiler
// Type: R_VAlUEList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
public class R_VAlUEList : IReference
{
  public List<R_VAlUE> value1 = new List<R_VAlUE>();

  public void SafeSetReferenceID(int uid)
  {
    List<R_VAlUE> list = this.value1;
    if (list == null)
      return;
    list.SafeSetReferenceID(uid);
  }

  public R_VAlUEList Copy()
  {
    R_VAlUEList rValUeList = ReferencePool.Acquire<R_VAlUEList>();
    List<R_VAlUE> list = this.value1;
    rValUeList.value1 = list != null ? list.Copy() : (List<R_VAlUE>) null;
    return rValUeList;
  }

  public void Clear()
  {
    List<R_VAlUE> list = this.value1;
    if (list == null)
      return;
    list.Release();
  }
}
