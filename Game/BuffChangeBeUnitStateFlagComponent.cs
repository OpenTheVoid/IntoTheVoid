// Decompiled with JetBrains decompiler
// Type: BuffChangeBeUnitStateFlagComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class BuffChangeBeUnitStateFlagComponent : BuffComponentBase
{
  public BuffChangeBeUnitStateFlagComponent.ChangeType EChangeType;
  public StateFlag EStateFlag;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    BuffChangeBeUnitStateFlagComponent stateFlagComponent = ReferencePool.Acquire<BuffChangeBeUnitStateFlagComponent>();
    stateFlagComponent.EChangeType = this.EChangeType;
    stateFlagComponent.EStateFlag = this.EStateFlag;
    return (IComponent) stateFlagComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    switch (this.EChangeType)
    {
      case BuffChangeBeUnitStateFlagComponent.ChangeType.Set:
        this.m_BuffTarget.SetState(this.EStateFlag);
        break;
      case BuffChangeBeUnitStateFlagComponent.ChangeType.Add:
        this.m_BuffTarget.AddState(this.EStateFlag);
        break;
      case BuffChangeBeUnitStateFlagComponent.ChangeType.Remove:
        this.m_BuffTarget.RemoveState(this.EStateFlag);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return true;
  }

  public override bool OnExit() => true;

  public enum ChangeType : byte
  {
    Set,
    Add,
    Remove,
  }
}
