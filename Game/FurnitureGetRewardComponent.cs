// Decompiled with JetBrains decompiler
// Type: FurnitureGetRewardComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Decorate;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class FurnitureGetRewardComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<FurnitureGetRewardComponent>();
  }

  public override bool OnEnter()
  {
    InteractiveUnit linkInteractiveUnit = this.m_Entity.linkInteractiveUnit;
    if (linkInteractiveUnit == null || (Object) linkInteractiveUnit.beObject == (Object) null)
      return false;
    DecorateFurniture component = linkInteractiveUnit.beObject.gameObject.GetComponent<DecorateFurniture>();
    if ((bool) (Object) component)
      Singleton<DecorateManager>.instance.SendProductionClaimReq(component.DeviceUId);
    else
      Debug.LogError((object) "该交互物不存在家具配饰，不应该有这个组件，@bjw @wwn");
    return true;
  }

  public override bool OnExit() => true;
}
