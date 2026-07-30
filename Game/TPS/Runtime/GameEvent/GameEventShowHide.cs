// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventShowHide
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventShowHide : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private EntityUnit _linkEntity;
  private ShowHideComponent.ShowHideData m_Data;

  public override string GameEventTag => nameof (GameEventShowHide);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return;
    this._linkEntity = this._interactiveUnit.beObject.GetLinkEntity();
    if (this._linkEntity == null)
      LogManager.LogError(this._interactiveUnit.beObject.name + "没有关联实体");
    else
      Opsive.Shared.Events.EventHandler.RegisterEvent<ShowHideComponent.ShowHideData>((object) this._interactiveUnit, this.GameEventTag, new Action<ShowHideComponent.ShowHideData>(this.InitData));
  }

  public override void UnInit()
  {
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<ShowHideComponent.ShowHideData>((object) this._interactiveUnit, this.GameEventTag, new Action<ShowHideComponent.ShowHideData>(this.InitData));
    if (this._linkEntity != null)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, Utility.QuestEntityUniversalEventArray[this.m_Data.eventID], (this.ShowHide));
    }
    this._linkEntity = (EntityUnit) null;
    this._interactiveUnit = (InteractiveUnit) null;
  }

  private void InitData(ShowHideComponent.ShowHideData data)
  {
    this.m_Data = data;
    InteractiveObject beObject = this._interactiveUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    beObject.Visible = false;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, Utility.QuestEntityUniversalEventArray[data.eventID], (this.ShowHide));
  }

  private void ShowHide(int val1, int val2, int val3, int val4, int val5)
  {
    InteractiveObject beObject = this._interactiveUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    beObject.Visible = val1 == 1;
  }
}
