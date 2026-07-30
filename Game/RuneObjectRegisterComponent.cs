// Decompiled with JetBrains decompiler
// Type: RuneObjectRegisterComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
public class RuneObjectRegisterComponent : EntityComponentBase
{
  public OnlyObjectType boxType;
  public RuneType runeType;
  public RuneObjectRegisterComponent.RuneActivateTrigger executeType = RuneObjectRegisterComponent.RuneActivateTrigger.OnDestroy;
  public SharedPBool DestroySelfOnReset;
  public SharedPBool DestroySelfOnSolved;
  private BeUnit boxUnit;
  private GameEventRuneBox boxEvent;

  public override void OnAwake(int uid)
  {
    this.DestroySelfOnReset?.SafeSetReferenceID(uid);
    this.DestroySelfOnSolved?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RuneObjectRegisterComponent registerComponent = ReferencePool.Acquire<RuneObjectRegisterComponent>();
    registerComponent.boxType = this.boxType;
    registerComponent.runeType = this.runeType;
    registerComponent.executeType = this.executeType;
    registerComponent.DestroySelfOnReset = this.DestroySelfOnReset?.Copy();
    registerComponent.DestroySelfOnSolved = this.DestroySelfOnSolved?.Copy();
    return (IComponent) registerComponent;
  }

  public override void Clear()
  {
    SharedPBool destroySelfOnReset = this.DestroySelfOnReset;
    if (destroySelfOnReset != null)
      ((IReference) destroySelfOnReset).Release();
    SharedPBool destroySelfOnSolved = this.DestroySelfOnSolved;
    if (destroySelfOnSolved == null)
      return;
    ((IReference) destroySelfOnSolved).Release();
  }

  public override bool OnEnter()
  {
    this.boxUnit = (BeUnit) this.GetRuneBoxUnit();
    if (this.boxUnit == null)
    {
      LogManager.LogError(this.m_Entity.beObject.name + "找不到关联的宝箱");
      return false;
    }
    this.boxEvent = Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this.boxUnit, "GameEventRunBox") as GameEventRuneBox;
    if (this.boxEvent == null)
    {
      LogManager.LogError($"@策划 obj={this.boxUnit.beObject} 没找到符文宝箱事件");
      return false;
    }
    this.boxEvent.OnRunePuzzleSolved += new Action(this.OnRunePuzzleSolved);
    this.boxEvent.OnRunePuzzleReset += new Action(this.OnRunePuzzleReset);
    this.boxEvent.OnRunePuzzleSuccess += new Action<RuneType>(this.OnRunePuzzleSuccess);
    this.boxEvent.OnRunePuzzleFail += new Action<RuneType>(this.OnRunePuzzleFail);
    switch (this.executeType)
    {
      case RuneObjectRegisterComponent.RuneActivateTrigger.OnDestroy:
        Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) this.m_Entity, "OnHitAfter", new Action<DamageProcessInfo>(this.OnDestroy));
        break;
      case RuneObjectRegisterComponent.RuneActivateTrigger.OnCharacterEnter:
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
        break;
      default:
        LogManager.LogError($"RuneActivateTrigger 未实现类型 {this.executeType}");
        break;
    }
    return true;
  }

  public override bool OnExit()
  {
    this.RemoveEvent();
    return true;
  }

  private void RemoveEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) this.m_Entity, "OnHitAfter", new Action<DamageProcessInfo>(this.OnDestroy));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
    if (this.boxEvent == null)
      return;
    this.boxEvent.OnRunePuzzleSolved -= new Action(this.OnRunePuzzleSolved);
    this.boxEvent.OnRunePuzzleReset -= new Action(this.OnRunePuzzleReset);
    this.boxEvent.OnRunePuzzleSuccess -= new Action<RuneType>(this.OnRunePuzzleSuccess);
    this.boxEvent.OnRunePuzzleFail -= new Action<RuneType>(this.OnRunePuzzleFail);
  }

  private void OnRuneActivate()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RuneType>((object) this.boxUnit, nameof (OnRuneActivate), this.runeType);
  }

  private void OnDestroy(DamageProcessInfo damageProcessInfo)
  {
    BeUnit receiver = damageProcessInfo.Receiver;
    // ISSUE: explicit non-virtual call
    if ((receiver != null ? ((receiver.IsDead) ? 1 : 0) : 1) == 0)
      return;
    this.OnRuneActivate();
  }

  private void OnCharacterEnter(CharacterObject characterObject) => this.OnRuneActivate();

  private void OnRunePuzzleSolved()
  {
    SharedPBool destroySelfOnSolved = this.DestroySelfOnSolved;
    if ((destroySelfOnSolved != null ? (destroySelfOnSolved.GetValue() ? 1 : 0) : 0) != 0)
      this.m_Entity.OriginalCreator.SetDead();
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Entity, nameof (OnRunePuzzleSolved));
  }

  private void OnRunePuzzleReset()
  {
    SharedPBool destroySelfOnReset = this.DestroySelfOnReset;
    if ((destroySelfOnReset != null ? (destroySelfOnReset.GetValue() ? 1 : 0) : 0) != 0)
      this.m_Entity.OriginalCreator.SetDead();
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Entity, nameof (OnRunePuzzleReset));
  }

  private void OnRunePuzzleSuccess(RuneType rType)
  {
    if (rType != this.runeType)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RuneType>((object) this.m_Entity, "OnRuneActivateSuccess", this.runeType);
  }

  private void OnRunePuzzleFail(RuneType rType)
  {
    if (rType != this.runeType)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RuneType>((object) this.m_Entity, "OnRuneActivateFail", this.runeType);
  }

  private InteractiveUnit GetRuneBoxUnit()
  {
    return Singleton<MapManager>.instance.GetOnlyObject(this.boxType).TryGetBeUnit() as InteractiveUnit;
  }

  [Flags]
  public enum RuneActivateTrigger : byte
  {
    OnDestroy = 1,
    OnCharacterEnter = 2,
  }
}
