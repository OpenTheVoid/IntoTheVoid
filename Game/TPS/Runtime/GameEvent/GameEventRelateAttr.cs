// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventRelateAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventRelateAttr : IGameEvent
{
  private AlliedUnit alliedUnit;

  public override string GameEventTag => nameof (GameEventRelateAttr);

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    this.alliedUnit = baseUnit as AlliedUnit;
    if (this.alliedUnit == null || this.alliedUnit.OriginalCreator == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) this.alliedUnit.OriginalCreator, "OnAttrValueChange", new Action<int, float, float>(this.OnAttrValueChange));
  }

  public override void UnInit()
  {
    if (this.alliedUnit.OriginalCreator != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this.alliedUnit.OriginalCreator, "OnAttrValueChange", new Action<int, float, float>(this.OnAttrValueChange));
    this.alliedUnit = (AlliedUnit) null;
  }

  private void OnAttrValueChange(int attr, float finalValue, float changedValue)
  {
    if (this.alliedUnit == null)
      return;
    AttributeType type = (AttributeType) attr;
    if (type != AttributeType.ExtraAttachFix)
      return;
    this.alliedUnit.SetAttrValue(type, finalValue);
  }
}
