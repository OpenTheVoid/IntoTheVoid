// Decompiled with JetBrains decompiler
// Type: DeviceGetTypeComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Decorate;
using GameFramework;
using Protos;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DeviceGetTypeComponent : EntityComponentBase
{
  public SharedPInt Type;

  public override void OnAwake(int uid) => this.Type?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    DeviceGetTypeComponent getTypeComponent = ReferencePool.Acquire<DeviceGetTypeComponent>();
    getTypeComponent.Type = this.Type?.Copy();
    return (IComponent) getTypeComponent;
  }

  public override void Clear()
  {
    SharedPInt type = this.Type;
    if (type == null)
      return;
    ((IReference) type).Release();
  }

  public override bool OnEnter()
  {
    InteractiveUnit linkInteractiveUnit = this.m_Entity.linkInteractiveUnit;
    if (linkInteractiveUnit == null || (Object) linkInteractiveUnit.beObject == (Object) null)
      return false;
    DecorateFurniture component = linkInteractiveUnit.beObject.gameObject.GetComponent<DecorateFurniture>();
    if ((bool) (Object) component)
    {
      this.Type.Value = 1;
      ProductionDevice productionDevices = Singleton<DecorateManager>.instance.GetProductionDevices(component.DeviceUId);
      if (productionDevices != null && productionDevices.ResId != 0)
        this.Type.Value = component.IsDeviceStop ? 3 : 2;
    }
    else
      Debug.LogError((object) "该交互物不存在家具配饰，不应该有这个组件，@bjw @wwn");
    return true;
  }

  public override bool OnExit() => true;
}
