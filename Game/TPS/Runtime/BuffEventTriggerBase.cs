// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BuffEventTriggerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class BuffEventTriggerBase : EventTriggerBase
{
  public static readonly Dictionary<BuffTriggerEventType, Action<BuffUnit>> _eventRegistrars = new Dictionary<BuffTriggerEventType, Action<BuffUnit>>()
  {
    {
      BuffTriggerEventType.OnResurgenceStart,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnResurgenceStart", (Action) (() => buff.TriggerEventListen(79))))
    },
    {
      BuffTriggerEventType.OnResurgenceComplete,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnResurgenceComplete", (Action) (() => buff.TriggerEventListen(37))))
    },
    {
      BuffTriggerEventType.OnCharaExitBattle,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnCharacterExitBattle", (Action) (() => buff.TriggerEventListen(42))))
    },
    {
      BuffTriggerEventType.OnCharaLoginBattle,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnCharacterLoginBattle", (Action) (() => buff.TriggerEventListen(43))))
    },
    {
      BuffTriggerEventType.OnBeginJump,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnBeginJump", (Action) (() => buff.TriggerEventListen(3))))
    },
    {
      BuffTriggerEventType.OnBeginRepeatedJump,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnBeginRepeatedJump", (Action) (() => buff.TriggerEventListen(80 /*0x50*/))))
    },
    {
      BuffTriggerEventType.OnRepeatedJump,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnRepeatedJump", (Action) (() => buff.TriggerEventListen(81))))
    },
    {
      BuffTriggerEventType.OnBeginFalter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnBeginFalter", (Action) (() => buff.TriggerEventListen(59))))
    },
    {
      BuffTriggerEventType.OnEnemyBeginFalter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnEnemyBeginFalter", (Action) (() => buff.TriggerEventListen(60))))
    },
    {
      BuffTriggerEventType.OnFalterEnd,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnFalterEnd", (Action) (() => buff.TriggerEventListen(61))))
    },
    {
      BuffTriggerEventType.OnBeginInTheAir,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnBeginInTheAir", (Action) (() => buff.TriggerEventListen(4))))
    },
    {
      BuffTriggerEventType.OnBeginFall,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnBeginFall", (Action) (() => buff.TriggerEventListen(57))))
    },
    {
      BuffTriggerEventType.OnGround,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnGround", (Action) (() => buff.TriggerEventListen(5))))
    },
    {
      BuffTriggerEventType.OnBeginMove,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnBeginMove", (Action) (() => buff.TriggerEventListen(6))))
    },
    {
      BuffTriggerEventType.OnStopMove,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnStopMove", (Action) (() => buff.TriggerEventListen(7))))
    },
    {
      BuffTriggerEventType.OnStopMoveAndOnGround,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnStopMoveAndOnGround", (Action) (() => buff.TriggerEventListen(9))))
    },
    {
      BuffTriggerEventType.OnDeath,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnDeath", (Action) (() => buff.TriggerEventListen(11))))
    },
    {
      BuffTriggerEventType.OnFocusStateEnter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnAimFocusEnter", (Action) (() => buff.TriggerEventListen(17))))
    },
    {
      BuffTriggerEventType.OnFocusStateStay,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnAimFocusStay", (Action) (() => buff.TriggerEventListen(18))))
    },
    {
      BuffTriggerEventType.OnFocusStateExit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnAimFocusExit", (Action) (() => buff.TriggerEventListen(19))))
    },
    {
      BuffTriggerEventType.OnShiftGear,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnShiftGear", (Action) (() => buff.TriggerEventListen(89))))
    },
    {
      BuffTriggerEventType.OnAimLockEnter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnAimLockEnter", (Action) (() => buff.TriggerEventListen(20))))
    },
    {
      BuffTriggerEventType.OnAimLockStay,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnAimLockStay", (Action) (() => buff.TriggerEventListen(21))))
    },
    {
      BuffTriggerEventType.OnAimLockExit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnAimLockExit", (Action) (() => buff.TriggerEventListen(22))))
    },
    {
      BuffTriggerEventType.OnJumpButtonDown,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnJumpButtonDown", (Action) (() => buff.TriggerEventListen(62))))
    },
    {
      BuffTriggerEventType.OnJumpButtonUp,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnJumpButtonUp", (Action) (() => buff.TriggerEventListen(63 /*0x3F*/))))
    },
    {
      BuffTriggerEventType.EnterNoAim,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "EnterNoAim", (Action) (() => buff.TriggerEventListen(66))))
    },
    {
      BuffTriggerEventType.ExitNoAim,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "ExitNoAim", (Action) (() => buff.TriggerEventListen(67))))
    },
    {
      BuffTriggerEventType.EnterAim,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "EnterAim", (Action) (() => buff.TriggerEventListen(68))))
    },
    {
      BuffTriggerEventType.ExitAim,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "Exit", (Action) (() => buff.TriggerEventListen(69))))
    },
    {
      BuffTriggerEventType.OnCharacterChangeWeapon,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "ChangeWeapon", (Action) (() => buff.TriggerEventListen(87))))
    },
    {
      BuffTriggerEventType.AfterDamageFrame,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "AfterDamageFrame", (Action) (() => buff.TriggerEventListen(88))))
    },
    {
      BuffTriggerEventType.EnterRunningState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "EnterRunningState", (Action) (() => buff.TriggerEventListen(70))))
    },
    {
      BuffTriggerEventType.ExitRunningState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "ExitRunningState", (Action) (() => buff.TriggerEventListen(71))))
    },
    {
      BuffTriggerEventType.EnterFlyState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "EnterFlyState", (Action) (() => buff.TriggerEventListen(72))))
    },
    {
      BuffTriggerEventType.ExitFlyState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "ExitFlyState", (Action) (() => buff.TriggerEventListen(73))))
    },
    {
      BuffTriggerEventType.OnUnitBornAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnUnitBornAfter", (Action) (() => buff.TriggerEventListen(77))))
    },
    {
      BuffTriggerEventType.OnBeUnitDestroy,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnBeUnitDestroy", (Action) (() => buff.TriggerEventListen(92))))
    },
    {
      BuffTriggerEventType.OnModBuffChange,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnModBuffChange", (Action) (() => buff.TriggerEventListen(78))))
    },
    {
      BuffTriggerEventType.OnQuestUniversalEvent1,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "QuestBuffUniversalEvent1", (Action) (() => buff.TriggerEventListen(82))))
    },
    {
      BuffTriggerEventType.OnQuestUniversalEvent2,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "QuestBuffUniversalEvent2", (Action) (() => buff.TriggerEventListen(83))))
    },
    {
      BuffTriggerEventType.OnQuestUniversalEvent3,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "QuestBuffUniversalEvent3", (Action) (() => buff.TriggerEventListen(84))))
    },
    {
      BuffTriggerEventType.BeginDialog,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "BeginDialog", (Action) (() => buff.TriggerEventListen(96 /*0x60*/))))
    },
    {
      BuffTriggerEventType.EndDialog,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "EndDialog", (Action) (() => buff.TriggerEventListen(97))))
    },
    {
      BuffTriggerEventType.OnHitOtherBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "OnHitOtherBefore", new Action<DamageProcessInfo>(buff.OnHitOtherBeforeEventFunc)))
    },
    {
      BuffTriggerEventType.OnHitOther,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "OnHitOther", new Action<DamageProcessInfo>(buff.OnHitOtherEventFunc)))
    },
    {
      BuffTriggerEventType.OnHitOtherAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "OnHitOtherAfter", new Action<DamageProcessInfo>(buff.OnHitOtherAfterEventFunc)))
    },
    {
      BuffTriggerEventType.OnHit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "OnHit", new Action<DamageProcessInfo>(buff.OnHitEventFunc)))
    },
    {
      BuffTriggerEventType.OnHitAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "OnHitAfter", new Action<DamageProcessInfo>(buff.OnHitAfterEventFunc)))
    },
    {
      BuffTriggerEventType.CalculateGiveDamageBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "CalculateGiveDamageBefore", new Action<DamageProcessInfo>(buff.CalculateDamageBeforeEventFunc)))
    },
    {
      BuffTriggerEventType.CalculateBeGiveDamageBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "CalculateBeGiveDamageBefore", new Action<DamageProcessInfo>(buff.CalculateBeDamageBeforeEventFunc)))
    },
    {
      BuffTriggerEventType.CalculateGiveDamageAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "CalculateGiveDamageAfter", new Action<DamageProcessInfo>(buff.CalculateDamageAfterEventFunc)))
    },
    {
      BuffTriggerEventType.CalculateBeGiveDamageAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "CalculateBeGiveDamageAfter", new Action<DamageProcessInfo>(buff.CalculateBeDamageAfterEventFunc)))
    },
    {
      BuffTriggerEventType.OnKillOtherBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "OnKillOtherBefore", new Action<DamageProcessInfo>(buff.OnKillOtherBeforeEventFunc)))
    },
    {
      BuffTriggerEventType.OnKillOther,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>((object) buff.Target, "OnKillOther", new Action<DamageProcessInfo>(buff.OnKillOtherEventFunc)))
    },
    {
      BuffTriggerEventType.OnInteract,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) buff.Target, "OnInteract", new Action<EntityUnit>(buff.OnInteractEventFunc)))
    },
    {
      BuffTriggerEventType.OnInteractEnd,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) buff.Target, "OnInteractEnd", new Action<EntityUnit>(buff.OnInteractEndEventFunc)))
    },
    {
      BuffTriggerEventType.OnSkillStart,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillStart", new Action<SkillUnitBase>(buff.OnSkillStartFunc)))
    },
    {
      BuffTriggerEventType.OnSkillCreateEntityBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillCreateEntityBefore", new Action<SkillUnitBase>(buff.OnSkillCreateEntityBeforeFunc)))
    },
    {
      BuffTriggerEventType.OnSkillCreateEntityAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillCreateEntityAfter", new Action<SkillUnitBase>(buff.OnSkillCreateEntityAfterFunc)))
    },
    {
      BuffTriggerEventType.OnSkillStartCoolDown,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillStartCoolDown", new Action<SkillUnitBase>(buff.OnSkillStartCoolDownFunc)))
    },
    {
      BuffTriggerEventType.OnSkillEndCoolDown,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillEndCoolDown", new Action<SkillUnitBase>(buff.OnSkillEndCoolDownFunc)))
    },
    {
      BuffTriggerEventType.OnSkillComplete,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillComplete", new Action<SkillUnitBase>(buff.OnSkillCompleteFunc)))
    },
    {
      BuffTriggerEventType.OnSkillEnergyCost,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase, float>((object) buff.Target, "OnSkillEnergyCost", new Action<SkillUnitBase, float>(buff.OnSkillEnergyCost)))
    },
    {
      BuffTriggerEventType.OnSkillN2Start,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillN2Start", new Action<SkillUnitBase>(buff.OnSkillN2StartFunc)))
    },
    {
      BuffTriggerEventType.OnSkillN2Update,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillN2Update", new Action<SkillUnitBase>(buff.OnSkillN2UpdateFunc)))
    },
    {
      BuffTriggerEventType.OnSkillN2Stop,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillN2Stop", new Action<SkillUnitBase>(buff.OnSkillN2StopFunc)))
    },
    {
      BuffTriggerEventType.AfterAddBuff,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>((object) buff.Target, "AfterAddBuff", new Action<BuffUnit>(buff.AfterAddBuffFunc)))
    },
    {
      BuffTriggerEventType.OnRemoveBuff,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>((object) buff.Target, "OnRemoveBuff", new Action<BuffUnit>(buff.OnRemoveBuffFunc)))
    },
    {
      BuffTriggerEventType.AfterRemoveBuff,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>((object) buff.Target, "AfterRemoveBuff", new Action<BuffUnit>(buff.AfterRemoveBuffFunc)))
    },
    {
      BuffTriggerEventType.AfterAddBuffOther,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<BuffUnit>((object) buff.Target, "AfterAddBuffOther", new Action<BuffUnit>(buff.AfterAddBuffOtherFunc)))
    },
    {
      BuffTriggerEventType.AddDotBuff,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<DotInfo, ElementFlag>((object) buff.Target, "AddDotBuff", new Action<DotInfo, ElementFlag>(buff.OnAddDotBuffFunc)))
    },
    {
      BuffTriggerEventType.OnBeforeCreateEntities,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<EntityMetaInfo, EntityComposer, EntityUnit[]>((object) buff.Target, "OnBeforeCreateEntities", new Action<EntityMetaInfo, EntityComposer, EntityUnit[]>(buff.OnBeforeCreateEntitiesFunc)))
    },
    {
      BuffTriggerEventType.OnDestroyEntities,
      (Action<BuffUnit>) (buff =>
      {
        if (Singleton<EnvironmentManager>.instance.Environment == null)
          return;
        Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) Singleton<EnvironmentManager>.instance.Environment, "OnEntityDestroy", new Action<EntityUnit>(buff.OnDestroyEntityFunc));
      })
    },
    {
      BuffTriggerEventType.OnEntityInvalid,
      (Action<BuffUnit>) (buff =>
      {
        if (Singleton<EnvironmentManager>.instance.Environment == null)
          return;
        Opsive.Shared.Events.EventHandler.RegisterEvent<EntityUnit>((object) Singleton<EnvironmentManager>.instance.Environment, "OnEntityInvalid", new Action<EntityUnit>(buff.OnEntityInvalidFunc));
      })
    },
    {
      BuffTriggerEventType.OnHitAttachPoint,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<BeAttachPointUnit>((object) buff.Target, "OnHitAttachPoint", new Action<BeAttachPointUnit>(buff.OnHitWeaknessesEventFunc)))
    },
    {
      BuffTriggerEventType.OnBreakAttachPoint,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<BeAttachPointUnit>((object) buff.Target, "OnBreakAttachPoint", new Action<BeAttachPointUnit>(buff.OnBreakAttachPointFunc)))
    },
    {
      BuffTriggerEventType.OnBreakOtherAttachPoint,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<BeAttachPointUnit>((object) buff.Target, "OnBreakOtherAttachPoint", new Action<BeAttachPointUnit>(buff.OnBreakOtherAttachPointFunc)))
    },
    {
      BuffTriggerEventType.OnShowOrHideAttachPoint,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<BeAttachPointUnit, bool>((object) buff.Target, "OnShowOrHideAttachPoint", new Action<BeAttachPointUnit, bool>(buff.OnShowOrHideWeaknessEventFunc)))
    },
    {
      BuffTriggerEventType.OnBeginReload,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) buff.Target, "OnBeginReload", new Action<int>(buff.OnBeginReloadFunc)))
    },
    {
      BuffTriggerEventType.OnReloading,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) buff.Target, "OnReloading", new Action<int>(buff.OnReloadingFunc)))
    },
    {
      BuffTriggerEventType.OnReloadComplete,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) buff.Target, "OnReloadComplete", new Action<int>(buff.OnReloadCompleteFunc)))
    },
    {
      BuffTriggerEventType.OnCharacterEnterRoom,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<int>("EnterRoom", new Action<int>(buff.OnCharacterEnterRoomFunc)))
    },
    {
      BuffTriggerEventType.OnCharacterLoginBattleImmediately,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit>("OnCharacterLoginBattleImmediately", new Action<CharacterUnit>(buff.OnCharacterLoginBattleImmediately)))
    },
    {
      BuffTriggerEventType.OnCharacterExitBattleImmediately,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit>("OnCharacterLoginBattleImmediately", new Action<CharacterUnit>(buff.OnCharacterExitBattleImmediately)))
    },
    {
      BuffTriggerEventType.CrushOtherShield,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) buff.Target, "OnCrushOtherShield", new Action<BeUnit>(buff.OnCrushOtherShiele)))
    },
    {
      BuffTriggerEventType.ShieldBeHit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff, "OnShieldBeHit", new Action(buff.OnShieldBeHitFunc)))
    },
    {
      BuffTriggerEventType.ShieldBeCrush,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff, "OnShieldBeCrush", new Action(buff.OnShieldBeCrushFunc)))
    },
    {
      BuffTriggerEventType.AllShieldBeHit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnAllShieldBeHit", new Action(buff.OnAllShieldBeHitFunc)))
    },
    {
      BuffTriggerEventType.SelfShieldBeCrush,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnSelfShieldBeCrush", new Action(buff.OnSelfShieldBeCrushFunc)))
    },
    {
      BuffTriggerEventType.ShieldBeRmv,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff, "OnShieldBeRmv", new Action(buff.OnShieldBeRmvFunc)))
    },
    {
      BuffTriggerEventType.OnEnterFightState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase>("UIRoomStateEvent", new Action<RoomBase>(buff.EnterOrExitFightFunc)))
    },
    {
      BuffTriggerEventType.OnExitFightState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase>("UIRoomStateEvent", new Action<RoomBase>(buff.EnterOrExitFightFunc)))
    },
    {
      BuffTriggerEventType.OnAttrValueChange,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) buff.Target, "OnAttrValueChange", new Action<int, float, float>(buff.OnAttrValueChange)))
    },
    {
      BuffTriggerEventType.OnResurrect,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnResurrect", new Action(buff.OnResurrect)))
    },
    {
      BuffTriggerEventType.BuffAnimationEvent,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) buff.Target, "BuffAnimationEvent", new Action<int, int>(buff.OnAnimationEvent)))
    }
  };
  public static readonly Dictionary<BuffTriggerEventType, Action<BuffUnit>> _globalEventRegistrars = new Dictionary<BuffTriggerEventType, Action<BuffUnit>>()
  {
    {
      BuffTriggerEventType.OnAlliedUnitCreate,
      (Action<BuffUnit>) (buff => buff.RegisterGlobalEvent(BuffTriggerEventType.OnAlliedUnitCreate))
    },
    {
      BuffTriggerEventType.OnGameGlobalTimeScale,
      (Action<BuffUnit>) (buff => buff.RegisterGlobalEvent(BuffTriggerEventType.OnGameGlobalTimeScale))
    },
    {
      BuffTriggerEventType.FightEnd,
      (Action<BuffUnit>) (buff => buff.RegisterGlobalEvent(BuffTriggerEventType.FightEnd))
    },
    {
      BuffTriggerEventType.GameFight,
      (Action<BuffUnit>) (buff =>
      {
        buff.RegisterGlobalEvent(BuffTriggerEventType.GameFight);
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) buff.Target, "OnTrainingCharacterExitBattle", new Action(BuffUnit.OnGlobalGameStart));
      })
    }
  };
  public static readonly Dictionary<BuffTriggerEventType, Action<BuffUnit>> _eventUnregistrars = new Dictionary<BuffTriggerEventType, Action<BuffUnit>>()
  {
    {
      BuffTriggerEventType.OnResurgenceStart,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnResurgenceStart", (Action) (() => buff.TriggerEventListen(79))))
    },
    {
      BuffTriggerEventType.OnResurgenceComplete,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnResurgenceComplete", (Action) (() => buff.TriggerEventListen(37))))
    },
    {
      BuffTriggerEventType.OnCharaExitBattle,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnCharacterExitBattle", (Action) (() => buff.TriggerEventListen(42))))
    },
    {
      BuffTriggerEventType.OnCharaLoginBattle,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnCharacterLoginBattle", (Action) (() => buff.TriggerEventListen(43))))
    },
    {
      BuffTriggerEventType.OnBeginJump,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnBeginJump", (Action) (() => buff.TriggerEventListen(3))))
    },
    {
      BuffTriggerEventType.OnBeginRepeatedJump,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnBeginRepeatedJump", (Action) (() => buff.TriggerEventListen(80 /*0x50*/))))
    },
    {
      BuffTriggerEventType.OnRepeatedJump,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnRepeatedJump", (Action) (() => buff.TriggerEventListen(81))))
    },
    {
      BuffTriggerEventType.OnBeginFalter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnBeginFalter", (Action) (() => buff.TriggerEventListen(59))))
    },
    {
      BuffTriggerEventType.OnEnemyBeginFalter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnEnemyBeginFalter", (Action) (() => buff.TriggerEventListen(60))))
    },
    {
      BuffTriggerEventType.OnFalterEnd,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnFalterEnd", (Action) (() => buff.TriggerEventListen(61))))
    },
    {
      BuffTriggerEventType.OnBeginInTheAir,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnBeginInTheAir", (Action) (() => buff.TriggerEventListen(4))))
    },
    {
      BuffTriggerEventType.OnBeginFall,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnBeginFall", (Action) (() => buff.TriggerEventListen(57))))
    },
    {
      BuffTriggerEventType.OnGround,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnGround", (Action) (() => buff.TriggerEventListen(5))))
    },
    {
      BuffTriggerEventType.OnBeginMove,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnBeginMove", (Action) (() => buff.TriggerEventListen(6))))
    },
    {
      BuffTriggerEventType.OnStopMove,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnStopMove", (Action) (() => buff.TriggerEventListen(7))))
    },
    {
      BuffTriggerEventType.OnStopMoveAndOnGround,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnStopMoveAndOnGround", (Action) (() => buff.TriggerEventListen(9))))
    },
    {
      BuffTriggerEventType.OnDeath,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnDeath", (Action) (() => buff.TriggerEventListen(11))))
    },
    {
      BuffTriggerEventType.OnFocusStateEnter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnAimFocusEnter", (Action) (() => buff.TriggerEventListen(17))))
    },
    {
      BuffTriggerEventType.OnFocusStateStay,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnAimFocusStay", (Action) (() => buff.TriggerEventListen(18))))
    },
    {
      BuffTriggerEventType.OnFocusStateExit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnAimFocusExit", (Action) (() => buff.TriggerEventListen(19))))
    },
    {
      BuffTriggerEventType.OnShiftGear,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnShiftGear", (Action) (() => buff.TriggerEventListen(89))))
    },
    {
      BuffTriggerEventType.OnAimLockEnter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnAimLockEnter", (Action) (() => buff.TriggerEventListen(20))))
    },
    {
      BuffTriggerEventType.OnAimLockStay,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnAimLockStay", (Action) (() => buff.TriggerEventListen(21))))
    },
    {
      BuffTriggerEventType.OnAimLockExit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnAimLockExit", (Action) (() => buff.TriggerEventListen(22))))
    },
    {
      BuffTriggerEventType.OnJumpButtonDown,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnJumpButtonDown", (Action) (() => buff.TriggerEventListen(62))))
    },
    {
      BuffTriggerEventType.OnJumpButtonUp,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnJumpButtonUp", (Action) (() => buff.TriggerEventListen(63 /*0x3F*/))))
    },
    {
      BuffTriggerEventType.EnterNoAim,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "EnterNoAim", (Action) (() => buff.TriggerEventListen(66))))
    },
    {
      BuffTriggerEventType.ExitNoAim,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "ExitNoAim", (Action) (() => buff.TriggerEventListen(67))))
    },
    {
      BuffTriggerEventType.EnterAim,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "EnterAim", (Action) (() => buff.TriggerEventListen(68))))
    },
    {
      BuffTriggerEventType.ExitAim,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "Exit", (Action) (() => buff.TriggerEventListen(69))))
    },
    {
      BuffTriggerEventType.OnCharacterChangeWeapon,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "ChangeWeapon", (Action) (() => buff.TriggerEventListen(87))))
    },
    {
      BuffTriggerEventType.AfterDamageFrame,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "AfterDamageFrame", (Action) (() => buff.TriggerEventListen(88))))
    },
    {
      BuffTriggerEventType.EnterRunningState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "EnterRunningState", (Action) (() => buff.TriggerEventListen(70))))
    },
    {
      BuffTriggerEventType.ExitRunningState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "ExitRunningState", (Action) (() => buff.TriggerEventListen(71))))
    },
    {
      BuffTriggerEventType.EnterFlyState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "EnterFlyState", (Action) (() => buff.TriggerEventListen(72))))
    },
    {
      BuffTriggerEventType.ExitFlyState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "ExitFlyState", (Action) (() => buff.TriggerEventListen(73))))
    },
    {
      BuffTriggerEventType.OnUnitBornAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnUnitBornAfter", (Action) (() => buff.TriggerEventListen(77))))
    },
    {
      BuffTriggerEventType.OnBeUnitDestroy,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnBeUnitDestroy", (Action) (() => buff.TriggerEventListen(92))))
    },
    {
      BuffTriggerEventType.OnModBuffChange,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnModBuffChange", (Action) (() => buff.TriggerEventListen(78))))
    },
    {
      BuffTriggerEventType.OnQuestUniversalEvent1,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "QuestBuffUniversalEvent1", (Action) (() => buff.TriggerEventListen(82))))
    },
    {
      BuffTriggerEventType.OnQuestUniversalEvent2,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "QuestBuffUniversalEvent2", (Action) (() => buff.TriggerEventListen(83))))
    },
    {
      BuffTriggerEventType.OnQuestUniversalEvent3,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "QuestBuffUniversalEvent3", (Action) (() => buff.TriggerEventListen(84))))
    },
    {
      BuffTriggerEventType.BeginDialog,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "BeginDialog", (Action) (() => buff.TriggerEventListen(96 /*0x60*/))))
    },
    {
      BuffTriggerEventType.EndDialog,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "EndDialog", (Action) (() => buff.TriggerEventListen(97))))
    },
    {
      BuffTriggerEventType.OnHitOther,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "OnHitOther", new Action<DamageProcessInfo>(buff.OnHitOtherEventFunc)))
    },
    {
      BuffTriggerEventType.OnHitOtherBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "OnHitOtherBefore", new Action<DamageProcessInfo>(buff.OnHitOtherBeforeEventFunc)))
    },
    {
      BuffTriggerEventType.OnHitOtherAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "OnHitOtherAfter", new Action<DamageProcessInfo>(buff.OnHitOtherAfterEventFunc)))
    },
    {
      BuffTriggerEventType.OnHit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "OnHit", new Action<DamageProcessInfo>(buff.OnHitEventFunc)))
    },
    {
      BuffTriggerEventType.OnHitAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "OnHitAfter", new Action<DamageProcessInfo>(buff.OnHitAfterEventFunc)))
    },
    {
      BuffTriggerEventType.CalculateGiveDamageBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "CalculateGiveDamageBefore", new Action<DamageProcessInfo>(buff.CalculateDamageBeforeEventFunc)))
    },
    {
      BuffTriggerEventType.CalculateGiveDamageAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "CalculateGiveDamageAfter", new Action<DamageProcessInfo>(buff.CalculateDamageAfterEventFunc)))
    },
    {
      BuffTriggerEventType.CalculateBeGiveDamageBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "CalculateBeGiveDamageBefore", new Action<DamageProcessInfo>(buff.CalculateBeDamageBeforeEventFunc)))
    },
    {
      BuffTriggerEventType.CalculateBeGiveDamageAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "CalculateBeGiveDamageAfter", new Action<DamageProcessInfo>(buff.CalculateBeDamageAfterEventFunc)))
    },
    {
      BuffTriggerEventType.OnKillOtherBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "OnKillOtherBefore", new Action<DamageProcessInfo>(buff.OnKillOtherBeforeEventFunc)))
    },
    {
      BuffTriggerEventType.OnKillOther,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>((object) buff.Target, "OnKillOther", new Action<DamageProcessInfo>(buff.OnKillOtherEventFunc)))
    },
    {
      BuffTriggerEventType.OnInteract,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>((object) buff.Target, "OnInteract", new Action<EntityUnit>(buff.OnInteractEventFunc)))
    },
    {
      BuffTriggerEventType.OnInteractEnd,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>((object) buff.Target, "OnInteractEnd", new Action<EntityUnit>(buff.OnInteractEndEventFunc)))
    },
    {
      BuffTriggerEventType.OnSkillStart,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillStart", new Action<SkillUnitBase>(buff.OnSkillStartFunc)))
    },
    {
      BuffTriggerEventType.OnSkillCreateEntityBefore,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillCreateEntityBefore", new Action<SkillUnitBase>(buff.OnSkillCreateEntityBeforeFunc)))
    },
    {
      BuffTriggerEventType.OnSkillCreateEntityAfter,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillCreateEntityAfter", new Action<SkillUnitBase>(buff.OnSkillCreateEntityAfterFunc)))
    },
    {
      BuffTriggerEventType.OnSkillStartCoolDown,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillStartCoolDown", new Action<SkillUnitBase>(buff.OnSkillStartCoolDownFunc)))
    },
    {
      BuffTriggerEventType.OnSkillEndCoolDown,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillEndCoolDown", new Action<SkillUnitBase>(buff.OnSkillEndCoolDownFunc)))
    },
    {
      BuffTriggerEventType.OnSkillComplete,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillComplete", new Action<SkillUnitBase>(buff.OnSkillCompleteFunc)))
    },
    {
      BuffTriggerEventType.OnSkillEnergyCost,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase, float>((object) buff.Target, "OnSkillEnergyCost", new Action<SkillUnitBase, float>(buff.OnSkillEnergyCost)))
    },
    {
      BuffTriggerEventType.AfterAddBuff,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>((object) buff.Target, "AfterAddBuff", new Action<BuffUnit>(buff.AfterAddBuffFunc)))
    },
    {
      BuffTriggerEventType.OnRemoveBuff,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>((object) buff.Target, "OnRemoveBuff", new Action<BuffUnit>(buff.OnRemoveBuffFunc)))
    },
    {
      BuffTriggerEventType.AfterRemoveBuff,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>((object) buff.Target, "AfterRemoveBuff", new Action<BuffUnit>(buff.AfterRemoveBuffFunc)))
    },
    {
      BuffTriggerEventType.AfterAddBuffOther,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<BuffUnit>((object) buff.Target, "AfterAddBuffOther", new Action<BuffUnit>(buff.AfterAddBuffOtherFunc)))
    },
    {
      BuffTriggerEventType.AddDotBuff,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<DotInfo, ElementFlag>((object) buff.Target, "AddDotBuff", new Action<DotInfo, ElementFlag>(buff.OnAddDotBuffFunc)))
    },
    {
      BuffTriggerEventType.OnBeforeCreateEntities,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityMetaInfo, EntityComposer, EntityUnit[]>((object) buff.Target, "OnBeforeCreateEntities", new Action<EntityMetaInfo, EntityComposer, EntityUnit[]>(buff.OnBeforeCreateEntitiesFunc)))
    },
    {
      BuffTriggerEventType.OnDestroyEntities,
      (Action<BuffUnit>) (buff =>
      {
        if (Singleton<EnvironmentManager>.instance.Environment == null)
          return;
        Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>((object) Singleton<EnvironmentManager>.instance.Environment, "OnEntityDestroy", new Action<EntityUnit>(buff.OnDestroyEntityFunc));
      })
    },
    {
      BuffTriggerEventType.OnEntityInvalid,
      (Action<BuffUnit>) (buff =>
      {
        if (Singleton<EnvironmentManager>.instance.Environment == null)
          return;
        Opsive.Shared.Events.EventHandler.UnregisterEvent<EntityUnit>((object) Singleton<EnvironmentManager>.instance.Environment, "OnEntityInvalid", new Action<EntityUnit>(buff.OnEntityInvalidFunc));
      })
    },
    {
      BuffTriggerEventType.OnBreakAttachPoint,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit>((object) buff.Target, "OnBreakAttachPoint", new Action<BeAttachPointUnit>(buff.OnBreakAttachPointFunc)))
    },
    {
      BuffTriggerEventType.OnBreakOtherAttachPoint,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit>((object) buff.Target, "OnBreakOtherAttachPoint", new Action<BeAttachPointUnit>(buff.OnBreakOtherAttachPointFunc)))
    },
    {
      BuffTriggerEventType.OnShowOrHideAttachPoint,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit, bool>((object) buff.Target, "OnShowOrHideAttachPoint", new Action<BeAttachPointUnit, bool>(buff.OnShowOrHideWeaknessEventFunc)))
    },
    {
      BuffTriggerEventType.OnHitAttachPoint,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit>((object) buff.Target, "OnHitAttachPoint", new Action<BeAttachPointUnit>(buff.OnHitWeaknessesEventFunc)))
    },
    {
      BuffTriggerEventType.OnBeginReload,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) buff.Target, "OnBeginReload", new Action<int>(buff.OnBeginReloadFunc)))
    },
    {
      BuffTriggerEventType.OnReloading,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) buff.Target, "OnReloading", new Action<int>(buff.OnReloadingFunc)))
    },
    {
      BuffTriggerEventType.OnReloadComplete,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) buff.Target, "OnReloadComplete", new Action<int>(buff.OnReloadCompleteFunc)))
    },
    {
      BuffTriggerEventType.OnCharacterEnterRoom,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("EnterRoom", new Action<int>(buff.OnCharacterEnterRoomFunc)))
    },
    {
      BuffTriggerEventType.OnCharacterLoginBattleImmediately,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterUnit>("OnCharacterLoginBattleImmediately", new Action<CharacterUnit>(buff.OnCharacterLoginBattleImmediately)))
    },
    {
      BuffTriggerEventType.OnCharacterExitBattleImmediately,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterUnit>("OnCharacterLoginBattleImmediately", new Action<CharacterUnit>(buff.OnCharacterExitBattleImmediately)))
    },
    {
      BuffTriggerEventType.OnSkillN2Start,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillN2Start", new Action<SkillUnitBase>(buff.OnSkillN2StartFunc)))
    },
    {
      BuffTriggerEventType.OnSkillN2Update,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillN2Update", new Action<SkillUnitBase>(buff.OnSkillN2UpdateFunc)))
    },
    {
      BuffTriggerEventType.OnSkillN2Stop,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) buff.Target, "OnSkillN2Stop", new Action<SkillUnitBase>(buff.OnSkillN2StopFunc)))
    },
    {
      BuffTriggerEventType.CrushOtherShield,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) buff.Target, "OnCrushOtherShield", new Action<BeUnit>(buff.OnCrushOtherShiele)))
    },
    {
      BuffTriggerEventType.ShieldBeHit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff, "OnShieldBeHit", new Action(buff.OnShieldBeHitFunc)))
    },
    {
      BuffTriggerEventType.ShieldBeCrush,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff, "OnShieldBeCrush", new Action(buff.OnShieldBeCrushFunc)))
    },
    {
      BuffTriggerEventType.AllShieldBeHit,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnAllShieldBeHit", new Action(buff.OnAllShieldBeHitFunc)))
    },
    {
      BuffTriggerEventType.SelfShieldBeCrush,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnSelfShieldBeCrush", new Action(buff.OnSelfShieldBeCrushFunc)))
    },
    {
      BuffTriggerEventType.ShieldBeRmv,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff, "OnShieldBeRmv", new Action(buff.OnShieldBeRmvFunc)))
    },
    {
      BuffTriggerEventType.OnEnterFightState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase>("UIRoomStateEvent", new Action<RoomBase>(buff.EnterOrExitFightFunc)))
    },
    {
      BuffTriggerEventType.OnExitFightState,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase>("UIRoomStateEvent", new Action<RoomBase>(buff.EnterOrExitFightFunc)))
    },
    {
      BuffTriggerEventType.OnAttrValueChange,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) buff.Target, "OnAttrValueChange", new Action<int, float, float>(buff.OnAttrValueChange)))
    },
    {
      BuffTriggerEventType.OnResurrect,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent((object) buff.Target, "OnResurrect", new Action(buff.OnResurrect)))
    },
    {
      BuffTriggerEventType.BuffAnimationEvent,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) buff.Target, "BuffAnimationEvent", new Action<int, int>(buff.OnAnimationEvent)))
    }
  };
  public static readonly Dictionary<BuffTriggerEventType, Action<BuffUnit>> _globalEventUnregistrars = new Dictionary<BuffTriggerEventType, Action<BuffUnit>>()
  {
    {
      BuffTriggerEventType.OnAlliedUnitCreate,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<AlliedUnit>("OnAlliedUnitCreate", new Action<AlliedUnit>(buff.OnAlliedUnitCreate)))
    },
    {
      BuffTriggerEventType.OnGameGlobalTimeScale,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent("OnGameGlobalTimeScale", new Action(buff.OnGameGlobalTimeScale)))
    },
    {
      BuffTriggerEventType.FightEnd,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent<GameState>("GameStateChange", new Action<GameState>(buff.OnGameStateChange)))
    },
    {
      BuffTriggerEventType.GameFight,
      (Action<BuffUnit>) (buff => Opsive.Shared.Events.EventHandler.UnregisterEvent("GameStart", new Action(buff.OnGameStateChange)))
    }
  };

  public static int TriggerCount => 11;

  public static int SubTriggerCount => 105;

  public static BuffEventTriggerBase Acquire() => DataHelper.GetBuffEventTrigger();

  public void Release() => DataHelper.ReleaseBuffEventTrigger(this);

  public void AddTriggerEvent(int excelID, int iType, CondAndComp condAndComp)
  {
    this.GetOrCreateTriggerList(iType).Add(condAndComp);
    DataEventSubscriptionManager.SetBuffTriggerSubscription(excelID, iType, true);
  }

  public void Sub_AddTriggerEvent(int excelID, int iType, CondAndComp condAndComp)
  {
    this.GetOrCreateTriggerList(iType, true).Add(condAndComp);
    DataEventSubscriptionManager.SetBuffSubTriggerSubscription(excelID, iType, true);
  }

  public bool ContainsTrigger(int excelID, int iType)
  {
    return DataEventSubscriptionManager.GetBuffTriggerSubscription(excelID, iType);
  }

  public bool ContainsSubTrigger(int excelID, int iType)
  {
    return DataEventSubscriptionManager.GetBuffSubTriggerSubscription(excelID, iType);
  }

  public Dictionary<int, bool> GetBuffSubTriggerEvent(int excelID)
  {
    return DataEventSubscriptionManager.GetBuffSubTriggerEvent(excelID);
  }

  public bool TriggerEvent(BuffTriggerType eType, BuffUnit buffUnit)
  {
    int num = (int) eType;
    if (this.TriggerDic == null)
      return this.ProcessHelper(eType, buffUnit, num);
    if (!this.ContainsTrigger(buffUnit.ExcelID, num))
      return false;
    FastList<CondAndComp> self;
    if (!this.TriggerDic.TryGetValue(num, out self))
      return this.ProcessHelper(eType, buffUnit, num);
    self.Invoke((BaseUnit) buffUnit, ComponentType.Buff);
    return true;
  }

  private bool ProcessHelper(BuffTriggerType eType, BuffUnit buffUnit, int eventType)
  {
    EventTriggerBase buffHelper = DataHelper.GetBuffHelper(buffUnit.ExcelID);
    if (buffHelper == null || !this.ContainsTrigger(buffUnit.ExcelID, eventType))
      return false;
    FastList<CondAndComp> fastList = buffHelper.TriggerDic[eventType];
    if (fastList.Count == 0)
      return false;
    bool flag = false;
    CondAndComp[] items = fastList.Items;
    int count = fastList.Count;
    for (int index = 0; index < count; ++index)
    {
      CondAndComp condAndComp1 = items[index];
      if (condAndComp1 != null)
      {
        CondAndComp condAndComp2 = condAndComp1.Copy();
        this.AddTriggerEvent(buffUnit.ExcelID, (int) eType, condAndComp2);
        condAndComp2.OnConditionAwake(buffUnit.UID, (BaseUnit) buffUnit);
        flag |= condAndComp2.InvokeOnEnter((BaseUnit) buffUnit, ComponentType.Buff);
      }
    }
    return flag;
  }

  public void OnBuffRemove()
  {
    if (this.TriggerDic != null)
    {
      foreach (KeyValuePair<int, FastList<CondAndComp>> keyValuePair in this.TriggerDic)
      {
        for (int index = 0; index < keyValuePair.Value.Count; ++index)
          keyValuePair.Value.Items[index]?.OnExit();
      }
    }
    if (this.SubTriggerDic == null)
      return;
    foreach (KeyValuePair<int, FastList<CondAndComp>> keyValuePair in this.SubTriggerDic)
    {
      for (int index = 0; index < keyValuePair.Value.Count; ++index)
        keyValuePair.Value.Items[index]?.OnExit();
    }
  }

  public bool Sub_TriggerEvent(BuffTriggerEventType eType, BuffUnit buffUnit)
  {
    int num = (int) eType;
    if (this.SubTriggerDic == null)
      return this.ProgressSubTriggerEvent(eType, buffUnit, num);
    if (!this.ContainsSubTrigger(buffUnit.ExcelID, num))
      return false;
    FastList<CondAndComp> self;
    return !this.SubTriggerDic.TryGetValue(num, out self) ? this.ProgressSubTriggerEvent(eType, buffUnit, num) : self.Invoke((BaseUnit) buffUnit, ComponentType.Buff);
  }

  private bool ProgressSubTriggerEvent(BuffTriggerEventType eType, BuffUnit buffUnit, int iType)
  {
    EventTriggerBase buffHelper = DataHelper.GetBuffHelper(buffUnit.ExcelID);
    FastList<CondAndComp> fastList;
    if (buffHelper == null || !this.ContainsSubTrigger(buffUnit.ExcelID, iType) || !buffHelper.SubTriggerDic.TryGetValue(iType, out fastList) || fastList.Count == 0)
      return false;
    for (int index = 0; index < fastList.Count; ++index)
    {
      CondAndComp condAndComp1 = fastList.Items[index];
      if (condAndComp1 != null)
      {
        CondAndComp condAndComp2 = condAndComp1.Copy();
        this.Sub_AddTriggerEvent(buffUnit.ExcelID, (int) eType, condAndComp2);
        condAndComp2.OnConditionAwake(buffUnit.UID, (BaseUnit) buffUnit);
        condAndComp2.InvokeOnEnter((BaseUnit) buffUnit, ComponentType.Buff);
      }
    }
    return true;
  }
}
