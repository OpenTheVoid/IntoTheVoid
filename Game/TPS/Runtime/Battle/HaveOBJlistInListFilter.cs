// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.HaveOBJlistInListFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class HaveOBJlistInListFilter : IGameObjectPredict
{
  public SharedPGameObjectList beGameObjectlist;

  protected override bool _invoke(GameObject obj)
  {
    if (this.beGameObjectlist?.Value == null || (Object) obj == (Object) null)
      return false;
    foreach (Object @object in this.beGameObjectlist.Value)
    {
      if (!(@object != (Object) obj))
        return true;
    }
    return false;
  }

  public override void SafeSetReferenceID(int uid)
  {
    this.beGameObjectlist?.SafeSetReferenceID(uid);
  }

  public override IGameObjectPredict Copy()
  {
    HaveOBJlistInListFilter jlistInListFilter = ReferencePool.Acquire<HaveOBJlistInListFilter>();
    jlistInListFilter.m_Reverse = this.m_Reverse;
    jlistInListFilter.beGameObjectlist = this.beGameObjectlist?.Copy();
    return (IGameObjectPredict) jlistInListFilter;
  }

  public override void Clear()
  {
    SharedPGameObjectList beGameObjectlist = this.beGameObjectlist;
    if (beGameObjectlist == null)
      return;
    ((IReference) beGameObjectlist).Release();
  }
}
