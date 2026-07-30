// Decompiled with JetBrains decompiler
// Type: WheelManager2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.Runtime.GridBuild2;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class WheelManager2 : Singleton<WheelManager2>
{
  public static int LIMITCOUNT = 1;
  private List<SkillIndex> blockSkillBtns = new List<SkillIndex>();
  private List<SkillUnitBase> blockSkillAbility = new List<SkillUnitBase>();

  public BuildSelector gridSelector { get; private set; }

  public BuildStateType buildStateType => this.gridSelector.buildState;

  public override void Init()
  {
    base.Init();
    this.gridSelector = new BuildSelector();
  }

  public override void UnInit() => base.UnInit();

  public void WheelCreateTower(
    int alliedLevelID,
    ItemData itemData,
    CreateBeObjectSuccessCallback callBack = null)
  {
    AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(alliedLevelID);
    AlliedSht alliedSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedSht>(alliedLevelSht.AlliedID);
    this.BuildBefore();
    this.gridSelector.Enter(alliedSht.ShowModel, (Action<Vector3, Quaternion>) ((bornPos, rot) => this.CreateTower(alliedLevelID, itemData, bornPos, rot, callBack)), new Action(this.BuildOver));
  }

  public bool Remove(AlliedUnit alliedUnit)
  {
    ItemData towerUnitItemData = Singleton<LevelManager>.instance.GetTowerUnitItemData(alliedUnit);
    if (towerUnitItemData == null)
      return false;
    Singleton<FightDataManager>.instance.RemoveBuildTower(towerUnitItemData);
    alliedUnit.SetDead();
    return true;
  }

  private void CreateTower(
    int alliedLevelID,
    ItemData itemData,
    Vector3 bornPos,
    Quaternion rot,
    CreateBeObjectSuccessCallback callBack = null)
  {
    if (LuaCSharpBridgeUtil.GetWheelTowerBuildCount(itemData) >= WheelManager2.LIMITCOUNT)
    {
      LuaCSharpBridgeUtil.ShowTips($"超过最大炮塔数量{WheelManager2.LIMITCOUNT}", LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
    }
    else
    {
      AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(alliedLevelID);
      if (alliedLevelSht != null)
      {
        float techTreeAttribute = Singleton<LevelManager>.instance.GetAlliedUnitTechTreeAttribute(CampType.Tower, AttributeType.BattleSupStartTime);
        float battleSupStartTime = alliedLevelSht.BattleSupStartTime * (1f + techTreeAttribute);
        float[] startTimeLevelFix = Singleton<LevelManager>.instance.levelSht?.StartTimeLevelFix;
        if (startTimeLevelFix != null && 1 < startTimeLevelFix.Length && (double) startTimeLevelFix[1] != 0.0)
          battleSupStartTime = FormulaCalculate.GetFinalBattleSupStartTime(battleSupStartTime, startTimeLevelFix[1]);
        if (!GlobalConfig.instance.NoSkillCoolDown && (double) Singleton<FightDataManager>.instance.BattleTime < (double) battleSupStartTime / 1000.0)
        {
          LuaCSharpBridgeUtil.ShowTips("启动时间未到", LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
          return;
        }
        if (Singleton<TeamManager>.instance.IsSupportItemInCooldown(alliedLevelID))
        {
          LuaCSharpBridgeUtil.ShowTips("冷却中", LuaCSharpBridgeUtil.BattleToastTypeEnums.Default);
          return;
        }
      }
      Singleton<FightDataManager>.instance.WheelNewBuildTower(itemData);
      Singleton<LevelManager>.instance.SetTowerLevelData(alliedLevelID, itemData);
      QuestEvent.BuildTower();
      Singleton<AlliedManager>.instance.CreateTower(alliedLevelID, itemData, bornPos, rot, callBack);
    }
  }

  private void BuildBefore()
  {
    this.SetUIEnable(false);
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.WheelBuildWindow);
  }

  private void BuildOver()
  {
    this.SetUIEnable(true);
    GameEntry.Lua.CloseUIWindow(LuaWindowConfig.WheelBuildWindow);
  }

  private void SetUIEnable(bool beCanUse)
  {
    Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(SkillIndex.Skill_FocusState, beCanUse, SkillUIManager.ActiveControlFlag.Wheel);
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.instance.GetAllUnit())
    {
      if (characterUnit != null)
      {
        SkillAbility[] skillAbilities = characterUnit.GetSkillAbilities();
        characterUnit.beObject.SupportWheelAbility.Enabled = beCanUse;
        foreach (SkillAbility skillAbility in skillAbilities)
        {
          if (skillAbility.m_SkillIndex != SkillIndex.Skill_Jump && skillAbility.m_SkillIndex != SkillIndex.Move_Joystick && skillAbility.m_SkillIndex != SkillIndex.Skill_LookTrackpad && skillAbility.m_SkillIndex != SkillIndex.Skill_FocusGear)
          {
            GameObject btnUI;
            if (characterUnit == Singleton<CharacterManager>.instance.Character && !beCanUse && Singleton<SkillUIManager>.GetInstance().TryGetBtnObjBySkillIndex(skillAbility.m_SkillIndex, out btnUI) && btnUI.gameObject.activeSelf)
            {
              Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(skillAbility.m_SkillIndex, false, SkillUIManager.ActiveControlFlag.Wheel);
              this.blockSkillBtns.Add(skillAbility.m_SkillIndex);
            }
            if (!beCanUse)
            {
              skillAbility.RuntimeSkillUnit.AddFlag(SkillFlag.BlockSkill);
              this.blockSkillAbility.Add(skillAbility.RuntimeSkillUnit);
            }
          }
        }
      }
    }
    if (!beCanUse)
      return;
    foreach (SkillIndex blockSkillBtn in this.blockSkillBtns)
      Singleton<SkillUIManager>.GetInstance().SetBtnActiveByFlag(blockSkillBtn, true, SkillUIManager.ActiveControlFlag.Wheel);
    this.blockSkillBtns.Clear();
    foreach (ISkillFlag self in this.blockSkillAbility)
      self.RemoveFlag(SkillFlag.BlockSkill);
    this.blockSkillAbility.Clear();
  }

  public bool GetIsPCPlatform() => true;
}
