// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TeamUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Input;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class TeamUnit : CharacterUnit
{
  private readonly Dictionary<AttributeType, int> dic = new Dictionary<AttributeType, int>()
  {
    {
      AttributeType.RevivalT1,
      0
    },
    {
      AttributeType.RevivalT2,
      1
    },
    {
      AttributeType.RevivalT3,
      2
    }
  };
  private SkillIndex[] SkillIndexArray = new SkillIndex[3]
  {
    SkillIndex.Skill_R1,
    SkillIndex.Skill_R2,
    SkillIndex.Skill_R3
  };
  public TeamStateFlag TeamStateFlag;

  public override float LocalTimeScale => 1f;

  public new CharacterObject beObject
  {
    get => (CharacterObject) Singleton<CharacterManager>.instance.CharacterObj;
  }

  public override void LateUpdate(float timer)
  {
  }

  public override void OnInit()
  {
    this.InitAttr();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) this, "OnAttrValueChange", new Action<int, float, float>((this).OnAttrValueChange));
  }

  public override void OnCreate()
  {
    this.StateInfo = UnitState.Ready;
    GameEventManager.AddGameEvent<GameEventSoundEffectTrigger>((BaseUnit) this);
    if (GameEntry.Procedure.CurrentProcedure is ProcedureCity)
      return;
    GameEventManager.AddGameEvent<GameEventTeamRecord>((BaseUnit) this);
    GameEventManager.AddGameEvent<GameEventAttackWarning3D>((BaseUnit) this);
    GameEventManager.AddGameEvent<GameEventBeHitEffect>((BaseUnit) this);
  }

  public override void OnDestroy()
  {
    this.UnregisterEvent();
    this.RemoveBuffAndGameEvent();
    this.DestroyAttr();
    this.DestroySkillAttr();
    this.StateInfo = UnitState.Destroyed;
  }

  private void UnregisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this, "OnAttrValueChange", new Action<int, float, float>((this).OnAttrValueChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float>((object) this, "EnergyChange_TeamQteSKill", new Action<int, float>(this.OnCharacterEnergyChange));
  }

  public override void Update(float timer)
  {
  }

  public override void InitAttr()
  {
    if (this.Attr == null)
    {
      this.Attr = (IBeUnitAttr) ReferencePool.Acquire<TeamAttr>();
      this.Attr.Initial((BeUnit) this);
    }
    if (this.SkillAttr == null)
      this.SkillAttr = (SkillAttr) new TeamSkillAttr();
    this.SkillAttr.Init((BeUnit) this);
    this.InitSkill();
  }

  public void UpdateTeamHp()
  {
    float num = 0.0f;
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.instance.GetAllUnit())
      num += characterUnit.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
    this.SetAttrValue(AttributeType.MaxHp, num);
    this.SetAttrValue(AttributeType.CurHp, num);
  }

  public void SetCurAttrHolder(BeUnit attrHolder)
  {
    if (!(this.Attr is TeamAttr attr))
      return;
    attr.SetCurAttrHolder(attrHolder);
  }

  protected override void InitSkill()
  {
    this.AllSkill = new HashSet<int>();
    this.InitSupportSkill();
    this.InitReplaceSkill();
    this.InitQTESkill();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float>((object) this, "EnergyChange_TeamQteSKill", new Action<int, float>(this.OnCharacterEnergyChange));
  }

  private IEnumerator OnCharacterEnergyChangeIE(int skillID, float curEnergy)
  {
    if (skillID != 0 && Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillID) != null)
    {
      bool btnDown = false;
      yield return (object) new WaitUntil(new Func<bool>(wait));
      btnDown = false;

      bool wait()
      {
        if (Singleton<CharacterManager>.GetInstance().Character == null || (UnityEngine.Object) Singleton<CharacterManager>.GetInstance().Character.beObject == (UnityEngine.Object) null)
          return true;
        PlayerInput playerInput = Singleton<CharacterManager>.GetInstance().Character.beObject.PlayerInput;
        if ((UnityEngine.Object) playerInput == (UnityEngine.Object) null)
          return true;
        if (playerInput.GetButton(skillID.ToString()))
          btnDown = true;
        return !btnDown || btnDown && playerInput.GetButtonUp(skillID.ToString());
      }
    }
  }

  private void OnCharacterEnergyChange(int skillID, float curEnergy)
  {
    GameEntry.Base.StartCoroutine(this.OnCharacterEnergyChangeIE(skillID, curEnergy));
  }

  private void InitReplaceSkill()
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      for (int index = 0; index < Singleton<TeamManager>.GetInstance().SkillRArray.Length; ++index)
      {
        int num = Singleton<TeamManager>.GetInstance().SkillRArray[index];
        if (num != 0)
        {
          MultiRSkill multiRskill = Singleton<SkillManager>.GetInstance().Create<MultiRSkill>(num, (BeUnit) this);
          multiRskill._characterUnit = Singleton<TeamManager>.GetInstance().AllCharacter[index];
          multiRskill.RuntimeType = TeamManager.Skill_R_Array[index];
          this.AddSkill(num);
        }
      }
    }
    else
    {
      for (int index = 0; index < Singleton<TeamManager>.GetInstance().SkillRArray.Length; ++index)
      {
        int num = Singleton<TeamManager>.GetInstance().SkillRArray[index];
        if (num != 0)
        {
          Singleton<SkillManager>.GetInstance().Create<RSKill>(num, (BeUnit) this).RuntimeType = TeamManager.Skill_R_Array[index];
          this.AddSkill(num);
        }
      }
    }
  }

  private void InitQTESkill()
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      for (int index = 0; index < Singleton<TeamManager>.GetInstance().SkillQTEArray.Length; ++index)
      {
        int skillQte = Singleton<TeamManager>.GetInstance().SkillQTEArray[index];
        if (skillQte != 0)
        {
          MultiQTESkill multiQteSkill = Singleton<SkillManager>.GetInstance().Create<MultiQTESkill>(skillQte, (BeUnit) this);
          multiQteSkill._characterUnit = Singleton<TeamManager>.GetInstance().AllCharacter[index];
          multiQteSkill.RuntimeType = TeamManager.Skill_R_Array[index];
          this.AddSkill(skillQte);
        }
      }
    }
    else
    {
      for (int index = 0; index < Singleton<TeamManager>.GetInstance().SkillQTEArray.Length; ++index)
      {
        int skillQte = Singleton<TeamManager>.GetInstance().SkillQTEArray[index];
        if (skillQte != 0)
        {
          Singleton<SkillManager>.GetInstance().Create<QteSkill>(skillQte, (BeUnit) this).RuntimeType = TeamManager.Skill_QTE[index];
          this.AddSkill(skillQte);
        }
      }
    }
  }

  private void AddSkill(int skillID)
  {
    this.AddSkillAttr(skillID);
    this.AllSkill.Add(skillID);
  }

  private void InitSupportSkill()
  {
    for (int index = 0; index < Singleton<TeamManager>.GetInstance().SkillTArray.Length; ++index)
    {
      int num = Singleton<TeamManager>.GetInstance().SkillTArray[index];
      if (num != 0)
      {
        Singleton<SkillManager>.GetInstance().Create<ExchangeSkill>(num, (BeUnit) this).RuntimeType = TeamManager.Skill_T_Array[index];
        this.AddSkill(num);
      }
    }
  }

  public void ReplaceSkill<T>(SkillIndex skillIndex, int skillID) where T : SkillUnitBase, new()
  {
    Singleton<SkillManager>.GetInstance().Create<T>(skillID, (BeUnit) this).RuntimeType = skillIndex;
    this.AddSkill(skillID);
  }

  public List<SkillUnitBase> GetAllSkillUnit()
  {
    List<SkillUnitBase> allSkillUnit = new List<SkillUnitBase>();
    foreach (int id in this.AllSkill)
    {
      SkillUnitBase outSkillUnit;
      Singleton<SkillManager>.instance.TryGetSkill(id, (BeUnit) this, out outSkillUnit);
      if (outSkillUnit != null)
        allSkillUnit.Add(outSkillUnit);
    }
    return allSkillUnit;
  }

  protected override LuaBattleTargetEnum GetLuaEnumByType() => LuaBattleTargetEnum.Team;

  public override bool Resurrect()
  {
    if ((double) this.GetAttrValue(AttributeType.ResurrectCount, AttributeStateType.Final, false) <= 0.0)
      return false;
    CharacterUnit[] allCharacter = Singleton<TeamManager>.instance.AllCharacter;
    if (allCharacter == null || allCharacter.Length == 0)
      return false;
    int length = allCharacter.Length;
    bool flag1 = false;
    for (int index = 0; index < length; ++index)
    {
      bool flag2 = allCharacter[index].Resurrect();
      flag1 |= flag2;
    }
    if (flag1)
      this.AddAttrValue(AttributeType.ResurrectCount, -1f);
    return flag1;
  }
}
