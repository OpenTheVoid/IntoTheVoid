// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.objIsNoDead
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class objIsNoDead : IGameObjectPredict
{
  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IGameObjectPredict Copy()
  {
    objIsNoDead objIsNoDead = ReferencePool.Acquire<objIsNoDead>();
    objIsNoDead.m_Reverse = this.m_Reverse;
    return (IGameObjectPredict) objIsNoDead;
  }

  protected override bool _invoke(GameObject obj)
  {
    HurtBox component = obj.GetComponent<HurtBox>();
    return !((Object) component != (Object) null) || !component.TryGetOwnerBeObject().beUnit.Invalid();
  }

  public override void Clear()
  {
  }
}
