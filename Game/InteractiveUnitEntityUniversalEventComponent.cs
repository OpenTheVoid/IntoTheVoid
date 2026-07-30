// Decompiled with JetBrains decompiler
// Type: InteractiveUnitEntityUniversalEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class InteractiveUnitEntityUniversalEventComponent : BuffComponentBase
{
  public SharedPBeUnit TargetUnit;
  public SharedPInt Index;

  public override void OnAwake(int uid)
  {
    this.TargetUnit?.SafeSetReferenceID(uid);
    this.Index?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    InteractiveUnitEntityUniversalEventComponent universalEventComponent = ReferencePool.Acquire<InteractiveUnitEntityUniversalEventComponent>();
    universalEventComponent.TargetUnit = this.TargetUnit?.Copy();
    universalEventComponent.Index = this.Index?.Copy();
    return (IComponent) universalEventComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPInt index = this.Index;
    if (index == null)
      return;
    ((IReference) index).Release();
  }

  public override bool OnEnter()
  {
    if ((this.TargetUnit == null || this.TargetUnit.Value == null ? this.m_BuffTarget : this.TargetUnit.Value) is InteractiveUnit interactiveUnit)
    {
      if ((Object) interactiveUnit.beObject == (Object) null)
        return false;
      EntityUnit linkEntity = interactiveUnit.beObject.GetLinkEntity();
      if (linkEntity == null)
        return false;
      string str = (string) null;
      switch (this.Index.Value)
      {
        case 1:
          str = "EntityUniversalEvent1";
          break;
        case 2:
          str = "EntityUniversalEvent2";
          break;
        case 3:
          str = "EntityUniversalEvent3";
          break;
        case 4:
          str = "EntityUniversalEvent4";
          break;
        case 5:
          str = "EntityUniversalEvent5";
          break;
        case 6:
          str = "EntityUniversalEvent6";
          break;
        case 7:
          str = "EntityUniversalEvent7";
          break;
        case 8:
          str = "EntityUniversalEvent8";
          break;
      }
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) linkEntity, str, 0, 0, 0, 0, 0);
    }
    return true;
  }

  public override bool OnExit() => true;
}
