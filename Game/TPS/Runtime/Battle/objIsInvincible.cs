// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.objIsInvincible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class objIsInvincible : IGameObjectPredict
{
  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IGameObjectPredict Copy()
  {
    objIsInvincible objIsInvincible = ReferencePool.Acquire<objIsInvincible>();
    objIsInvincible.m_Reverse = this.m_Reverse;
    return (IGameObjectPredict) objIsInvincible;
  }

  protected override bool _invoke(GameObject obj)
  {
    HurtBox component = obj.GetComponent<HurtBox>();
    if ((Object) component == (Object) null)
      return false;
    BeObject ownerBeObject = component.TryGetOwnerBeObject();
    if ((Object) ownerBeObject == (Object) null)
      return false;
    BeUnit beUnit = ownerBeObject.beUnit;
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 0) != 0)
      return false;
    BeAttachPointUnit attachPointUnit = component.AttachPointUnit;
    if (attachPointUnit == null)
      return false;
    return attachPointUnit.IsFollowInvincible || attachPointUnit.IsSelfInvincible;
  }

  public override void Clear()
  {
  }
}
