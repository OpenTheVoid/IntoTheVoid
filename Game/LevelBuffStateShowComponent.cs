// Decompiled with JetBrains decompiler
// Type: LevelBuffStateShowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class LevelBuffStateShowComponent : EntityComponentBase
{
  public LevelBuffStateShowComponent.UIType UIShowType;
  public SharedPInt TipTextID;
  public SharedPInt TipShowTime;
  public SharedPInt ShowTextID;
  public SharedPInt ShowIconID;
  public SharedPInt ShowTime;
  public TextDestroyType destroyType = TextDestroyType.OnCharacterEnter;
  private ITextDestroyHandler _destroyHandler;
  private static bool isDestroyExit;

  public override void OnAwake(int uid)
  {
    this.TipTextID?.SafeSetReferenceID(uid);
    this.TipShowTime?.SafeSetReferenceID(uid);
    this.ShowTextID?.SafeSetReferenceID(uid);
    this.ShowIconID?.SafeSetReferenceID(uid);
    this.ShowTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    LevelBuffStateShowComponent stateShowComponent = ReferencePool.Acquire<LevelBuffStateShowComponent>();
    stateShowComponent.UIShowType = this.UIShowType;
    stateShowComponent.TipTextID = this.TipTextID?.Copy();
    stateShowComponent.TipShowTime = this.TipShowTime?.Copy();
    stateShowComponent.ShowTextID = this.ShowTextID?.Copy();
    stateShowComponent.ShowIconID = this.ShowIconID?.Copy();
    stateShowComponent.ShowTime = this.ShowTime?.Copy();
    stateShowComponent.destroyType = this.destroyType;
    return (IComponent) stateShowComponent;
  }

  public override void Clear()
  {
    SharedPInt tipTextId = this.TipTextID;
    if (tipTextId != null)
      ((IReference) tipTextId).Release();
    SharedPInt tipShowTime = this.TipShowTime;
    if (tipShowTime != null)
      ((IReference) tipShowTime).Release();
    SharedPInt showTextId = this.ShowTextID;
    if (showTextId != null)
      ((IReference) showTextId).Release();
    SharedPInt showIconId = this.ShowIconID;
    if (showIconId != null)
      ((IReference) showIconId).Release();
    SharedPInt showTime = this.ShowTime;
    if (showTime == null)
      return;
    ((IReference) showTime).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Entity == null)
      return false;
    if (this.UIShowType == LevelBuffStateShowComponent.UIType.Text)
      GlobalEvent.DispatchEvent("LevelBuffStateShowText", (object) this.TipTextID.Value, (object) this.TipShowTime.Value, (object) this.ShowTextID.Value, (object) this.m_Entity, (object) this);
    else if (this.UIShowType == LevelBuffStateShowComponent.UIType.Icon)
      GlobalEvent.DispatchEvent("LevelBuffStateShowIcon", (object) this.TipTextID.Value, (object) this.TipShowTime.Value, (object) this.ShowIconID.Value, (object) this.ShowTime.Value, (object) this.m_Entity, (object) this);
    this.AddEvent();
    return true;
  }

  public override bool OnExit()
  {
    this.RemoveEvent();
    if (!LevelBuffStateShowComponent.isDestroyExit)
    {
      this.RemoveUI(true);
      LevelBuffStateShowComponent.isDestroyExit = true;
    }
    return true;
  }

  private void AddEvent()
  {
    if (this._destroyHandler == null)
      this._destroyHandler = (ITextDestroyHandler) new TextDestroyHandler();
    this._destroyHandler.RegisterDestroyEvents(this.destroyType, this.m_Entity, this.m_EntityGO);
    this._destroyHandler.OnEntityTriggerEvent += new Action(this.RemoveUI);
    this._destroyHandler.CharacterTriggerEvent += new Action(this.RemoveUI);
  }

  private void RemoveEvent()
  {
    if (this._destroyHandler == null)
      return;
    this._destroyHandler.UnregisterDestroyEvents(this.destroyType, this.m_Entity, this.m_EntityGO);
    this._destroyHandler.OnEntityTriggerEvent -= new Action(this.RemoveUI);
    this._destroyHandler.CharacterTriggerEvent -= new Action(this.RemoveUI);
    this._destroyHandler = (ITextDestroyHandler) null;
  }

  private void RemoveUI() => this.RemoveUI(false);

  private void RemoveUI(bool clearAll)
  {
    LevelBuffStateShowComponent stateShowComponent = clearAll ? (LevelBuffStateShowComponent) null : this;
    if (this.UIShowType == LevelBuffStateShowComponent.UIType.Text)
    {
      GlobalEvent.DispatchEvent("RemoveLevelBuffStateShowText", (object) this.m_Entity, (object) stateShowComponent);
    }
    else
    {
      if (this.UIShowType != LevelBuffStateShowComponent.UIType.Icon)
        return;
      GlobalEvent.DispatchEvent("RemoveLevelBuffStateShowIcon", (object) this.m_Entity, (object) stateShowComponent);
    }
  }

  public enum UIType
  {
    Text,
    Icon,
  }
}
