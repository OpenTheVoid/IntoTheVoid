// Decompiled with JetBrains decompiler
// Type: SetEntityLayerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SetEntityLayerComponent : EntityComponentBase
{
  public MyLayerMask layer;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    SetEntityLayerComponent entityLayerComponent = ReferencePool.Acquire<SetEntityLayerComponent>();
    entityLayerComponent.layer = this.layer;
    return (IComponent) entityLayerComponent;
  }

  public override bool OnEnter()
  {
    if ((Object) this.m_EntityObj != (Object) null && (Object) this.m_EntityObj.gameObject != (Object) null)
      this.m_EntityObj.gameObject.SetLayer((int) this.layer);
    return true;
  }

  public override bool OnExit() => true;
}
