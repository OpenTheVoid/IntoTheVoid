// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventInteractiveEndlessWaveListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventInteractiveEndlessWaveListener : IGameEvent
{
  private InteractiveUnit _interactionUnit;

  public override string GameEventTag => nameof (GameEventInteractiveEndlessWaveListener);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactionUnit = baseUnit as InteractiveUnit;
    if (this._interactionUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent("EndlessWaveChangeEvent", new Action(this.ReceiveEvent));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("EndlessWaveChangeEvent", new Action(this.ReceiveEvent));
  }

  private void ReceiveEvent()
  {
    if (this._interactionUnit == null || this._interactionUnit.Invalid() || !(this._interactionUnit.Attr is InteractiveUnitAttr attr))
      return;
    attr.RecalculateEndlessWaveChangeAttrs();
    Singleton<ShieldManager>.instance.InitSelfShield((BeUnit) this._interactionUnit);
  }
}
