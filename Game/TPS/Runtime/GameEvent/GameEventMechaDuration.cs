// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventMechaDuration
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventMechaDuration : IGameEvent
{
  private CharacterUnit mechUnit;
  private float curDurationTimer;
  private CoroutineHandle _handle;
  private bool beginExitMech;
  private static readonly HashSet<int> s_Unlimited = new HashSet<int>();
  private static readonly Dictionary<int, float> s_Timers = new Dictionary<int, float>();
  private static readonly Dictionary<int, float> s_Limits = new Dictionary<int, float>();

  public override string GameEventTag => nameof (GameEventMechaDuration);

  private float BattleSupDuration
  {
    get
    {
      return this.mechUnit == null ? 30f : this.mechUnit.GetAttrValue(AttributeType.BattleSupDuration, AttributeStateType.Final, false) / 1000f;
    }
  }

  public static void SetUnlimited(int excelId, bool unlimited)
  {
    if (unlimited)
      GameEventMechaDuration.s_Unlimited.Add(excelId);
    else
      GameEventMechaDuration.s_Unlimited.Remove(excelId);
  }

  public static bool TryGetProgress(int excelId, out float timer, out float limit)
  {
    return GameEventMechaDuration.s_Timers.TryGetValue(excelId, out timer) & GameEventMechaDuration.s_Limits.TryGetValue(excelId, out limit);
  }

  public override void Init(BaseUnit baseUnit)
  {
    this.mechUnit = (CharacterUnit) baseUnit;
    base.Init(baseUnit);
    this.curDurationTimer = 0.0f;
    this._handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.Update));
    if (this.mechUnit != null)
    {
      GameEventMechaDuration.s_Limits[this.mechUnit.ExcelID] = GameEventMechaDuration.s_Unlimited.Contains(this.mechUnit.ExcelID) ? float.PositiveInfinity : this.BattleSupDuration;
      GameEventMechaDuration.s_Timers[this.mechUnit.ExcelID] = this.curDurationTimer;
    }
    float num = this.mechUnit != null ? this.mechUnit.GetAttrValue(AttributeType.BattleSupStartTime, AttributeStateType.Final, false) / 1000f : 30f;
    CharacterUnit mechUnit = this.mechUnit;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float>("SupportCd", mechUnit != null ? mechUnit.ExcelID : 0, num);
  }

  public override void UnInit()
  {
    Timing.KillCoroutines(this._handle);
    if (this.mechUnit != null)
    {
      GameEventMechaDuration.s_Timers.Remove(this.mechUnit.ExcelID);
      GameEventMechaDuration.s_Limits.Remove(this.mechUnit.ExcelID);
    }
    this.mechUnit = (CharacterUnit) null;
  }

  private void Update()
  {
    if (this.mechUnit == null || (UnityEngine.Object) this.mechUnit.beObject == (UnityEngine.Object) null)
      return;
    if (this.mechUnit.ExcelID == Singleton<CharacterManager>.GetInstance().characterID && !(Singleton<CharacterManager>.GetInstance().Character is TempCharacterUnit))
    {
      this.curDurationTimer += GameGlobalManager.GlobalDeltaTime;
      GameEventMechaDuration.s_Timers[this.mechUnit.ExcelID] = this.curDurationTimer;
      float num = GameEventMechaDuration.s_Unlimited.Contains(this.mechUnit.ExcelID) ? float.PositiveInfinity : this.BattleSupDuration;
      GameEventMechaDuration.s_Limits[this.mechUnit.ExcelID] = num;
      if ((double) this.curDurationTimer >= (double) num)
      {
        SkillAbility[] abilities = this.mechUnit.beObject.CharacterLocomotion.GetAbilities<SkillAbility>();
        this.mechUnit.AddState(StateFlag.BlockSkill);
        this.mechUnit.AddState(StateFlag.BlockShootSkill);
        this.beginExitMech = true;
        for (int index = 0; index < abilities.Length; ++index)
        {
          if (abilities[index].IsActive)
            return;
        }
        this.mechUnit.RemoveState(StateFlag.BlockShootSkill);
        this.mechUnit.RemoveState(StateFlag.BlockSkill);
        Singleton<TeamManager>.GetInstance().MechaExit();
        this.beginExitMech = false;
        this.curDurationTimer = 0.0f;
        GameEventMechaDuration.s_Timers[this.mechUnit.ExcelID] = this.curDurationTimer;
      }
      else
      {
        if (!this.beginExitMech)
          return;
        this.mechUnit.RemoveState(StateFlag.BlockShootSkill);
        this.mechUnit.RemoveState(StateFlag.BlockSkill);
        this.beginExitMech = false;
      }
    }
    else
    {
      this.curDurationTimer = 0.0f;
      if (this.mechUnit == null)
        return;
      GameEventMechaDuration.s_Timers[this.mechUnit.ExcelID] = this.curDurationTimer;
    }
  }
}
