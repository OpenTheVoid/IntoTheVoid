// Decompiled with JetBrains decompiler
// Type: GetEntityTriggerEventParamComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class GetEntityTriggerEventParamComponent : EntityComponentBase
{
  public EntityEventParamsForComponent.EntityEventParamsBase R_Params;

  public override void OnAwake(int uid) => this.R_Params?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetEntityTriggerEventParamComponent eventParamComponent = ReferencePool.Acquire<GetEntityTriggerEventParamComponent>();
    eventParamComponent.R_Params = this.R_Params?.Copy();
    return (IComponent) eventParamComponent;
  }

  public override void Clear()
  {
    EntityEventParamsForComponent.EntityEventParamsBase rParams = this.R_Params;
    if (rParams == null)
      return;
    ((IReference) rParams).Release();
  }

  public override bool OnEnter()
  {
    this.R_Params?.Invoke(this.m_Entity);
    return true;
  }

  public override bool OnExit() => true;
}
