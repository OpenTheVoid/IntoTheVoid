// Decompiled with JetBrains decompiler
// Type: CommonSpawnerControlComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSData;

#nullable disable
public class CommonSpawnerControlComponent : CommonComponentBase
{
  public CommonSpawnerControlComponent.ControlType controlType;
  public SpawnerFlag flag;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    CommonSpawnerControlComponent controlComponent = ReferencePool.Acquire<CommonSpawnerControlComponent>();
    controlComponent.controlType = this.controlType;
    controlComponent.flag = this.flag;
    return (IComponent) controlComponent;
  }

  public override bool OnEnter()
  {
    switch (this.controlType)
    {
      case CommonSpawnerControlComponent.ControlType.PauseSpawner:
      case CommonSpawnerControlComponent.ControlType.ResumeSpawner:
        return base.OnEnter();
      case CommonSpawnerControlComponent.ControlType.PauseSpawnerTimer:
        FightDataManager.calculateBattleTimer = false;
        goto case CommonSpawnerControlComponent.ControlType.PauseSpawner;
      case CommonSpawnerControlComponent.ControlType.ResumeSpawnerTimer:
        FightDataManager.calculateBattleTimer = true;
        goto case CommonSpawnerControlComponent.ControlType.PauseSpawner;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public enum ControlType : byte
  {
    PauseSpawner,
    ResumeSpawner,
    PauseSpawnerTimer,
    ResumeSpawnerTimer,
  }
}
