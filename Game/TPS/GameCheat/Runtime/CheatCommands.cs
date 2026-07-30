// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.CheatCommands
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using CODEROR.Scripts.Battle.Multiplayer;
using CODEROR.Scripts.BeginnerGuidance;
using CODEROR.Scripts.SDKManager.Payment;
using CODEROR.Scripts.TestScripts;
using Frame.Render;
using Google.Protobuf;
using Guirao.UltimateTextDamage;
using JahroConsole;
using LitJson;
using MagicaCloth2;
using MEC;
using MyInk;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Input;
using Pathfinding;
using Protos;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.RunTime.Movement;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.Spawner;
using TPS.UI;
using TPS.Utility;
using TPSData;
using TPSFramework;
using UI.ThreeDimensional;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


using TeamManager = TPS.RunTime.TeamManager;

#nullable disable
namespace TPS.GameCheat.Runtime;

public class CheatCommands
{
  public static BeAIUnit _woodenBeUnit;
  public static CoroutineHandle _timer;
  private static int oldSkillID;
  private static int newSkillID;
  private static bool pauseGame;

  [JahroCommand("设置URP渲染缩放比例", "", "测试")]
  public static void SetRenderScale(float renderScale)
  {
    Singleton<URPRenderManager>.GetInstance().SetRenderScale(renderScale);
  }

  [JahroCommand("关闭所有maigicCloth", "", "测试")]
  public static void CloseMaigicCloth(bool active)
  {
    foreach (Component component in UnityEngine.Object.FindObjectsByType<MagicaCloth>(FindObjectsSortMode.None))
      component.gameObject.SetActive(active);
  }

  [JahroCommand("重置相机渲染层级为原始配置", "", "测试")]
  public static void ResetCameraLayers()
  {
    CameraManager instance = Singleton<CameraManager>.GetInstance();
    if (instance != null)
      instance.ResetCameraLayersToOriginal();
    else
      Debug.LogError((object) "CameraManager实例不存在");
  }

  [JahroCommand("排除角色层级渲染", "", "测试")]
  public static void ExcludeCharacterLayer()
  {
    CameraManager instance = Singleton<CameraManager>.GetInstance();
    if (instance == null)
      return;
    int layerMask = instance.GetMainCameraLayers() & ~(1 << LayerManager.Character | 1 << LayerManager.SubCharacter);
    instance.SetMainCameraLayers(layerMask);
    Debug.Log((object) $"已排除角色层级，当前渲染层级: {layerMask}");
  }

  [JahroCommand("排除敌人交互物层级渲染", "", "测试")]
  public static void ExcludeEnemyLayer()
  {
    CameraManager instance = Singleton<CameraManager>.GetInstance();
    if (instance == null)
      return;
    int layerMask = instance.GetMainCameraLayers() & ~(1 << LayerManager.Enemy | 1 << LayerManager.InteractiveObject);
    instance.SetMainCameraLayers(layerMask);
    Debug.Log((object) $"已排除敌人层级，当前渲染层级: {layerMask}");
  }

  [JahroCommand("排除敌人交互五层级渲染", "", "测试")]
  public static void ExcludeInteractiveLayer()
  {
    CameraManager instance = Singleton<CameraManager>.GetInstance();
    if (instance == null)
      return;
    int layerMask = instance.GetMainCameraLayers() & ~(1 << LayerManager.InteractiveObject);
    instance.SetMainCameraLayers(layerMask);
    Debug.Log((object) $"已排除敌人层级，当前渲染层级: {layerMask}");
  }

  [JahroCommand("排除特效层级渲染", "", "测试")]
  public static void ExcludeEffectLayer()
  {
    CameraManager instance = Singleton<CameraManager>.GetInstance();
    if (instance == null)
      return;
    int layerMask = instance.GetMainCameraLayers() & ~(1 << LayerManager.VisualEffect | 1 << LayerManager.Default);
    instance.SetMainCameraLayers(layerMask);
    Debug.Log((object) $"已排除特效层级，当前渲染层级: {layerMask}");
  }

  [JahroCommand("排除环境层级渲染", "", "测试")]
  public static void ExcludeEnvironmentLayer()
  {
    CameraManager instance = Singleton<CameraManager>.GetInstance();
    if (instance == null)
      return;
    int layerMask = instance.GetMainCameraLayers() & ~(1 << LayerManager.Default | 1 << LayerManager.Wall | 1 << LayerManager.Water | 1 << LayerManager.MovingPlatform);
    instance.SetMainCameraLayers(layerMask);
    Debug.Log((object) $"已排除环境层级，当前渲染层级: {layerMask}");
  }

  [JahroCommand("排除UI层级渲染", "", "测试")]
  public static void ExcludeUILayer(bool visible)
  {
    UICameraManager instance = Singleton<UICameraManager>.GetInstance();
    if (instance == null)
      return;
    int uiCameraLayers = instance.GetUICameraLayers();
    int num = 1 << LayerManager.UI;
    if (visible)
    {
      instance.SetMainCameraLayers(1 << LayerManager.UI);
    }
    else
    {
      int layerMask = uiCameraLayers & ~num;
      instance.SetMainCameraLayers(layerMask);
      Debug.Log((object) $"已排除UI层级，当前渲染层级: {layerMask}");
    }
  }

  [JahroCommand("测试切换临时角色", "", "人物")]
  public static void CommandChangeTempCharacter(int preinstallID)
  {
    Singleton<TeamManager>.GetInstance().ChangeTempCharacter(preinstallID);
  }

  [JahroCommand("测试切换退出角色", "", "人物")]
  public static void CommandExitTempCharacter()
  {
    Singleton<TeamManager>.GetInstance().ChangeLastCharacter();
  }

  [JahroCommand("New换角", "", "人物")]
  public static void CommandNewChangeCharacter(int characterID)
  {
    Singleton<TeamManager>.GetInstance().ChangeCharacterId(characterID);
  }

  [JahroCommand("进入新基地", "", "系统")]
  public static void EnterNewCity()
  {
    Singleton<LevelManager>.instance.EnterNewLevel(43400332, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (PetItemData) null);
  }

  [JahroCommand("PDA按钮滑动到屏幕中心", "", "系统")]
  public static void CommandPDAScroll(int pdaShtID)
  {
    GameEntry.Lua.GetGuideTarget($"GetPDAButton,{pdaShtID}", string.Empty);
  }

  [JahroCommand("切换角色", "", "人物")]
  public static void CommandChangeCharacter(int characterID)
  {
    Singleton<TeamManager>.GetInstance().NormalChangeCharacter(characterID);
  }

  [JahroCommand("加钱", "", "人物")]
  public static void CommandAddGold(float intValue)
  {
    Singleton<GameGlobalManager>.GetInstance().Character.beUnit.AddAttrValue(AttributeType.Gold, intValue);
  }

  [JahroCommand("加能量", "", "人物")]
  public static void CommandAddSkillEnergy(float intValue)
  {
    Singleton<GameGlobalManager>.GetInstance().Character.beUnit.AddAttrValue(AttributeType.CurEnergy, intValue);
  }

  [JahroCommand("加全体能量", "", "人物")]
  public static void CommandAddTeamSkillEnergy(float intValue)
  {
    foreach (BeUnit enumerateAllUnit in Singleton<CharacterManager>.GetInstance().EnumerateAllUnits())
      enumerateAllUnit.AddAttrValue(AttributeType.CurEnergy, intValue);
  }

  [JahroCommand("角色属性", "", "人物")]
  public static void CommandAddAttr(AttributeType attributeType, float attrValue)
  {
    Singleton<GameGlobalManager>.GetInstance().Character.beUnit.AddAttrValue(attributeType, attrValue);
  }

  [JahroCommand("创建Drone")]
  public static void CommandCreatDrone(int intValue)
  {
    Vector3 bornPos = CheatCommands.RandomPos(4f, 10f);
    Singleton<AlliedManager>.GetInstance().Create(intValue, bornPos, Quaternion.identity);
  }

  [JahroCommand("创建木桩单位", "", "怪物")]
  public static void CommandSpawnTargetEnemy(int id, int level = 1)
  {
    Vector3 spawnerPos = CheatCommands.RandomPos(1f, 5f);
    if (CheatCommands._woodenBeUnit != null && !CheatCommands._woodenBeUnit.IsDead)
      CheatCommands._woodenBeUnit?.DeadProgress();
    CheatCommands._woodenBeUnit = BeAIUnitEX.Create(id, spawnerPos, enemyLv: level);
    if ((UnityEngine.Object) CheatCommands._woodenBeUnit.beObject?.AI != (UnityEngine.Object) null)
      CheatCommands._woodenBeUnit.beObject.AI.PerFrame = 0;
    GameTagManager.SetUnitTag((BeUnit) CheatCommands._woodenBeUnit, "Tag_RemoveAITree", "");
    Timing.KillCoroutines(CheatCommands._timer);
    CheatCommands._timer = Timing.CallContinuously((float) int.MaxValue, new Action(OnUpdate));

    static void OnUpdate()
    {
      if (UnityEngine.Input.GetKey(KeyCode.LeftShift))
      {
        if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha0))
          CheatCommands._woodenBeUnit.ActionSkill(10);
        else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha1))
          CheatCommands._woodenBeUnit.ActionSkill(11);
        else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha2))
          CheatCommands._woodenBeUnit.ActionSkill(12);
        else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha3))
          CheatCommands._woodenBeUnit.ActionSkill(13);
        else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha4))
          CheatCommands._woodenBeUnit.ActionSkill(14);
        else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha5))
          CheatCommands._woodenBeUnit.ActionSkill(15);
        else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha6))
          CheatCommands._woodenBeUnit.ActionSkill(16 /*0x10*/);
        else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha7))
          CheatCommands._woodenBeUnit.ActionSkill(17);
        else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha8))
        {
          CheatCommands._woodenBeUnit.ActionSkill(18);
        }
        else
        {
          if (!UnityEngine.Input.GetKeyUp(KeyCode.Alpha9))
            return;
          CheatCommands._woodenBeUnit.ActionSkill(19);
        }
      }
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha0))
        CheatCommands._woodenBeUnit.ActionSkill(0);
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha1))
        CheatCommands._woodenBeUnit.ActionSkill(1);
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha2))
        CheatCommands._woodenBeUnit.ActionSkill(2);
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha3))
        CheatCommands._woodenBeUnit.ActionSkill(3);
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha4))
        CheatCommands._woodenBeUnit.ActionSkill(4);
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha5))
        CheatCommands._woodenBeUnit.ActionSkill(5);
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha6))
        CheatCommands._woodenBeUnit.ActionSkill(6);
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha7))
        CheatCommands._woodenBeUnit.ActionSkill(7);
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha8))
        CheatCommands._woodenBeUnit.ActionSkill(8);
      else if (UnityEngine.Input.GetKeyUp(KeyCode.Alpha9))
      {
        CheatCommands._woodenBeUnit.ActionSkill(9);
      }
      else
      {
        if (!UnityEngine.Input.GetKeyUp(KeyCode.L) || !((UnityEngine.Object) CheatCommands._woodenBeUnit.beObject.AI != (UnityEngine.Object) null))
          return;
        CheatCommands._woodenBeUnit.beObject.transform.LookAt(Singleton<GameGlobalManager>.GetInstance().Character.transform, Vector3.up);
        ((AIBase) CheatCommands._woodenBeUnit.beObject.AI).rotation = CheatCommands._woodenBeUnit.beObject.transform.rotation;
      }
    }
  }

  [JahroCommand("木桩怪物释放技能", "", "怪物")]
  public static string TargetEnemyActionSkill(int index, bool lookAt)
  {
    if (CheatCommands._woodenBeUnit == null)
      return "未创建木头怪";
    if (lookAt)
      CheatCommands._woodenBeUnit.beObject.transform.LookAt(Singleton<GameGlobalManager>.GetInstance().Character.transform, Vector3.up);
    CheatCommands._woodenBeUnit.ActionSkill(index);
    return "";
  }

  [JahroCommand("显示怪物Buff", "", "怪物")]
  public static string CommandViewEnemyBuff(int uid, int excelID)
  {
    string str = "";
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs(uid == 0 ? (IBuffTarget) Singleton<EnemyManager>.GetInstance().GetUnitByExcelID(excelID) : (IBuffTarget) Singleton<EnemyManager>.GetInstance().GetUnit(uid));
    if (buffs == null || buffs.Count <= 0)
      return str;
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in buffs.Where<KeyValuePair<int, BuffUnit>>((Func<KeyValuePair<int, BuffUnit>, bool>) (buff => buff.Value != null)))
      str += $"ID:{keyValuePair.Key},layer:{keyValuePair.Value.buffLayer},timer:{keyValuePair.Value.TotalDurationTime},maxStack:{keyValuePair.Value.MaxStack}\n";
    return str;
  }

  [JahroCommand("显示怪物属性", "", "怪物")]
  public static string CommandViewEnemyAttributes(int uid, int excelID)
  {
    string str = "";
    EnemyUnit enemyUnit = uid == 0 ? Singleton<EnemyManager>.GetInstance().GetUnitByExcelID(excelID) : Singleton<EnemyManager>.GetInstance().GetUnit(uid);
    for (int type = 0; type < 449; ++type)
    {
      float attrValue = enemyUnit.GetAttrValue((AttributeType) type, AttributeStateType.Final, false);
      str += $"[{(Enum) (AttributeType) type}] = {attrValue},";
    }
    return str;
  }

  public static Vector3 RandomPos(float min, float max)
  {
    CharacterObject character = Singleton<GameGlobalManager>.GetInstance().Character;
    float num1 = UnityEngine.Random.Range(min, max);
    float num2 = UnityEngine.Random.Range(-max, max);
    return character.transform.position + character.transform.forward * num1 + character.transform.right * num2;
  }

  [JahroCommand("创建指定怪物", "", "怪物")]
  public static void CommandSpawnEnemy(int id, int level = 1)
  {
    Vector3 spawnerPos = CheatCommands.RandomPos(1f, 5f);
    Singleton<EnemyManager>.instance.CreateEnemyAsync(id, spawnerPos, enemyLv: level);
  }

  [JahroCommand("添加Buff", "", "人物")]
  public static void CommandAddBuff(int buffId)
  {
    Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) Singleton<CharacterManager>.GetInstance().Character, buffId, lastUnit: (BaseUnit) Singleton<CharacterManager>.GetInstance().Character, originalCreator: (BeUnit) Singleton<CharacterManager>.GetInstance().Character);
  }

  [JahroCommand("移除Buff", "", "Buff")]
  public static void CommandRemoveBuff(int uid, int buffId)
  {
    CharacterUnit unit1 = Singleton<CharacterManager>.GetInstance().GetUnit(uid);
    if (unit1 != null)
    {
      Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) unit1, buffId);
    }
    else
    {
      EnemyUnit unit2 = Singleton<EnemyManager>.GetInstance().GetUnit(uid);
      if (unit2 != null)
      {
        Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) unit2, buffId);
      }
      else
      {
        AlliedUnit unit3 = Singleton<AlliedManager>.GetInstance().GetUnit(uid);
        if (unit3 == null)
          return;
        Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) unit3, buffId);
      }
    }
  }

  [JahroCommand("修改技能属性", "", "人物")]
  public static void ModifySkillAttr(SkillIndex skillIndex, SkillAttr.AttrType type, float value)
  {
    Singleton<GameGlobalManager>.GetInstance().Character.beUnit.AddSkillAttrValue(Singleton<SkillManager>.GetInstance().GetSkillIDIndexByIndex(skillIndex), type, value);
  }

  [JahroCommand("切换角色武器", "", "人物")]
  public static void CommandChangeCharacterWeapon(int weaponIndex)
  {
    Singleton<CharacterManager>.GetInstance().ChangeCharacterWeaponID(weaponIndex);
    Singleton<AudioManager>.GetInstance().ResetDic();
    AudioStringProcessor.ClearCache();
    Singleton<CharacterManager>.instance.CharacterObj.ReloadRuntime();
  }

  [JahroCommand("角色动画重载入", "", "人物")]
  public static void CommandChangeCharacterWeapon()
  {
    Singleton<CharacterManager>.instance.CharacterObj.ReloadRuntime();
  }

  [JahroCommand("修改技能属性(ID)", "", "人物")]
  public static void ModifySkillAttrByID(int skillID, SkillAttr.AttrType type, float value)
  {
    Singleton<GameGlobalManager>.GetInstance().Character.beUnit.AddSkillAttrValue(skillID, type, value);
  }

  [JahroCommand("更换A1技能组", "更换A1技能组", "人物")]
  public static void ReplaceCharacterSkillA1Group(SkillIndex skillIndex, int newSkillIndex)
  {
  }

  [JahroCommand("更换人物技能", "更换场上角色技能", "人物")]
  public static void ReplaceCharacterSkill(SkillIndex skillIndex, int newSkillIndex)
  {
    CheatCommands.oldSkillID = 0;
    CheatCommands.newSkillID = 0;
    Singleton<SkillManager>.GetInstance().ReplaceBattleCharacterSkill(newSkillIndex, skillIndex, ref CheatCommands.oldSkillID, ref CheatCommands.newSkillID);
  }

  [JahroCommand("切换角色战甲", "更换场上角色战甲", "人物")]
  public static void ReplaceCharacterFrame(int newFrameID)
  {
    Singleton<TeamManager>.GetInstance().ReplaceCharacterFrame(Singleton<CharacterManager>.instance.characterID, newFrameID);
    Singleton<AudioManager>.GetInstance().ResetDic();
    AudioStringProcessor.ClearCache();
  }

  [JahroCommand("还原人物技能", "还原场上角色技能", "人物")]
  public static void ReplaceCharacterSkill(SkillIndex skillIndex)
  {
    if (CheatCommands.oldSkillID == 0 || CheatCommands.newSkillID == 0)
      return;
    Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(skillIndex, CheatCommands.oldSkillID);
  }

  [JahroCommand("还原初始人物技能", "还原初始人物技能", "人物")]
  public static void ResetDefaultCharacterSkill(SkillIndex skillIndex)
  {
    if (CheatCommands.oldSkillID == 0)
      return;
    Singleton<SkillManager>.GetInstance().ResetDefaultCharacterSkill(skillIndex, CheatCommands.oldSkillID);
  }

  [JahroCommand("木桩怪添加Buff", "", "怪物")]
  public static void CommandTargetEnemyAddBuff(int buffID)
  {
    Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) CheatCommands._woodenBeUnit, buffID);
  }

  [JahroCommand("创建交互物", "", "交互物")]
  public static void CommandSpawnEntity(int id)
  {
    Vector3 pos = CheatCommands.RandomPos(1f, 5f);
    Singleton<EntityManager>.GetInstance().CreateEntity(id, pos, Quaternion.identity);
  }

  [JahroCommand("创建新版交互物", "", "交互物")]
  public static void CommandCreatInteractItem(int id)
  {
    Vector3 bornPos = CheatCommands.RandomPos(1f, 5f);
    Singleton<InteractiveManager>.GetInstance().Create(id, bornPos, Quaternion.identity);
  }

  [JahroCommand("创建召唤物", "", "召唤物")]
  public static void CommandCreateSummoned(int id)
  {
    Vector3 bornPos = CheatCommands.RandomPos(1f, 5f);
    Singleton<SummonedManager>.GetInstance().Create(id, bornPos, Quaternion.identity, Vector3.one);
  }

  [JahroCommand("开关智能瞄准", "", "通用")]
  public static void CommandSmartAimAssist(bool open)
  {
    if (Singleton<CharacterManager>.instance.lockTargetData != null)
      Singleton<CharacterManager>.instance.lockTargetData.UseSmartAimAssist = open;
    if (!((UnityEngine.Object) Singleton<CameraManager>.instance.AimAssist != (UnityEngine.Object) null))
      return;
    Singleton<CameraManager>.instance.AimAssist.SetUseSmartAimAssist(open);
  }

  [JahroCommand("设置准星吸附速度", "", "通用")]
  public static void CommandSetAimAssistRotateSpd(float value)
  {
    Singleton<CameraManager>.instance.AimAssist.RotateSpd = value;
  }

  [JahroCommand("显示角色UID", "", "通用")]
  public static string CommandShowAllUnit()
  {
    string str = "";
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
      str = characterUnit != Singleton<CharacterManager>.GetInstance().Character ? str + $"当前备战角色: UID:{characterUnit.UID},excelID:{characterUnit.ExcelID},Name:{characterUnit.characterSht?.NAME ?? ""}\n" : str + $"当前上场角色: UID:{characterUnit.UID},excelID:{characterUnit.ExcelID},Name:{characterUnit.characterSht.NAME}\n";
    return str;
  }

  [JahroCommand("显示角色属性", "", "人物")]
  public static string CommandViewCharacterAttributes()
  {
    string str = "";
    SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
    for (int type = 0; type < 449; ++type)
    {
      float attrValue = character.GetAttrValue((AttributeType) type, AttributeStateType.Final, false);
      str += $"[{(Enum) (AttributeType) type}] = {attrValue},";
    }
    return str;
  }

  [JahroCommand("显示角色Buff", "", "人物")]
  public static string CommandViewCharacterBuff()
  {
    string str = "";
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) Singleton<CharacterManager>.GetInstance().Character);
    if (buffs == null || buffs.Count <= 0)
      return str;
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in buffs.Where<KeyValuePair<int, BuffUnit>>((Func<KeyValuePair<int, BuffUnit>, bool>) (buff => buff.Value != null)))
      str += $"ID:{keyValuePair.Key},layer:{keyValuePair.Value.buffLayer},timer:{keyValuePair.Value.TotalDurationTime},maxStack:{keyValuePair.Value.MaxStack}\n";
    return str;
  }

  [JahroCommand("修改时间缩放倍率", "", "通用")]
  public static string CommandTimeScale(float timeScale)
  {
    GameEntry.Base.GameSpeed = timeScale;
    return $"当前gameSpeed: {GameEntry.Base.GameSpeed}";
  }

  [JahroCommand("暂停战斗", "", "通用")]
  public static void CommandPauseBattle()
  {
    CheatCommands.pauseGame = !CheatCommands.pauseGame;
    if (CheatCommands.pauseGame)
      GameEntry.Base.PauseGame();
    else
      GameEntry.Base.ResumeGame();
  }

  [JahroCommand("人物无敌", "", "通用")]
  public static string CommandInvincible(bool invincible)
  {
    if (invincible)
      GlobalSystemState.AddFlag(GlobalSystemFlag.CharacterInvincible);
    else
      GlobalSystemState.RemoveFlag(GlobalSystemFlag.CharacterInvincible);
    return $"{"人物无敌"}: {GlobalSystemState.HasFlag(GlobalSystemFlag.CharacterInvincible)}";
  }

  [JahroCommand("人物锁血", "", "通用")]
  public static string CommandResurgence()
  {
    if (Singleton<CharacterManager>.instance.Character.HasState(StateFlag.Resurgence))
      Singleton<CharacterManager>.instance.Character.RemoveState(StateFlag.Resurgence);
    else
      Singleton<CharacterManager>.instance.Character.AddState(StateFlag.Resurgence);
    return $"{"人物锁血"}: {Singleton<CharacterManager>.instance.Character.HasState(StateFlag.Resurgence)}";
  }

  [JahroCommand("无CD模式", "", "通用")]
  public static string CommandNoSkillCoolDown()
  {
    GlobalConfig.instance.NoSkillCoolDown = !GlobalConfig.instance.NoSkillCoolDown;
    return $"{"无CD模式"}: {GlobalConfig.instance.NoSkillCoolDown}";
  }

  [JahroCommand("一枪超人", "", "通用")]
  public static string CommandOneShootMan()
  {
    GlobalConfig.instance.bOneShootMan = !GlobalConfig.instance.bOneShootMan;
    return $"{"一枪超人"}: {GlobalConfig.instance.bOneShootMan}";
  }

  [JahroCommand("固定伤害", "固定伤害", "通用")]
  public static string CommandFixedDamage(int damage)
  {
    GlobalConfig.instance.bFixedDamage = true;
    GlobalConfig.instance.shootDamage = damage;
    return $"{"一枪超人"}: {GlobalConfig.instance.bOneShootMan}";
  }

  [JahroCommand("无限子弹", "", "通用")]
  public static string CommandInfiniteBullet()
  {
    GlobalConfig.instance.InfiniteBullet = !GlobalConfig.instance.InfiniteBullet;
    return $"{"无限子弹"}: {GlobalConfig.instance.InfiniteBullet}";
  }

  [JahroCommand("无限能量/耐力/燃料", "", "通用")]
  public static string CommandInfiniteEnergy()
  {
    GlobalConfig.instance.InfiniteEnergy = !GlobalConfig.instance.InfiniteEnergy;
    return $"{"无限能量/耐力/燃料"}: {GlobalConfig.instance.InfiniteEnergy}";
  }

  [JahroCommand("buff显隐", "", "通用")]
  public static void CommandShowBuffToast(BuffOperator buffOperator)
  {
    GlobalConfig.instance.ShowBuffTrigger = buffOperator;
  }

  [JahroCommand("碰撞框显隐", "", "通用")]
  public static string CommandDrawGizmos()
  {
    GlobalConfig.instance.drawGizmos = !GlobalConfig.instance.drawGizmos;
    return $"{"碰撞框显隐"}: {GlobalConfig.instance.drawGizmos}";
  }

  [JahroCommand("攻击轨道显隐", "", "通用")]
  public static string CommandDrawRaycast()
  {
    GlobalConfig.instance.drawLine = !GlobalConfig.instance.drawLine;
    return $"{"攻击轨道显隐"}: {GlobalConfig.instance.drawLine}";
  }

  [JahroCommand("进入最终房间", "进入最后一个战斗房!!", "关卡")]
  public static void CommandToFinalRoom()
  {
    if (!(GameEntry.Procedure.CurrentProcedure is ProcedureBattle))
      return;
    int roomIndex = Singleton<MapManager>.instance.GetAllRoomRes().Length - 1;
    if (roomIndex == Singleton<MapManager>.instance.curRoomIndex)
      return;
    UniRx.Async.UniTaskExtensions.Forget(Singleton<MapManager>.instance.CharacterEnterRoom(roomIndex, (Action<bool>) (isSuccess =>
    {
      if (!isSuccess)
        return;
      Singleton<MapManager>.instance.DispatchRegisterObjectEvent();
    })));
  }

  [JahroCommand("使用射线烘焙", "设置为Recast烘焙?", "关卡")]
  public static void CommandToRecastGraph(bool isOpen)
  {
    GlobalConfig.instance.recastGraph = isOpen;
  }

  [JahroCommand("切换房间状态", "切换房间状态?", "关卡")]
  public static void CommandToChangeRoomState(RoomState roomState)
  {
    Singleton<MapManager>.instance.activeRoom?.SetRoomState(roomState);
  }

  [JahroCommand("关闭房间怪物生成并清除场上所有怪物", "清除当前房间怪物并结束怪物生成?", "关卡")]
  public static void CommandToClearEmyAndEndSpawner()
  {
    Singleton<MapManager>.instance.activeRoom?.StopEmySpawner(true);
  }

  [JahroCommand("解锁测试章节", "解锁所有GameConfig→CheatChapter", "关卡")]
  public static void CommandAddUnlockCheatChapter()
  {
    CheatUnlockCityRequest unlockCityRequest = new CheatUnlockCityRequest();
    List<CitySht> list = Singleton<ExcelDataLoader>.GetInstance().GetList<CitySht>();
    for (int index = 0; index < list.Count; ++index)
      unlockCityRequest.CityID.Add(list[index].ID);
    NetworkManager.SendProtoMessage((IMessage) unlockCityRequest);
  }

  [JahroCommand("添加Token入池", "数据添加到池中？(如果池中已有该类型则忽略cdTime参数)?", "关卡")]
  public static void AddTokenToPool(TPSData.TokenType tokenType, int addNum, float cdTime)
  {
    if (tokenType <= TPSData.TokenType.Null || tokenType >= TPSData.TokenType.MaxCount)
      return;
    int val1 = addNum;
    Dictionary<int, Tuple<int, float>> allTokenDict = Singleton<NormalTokenManager>.instance.allTokenDict;
    Tuple<int, float> tuple;
    if (allTokenDict.TryGetValue((int) tokenType, out tuple))
    {
      val1 = tuple.Item1 + addNum;
      cdTime = tuple.Item2;
    }
    int num = Math.Max(val1, 0);
    cdTime = Math.Max(cdTime, 0.0f);
    allTokenDict[(int) tokenType] = new Tuple<int, float>(num, cdTime);
  }

  [JahroCommand("退出战斗", "退出战斗", "关卡")]
  public static void CommandExitBattle()
  {
    if (FightDataManager.GameState == TPS.RunTime.Battle.GameState.GameFight)
    {
      FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameEnd);
    }
    else
    {
      if (!FightDataManager.FightIsEnd())
        return;
      GameEntry.Lua.CloseUIWindow(LuaWindowConfig.CalculateWindow);
      LuaCSharpBridgeUtil.SetLeaveFightPort("BackToMap");
      LuaCSharpBridgeUtil.ExitFightToMain();
      LuaCSharpBridgeUtil.SetNextDetailStatus(true);
    }
  }

  [JahroCommand("立即通关", "注意无法完成任务", "关卡")]
  public static void CommandPassBattle() => QuestEvent.Victory(new ValuePars());

  [JahroCommand("进入关卡", "", "关卡")]
  public static void CommandEnterBattle(int levelID)
  {
    GlobalEvent.DispatchEvent("EnterBattle", (object) levelID);
  }

  [JahroCommand("设置恐惧谜影权重", "", "关卡")]
  public static void SetStalkerWeight(float weight)
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatStalkerWeightSetRequest()
    {
      Weight = weight
    });
  }

  [JahroCommand("打开UI", "不要打开需要数据的界面", "局外系统")]
  public static void OpenWindow(int winID) => GameEntry.Lua.OpenUIWindow(winID);

  [JahroCommand("加金币", "增加账号金币20w", "局外系统")]
  public static void CommandAddCurrencyGold()
  {
    AddBackItemRequest addBackItemRequest = new AddBackItemRequest();
    addBackItemRequest.AddID.Add(34100001);
    addBackItemRequest.AddCount = 20;
    addBackItemRequest.Type = AddItemType.Item;
    NetworkManager.SendProtoMessage((IMessage) addBackItemRequest);
  }

  [JahroCommand("添加Item", "添加数量无限制", "局外系统")]
  public static void CommandAddItem(int itemID, int count)
  {
    AddBackItemRequest addBackItemRequest = new AddBackItemRequest();
    addBackItemRequest.AddID.Add(itemID);
    addBackItemRequest.AddCount = count;
    addBackItemRequest.Type = AddItemType.Item;
    NetworkManager.SendProtoMessage((IMessage) addBackItemRequest);
  }

  [JahroCommand("添加ItemPool", "添加数量无限制", "局外系统")]
  public static void CommandAddItemPool(int itemPoolID, int count)
  {
    count = count <= 0 ? 1 : count;
    AddBackItemRequest addBackItemRequest = new AddBackItemRequest();
    addBackItemRequest.AddID.Add(itemPoolID);
    addBackItemRequest.AddCount = count;
    addBackItemRequest.Type = AddItemType.ItemPool;
    NetworkManager.SendProtoMessage((IMessage) addBackItemRequest);
  }

  [JahroCommand("测试局内ItemPool", "测试局内ItemPool", "通用")]
  public static void CommandTestItemPool(int itemPoolID, int count)
  {
    ItemPoolSht itemPoolSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemPoolSht>(itemPoolID);
    if (itemPoolSht == null || count <= 0)
      return;
    Dictionary<int, int> outDic = DictionaryPool<int, int>.Get();
    for (int index = 0; index < count; ++index)
    {
      int singleCount = itemPoolSht.RandomType == RandomType.Fixed ? itemPoolSht.GetItemPoolCount() : itemPoolSht.GetItemPoolShtDefaultCount();
      RandomPool.PoolToItems<ItemPoolSht>(itemPoolSht, ref outDic, singleCount: singleCount);
    }
    if (outDic != null && outDic.Count > 0)
    {
      foreach (KeyValuePair<int, int> keyValuePair in outDic)
        ;
    }
    DictionaryPool<int, int>.Release(outDic);
  }

  [JahroCommand("一键添加Mod", "", "局外系统")]
  public static void CommandAddRandomMod()
  {
    AddBackItemRequest addBackItemRequest = new AddBackItemRequest();
    addBackItemRequest.AddID.Add(34300612);
    addBackItemRequest.AddCount = 0;
    addBackItemRequest.Type = AddItemType.Mixture;
    NetworkManager.SendProtoMessage((IMessage) addBackItemRequest);
  }

  [JahroCommand("一键添加所有投放Mod", "", "局外系统")]
  public static void CommandAddAllMod()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatGetAllShownModRequest());
  }

  [JahroCommand("自定义RivenMod", "", "局外系统")]
  public static void CommandAddCustomRivenMod(
    RivenModItemIDType itemID,
    RivenType rivenType,
    RivenModAttributeIDType negativeID,
    RivenModAttributeIDType[] positiveIDs)
  {
    CheatCustomizeRivenModRequest customizeRivenModRequest = new CheatCustomizeRivenModRequest();
    customizeRivenModRequest.ItemID = (int) itemID;
    customizeRivenModRequest.RivenType = (int) rivenType;
    customizeRivenModRequest.NegativeAttributes.Add((int) negativeID);
    foreach (RivenModAttributeIDType positiveId in positiveIDs)
      customizeRivenModRequest.PositiveAttributes.Add((int) positiveId);
    NetworkManager.SendProtoMessage((IMessage) customizeRivenModRequest);
  }

  [JahroCommand("玩家等级加N", "", "局外系统")]
  public static void CommandAddPlayerExp(int addLevel)
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatPlayerLvUpRequest()
    {
      Value = (long) addLevel
    });
  }

  [JahroCommand("增加体力值", "增加100点体力值", "局外系统")]
  public static void CommandAddPowerValue()
  {
    AddBackItemRequest addBackItemRequest = new AddBackItemRequest();
    addBackItemRequest.AddID.Add(34100007);
    addBackItemRequest.AddCount = 1;
    addBackItemRequest.Type = AddItemType.Item;
    NetworkManager.SendProtoMessage((IMessage) addBackItemRequest);
  }

  [JahroCommand("肉鸽测试编队", "", "局外系统")]
  public static void CommandRogueChangeSquad(int levelID, int pos, int id)
  {
    GlobalEvent.DispatchEvent(nameof (CommandRogueChangeSquad), (object) levelID, (object) pos, (object) id);
  }

  [JahroCommand("怪物UID显隐", "", "怪物")]
  public static void CommandShowOrHideEnemyUID()
  {
    GlobalConfig.instance.bEnemyShowUID = !GlobalConfig.instance.bEnemyShowUID;
  }

  [JahroCommand("设置战斗UI激活状态", "勾选则隐藏战斗UI", "通用")]
  public static void CommandSetQuest(bool hideOnUI)
  {
    Singleton<SkillUIManager>.instance.SetSkillScreenActive(!hideOnUI);
    UltimateTextDamageManager.ShowOrHide(!hideOnUI);
    Singleton<UIGuidManager>.instance.SetActive(!hideOnUI);
    Singleton<SkillUIManager>.instance.SetPlayerCanvasActive(!hideOnUI);
    Singleton<MapManager>.instance.SetMapCanvasActive(!hideOnUI);
    GameObject gameObject = GameEntry.Lua.Get2DUICanvas().gameObject;
    if (gameObject == null)
      return;
    gameObject.UICustomActive(!hideOnUI);
  }

  [JahroCommand("log设置", "", "通用")]
  public static void CommandLog(LOGTYPE logtype) => LogConfig.instance._logtype = logtype;

  [JahroCommand("进入对话", "", "通用")]
  public static void CommandEnterDialogue(int fungusID)
  {
    MonoSingleton<DialogueManager>.Instance.EnterDialogue(Singleton<ExcelDataLoader>.instance.Get<FungusSht>(fungusID), (Action) null);
  }

  [JahroCommand("增加MR点数", "增加一点点MasteryRank", "局外系统")]
  public static void CommandAddMasteryRankValue(int val)
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatAddMRRequest()
    {
      Value = (long) val
    });
  }

  [JahroCommand("增加武器/战甲exp", "", "局外系统")]
  public static void CommandAddWeaponOrFrameExpValue(
    CheatAddExpType type,
    int characterID,
    int val)
  {
    CheatAddEquipmentExpRequest equipmentExpRequest = new CheatAddEquipmentExpRequest();
    switch (type)
    {
      case CheatAddExpType.Frame:
        equipmentExpRequest.Type = CheatType.Frame;
        break;
      case CheatAddExpType.Weapon:
        equipmentExpRequest.Type = CheatType.Weapon;
        break;
      case CheatAddExpType.Servant:
        equipmentExpRequest.Type = CheatType.Servant;
        break;
      case CheatAddExpType.Mecha:
        equipmentExpRequest.Type = CheatType.Mecha;
        break;
    }
    equipmentExpRequest.CharacterID = (long) characterID;
    equipmentExpRequest.Value = (long) val;
    NetworkManager.SendProtoMessage((IMessage) equipmentExpRequest);
  }

  [JahroCommand("增加武器/战甲并设置相位", "", "局外系统")]
  public static void CommandAddWeaponOrFrameWithPolarity(int itemID, PolarityType[] polarityTypes)
  {
    CheatPolarizationRequest polarizationRequest = new CheatPolarizationRequest();
    polarizationRequest.ItemId = itemID;
    for (int index = 0; index < polarityTypes.Length; ++index)
    {
      PolarityType polarityType = polarityTypes[index];
      switch (polarityType)
      {
        case PolarityType.Null:
        case PolarityType.MaxCount:
          continue;
        default:
          polarizationRequest.SlotPolarityType.Add(index + 1, (int) polarityType);
          continue;
      }
    }
    NetworkManager.SendProtoMessage((IMessage) polarizationRequest);
  }

  [JahroCommand("宠物一键满级", "", "局外系统")]
  public static void CommandCheatPetRankMaxRequest()
  {
    NetworkManager.SendProtoMessage((IMessage) new GMPetUpRankRequest());
  }

  [JahroCommand("机甲编队", "输入要编队的机甲ItemID(必须背包已拥有)", "局外系统")]
  public static void CommandMechaSquad(int itemID)
  {
    GlobalEvent.DispatchEvent(nameof (CommandMechaSquad), (object) itemID);
  }

  [JahroCommand("结束任务时间", "", "任务")]
  public static void GameCheatFinishStepTimer(int characterID)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent(nameof (GameCheatFinishStepTimer));
  }

  [JahroCommand("一键完成关卡任务", "", "任务")]
  public static void CommandFinishLevelQuest()
  {
    Singleton<QuestManager>.GetInstance().CommandFinishQuest();
  }

  [JahroCommand("完成关卡任务Step", "", "任务")]
  public static void CommandFinishStep()
  {
    Singleton<QuestManager>.GetInstance().CommandFinishStep();
  }

  [JahroCommand("设置局外任务Tag", "", "任务")]
  public static void SetGlobalQuestTag(string questTag, int tagValue)
  {
    GameTagManager.QuestAddTagValue(questTag, tagValue);
    TagHandle.ChangeTag(questTag, tagValue, ActionTag.Update);
  }

  [JahroCommand("解锁局外任务", "可选清除其他所有局外任务.", "任务")]
  public static void CommandSetQuest(int questPoolID, int questID, bool clearOther)
  {
    CheatSetQuestRequest cheatSetQuestRequest = new CheatSetQuestRequest();
    QuestPack questPack = new QuestPack();
    questPack.QuestID = questPoolID;
    questPack.LineIDs.Add(questID);
    cheatSetQuestRequest.QuestData.Add(questPack);
    cheatSetQuestRequest.ClearOther = clearOther;
    NetworkManager.SendProtoMessage((IMessage) cheatSetQuestRequest);
  }

  [JahroCommand("修改客户端State", "只会修改客户端, 重登陆恢复", "任务")]
  public static void CommandChangeClinetState(int interactionID, int stateID)
  {
    InteractionState interactionState = new InteractionState();
    interactionState.InteractionID = interactionID;
    interactionState.StateIDList.Add(stateID);
    Singleton<NPCStateDataService>.instance.InteractionStateChangeResponse(interactionState);
  }

  [JahroCommand("打开辅助瞄准设置", "", "任务")]
  public static void OpenOptonChoose(int itemID)
  {
    QuestEvent.AimAssistOptionEvent(ValuePars.Default());
  }

  [JahroCommand("修改任务时间", "", "任务")]
  public static void GameCheatChangeTimer(int monitorID, int time)
  {
    QuestEvent.ChangeCountdown(new ValuePars(monitorID, time));
  }

  [JahroCommand("修改任务时间下降速率", "", "任务")]
  public static void GameCheatChangeTimeRate(int monitorID, int time)
  {
    QuestEvent.ChangeQuestStepTimeRate(new ValuePars(monitorID, time));
  }

  [JahroCommand("一键解锁全图鉴", "", "局外系统")]
  public static void CommandFullAtlas()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatGraduateRequest());
  }

  [JahroCommand("一键解锁生物图鉴", "", "局外系统")]
  public static void CommandEnemyAtlas()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatUnlockAllEnemyRequest());
  }

  [JahroCommand("一键添加宝箱", "", "局外系统")]
  public static void CommandAddRewardChest(int value)
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatAddRewardChestRequest()
    {
      Value = (long) value
    });
  }

  [JahroCommand("重置账号状态", "重置切片ID", "局外系统")]
  public static void CommandResetAccount(int value)
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatSetSliceRequest()
    {
      SliceID = (81000000 + value).ToString()
    });
  }

  [JahroCommand("测试按键隐藏", "测试按键隐藏", "任务")]
  public static void CommandSetGuide(int value1, int value2)
  {
    QuestEvent.GuideSkillFlag(new ValuePars(value1, value2));
  }

  [JahroCommand("退出登录", "退出登录", "系统")]
  public static void CommandReturnToLogin()
  {
    Singleton<CharacterManager>.GetInstance().ReLoginToLaunch();
  }

  [JahroCommand("强制关闭自动系统流程", "关系系统自动流程", "系统")]
  public static void CommandAutoGuide(bool bAuto)
  {
    GlobalEvent.DispatchEvent("SwitchAutoGuide", (object) bAuto);
  }

  [JahroCommand("屏蔽词替换*", "结果在Log控制台", "系统")]
  public static void IllegalWordReplace(string word)
  {
    LogManager.LogError(LuaCSharpBridgeUtil.LuaCallIllegalWordFilter(word));
  }

  [JahroCommand("复活角色", "", "人物")]
  public static void CommandResurrectCharacter(int characterID)
  {
    Singleton<TeamManager>.GetInstance().ResurrectCharacter(characterID);
  }

  [JahroCommand("显示考试作弊关卡", "", "系统")]
  public static void CommandShowExamUI() => LuaCSharpBridgeUtil.SetExamUIState();

  [JahroCommand("设置帧数", "", "系统")]
  public static void CommandSetFrame(int intValue)
  {
    intValue = Math.Clamp(intValue, 0, 120);
    GameEntry.Base.FrameRate = intValue;
  }

  [JahroCommand("测试遮罩Item", "", "系统")]
  public static void CommandMaskItem(int shadowWayID)
  {
    Singleton<GuideManager>.instance.EnterMask(Singleton<ExcelDataLoader>.GetInstance().Get<ShadowWaySht>(shadowWayID));
  }

  [JahroCommand("测试改名", "", "系统")]
  public static void CommandSetQuest() => GameEntry.Lua.OpenUIWindow(LuaWindowConfig.RenameWindow);

  [JahroCommand("进入第一个任务页签", "", "引导系统")]
  public static void CommandEnterFirstQuestNavigation()
  {
    QuestEvent.EnterFirstQuestNavigation(ValuePars.Default());
  }

  [JahroCommand("进入第一个活动页签", "", "引导系统")]
  public static void CommandEnterFirstActive() => QuestEvent.EnterFirstActive(ValuePars.Default());

  [JahroCommand("轮盘Pose", "", "动画")]
  public static void CommandWheelPlayAnimation(int actinoShtID)
  {
    Singleton<CharacterManager>.instance.Character.beObject.SetPlayable(actinoShtID);
  }

  [JahroCommand("调整gyro系数", "", "通用")]
  public static void CommandZZRTestGyro(
    int x,
    int y,
    int limit,
    float l2,
    float l3,
    bool openLog)
  {
    GyroInput.speedX = (float) x;
    GyroInput.speedY = (float) y;
    GyroInput.Limit = (float) limit;
    GyroInput.ValidateHorizonBigInput = l2;
    GyroInput.ValidateHorizonSmallInput = l3;
    GyroInput.OpenLog = openLog;
  }

  [JahroCommand("击飞", "", "通用")]
  public static void HitFlyEnemy(float y, int enemyid = 0)
  {
    EnemyUnit unitByExcelId;
    if (enemyid != 0)
    {
      unitByExcelId = Singleton<EnemyManager>.GetInstance().GetUnitByExcelID(enemyid);
    }
    else
    {
      IReadOnlyList<EnemyUnit> allUnit = Singleton<EnemyManager>.GetInstance().GetAllUnit();
      unitByExcelId = allUnit[UnityEngine.Random.Range(0, ((IReadOnlyCollection<EnemyUnit>) allUnit).Count)];
    }
    Vector3 dir = Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position - unitByExcelId.beObject.transform.position;
    dir = new Vector3(0.0f, y, 0.0f);
    Vector3 vector3 = unitByExcelId.beObject.transform.InverseTransformDirection(dir.normalized);
    AnimatorMonitor component = unitByExcelId.beObject.GetComponent<AnimatorMonitor>();
    component.SetBeHitHorizontalMovementParameter(vector3.x, 1f);
    component.SetBeHitForwardMovementParameter(vector3.z, 1f);
    CheatCommands.ExecuteHitFlyCheat(unitByExcelId, dir);
  }

  private static void ExecuteHitFlyCheat(EnemyUnit enemyUnit, Vector3 dir)
  {
    if (enemyUnit.HasState(StateFlag.DontBeBeatBack) || enemyUnit.HasState(StateFlag.DontBeAdsorption))
      return;
    int stopLayer = 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject;
    int stuckLayer = 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject;
    MoveData hitFlyRequest = MoveDataExtensions.CreateHitFlyRequest(dir, 2000, (LayerMask) stopLayer, (LayerMask) stuckLayer);
    Singleton<AIMovementManager>.GetInstance().RequestMovement((BeAIUnit) enemyUnit, hitFlyRequest);
  }

  [JahroCommand("作弊签到", "作弊签到", "局外系统")]
  public static void CommandCheatCheck()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatSignInRequest());
  }

  [JahroCommand("作弊充值", "作弊充值", "局外系统")]
  public static void CommandCheatPaymentFinish(int itemID)
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatPaymentFinishRequest()
    {
      ShopID = itemID
    });
  }

  [JahroCommand("测试player017", "Player017_55问题测试", "人物")]
  public static void CreatePlayerO17()
  {
    EntityExtension.ShowCommonEntity("ModelPrefab/Characters/Player055", (TPSFramework.CreateBeObjectSuccessCallback) (meshObj => CheatCommands.CreateSkeleton(meshObj, "ModelPrefab/Characters/Player018_Skeleton")));
  }

  [JahroCommand("测试player017", "Player017问题测试", "人物")]
  public static void CreatePlayerO17_2()
  {
    EntityExtension.ShowCommonEntity("ModelPrefab/Characters/Player017", (TPSFramework.CreateBeObjectSuccessCallback) (meshObj =>
    {
      Debug.Log((object) ("[测试代码]=》TeamManager 加载角色Mesh成功 name=" + meshObj.name));
      CheatCommands.CreateSkeleton(meshObj, "ModelPrefab/Characters/Player017_Skeleton");
    }));
  }

  private static void CreateSkeleton(CommonEntityObject entityObj, string skePath)
  {
    EntityExtension.ShowCommonEntity(skePath, (TPSFramework.CreateBeObjectSuccessCallback) (skeObj =>
    {
      skeObj.gameObject.name = "Player018";
      skeObj.transform.position = Singleton<CharacterManager>.instance.CharacterObj.transform.position;
    }));
  }

  [JahroCommand("测试player017", "Player017正式加载问题测试", "人物")]
  public static void CreatePlayer017_3()
  {
    Singleton<TeamManager>.instance.CreateAndChangeCharacter(16100039);
  }

  [JahroCommand("增加威灵点数", "增加威灵点数", "局外系统")]
  public static void AddWellingPoint(int point)
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatAddWellingPointsRequest()
    {
      Points = point
    });
  }

  [JahroCommand("一键升满所有mod", "一键升满所有mod", "局外系统")]
  public static void FullRankAllMod()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatFullRankAllModRequest());
  }

  [JahroCommand("切换机甲", "切换机甲", "人物")]
  public static void ChangeMech() => QuestEvent.SwitchMecha(ValuePars.Default());

  [JahroCommand("强制切换机甲", "切换机甲", "人物")]
  public static void ForceChangeMech() => QuestEvent.AddFuelSwitchMecha(ValuePars.Default());

  [JahroCommand("测试角色渲染", "替换shader", "人物")]
  public static void SetCharacterMatShader()
  {
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      Material material = Resources.Load<Material>("MyPostShaders/Materials/MyVertexColor");
      characterUnit.beObject.skinRenderGroup.ReplaceMat((string) null, material, -1f);
      characterUnit.beObject.skinRenderGroup.ReplaceWeaponMat((string) null, material, -1f);
    }
  }

  [JahroCommand("测试场景渲染", "替换shader", "人物")]
  public static void SetSceneMatShader()
  {
    Material material = Resources.Load<Material>("MyPostShaders/Materials/MyVertexColor");
    PrefabLightmapData[] objectsOfType = UnityEngine.Object.FindObjectsOfType<PrefabLightmapData>();
    if (objectsOfType == null)
      return;
    foreach (PrefabLightmapData prefabLightmapData in objectsOfType)
    {
      if (!((UnityEngine.Object) prefabLightmapData == (UnityEngine.Object) null))
      {
        MeshRenderer[] componentsInChildren = prefabLightmapData.gameObject.GetComponentsInChildren<MeshRenderer>();
        if (componentsInChildren != null)
        {
          foreach (UnityEngine.Renderer renderer in componentsInChildren)
            renderer.material = material;
        }
      }
    }
  }

  [JahroCommand("释放技能", "释放技能", "人物")]
  public static void StartSkill(SkillIndex skillIndex)
  {
    Singleton<SkillManager>.GetInstance().TryStartSkillAbility(skillIndex);
  }

  [JahroCommand("自动技能怪物释放测试", "自动技能怪物释放测试", "自动技能怪物释放测试")]
  public static void RunAutoSkillTest()
  {
    LevelManager.ForceTestBattle = true;
    AutoSkillTest.AllInOne();
  }

  [JahroCommand("怪物", "怪物", "自动技能怪物释放测试")]
  public static void RunAutoSkillTestMonster()
  {
    LevelManager.ForceTestBattle = true;
    AutoSkillTest.OnlyMonster();
  }

  [JahroCommand("角色", "角色", "自动技能怪物释放测试")]
  public static void RunAutoSkillTestCharacter()
  {
    LevelManager.ForceTestBattle = true;
    AutoSkillTest.OnlyCharacter();
  }

  [JahroCommand("动态创建机甲", "动态创建机甲", "人物")]
  public static void LoadMech(int mechID = 34145007)
  {
    Singleton<LevelManager>.instance.ResetMechaData2Preinstall(mechID);
  }

  [JahroCommand("装备一键满级", "仓库Frame/Weapon全部满级", "局外系统")]
  public static void CheatAllEquipmentLvUpToMax()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatAllEquipmentLvUpToMaxRequest());
  }

  [JahroCommand("作弊WildOffer", "作弊特惠推荐", "局外系统")]
  public static void CheatWildOffer()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatWildOfferRequest());
  }

  [JahroCommand("增加虚弱宠物", "增加虚弱宠物(目前无效)", "局外系统")]
  public static void AddWeakPet(int itemID)
  {
  }

  [JahroCommand("联机加入房间", "", "联机相关")]
  public static void TestMultiplayerJoinRoom()
  {
    RoomManagerDemo.SendCreateRoomReq();
    Timing.CallDelayed(1f, (Action) (() => RoomManagerDemo.SendJoinRoomReq()));
  }

  [JahroCommand("联机获取关卡状态", "", "联机相关")]
  public static void CommandMultiplayerLevelInfo()
  {
    RoomManagerDemo.SendActionSubMsg<C_GM>(new C_GM()
    {
      Cmd = "LevelInfo"
    });
  }

  [JahroCommand("联机掉落创建", "", "联机相关")]
  public static void CommandMultiplayerLevelInfo(int id, int num)
  {
    RoomManagerDemo.SendActionSubMsg<C_GM>(new C_GM()
    {
      Cmd = "CreateDrop",
      Param = $"{id}|{num}"
    });
  }

  [JahroCommand("联机复活", "", "联机相关")]
  public static void CommandMultiplayerResurrection()
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      RoomManagerDemo.SendActionSubMsg<CS_Resurrection>(new CS_Resurrection());
    else
      Singleton<CharacterManager>.GetInstance().Character.Resurrect();
  }

  [JahroCommand("联机自杀", "", "联机相关")]
  public static void CommandMultiplayerKillSelf()
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      RoomManagerDemo.SendActionSubMsg<C_GM>(new C_GM()
      {
        Cmd = "KillSelf"
      });
    else
      Singleton<CharacterManager>.GetInstance().Character.SetDemiDead();
  }

  [JahroCommand("清理背包", "", "联机相关")]
  public static void CheatCleanupBag()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatCleanBagRequest());
  }

  [JahroCommand("开启LuaProfiler", "", "测试")]
  public static void CommandLuaProfiler() => Debug.Log((object) "没有开启LuaProfiler宏");

  [JahroCommand("关闭LuaProfiler", "", "测试")]
  public static void CommandCloseLuaProfiler() => Debug.Log((object) "没有开启LuaProfiler宏");

  [JahroCommand("卸载资源", "", "测试")]
  public static void UnloadRes() => UniRx.Async.UniTaskExtensions.Forget(ResourceManager.AsyncRelease());

  [JahroCommand("卸载未引用资源", "", "测试")]
  public static void UnloadRes2() => Resources.UnloadUnusedAssets();

  [JahroCommand("修改TextureStreaming", "", "测试")]
  public static void ChangeRenderScale(int num)
  {
    Debug.Log((object) ("系统内存:" + SystemInfo.systemMemorySize.ToString()));
    Debug.Log((object) ("实际已加载的纹理内存:" + Texture.currentTextureMemory.ToString()));
    Debug.Log((object) ("纹理期望的内存需求:" + Texture.desiredTextureMemory.ToString()));
    Debug.Log((object) ("所有纹理管理的内存:" + Texture.totalTextureMemory.ToString()));
    Debug.Log((object) ("流式系统的内存预算:" + Texture.targetTextureMemory.ToString()));
    Debug.Log((object) ("非流式纹理的内存:" + Texture.nonStreamingTextureMemory.ToString()));
    if (num == 1)
    {
      QualitySettings.streamingMipmapsActive = true;
      QualitySettings.streamingMipmapsMemoryBudget = 512f;
      QualitySettings.streamingMipmapsRenderersPerFrame = 24;
      QualitySettings.streamingMipmapsMaxLevelReduction = 2;
      QualitySettings.streamingMipmapsMaxFileIORequests = 12;
    }
    if (num == 2)
    {
      QualitySettings.streamingMipmapsActive = true;
      QualitySettings.streamingMipmapsMemoryBudget = 256f;
      QualitySettings.streamingMipmapsRenderersPerFrame = 12;
      QualitySettings.streamingMipmapsMaxLevelReduction = 3;
      QualitySettings.streamingMipmapsMaxFileIORequests = 5;
    }
    if (num == 3)
    {
      QualitySettings.streamingMipmapsActive = true;
      QualitySettings.streamingMipmapsMemoryBudget = 128f;
      QualitySettings.streamingMipmapsRenderersPerFrame = 6;
      QualitySettings.streamingMipmapsMaxLevelReduction = 4;
      QualitySettings.streamingMipmapsMaxFileIORequests = 3;
    }
    if (num != 4)
      return;
    QualitySettings.streamingMipmapsActive = false;
  }

  [JahroCommand("测试获取oaid", "", "测试")]
  public static void ChangeRenderScale(string url)
  {
    Debug.Log((object) ("oaid:" + LuaCSharpBridgeUtil.GetSDKOaid()));
  }

  [JahroCommand("测试sdk登录", "", "测试")]
  public static void SdkLogin() => LuaCSharpBridgeUtil.LuaCallSdkLogin();

  [JahroCommand("测试sdk支付", "", "测试")]
  public static void SdkPay(string id)
  {
    LuaCSharpBridgeUtil.CallSdkPay(id, "", (Action<bool, int>) null);
  }

  [JahroCommand("测试sdk切换账号", "", "测试")]
  public static void SdkSwitchAccount() => Singleton<global::SDKManager>.instance.SwitchAccount();

  [JahroCommand("测试sdk上传支付", "", "测试")]
  public static void SetSDKTrackPay()
  {
    JsonData jsonData = new JsonData();
    jsonData["money"] = (JsonData) 10;
    jsonData["outOrderNo"] = (JsonData) 1;
    jsonData["shopItemID"] = (JsonData) 1;
    LuaCSharpBridgeUtil.SetSDKTrack(BuryingPointContent.PURCHASE, jsonData.ToString());
  }

  [JahroCommand("支付宝是否安装", "", "测试")]
  public static void lipayInstalle()
  {
    Debug.Log((object) ("支付宝是否安装: " + Singleton<PaymentManager>.instance.IsAlipayInstalled().ToString()));
  }

  [JahroCommand("开始资源下载", "", "测试")]
  public static void PatchDownload()
  {
    Singleton<PatchDownloaderManager>.instance.StartBackGroundDownload();
  }

  [JahroCommand("新手资源结束", "", "测试")]
  public static void ChangeNewHandState()
  {
    Singleton<PatchDownloaderManager>.instance.ChangeNewHandState();
  }

  [JahroCommand("输出战斗加载信息", "", "测试")]
  public static void OutputBattleDataLog()
  {
  }

  [JahroCommand("单人进入联机关", "", "联机相关")]
  public static void SingleEnterRoom(int levelID = 43400012)
  {
    GMTeamEnterLevelRequest enterLevelRequest = new GMTeamEnterLevelRequest();
    enterLevelRequest.LeveL = levelID;
    RoomManagerDemo.SinglePlayerTestMode = true;
    NetworkManager.SendProtoMessage((IMessage) enterLevelRequest);
  }

  [JahroCommand("队伍选择关卡", "", "联机相关")]
  public static void RoomEnterRoom(int levelID = 43400012)
  {
    GlobalEvent.DispatchEvent("GmTeamEnterBattle", (object) levelID);
  }

  [JahroCommand("查找当前Window", "", "人物")]
  public static void CommandAddSkillEnergy()
  {
    GameObject.Find("CalculateWindow");
    GameObject.Find("LevelWindow");
    Transform visibleWindowExceptWin = GameEntry.Lua.GetStackVisibleWindowExceptWin();
    if ((bool) (UnityEngine.Object) visibleWindowExceptWin)
    {
      string name = visibleWindowExceptWin.name;
    }
    Singleton<UILayerManager>.instance.LogAllWindowNames();
    GameObject gameObject = GameObject.Find("UIPool");
    if (!(bool) (UnityEngine.Object) gameObject)
      return;
    foreach (UnityEngine.Object @object in gameObject.transform)
    {
      int num = (bool) @object ? 1 : 0;
    }
  }

  [JahroCommand("单人组队", "", "联机相关")]
  public static void SetSingleRoom() => GlobalEvent.DispatchEvent("GmTeamEnterBattle");

  [JahroCommand("连续发送5条招募消息", "", "联机相关")]
  public static void SendRecruitMessage()
  {
    for (int index = 1; index <= 5; ++index)
      NetworkManager.SendProtoMessage((IMessage) new SendMessageRequest()
      {
        Content = LuaCSharpBridgeUtil.StringToBytes($"作弊连需招募测试{index}"),
        Type = Protos.RoomType.RecruitRoom
      });
  }

  [JahroCommand("返回主界面", "", "联机相关")]
  public static void GoBackToMain()
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      LuaCSharpBridgeUtil.LeaveCityToMainCity();
      NetworkManager.SendProtoMessage((IMessage) new OperateTeamRequest()
      {
        Type = TeamOperateType.ExitTeam
      });
    }
    else
      FightDataManager.SetGameState(TPS.RunTime.Battle.GameState.GameDefeat);
  }

  [JahroCommand("地图炮", "", "怪物")]
  public static void CommandMapKill()
  {
    IReadOnlyList<EnemyUnit> allUnit = Singleton<EnemyManager>.instance.GetAllUnit();
    if (allUnit == null || ((IReadOnlyCollection<EnemyUnit>) allUnit).Count == 0)
      return;
    foreach (EnemyUnit enemyUnit in (IEnumerable<EnemyUnit>) allUnit)
    {
      if (enemyUnit != null && !enemyUnit.IsDead && !enemyUnit.HasState(StateFlag.Invincible))
      {
        enemyUnit.SetDead(true);
        if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
          RoomManagerDemo.SendActionSubMsg<CS_Damage>(new CS_Damage()
          {
            NetworkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) enemyUnit),
            Damage = 1000000
          });
      }
    }
  }

  [JahroCommand("添加角色经验", "", "人物")]
  public static void CommandAddCharacterExp(int expVal)
  {
    int excelId = Singleton<CharacterManager>.instance.Character.ExcelID;
    List<int> fightCharacterId = Singleton<LevelManager>.instance.GetAllFightCharacterID();
    FormulaUtilities.FinalMonsterExp finalMonsterExp = FormulaCalculate.FinalMonsterExp;
    finalMonsterExp.MonsterExp = (double) expVal;
    finalMonsterExp.ExpBuff1 = 0.0;
    finalMonsterExp.ExpBuff2 = 0.0;
    finalMonsterExp.ExpBuff3 = 0.0;
    float num1 = (float) finalMonsterExp.GetValue();
    finalMonsterExp.ExpBuff1 = (double) Singleton<LevelManager>.instance.xPBoostVal;
    finalMonsterExp.ExpBuff2 = (double) Singleton<LevelManager>.instance.tmpXpBoostVal;
    float num2 = (float) finalMonsterExp.GetValue();
    int mainCharaID = excelId;
    double finalExp = (double) num1;
    double boostFinalExp = (double) num2;
    FightDataManager.AddCharacterExp(fightCharacterId, mainCharaID, (float) finalExp, (float) boostFinalExp);
  }

  [JahroCommand("添加我的荣誉", "", "社团数据")]
  public static void AddGuildSelfHonor(int count = 0)
  {
    NetworkManager.SendProtoMessage((IMessage) new GMAddGuildPointRequest()
    {
      Point = count
    });
  }

  [JahroCommand("重置社团任务", "", "社团数据")]
  public static void RefreshGuildQuest()
  {
    NetworkManager.SendProtoMessage((IMessage) new GMAddGuildPointRequest()
    {
      Point = -1
    });
  }

  [JahroCommand("社团交互物满级", "", "社团数据")]
  public static void SetGuildLevelMax()
  {
    NetworkManager.SendProtoMessage((IMessage) new GMGuildRepairRequest());
  }

  [JahroCommand("添加指定悬赏", "", "局外系统")]
  public static void CommandAddBounty(int EventID, int BountyID)
  {
    if (EventID <= 0 || BountyID <= 0)
      return;
    NetworkManager.SendProtoMessage((IMessage) new CheatAddBountyRequest()
    {
      EventID = EventID,
      BountyID = BountyID
    });
  }

  [JahroCommand("重置AnimationMode", "", "局外系统")]
  public static void CommandRoleCurrentAnimationMode(AnimationMode mode)
  {
    if (mode == AnimationMode.None)
      return;
    GlobalEvent.DispatchEvent("CheatAnimationModeChangeEvent", (object) mode);
  }

  [JahroCommand("分享码生成作弊", "", "系统")]
  public static void CommandLinkCompressor(string content)
  {
    LuaCSharpBridgeUtil.ShowTips(LinkCompressor.CompressLink(content));
  }

  [JahroCommand("科研一键作弊", "科技树全上限，角色五级，武器全槽位", "局外系统")]
  public static void CommandScience()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatFrameSkillAndWeaponSlotRequest());
  }

  [JahroCommand("科研点数一键添加", "科研通用点数100", "局外系统")]
  public static void CommandResearchPoint()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatSearchPointRequest());
  }

  [JahroCommand("Mod四合一", "mod+mod+mod+mod=mod", "局外系统")]
  public static void CommandCheatTransformNormal(
    int randomTimes,
    int[] modRare,
    PolarityType[] polarityType,
    ModType[] modTypes)
  {
    CheatTransformNormalRequest transformNormalRequest = new CheatTransformNormalRequest();
    transformNormalRequest.RandCount = randomTimes;
    for (int index = 0; index < modRare.Length; ++index)
      transformNormalRequest.InputRare.Add((IEnumerable<int>) modRare);
    for (int index = 0; index < polarityType.Length; ++index)
      transformNormalRequest.InputPolarity.Add((int) polarityType[index]);
    for (int index = 0; index < modTypes.Length; ++index)
      transformNormalRequest.InputModType.Add((int) modTypes[index]);
    NetworkManager.SendProtoMessage((IMessage) transformNormalRequest);
  }

  [JahroCommand("作弊QuestShow", "上限50", "任务")]
  public static void CommonCheatQuestShowMulti(int questShowID, int count)
  {
    if (questShowID <= 0 || count <= 0)
      return;
    count = count > 50 ? 50 : count;
    NetworkManager.SendProtoMessage((IMessage) new CheatQuestShowMultiRequest()
    {
      QuestShowID = questShowID,
      Count = count
    });
  }

  [JahroCommand("作弊添加失物邮件", "输入邮件数量", "系统")]
  public static void CommonCheatAddLostMailRequest(int mailCount)
  {
    if (mailCount <= 0)
      return;
    NetworkManager.SendProtoMessage((IMessage) new CheatAddLostMailRequest()
    {
      Count = mailCount
    });
  }

  [JahroCommand("修改场景后处理", "", "测试")]
  public static void ChangeMaincameraGlobalVolumeState()
  {
    if (Singleton<CutSceneManager>.GetInstance() == null)
      return;
    Volume volume = Singleton<CutSceneManager>.instance.Volume;
    if (!(bool) (UnityEngine.Object) volume)
      return;
    bool enabled = volume.enabled;
    volume.enabled = !enabled;
    Debug.Log((object) $"已修改后处理{volume.gameObject.name}, 当前状态: {!enabled}");
  }

  [JahroCommand("取消活动不再弹窗", "输入活动 id", "本地记录")]
  public static void CommonCheatClearActivityNotPopupRecord(int id)
  {
    if (id <= 0)
      return;
    string key = id.ToString();
    RecordManager.SaveRecord(LuaCSharpBridgeUtil.GetUserUid() + key, key, "");
  }

  [JahroCommand("取消广告不再弹窗", "输入广告 id", "本地记录")]
  public static void CommonCheatClearAdvertiseNotPopupRecord(int id)
  {
    string str = LuaCSharpBridgeUtil.GetUserUid() + "AdvertiseWindow";
    if (id <= 0)
      RecordManager.CleanRecord(str);
    else
      RecordManager.SaveRecord(str, id.ToString(), 0);
  }

  [JahroCommand("清空商城购买记录", "", "玩家数据")]
  public static void CommonCheatClearShopBuyInfoRecord()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatClearShopBuyInfoRequest());
  }

  [JahroCommand("完成RR突破条件", "突破1级/突破到满级", "系统")]
  public static void CommandCheatRoadSRankBreak(bool fullLevel)
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatRoadSRankBreakRequest()
    {
      Full = fullLevel
    });
  }

  [JahroCommand("开关Loading视频", "", "测试")]
  public static void ForcePlayLoadingMedia()
  {
    if (VideoManager.LoadingVideoPlaying)
      GlobalEvent.DispatchEvent("MediaLoadingWindowEvent");
    else
      Singleton<VideoManager>.instance.PlayLoadingMedia(61332002);
  }

  [JahroCommand("设置玩家回归 ID", "输入 ReturnEvent.csv 中的 ID", "玩家数据")]
  public static void CommonCheatSetUserReturnBackID(int id)
  {
    if (id <= 0)
      return;
    NetworkManager.SendProtoMessage((IMessage) new CheatSetBackFlagRequest()
    {
      BackID = id
    });
  }

  [JahroCommand("解锁所有社团研究项目", "解锁社团所有研究项目", "社团数据")]
  public static void UnlockGuildResearch()
  {
    NetworkManager.SendProtoMessage((IMessage) new CheatGuildResearchRequest());
  }

  [JahroCommand("设置里程碑值", "设置里程碑值(campID,Score)", "活动数据")]
  public static void SetMileScore(int campID, int score)
  {
    if (campID <= 0 || score <= 0)
      return;
    NetworkManager.SendProtoMessage((IMessage) new CheatSetMileScoreRequest()
    {
      CampID = campID,
      Score = score
    });
  }

  [JahroCommand("修改自己选的阵容", "修改自己选的里程碑(CampID)", "活动数据")]
  public static void ChangeUserCamp(int campID)
  {
    if (campID <= 0)
      return;
    NetworkManager.SendProtoMessage((IMessage) new CheatChangeUserCampRequest()
    {
      CampID = campID
    });
  }

  [JahroCommand("完成指定悬赏", "完成指定的悬赏(EventID,BountyID)", "活动数据")]
  public static void CompleteBounty(int eventID, int bountyID)
  {
    if (eventID <= 0 || bountyID <= 0)
      return;
    NetworkManager.SendProtoMessage((IMessage) new CheatCompleteBountyRequest()
    {
      EventID = eventID,
      BountyID = bountyID
    });
  }
}
