// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondGameObjectisNull
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Game;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondGameObjectisNull : ConditionBase
{
  public SharedPGameObject CheckTarget;
  public SharedPBool TriggerNull;

  public override void EditorInit()
  {
    this.CheckTarget = SharedPGameObject.Acquire();
    this.TriggerNull = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.CheckTarget?.SafeSetReferenceID(uid);
    this.TriggerNull?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPGameObject checkTarget = this.CheckTarget;
    if (checkTarget != null)
      ((IReference) checkTarget).Release();
    SharedPBool triggerNull = this.TriggerNull;
    if (triggerNull == null)
      return;
    ((IReference) triggerNull).Release();
  }

  public override IConditionComponent Copy()
  {
    CondGameObjectisNull gameObjectisNull = ReferencePool.Acquire<CondGameObjectisNull>();
    gameObjectisNull.CheckTarget = this.CheckTarget?.Copy();
    gameObjectisNull.TriggerNull = this.TriggerNull?.Copy();
    return (IConditionComponent) gameObjectisNull;
  }

  public override bool OnCondition()
  {
    SharedPBool triggerNull = this.TriggerNull;
    bool flag = triggerNull != null && triggerNull.Value;
    if (this.CheckTarget == null || (Object) this.CheckTarget.Value == (Object) null)
      return flag;
    HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(this.CheckTarget.Value);
    if ((bool) (Object) cachedComponent)
    {
      BeUnit beUnit = cachedComponent.TryGetOwnerBeObject()?.beUnit;
      if (beUnit == null)
        return false;
      if (beUnit.Invalid() == flag)
        return true;
      BeAttachPointUnit attachPointUnit = cachedComponent.AttachPointUnit;
      if ((attachPointUnit != null ? (attachPointUnit.IsBroken ? 1 : 0) : (!flag ? 1 : 0)) != 0)
        return true;
    }
    return false;
  }
}
