// Decompiled with JetBrains decompiler
// Type: DrawPathfinderNavigationLineComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class DrawPathfinderNavigationLineComponent : EntityComponentBase
{
  public TextDestroyType destroyType = TextDestroyType.OnCharacterEnter;
  private ITextDestroyHandler _destroyHandler;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    DrawPathfinderNavigationLineComponent navigationLineComponent = ReferencePool.Acquire<DrawPathfinderNavigationLineComponent>();
    navigationLineComponent.destroyType = this.destroyType;
    return (IComponent) navigationLineComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.m_Entity == null)
      return false;
    this.AddEvent();
    Singleton<TrackManager>.instance.StartManualNavigation((BeUnit) this.m_Entity.beObject.beUnit);
    return true;
  }

  public override bool OnExit()
  {
    this.RemoveEvent();
    this.DestroyEvent();
    return true;
  }

  private void AddEvent()
  {
    if (this._destroyHandler == null)
      this._destroyHandler = (ITextDestroyHandler) new TextDestroyHandler();
    this._destroyHandler.RegisterDestroyEvents(this.destroyType, this.m_Entity, this.m_EntityGO);
    this._destroyHandler.OnAnyTriggerEvent += new Action(this.DestroyEvent);
  }

  private void RemoveEvent()
  {
    if (this._destroyHandler == null)
      return;
    this._destroyHandler.UnregisterDestroyEvents(this.destroyType, this.m_Entity, this.m_EntityGO);
    this._destroyHandler.OnAnyTriggerEvent -= new Action(this.DestroyEvent);
    this._destroyHandler = (ITextDestroyHandler) null;
  }

  private void DestroyEvent() => Singleton<TrackManager>.instance.StopManualNavigation();
}
