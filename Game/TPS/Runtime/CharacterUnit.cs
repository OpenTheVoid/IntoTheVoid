// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Protos;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Level;
using TPS.RunTime.Skill;
using TPS.RunTime.Tools;
using TPSData;
using TPSFramework;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterUnit : BeUnit
{
  private static readonly SkillIndex[] ReplaceSkillArray = new SkillIndex[10]
  {
    SkillIndex.Skill_R,
    SkillIndex.Skill_A1,
    SkillIndex.Skill_P1,
    SkillIndex.Skill_A5,
    SkillIndex.Skill_A4,
    SkillIndex.Skill_DoubleJump,
    SkillIndex.Skill_ChargeJump,
    SkillIndex.Skill_QTE,
    SkillIndex.Skill_P1,
    SkillIndex.Skill_ExitTransform
  };
  private readonly SkillIndex[] _indices = new SkillIndex[2]
  {
    SkillIndex.Skill_N,
    SkillIndex.Skill_N2
  };
  protected bool _bHasAddEvent;
  private Dictionary<SkillIndex, SkillAbility> _mSkillAbilityMap;
  private SkillAbility[] _skillAbilitiesArray;

  protected Dictionary<SkillIndex, int> SkillMap { get; set; }

  private Dictionary<int, (int, int)> treeSkillMap { get; set; }

  public CharacterObject beObject
  {
    get => (CharacterObject) base.beObject;
    set => base.beObject = (BeObject) value;
  }

  public override ThreatType threatType => ThreatType.Allied1;

  public override bool CanBeHurt
  {
    get
    {
      return this._canBeHurt && !GlobalSystemState.HasFlag(GlobalSystemFlag.CharacterInvincible) && !GlobalSystemState.HasFlag(GlobalSystemFlag.TrainingInvincible);
    }
    set => this._canBeHurt = value;
  }

  public CharacterSht characterSht { get; protected set; }

  public ModType WeaponAudioType { get; set; }

  public int WeaponID { get; set; }

  public int WeaponItemID { get; set; }

  public WeaponSht weaponSht { get; protected set; }

  public float weaponElementFlagDmg { get; protected set; }

  public int WeaponIndex { get; protected set; }

  public FrameSht frameSht { get; protected set; }

  public int frameID { get; protected set; }

  public int frameItemID { get; protected set; }

  public int oriFrameRank { get; protected set; }

  public int frameRank { get; protected set; }

  public int frameExp { get; protected set; }

  public virtual int AttrCharaID => this.characterSht.ID;

  public int oriWeaponRank { get; protected set; }

  public int WeaponRank { get; protected set; }

  public int WeaponExp { get; protected set; }

  public bool WeaponIsSniper { get; protected set; }

  public List<Tuple<ModSht, int>> weaponMods { get; protected set; }

  public List<Tuple<ModSht, int>> frameMods { get; protected set; }

  public List<Tuple<ModSht, int>> allMods { get; protected set; }

  public Action<CharacterObject> combineSkeletonMeshEvent { get; set; }

  public Dictionary<int, FrameAccessorySht> accessoryDict
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.beObject)
        return (Dictionary<int, FrameAccessorySht>) null;
      return this.beObject.characterAccessoryData?.accessoryDict;
    }
  }

  public FrameCommonAccessorySht cloakFrameCommonAccessorySht
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.beObject)
        return (FrameCommonAccessorySht) null;
      return this.beObject.characterAccessoryData?.cloakFrameCommonAccessorySht;
    }
  }

  public FrameCommonAccessorySht helmetFrameCommonAccessorySht
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.beObject)
        return (FrameCommonAccessorySht) null;
      return this.beObject.characterAccessoryData?.helmetFrameCommonAccessorySht;
    }
  }

  public FrameCommonAccessorySht tailFrameCommonAccessorySht
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.beObject)
        return (FrameCommonAccessorySht) null;
      return this.beObject.characterAccessoryData?.tailFrameCommonAccessorySht;
    }
  }

  public FrameCommonAccessorySht circletFrameCommonAccessorySht
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.beObject)
        return (FrameCommonAccessorySht) null;
      return this.beObject.characterAccessoryData?.circletFrameCommonAccessorySht;
    }
  }

  public FrameCommonAccessorySht afterimageFrameCommonAccessorySht
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.beObject)
        return (FrameCommonAccessorySht) null;
      return this.beObject.characterAccessoryData?.afterimageFrameCommonAccessorySht;
    }
  }

  public FrameCommonAccessorySht suspensionFrameCommonAccessorySht
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.beObject)
        return (FrameCommonAccessorySht) null;
      return this.beObject.characterAccessoryData?.suspensionFrameCommonAccessorySht;
    }
  }

  public FrameCommonAccessorySht phantomFrameCommonAccessorySht
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.beObject)
        return (FrameCommonAccessorySht) null;
      return this.beObject.characterAccessoryData?.phantomFrameCommonAccessorySht;
    }
  }

  public FrameCommonAccessorySht wingFrameCommonAccessorySht
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.beObject)
        return (FrameCommonAccessorySht) null;
      return this.beObject.characterAccessoryData?.wingFrameCommonAccessorySht;
    }
  }

  public CharacterAccessoryData characterAccessoryData
  {
    get
    {
      return !(bool) (UnityEngine.Object) this.beObject ? (CharacterAccessoryData) null : this.beObject.characterAccessoryData;
    }
  }

  public bool UpdateCurrent { get; set; } = true;

  public bool LockX
  {
    get
    {
      return (UnityEngine.Object) this.beObject != (UnityEngine.Object) null && (UnityEngine.Object) this.beObject.CharacterLocomotion != (UnityEngine.Object) null && this.beObject.CharacterLocomotion.LockX;
    }
    set
    {
      if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) this.beObject.CharacterLocomotion != (UnityEngine.Object) null))
        return;
      this.beObject.CharacterLocomotion.LockX = value;
    }
  }

  public bool LockY
  {
    get
    {
      return (UnityEngine.Object) this.beObject != (UnityEngine.Object) null && (UnityEngine.Object) this.beObject.CharacterLocomotion != (UnityEngine.Object) null && this.beObject.CharacterLocomotion.LockY;
    }
    set
    {
      if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) this.beObject.CharacterLocomotion != (UnityEngine.Object) null))
        return;
      this.beObject.CharacterLocomotion.LockY = value;
      this.beObject.CharacterLocomotion.AllowUseGravity = !value;
    }
  }

  public bool LockZ
  {
    get
    {
      return (UnityEngine.Object) this.beObject != (UnityEngine.Object) null && (UnityEngine.Object) this.beObject.CharacterLocomotion != (UnityEngine.Object) null && this.beObject.CharacterLocomotion.LockZ;
    }
    set
    {
      if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) this.beObject.CharacterLocomotion != (UnityEngine.Object) null))
        return;
      this.beObject.CharacterLocomotion.LockZ = value;
    }
  }

  public bool DoubleJumpSkill => this.GetDoubleJumpSkill() > 0;

  public bool ChargeJump => this.GeChargeJumpSkill() > 0;

  public override void OnInit()
  {
    this.m_BeUnitCamp = BeUnitCamp.Character1;
    this._mSkillAbilityMap = new Dictionary<SkillIndex, SkillAbility>();
    this.characterSht = (CharacterSht) Singleton<ExcelDataLoader>.GetInstance().Get(this.ExcelID, typeof (CharacterSht));
    this.InitFrameData();
    this.InitWeaponData();
    this.InitModData();
    base.OnInit();
  }

  protected virtual void InitFrameData()
  {
    FriendCampUnitType characterType = FriendCampUnitType.NormalCharacter;
    ItemData itemData = (ItemData) null;
    if (this.excelID == Singleton<TeamManager>.GetInstance().MechaID)
    {
      if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
        this.InitDefaultFrame();
      else
        itemData = this.InitMechaFrameData(ref characterType);
    }
    else
    {
      itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this);
      characterType = itemData.ItemDataToCharacterFriendCampType();
    }
    if (itemData != null)
    {
      int frameShtID;
      int frameItemID;
      int frameRank;
      int frameExp;
      Singleton<FriendlyUnitAttributeService>.instance.GetUnitFrameData(itemData, out frameShtID, out frameItemID, out frameRank, out frameExp, characterType);
      this.frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameShtID);
      if (this.frameSht != null)
        this.frameID = this.frameSht.ID;
      this.frameRank = frameRank;
      this.frameExp = frameExp;
      this.frameItemID = frameItemID;
      this.oriFrameRank = this.frameRank;
    }
    if (this.frameSht == null)
      LogManager.LogError($"@策划 人物ID={this.characterSht.ID}没有找到对应的战甲数据");
    else
      this.beObject.RefreshAimIkPoint(this.frameSht.GunPoint, this.frameSht.GunTail);
  }

  private ItemData InitMechaFrameData(ref FriendCampUnitType characterType)
  {
    if (Singleton<LevelManager>.instance.levelMechaData == null)
      return (ItemData) null;
    ItemData itemData;
    if (!Singleton<LevelManager>.instance.levelMechaData.GetMechaData(out itemData))
    {
      LogManager.LogError($"cant find mechaData ID={this.characterSht.ID}");
    }
    else
    {
      LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
      bool flag = levelMechaData != null && levelMechaData.GetPreMecha(this.characterSht.ID, out int _);
      characterType = flag ? FriendCampUnitType.TempMechaCharacter : FriendCampUnitType.MechaCharacter;
    }
    return itemData;
  }

  protected void InitDefaultFrame()
  {
    if (this.frameSht != null)
      return;
    int defaultFrame = this.characterSht.DefaultFrame;
    if (defaultFrame <= 0)
      return;
    ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(defaultFrame);
    if (itemSht == null)
      return;
    this.frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(itemSht.LinkID);
    if (this.frameSht != null)
      this.frameID = this.frameSht.ID;
    this.frameRank = 1;
    this.oriFrameRank = 1;
    this.frameExp = 0;
    this.frameItemID = defaultFrame;
  }

  public override void OnCreate()
  {
    base.OnCreate();
    this.RefreshWeaponEvent();
    this.ResetCharaModBuffs();
    this.AddGameEventIfNeed();
  }

  protected virtual void InitModData()
  {
    this.weaponMods = new List<Tuple<ModSht, int>>();
    this.frameMods = new List<Tuple<ModSht, int>>();
    this.allMods = new List<Tuple<ModSht, int>>();
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InFullyBattle)
    {
      ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this);
      if (itemDataByCharacter != null && itemDataByCharacter.SeqID > 0)
      {
        Singleton<FriendlyUnitAttributeService>.instance.GetWeaponMod(itemDataByCharacter, this.weaponMods, FriendCampUnitType.NormalCharacter);
        Singleton<FriendlyUnitAttributeService>.instance.GetFrameMod(itemDataByCharacter, this.frameMods, FriendCampUnitType.NormalCharacter);
      }
      else if (Singleton<LevelManager>.instance.GetPreCharacter(this.characterSht.ID) != null)
      {
        Singleton<FriendlyUnitAttributeService>.instance.GetWeaponMod(itemDataByCharacter, this.weaponMods, FriendCampUnitType.TempCharacter);
        Singleton<FriendlyUnitAttributeService>.instance.GetFrameMod(itemDataByCharacter, this.frameMods, FriendCampUnitType.TempCharacter);
      }
      else if (this.characterSht.ID == Singleton<TeamManager>.instance.MechaID)
      {
        FriendCampUnitType characterType = FriendCampUnitType.MechaCharacter;
        int preCharacterID = 0;
        ItemData itemData;
        Singleton<LevelManager>.instance.levelMechaData.GetMechaData(out itemData);
        if (itemData != null)
        {
          LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
          if ((levelMechaData != null ? (levelMechaData.GetPreMecha(this.characterSht.ID, out preCharacterID) ? 1 : 0) : 0) != 0)
            characterType = FriendCampUnitType.TempMechaCharacter;
          Singleton<FriendlyUnitAttributeService>.instance.GetWeaponMod(itemData, this.weaponMods, characterType);
          Singleton<FriendlyUnitAttributeService>.instance.GetFrameMod(itemData, this.frameMods, characterType);
        }
      }
    }
    if (this.weaponMods == null || this.frameMods == null)
      this.allMods = (List<Tuple<ModSht, int>>) null;
    this.allMods = this.weaponMods.Concat<Tuple<ModSht, int>>((IEnumerable<Tuple<ModSht, int>>) this.frameMods).ToList<Tuple<ModSht, int>>();
  }

  protected override void InitStateMachine()
  {
    if (this.StateMachine == null)
    {
      this.StateMachine = (StateMachineBase) new CharacterStateMachine((BeUnit) this);
      this.StateMachine?.Init();
    }
    else
    {
      this.StateMachine.Refresh((BeUnit) this);
      this.StateMachine?.Init();
    }
  }

  protected override void Dying()
  {
    this.OnDyingBeforeEvent();
    this.VFX_OnDead();
    this.SetLocomotionDead(true);
    base.Dying();
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterUnit>("CharacterDead", this);
    this.ChangeNextCharacter();
  }

  public override bool Resurrect()
  {
    if (this.clientMarkDead || !this.IsDemiDead)
      return false;
    this.IsDemiDead = false;
    int num = GameConfigUtilities.ResurrectionState.Length > 1 ? 1 : 0;
    this.SetAttrValue(AttributeType.CurHp, this.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false) * (num != 0 ? GameConfigUtilities.ResurrectionState[0] : 1f));
    this.SetAttrValue(AttributeType.CurEnergy, this.GetAttrValue(AttributeType.MaxEnergy, AttributeStateType.Final, false) * (num != 0 ? GameConfigUtilities.ResurrectionState[1] : 1f));
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "OnResurrect");
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterUnit>("OnUIResurrect", this);
    if ((bool) (UnityEngine.Object) this.beObject)
      this.beObject.Resurrect();
    this.VFX_OnHoming();
    this.SetLocomotionDead(false);
    Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) this, 13149973);
    Singleton<BuffManager>.instance.AddBuff((IBuffTarget) this, 13149972);
    CharacterManager.ShowOrHideOnFxFollow(this.beObject.transform, true);
    return true;
  }

  public override void SetDemiDead()
  {
    if (this.IsDemiDead)
      return;
    base.SetDemiDead();
    this.VFX_OnDead();
    this.SetLocomotionDead(true);
    this.beObject.TryStopAbility(true);
    Singleton<EffectManager>.GetInstance().RemoveAllEffectsOnUnitDeath(this.UID);
    Singleton<BuffManager>.instance.AddBuff((IBuffTarget) this, 13149973);
    CharacterManager.ShowOrHideOnFxFollow(this.beObject.transform, false);
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterUnit>("CharacterDead", this);
    this.ChangeNextCharacter();
  }

  private void SetLocomotionDead(bool value)
  {
    if (!(bool) (UnityEngine.Object) this.beObject || !(bool) (UnityEngine.Object) this.beObject.CharacterLocomotion)
      return;
    this.beObject.CharacterLocomotion.IsDead = value;
  }

  public void SetRealDead()
  {
    this.IsDead = true;
    this.ChangeNextCharacter();
  }

  private void ChangeNextCharacter()
  {
    CharacterAsset objectAsset = (bool) (UnityEngine.Object) this.beObject ? this.beObject.objectAsset as CharacterAsset : (CharacterAsset) null;
    float delay = 1f;
    if ((UnityEngine.Object) objectAsset != (UnityEngine.Object) null)
      delay = (UnityEngine.Object) objectAsset != (UnityEngine.Object) null ? (float) objectAsset.deadTime / 1000f : 0.0f;
    Timing.CallDelayed(delay, (Action) (() =>
    {
      if (!this.IsDead || this != Singleton<CharacterManager>.GetInstance().Character)
        return;
      Singleton<TeamManager>.GetInstance().ChangeNextCharacter();
    }));
  }

  private void OnDyingBeforeEvent()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<CharacterUnit>("OnDyingBefore", this);
  }

  private static void Audio_OnDead()
  {
    Singleton<AudioManager>.GetInstance().PlayBeUnitVoice(61250297);
  }

  public void VFX_OnDead()
  {
    CharacterAsset objectAsset = (bool) (UnityEngine.Object) this.beObject ? this.beObject.objectAsset as CharacterAsset : (CharacterAsset) null;
    if ((UnityEngine.Object) objectAsset == (UnityEngine.Object) null)
      return;
    EffectTools.CreatDeadEffect((BeUnit) this, objectAsset);
    EffectTools.ChangeMaterial((BeObject) this.beObject, objectAsset.deadMaterialValueType);
  }

  public void VFX_OnHoming()
  {
    CharacterAsset objectAsset = (bool) (UnityEngine.Object) this.beObject ? this.beObject.objectAsset as CharacterAsset : (CharacterAsset) null;
    if ((UnityEngine.Object) objectAsset == (UnityEngine.Object) null)
      return;
    EffectTools.CreatHomingEffect((BeUnit) this, objectAsset);
    EffectTools.ChangeMaterial((BeObject) this.beObject, objectAsset.homingMaterialValueType);
  }

  public override void OnDestroy()
  {
    this.SetEntityUnLocked();
    this.StopAudio();
    base.OnDestroy();
    this.characterSht = (CharacterSht) null;
    this.weaponSht = (WeaponSht) null;
    this.characterAccessoryData?.Release();
  }

  protected override void DestroySkillAttr()
  {
    base.DestroySkillAttr();
    this.SkillMap?.Clear();
    this.SkillMap = (Dictionary<SkillIndex, int>) null;
    this.treeSkillMap?.Clear();
    this.treeSkillMap = (Dictionary<int, (int, int)>) null;
  }

  public void ReplaceSkill(SkillIndex skillIndex, int skillID)
  {
    if (skillIndex == SkillIndex.Skill_N || skillIndex == SkillIndex.Skill_N2)
      this.AddFireAttr(skillID);
    else
      this.AddSkillAttr(skillID);
    this._ReplaceSkill(skillIndex, skillID);
  }

  private void _ReplaceSkill(SkillIndex skillIndex, int skillID)
  {
    if (this.SkillMap != null)
      this.SkillMap[skillIndex] = skillID;
    if (!this.HasSkill(skillID))
      this.AddSkillGraph(skillID);
    if (this.HasSkillGraph(skillID))
      return;
    this.AddSkillGraph(skillID);
  }

  private void SetEntityUnLocked()
  {
    if (!((UnityEngine.Object) this.beObject != (UnityEngine.Object) null))
      return;
    EntityExtension.SetEntityInstanceLocked(this.beObject.Entity, false);
  }

  public override void AfterLoadClip()
  {
    if (!(bool) (UnityEngine.Object) this.beObject)
      return;
    this.beObject.SetLockLayer(false);
  }

  public void ForceStartSkillAbility(SkillIndex index)
  {
    SkillAbility skillAbility = this.GetSkillAbility(index);
    if (skillAbility == null || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.beObject.CharacterLocomotion == (UnityEngine.Object) null)
      return;
    skillAbility.AddFlag(SkillFlag.IgnoreBlockSkill);
    this.beObject.CharacterLocomotion.TryStartAbility((Ability) skillAbility);
    skillAbility.RemoveFlag(SkillFlag.IgnoreBlockSkill);
  }

  public void TryStartSkillAbility(SkillAbility ability)
  {
    if (ability == null || (UnityEngine.Object) this.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.beObject.CharacterLocomotion == (UnityEngine.Object) null)
      return;
    this.beObject.CharacterLocomotion.TryStartAbility((Ability) ability);
  }

  public void TryStartSkillAbility(SkillIndex index)
  {
    this.TryStartSkillAbility(this.GetSkillAbility(index));
  }

  public void TryStopSkillAbility(bool force = false)
  {
    if (this._mSkillAbilityMap == null || this._mSkillAbilityMap == null)
      return;
    foreach (SkillAbility skillAbility in new List<SkillAbility>((IEnumerable<SkillAbility>) this._mSkillAbilityMap.Values))
    {
      if (skillAbility != null && (UnityEngine.Object) this.beObject != (UnityEngine.Object) null && (UnityEngine.Object) this.beObject.CharacterLocomotion != (UnityEngine.Object) null)
        this.beObject.CharacterLocomotion.TryStopAbility((Ability) skillAbility, force);
    }
  }

  public void TryStopAbility(SkillIndex index, bool force = false)
  {
    SkillAbility skillAbility;
    if (this._mSkillAbilityMap != null && this._mSkillAbilityMap.TryGetValue(index, out skillAbility))
    {
      this.beObject.CharacterLocomotion.TryStopAbility((Ability) skillAbility, force);
    }
    else
    {
      switch (index)
      {
        case SkillIndex.Skill_FocusState:
          Opsive.UltimateCharacterController.Character.Abilities.FocusState focusStateAbility = this.beObject.FocusStateAbility;
          if (focusStateAbility == null)
            break;
          this.beObject.CharacterLocomotion.TryStopAbility((Ability) focusStateAbility, force);
          break;
        case SkillIndex.SupportWheel:
          SupportWheel supportWheelAbility = this.beObject.SupportWheelAbility;
          if (supportWheelAbility == null)
            break;
          this.beObject.CharacterLocomotion.TryStopAbility((Ability) supportWheelAbility, force);
          break;
      }
    }
  }

  public void TryStopSkillAbility(SkillIndex index, bool force = false)
  {
    SkillAbility skillAbility;
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null || this._mSkillAbilityMap == null || !this._mSkillAbilityMap.TryGetValue(index, out skillAbility))
      return;
    this.beObject.CharacterLocomotion.TryStopAbility((Ability) skillAbility, force);
  }

  public SkillAbility GetSkillAbility(SkillIndex skillIndex)
  {
    Dictionary<SkillIndex, SkillAbility> mSkillAbilityMap = this._mSkillAbilityMap;
    return mSkillAbilityMap == null ? (SkillAbility) null : CollectionExtensions.GetValueOrDefault<SkillIndex, SkillAbility>((IReadOnlyDictionary<SkillIndex, SkillAbility>) mSkillAbilityMap, skillIndex);
  }

  public bool IsDefaultFrame(int frameID)
  {
    return ExcelUtility.GetShtLinkID(this.characterSht.DefaultFrame) == frameID;
  }

  public SkillAbility[] GetSkillAbilities()
  {
    if (this._skillAbilitiesArray == null)
    {
      Dictionary<SkillIndex, SkillAbility> mSkillAbilityMap = this._mSkillAbilityMap;
      this._skillAbilitiesArray = mSkillAbilityMap != null ? mSkillAbilityMap.Values.ToArray<SkillAbility>() : (SkillAbility[]) null;
    }
    if (this._skillAbilitiesArray != null && this._mSkillAbilityMap != null && this._mSkillAbilityMap.Values.Count != this._skillAbilitiesArray.Length)
    {
      Dictionary<SkillIndex, SkillAbility> mSkillAbilityMap = this._mSkillAbilityMap;
      this._skillAbilitiesArray = mSkillAbilityMap != null ? mSkillAbilityMap.Values.ToArray<SkillAbility>() : (SkillAbility[]) null;
    }
    return this._skillAbilitiesArray;
  }

  public void AddSkillAbility(SkillIndex skillIndex, SkillAbility skillAbility)
  {
    if (this._mSkillAbilityMap == null)
      return;
    this._mSkillAbilityMap[skillIndex] = skillAbility;
  }

  public override void Move(ref SkillRootMotion rootMotion)
  {
    Vector3 delPos = rootMotion.GetDelPos();
    Quaternion rotWorld = rootMotion.GetRotWorld();
    if (delPos == this.beObject.transform.position || delPos.IsNaN())
      return;
    UltimateCharacterLocomotion characterLocomotion = this.beObject.CharacterLocomotion;
    Quaternion rotation = characterLocomotion.transform.rotation * rotWorld;
    bool flag1 = (double) delPos.magnitude > 1.0 / 1000.0;
    bool flag2 = this.Approximately(rotWorld, (Quaternion) quaternion.identity, 0.01f);
    if (flag1 & flag2)
      characterLocomotion.SetPositionAndRotation(delPos, rotation, false, false);
    else if (flag1)
    {
      characterLocomotion.SetPosition(delPos, false);
    }
    else
    {
      if (!flag2)
        return;
      characterLocomotion.SetRotation(rotation, false);
    }
  }

  public bool Approximately(Quaternion quatA, Quaternion value, float acceptableRange)
  {
    return 1.0 - (double) Mathf.Abs(Quaternion.Dot(quatA, value)) < (double) acceptableRange;
  }

  protected override void InitCamp()
  {
    base.InitCamp();
    this.Camp = CampType.Char;
  }

  protected override void InitSkill()
  {
    base.InitSkill();
    foreach ((SkillIndex index, int skillId) in this.GetInitSkill())
    {
      this.AllSkill.Add(skillId);
      Singleton<SkillManager>.GetInstance().CreatSkillUnitBase(index, skillId, (BeUnit) this);
    }
    this.InitMechaSkill();
  }

  protected virtual void InitMechaSkill()
  {
  }

  private IEnumerable<(SkillIndex, int)> GetInitSkill()
  {
    CharacterUnit characterUnit = this;
    int[] numArray = characterUnit.GetSkillA4();
    int index;
    for (index = 0; index < numArray.Length; ++index)
    {
      int num = numArray[index];
      if (num != 0)
        yield return (SkillIndex.Skill_A4, num);
    }
    numArray = (int[]) null;
    numArray = characterUnit.GetFrameSkillN();
    for (index = 0; index < numArray.Length; ++index)
    {
      int num = numArray[index];
      if (num != 0)
        yield return (SkillIndex.Skill_N, num);
    }
    numArray = (int[]) null;
    int doubleJumpSkill = characterUnit.GetDoubleJumpSkill();
    if (doubleJumpSkill > 0)
      yield return (SkillIndex.Skill_DoubleJump, doubleJumpSkill);
    int num1 = characterUnit.GeChargeJumpSkill();
    if (num1 > 0)
      yield return (SkillIndex.Skill_ChargeJump, num1);
    SkillIndex[] initialSKills = Singleton<LevelManager>.instance.battleModeType == BattleModeType.InSimplerBattle ? SkillTools.SIMPLESKILLINDEX : SkillTools.SKILLINDEX;
    SkillIndex[] skillIndexArray = initialSKills;
    for (index = 0; index < skillIndexArray.Length; ++index)
    {
      SkillIndex skillIndex = skillIndexArray[index];
      int skillId = characterUnit.GetSkillID(skillIndex);
      if (skillId != 0)
      {
        characterUnit.SkillAttr.AddSkillAttr(skillIndex, skillId);
        yield return (skillIndex, skillId);
      }
    }
    skillIndexArray = (SkillIndex[]) null;
    foreach (SkillIndex skillIndex in initialSKills)
    {
      int skillId = characterUnit.GetSkillID(skillIndex);
      if (skillId != 0 && (skillIndex == SkillIndex.Skill_R || skillIndex == SkillIndex.Skill_A5 || skillIndex == SkillIndex.Skill_A4 || skillIndex == SkillIndex.Skill_N || skillIndex == SkillIndex.Skill_A1 || skillIndex == SkillIndex.Skill_AC))
      {
        AllSkillSht allSkillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillId);
        if (allSkillSht != null)
        {
          foreach (int num2 in allSkillSht.SkillSwitchGroup)
            characterUnit.AllSkill.Add(num2);
        }
      }
    }
  }

  public void AddMechSkill(int mechaSkill)
  {
    if (mechaSkill == 0)
      return;
    this.SkillAttr.AddSkillAttr(SkillIndex.Skill_M, mechaSkill);
    MechaSkill skillUnit;
    if (!Singleton<SkillManager>.GetInstance().TryCreate<MechaSkill>(mechaSkill, (BeUnit) this, out skillUnit))
      return;
    skillUnit.RuntimeType = SkillIndex.Skill_M;
    this.AllSkill.Add(mechaSkill);
  }

  public void MechAddNormalSkill(int mechaSkill)
  {
    if (mechaSkill == 0)
      return;
    this.SkillAttr.AddSkillAttr(SkillIndex.Skill_Replace, mechaSkill);
    Singleton<SkillManager>.GetInstance().Create<NormalSkill>(mechaSkill, (BeUnit) this).RuntimeType = SkillIndex.Skill_Replace;
    this.AllSkill.Add(mechaSkill);
  }

  protected override StateFlag SetBuffStateToObjectState(StateType type)
  {
    StateFlag objectState = StateFlag.NUll;
    switch (type)
    {
      case StateType.Stun:
        objectState = StateFlag.InterruptSkills | StateFlag.UnArm | StateFlag.BlockInputMove | StateFlag.BlockInputSkill | StateFlag.BlockInputJump | StateFlag.Stun;
        break;
      case StateType.Root:
        objectState = StateFlag.InterruptSkills | StateFlag.BlockInputMove | StateFlag.BlockInputJump | StateFlag.FalterFall;
        break;
      case StateType.Silence:
        objectState = StateFlag.InterruptSkills | StateFlag.BlockInputSkill;
        break;
      case StateType.Invincible:
        objectState = StateFlag.Invincible;
        break;
      case StateType.Invisible:
        objectState = StateFlag.Invincible;
        break;
      case StateType.UnArm:
        objectState = StateFlag.UnArm;
        break;
      case StateType.Ghost:
        objectState = StateFlag.Ghost;
        break;
    }
    return objectState;
  }

  public virtual int GetSkillReLoadExcelID() => this.weaponSht.Skill_AC;

  public override int GetWeaponSkillExcelID() => this.WeaponID;

  public virtual bool IsSkillInCd(int index)
  {
    LogManager.LogError(" 暂不支持通过 Index 去获取 人物角色技能 CD 状态");
    return false;
  }

  public override float GetSkillCoolDownByID(int skillID)
  {
    return (float) Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillID).CoolDown;
  }

  public int PlayerChangeCharacterSkill(SkillIndex skillIndex = SkillIndex.Null, bool forceUpdateAnim = false)
  {
    int skillId = this.GetSkillID(skillIndex);
    if (skillId != 0)
    {
      SkillAbility skillAbility = this.GetSkillAbility(skillIndex);
      if (skillAbility != null)
        this.beObject.CharacterLocomotion.TryStartAbility((Ability) skillAbility);
      this.beObject.StartSkillAnim(skillId, SkillIndex.Skill_N, SkillFrameData.Default());
      if (forceUpdateAnim)
        this.beObject.UpdateSkillAnim(skillId, 0, SkillFrameData.Default(), true);
    }
    return skillId;
  }

  protected virtual void InitWeaponData() => this.RefreshWeaponData();

  private void RefreshWeaponData()
  {
    FriendCampUnitType characterType = FriendCampUnitType.NormalCharacter;
    ItemData itemData = (ItemData) null;
    this.GetUnitTypeWithItemData(ref characterType, ref itemData);
    if (characterType == FriendCampUnitType.Null)
      return;
    int weaponID;
    int weaponSeqID;
    int weaponItemID;
    int weaponExp;
    int weaponRank;
    Singleton<FriendlyUnitAttributeService>.instance.GetUnitWeaponData(itemData, out weaponID, out weaponSeqID, out weaponItemID, out weaponExp, out weaponRank, characterType);
    this.WeaponItemID = weaponItemID;
    this.WeaponID = weaponID;
    this.WeaponExp = weaponExp;
    this.WeaponRank = weaponRank;
    this.oriWeaponRank = weaponRank;
    this.weaponSht = Singleton<ExcelDataLoader>.GetInstance().Get<WeaponSht>(this.WeaponID);
    WeaponSht weaponSht1 = this.weaponSht;
    this.weaponElementFlagDmg = weaponSht1 != null ? ((IEnumerable<float>) weaponSht1.WeaponElementFlagDmg).Sum() : 0.0f;
    this.WeaponIndex = weaponSeqID;
    WeaponSht weaponSht2 = this.weaponSht;
    this.WeaponIsSniper = weaponSht2 != null && ((IEnumerable<ModType>) weaponSht2.ModType).Contains<ModType>(ModType.Sniper);
    WeaponSht weaponSht3 = this.weaponSht;
    this.WeaponAudioType = weaponSht3 != null ? weaponSht3.WeaponAudioType : ModType.Null;
  }

  public bool IsNetworkedMecha()
  {
    if (!(this is PlayerUnit))
      return false;
    if (this.characterSht != null)
      return this.characterSht.CampType == CampType.Mecha;
    CharacterSht characterSht = (CharacterSht) Singleton<ExcelDataLoader>.GetInstance().Get(this.ExcelID, typeof (CharacterSht));
    return characterSht != null && characterSht.CampType == CampType.Mecha;
  }

  private void GetUnitTypeWithItemData(ref FriendCampUnitType characterType, ref ItemData itemData)
  {
    if (this.IsNetworkedMecha())
    {
      Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) this);
      characterType = FriendCampUnitType.MechaCharacter;
      itemData = ((PlayerUnit) this).itemData;
    }
    else if (this.characterSht.ID == Singleton<TeamManager>.instance.MechaID)
    {
      LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
      bool flag = levelMechaData != null && levelMechaData.GetPreMecha(this.characterSht.ID, out int _);
      characterType = Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle ? FriendCampUnitType.TestMechaCharacter : (flag ? FriendCampUnitType.TempMechaCharacter : FriendCampUnitType.MechaCharacter);
      if (Singleton<LevelManager>.instance.levelMechaData == null)
        return;
      Singleton<LevelManager>.instance.levelMechaData.GetMechaData(out itemData);
    }
    else
    {
      itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) this);
      if (itemData == null)
      {
        LogManager.LogError($"Bug !! Dont Find ItemData by CharacterID={this.characterSht.ID}");
        characterType = FriendCampUnitType.Null;
      }
      else
        characterType = itemData.ItemDataToCharacterFriendCampType();
    }
  }

  public void RefreshDataWhileUpgrade()
  {
    try
    {
      ItemData itemData = (ItemData) null;
      FriendCampUnitType characterType = FriendCampUnitType.NormalCharacter;
      this.GetUnitTypeWithItemData(ref characterType, ref itemData);
      if (itemData == null || characterType == FriendCampUnitType.Null)
        return;
      int weaponExp;
      int weaponRank;
      Singleton<FriendlyUnitAttributeService>.instance.GetUnitWeaponData(itemData, out int _, out int _, out int _, out weaponExp, out weaponRank, characterType);
      this.WeaponExp = weaponExp;
      this.WeaponRank = weaponRank;
      this.oriWeaponRank = weaponRank;
      int frameRank;
      int frameExp;
      Singleton<FriendlyUnitAttributeService>.instance.GetUnitFrameData(itemData, out int _, out int _, out frameRank, out frameExp, characterType);
      this.frameExp = frameExp;
      if (frameRank <= this.frameRank)
        return;
      this.frameRank = frameRank;
      this.oriFrameRank = this.frameRank;
      this.AddSkillBuff(this.frameSht.Skill_P4);
    }
    catch (Exception ex)
    {
      LogManager.LogError("RefreshDataWhileUpgrade =>" + ex.Message);
    }
  }

  public void RefreshWeaponDataWhileUpgrade(int newRank)
  {
    if (this.WeaponRank >= newRank)
      return;
    this.WeaponRank = newRank;
  }

  public void RefreshFrameDataWhileUpgrade(int newRank)
  {
    try
    {
      if (this.frameRank >= newRank)
        return;
      this.frameRank = newRank;
      this.AddSkillBuff(this.frameSht.Skill_P4);
    }
    catch (Exception ex)
    {
      LogManager.LogError("RefreshFrameDataWhileUpgrade =>" + ex.Message);
    }
  }

  private void RefreshWeaponEvent() => Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "ChangeWeapon");

  private void InvokePassiveSkill()
  {
    this.AddSkillBuff(this.characterSht.Skill_P3);
    this.AddTreeSkillBuff();
    this.AddSkillBuff(this.frameSht.Skill_P4);
    this.AddSkillBuff(this.weaponSht.TriggerEffect);
  }

  private void AddTreeSkillBuff()
  {
    Dictionary<int, (int, int)> treeSkillMap = this.treeSkillMap;
    if (treeSkillMap == null || treeSkillMap.Count <= 0)
      return;
    foreach (KeyValuePair<int, (int, int)> treeSkill in this.treeSkillMap)
    {
      FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(treeSkill.Value.Item1);
      if (frameSkillTreeSht != null)
      {
        int[] skillP4 = frameSkillTreeSht.Skill_P4;
        if (skillP4 != null && skillP4.Length > 0)
          this.AddSkillBuff(frameSkillTreeSht.Skill_P4);
      }
    }
  }

  private void RemoveTreeSkillBuff()
  {
    Dictionary<int, (int, int)> treeSkillMap = this.treeSkillMap;
    if (treeSkillMap == null || treeSkillMap.Count <= 0)
      return;
    foreach (KeyValuePair<int, (int, int)> treeSkill in this.treeSkillMap)
    {
      FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(treeSkill.Value.Item1);
      if (frameSkillTreeSht != null)
      {
        int[] skillP4 = frameSkillTreeSht.Skill_P4;
        if (skillP4 != null && skillP4.Length > 0)
          this.RemoveSkillBuff(frameSkillTreeSht.Skill_P4);
      }
    }
  }

  protected virtual bool AddGameEventIfNeed()
  {
    if (this._bHasAddEvent)
      return false;
    if (!LevelManager.InCity)
      this.InvokePassiveSkill();
    if (GlobalConfig.instance.bResurgence)
      GameEventManager.AddGameEvent((BaseUnit) this, (IGameEvent) new GameEventBuffResurgence(1, 1f, 0.1f));
    if (!LevelManager.InCity)
      Singleton<ShieldManager>.instance.InitSelfShield((BeUnit) this);
    GameEventManager.AddGameEvent<GameEventCharacterRecord>((BaseUnit) this);
    GameEventManager.AddGameEvent<GameEventFightStateChange>((BaseUnit) this);
    if (LevelManager.InCity)
    {
      if (!(this is TempCharacterUnit))
        GameEventManager.AddGameEvent<GameEventTownPlayerUnitHUD>((BaseUnit) this);
    }
    else
    {
      if (!(this is TempCharacterUnit))
        GameEventManager.AddGameEvent<GameEventPlayerUnitSlider>((BaseUnit) this);
      GameEventManager.AddGameEvent<GameEventRecoverEnergy>((BaseUnit) this);
    }
    if (this.excelID == Singleton<TeamManager>.GetInstance().MechaID)
      GameEventManager.AddGameEvent<GameEventMechaDuration>((BaseUnit) this);
    this._bHasAddEvent = true;
    return true;
  }

  public bool RefreshFrameSkill()
  {
    foreach (SkillIndex replaceSkill in CharacterUnit.ReplaceSkillArray)
      this.ReplaceSkillByFrame(replaceSkill, this.frameSht);
    if (this.Attr is CharacterAttr attr)
      attr.RecalculateFrameAttr(this.frameSht);
    foreach (int skillId in this.GetFrameSkillN())
    {
      if (skillId != 0)
      {
        Singleton<SkillManager>.GetInstance().CreatSkillUnitBase(SkillIndex.Skill_N, skillId, (BeUnit) this);
        this.AllSkill.Add(skillId);
      }
    }
    AllSkillSht allSkillSht1 = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(this.frameSht.FrameRSkill);
    if (allSkillSht1 != null)
    {
      foreach (int num in allSkillSht1.SkillSwitchGroup)
        this.AllSkill.Add(num);
    }
    AllSkillSht allSkillSht2 = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(this.frameSht.FrameASkill);
    if (allSkillSht2 != null)
    {
      foreach (int num in allSkillSht2.SkillSwitchGroup)
        this.AllSkill.Add(num);
    }
    AllSkillSht allSkillSht3 = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(this.frameSht.Skill_A5);
    if (allSkillSht3 != null)
    {
      foreach (int num in allSkillSht3.SkillSwitchGroup)
        this.AllSkill.Add(num);
    }
    this.beObject.RefreshAimIkPoint(this.frameSht.GunPoint, this.frameSht.GunTail);
    return true;
  }

  public void RefreshFrameSkillAfter()
  {
    this.AddSkillBuff(this.frameSht.Skill_P4);
    this.AddTreeSkillBuff();
  }

  public bool ReplaceFrameID(int newID)
  {
    if (newID <= 0)
      return false;
    this.RemoveSkillBuff(this.frameSht.Skill_P4);
    this.RemoveTreeSkillBuff();
    FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(newID);
    if (frameSht != null)
    {
      int id1 = frameSht.ID;
      int? id2 = this.frameSht?.ID;
      int valueOrDefault = id2 ?? default;
      if (!(id1 == valueOrDefault & id2.HasValue))
      {
        this.frameSht = frameSht;
        this.frameID = frameSht.ID;
        ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(frameSht.LinkItemID);
        if (itemSht != null)
          this.frameItemID = itemSht.ID;
        Singleton<LevelManager>.instance.ReplaceCharacterFrame(this.excelID, newID);
        return true;
      }
    }
    return false;
  }

  public bool ReplacePreinstallFrame(int preinstallID, int newFrameID)
  {
    FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(newFrameID);
    this.RemoveSkillBuff(this.frameSht.Skill_P4);
    this.RemoveTreeSkillBuff();
    this.frameSht = frameSht;
    this.frameID = frameSht.ID;
    ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(frameSht.LinkItemID);
    if (itemSht != null)
      this.frameItemID = itemSht.ID;
    Singleton<LevelManager>.instance.ReplacePreCharacterFrame(this.excelID, preinstallID);
    return true;
  }

  private void ReplaceSkillByFrame(SkillIndex index, FrameSht frame)
  {
    int skillID1 = 0;
    bool flag = true;
    switch (index)
    {
      case SkillIndex.Skill_R:
        skillID1 = frame.FrameRSkill;
        break;
      case SkillIndex.Skill_A1:
        skillID1 = frame.FrameASkill;
        break;
      case SkillIndex.Skill_A4:
        for (int index1 = 0; index1 < frame.Skill_A4.Length; ++index1)
        {
          int skillID2 = frame.Skill_A4[index1];
          this._ReplaceSkill(index, skillID2);
          Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(index, skillID2, this);
        }
        return;
      case SkillIndex.Skill_QTE:
        skillID1 = frame.ExecuteQTE;
        break;
      case SkillIndex.Skill_P1:
        skillID1 = frame.Skill_P1;
        flag = false;
        break;
      case SkillIndex.Skill_A5:
        skillID1 = frame.Skill_A5;
        break;
      case SkillIndex.Skill_DoubleJump:
        skillID1 = frame.DoublJumpSkill;
        break;
      case SkillIndex.Skill_ChargeJump:
        skillID1 = frame.ChargeJump;
        break;
      case SkillIndex.Skill_ExitTransform:
        skillID1 = frame.QutHenshin;
        break;
    }
    this.AllSkill.Add(skillID1);
    this._ReplaceSkill(index, skillID1);
    if (!flag)
      return;
    Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(index, skillID1, this);
  }

  public void ChangeFrameCallBack() => this.beObject.ChangeFrameCallBack();

  private void ReplaceFrameBuff(FrameSht lastFrameSht, FrameSht newFrameSht)
  {
    if (LevelManager.InCity)
      return;
    this.RemoveSkillBuff(lastFrameSht.Skill_P4);
  }

  public string GetFrameSkillIndex()
  {
    string str = this.frameSht.ID.ToString();
    return str.Substring(str.Length - 3, 3);
  }

  public string GetWeaponSkillIndex()
  {
    string str = this.WeaponID.ToString();
    return str.Substring(str.Length - 3, 3);
  }

  public string GetWeaponAudioType() => this.WeaponAudioType.ToString();

  public void ReplaceWeaponID(int newWeaponID, int index = 0)
  {
    Singleton<AudioManager>.GetInstance().ResetDic();
    this.WeaponID = newWeaponID;
    this.WeaponIndex = index;
    this.RemoveSkillBuff(this.weaponSht.TriggerEffect);
    this.ReplaceWeaponModel(newWeaponID);
    WeaponSht weaponSht = this.weaponSht;
    this.AddSkillBuff(weaponSht.TriggerEffect);
    this.ReplaceSkillNType();
    Singleton<SkillManager>.GetInstance().Create<ReloadSkill>(weaponSht.Skill_AC, (BeUnit) this);
    Singleton<SkillManager>.GetInstance().ReplaceCharacterSkill(SkillIndex.Skill_N, weaponSht.SkillN1, this);
    Singleton<SkillManager>.GetInstance().ReplaceReloadSkill(this, weaponSht.Skill_AC);
    if (this.Attr is CharacterAttr attr)
      attr.RecalculateWeaponAttr(weaponSht, Mathf.Max(1, this.WeaponRank));
    this.SkillMap[SkillIndex.Skill_N] = weaponSht.SkillN1;
    this.SkillMap[SkillIndex.Skill_AC] = weaponSht.Skill_AC;
    this.AllSkill.Add(weaponSht.SkillN1);
    this.AllSkill.Add(weaponSht.Skill_AC);
    AllSkillSht allSkillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(weaponSht.SkillN1);
    if (allSkillSht != null)
    {
      foreach (int num in allSkillSht.SkillSwitchGroup)
        this.AllSkill.Add(num);
    }
    this.beObject.ReloadWeaponAsset();
    this.RefreshWeaponEvent();
  }

  private void ReplaceSkillNType()
  {
    foreach (SkillIndex index in this._indices)
    {
      int skillId = this.GetSkillID(index);
      if (skillId > 0)
      {
        this.AddFireAttr(skillId);
        Singleton<SkillManager>.GetInstance().CreatSkillUnitBase(index, skillId, (BeUnit) this);
        this.AllSkill.Add(skillId);
      }
    }
  }

  public void RefreshTrainingWeaponData(int seqID)
  {
    if (!(Singleton<LevelManager>.instance.levelInterface is LevelTrainingManager levelInterface) || !levelInterface.ExistFlag(CharaSystemAttrChangeType.WeaponChange, seqID))
      return;
    this.RecalculateWeaponData();
  }

  public void RefreshTrainingUnitData(int seqID)
  {
    if (!(Singleton<LevelManager>.instance.levelInterface is LevelTrainingManager levelInterface) || !levelInterface.ExistFlag(CharaSystemAttrChangeType.ModChange, seqID))
      return;
    this.InitModData();
    ((CharacterAttr) this.Attr)?.RecalculateAllAttrs();
  }

  public void RefreshTrainingMechUnitData(int seqID)
  {
    if (!(Singleton<LevelManager>.instance.levelInterface is LevelTrainingManager levelInterface))
      return;
    bool flag = false;
    if (levelInterface.ExistFlag(CharaSystemAttrChangeType.WeaponChange, seqID))
    {
      this.RecalculateWeaponData();
      flag = true;
    }
    else if (levelInterface.ExistFlag(CharaSystemAttrChangeType.ModChange, seqID))
      flag = true;
    if (!flag)
      return;
    this.InitModData();
    ((CharacterAttr) this.Attr)?.RecalculateAllAttrs();
  }

  private void RecalculateWeaponData()
  {
    FriendCampUnitType characterType = FriendCampUnitType.NormalCharacter;
    ItemData itemData = (ItemData) null;
    this.GetUnitTypeWithItemData(ref characterType, ref itemData);
    if (characterType == FriendCampUnitType.Null)
      return;
    int weaponID;
    int weaponSeqID;
    int weaponItemID;
    int weaponExp;
    int weaponRank;
    Singleton<FriendlyUnitAttributeService>.instance.GetUnitWeaponData(itemData, out weaponID, out weaponSeqID, out weaponItemID, out weaponExp, out weaponRank, characterType);
    if (this.WeaponID == weaponID && this.WeaponIndex == weaponSeqID && this.WeaponRank == weaponRank)
      return;
    this.WeaponItemID = weaponItemID;
    this.WeaponExp = weaponExp;
    this.WeaponRank = weaponRank;
    this.oriWeaponRank = weaponRank;
    this.ReplaceWeaponID(weaponID, weaponSeqID);
    Singleton<AudioManager>.GetInstance().ResetDic();
    AudioStringProcessor.ClearCache();
    Singleton<CharacterManager>.instance.CharacterObj.ReloadRuntime();
  }

  public void ReplaceWeaponByItemID(int weaponItemID)
  {
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(weaponItemID);
    if (itemSht == null || itemSht.LinkID <= 0)
      return;
    this.WeaponItemID = weaponItemID;
    this.ReplaceWeaponID(itemSht.LinkID);
  }

  public ItemData GetWeaponItemData()
  {
    ItemData weaponItemData = (ItemData) null;
    if (this.WeaponIndex > 0)
      weaponItemData = GameEntry.Lua.GetBagItemData(this.WeaponIndex, ItemType.Weapon);
    if (weaponItemData == null)
      weaponItemData = new ItemData()
      {
        SeqID = 0,
        ItemID = this.WeaponItemID,
        Rank = this.WeaponRank
      };
    return weaponItemData;
  }

  public void ReplaceWeaponModel(int weaponShtID)
  {
    this.weaponSht = Singleton<ExcelDataLoader>.GetInstance().Get<WeaponSht>(weaponShtID);
    WeaponSht weaponSht1 = this.weaponSht;
    this.weaponElementFlagDmg = weaponSht1 != null ? ((IEnumerable<float>) weaponSht1.WeaponElementFlagDmg).Sum() : 0.0f;
    WeaponSht weaponSht2 = this.weaponSht;
    this.WeaponIsSniper = weaponSht2 != null && ((IEnumerable<ModType>) weaponSht2.ModType).Contains<ModType>(ModType.Sniper);
    WeaponSht weaponSht3 = this.weaponSht;
    this.WeaponAudioType = weaponSht3 != null ? weaponSht3.WeaponAudioType : ModType.Null;
    this.beObject.SetWeaponPrefab();
  }

  public void ReplaceAccessoryModel(Dictionary<int, int> accDict)
  {
    this.characterAccessoryData?.ReplaceAccessoryModel(accDict);
  }

  public void ReplaceNetWorkCommonAccessoryModel()
  {
    this.characterAccessoryData?.ReplaceNetWorkCommonAccessoryModel();
  }

  public void ReplaceCommonAccessoryModel(Dictionary<int, int> accDict)
  {
    this.characterAccessoryData?.ReplaceCommonAccessoryModel(accDict);
  }

  public void RmvCommonAccessoryModel(CommonAccessoryType commonAccessoryType)
  {
    this.characterAccessoryData?.RmvCommonAccessoryModel(commonAccessoryType);
  }

  public void RmvCommonAccessoryModelByArea(int area)
  {
    this.characterAccessoryData?.RmvCommonAccessoryModelByArea(area);
  }

  public override float GetDestroyTimer() => 3f;

  protected override LuaBattleTargetEnum GetLuaEnumByType() => LuaBattleTargetEnum.Character;

  protected override void OnHpValueChange(float changedValue, float finalValue)
  {
    this.AddLuaDirty(LuaDirty.Hp);
    if ((double) changedValue == 0.0 || (double) finalValue > 0.0)
      return;
    if (this.excelID == Singleton<TeamManager>.GetInstance().MechaID)
      Singleton<TeamManager>.GetInstance().MechaExit();
    else
      this.SetDead();
  }

  public override bool CheckFrameID(int checkID) => this.frameID == checkID;

  public void ResetCharaModBuffs()
  {
    if (!LevelManager.InCity)
      return;
    int[] cityBuff = this.frameSht.CityBuff;
    if (cityBuff.IntArrayIsEmpty())
      return;
    foreach (int buffID in cityBuff)
      Singleton<BuffManager>.instance.AddBuff((IBuffTarget) this, buffID);
  }

  protected override void InitSkillID()
  {
    base.InitSkillID();
    this.treeSkillMap = new Dictionary<int, (int, int)>();
    if (this is PlayerUnit playerUnit)
      this.treeSkillMap = playerUnit.GetTreeSkill();
    else
      Singleton<LevelManager>.instance.GetCharaAllTreeSkillsByCharacter((BeUnit) this, this.treeSkillMap);
    if (this.weaponSht != null)
      this.SkillMap = new Dictionary<SkillIndex, int>()
      {
        {
          SkillIndex.Skill_N,
          this.weaponSht.SkillN1
        },
        {
          SkillIndex.Skill_N2,
          this.weaponSht.SkillN2
        },
        {
          SkillIndex.Skill_AC,
          this.weaponSht.Skill_AC
        }
      };
    else
      this.SkillMap = new Dictionary<SkillIndex, int>()
      {
        {
          SkillIndex.Skill_N,
          0
        },
        {
          SkillIndex.Skill_N2,
          0
        },
        {
          SkillIndex.Skill_AC,
          0
        }
      };
    int num1 = this.characterSht.Skill_A1;
    if (this.frameSht != null && this.frameSht.FrameASkill > 0)
      num1 = this.frameSht.FrameASkill;
    this.SkillMap.Add(SkillIndex.Skill_A1, num1);
    int skillA4 = this.characterSht.Skill_A4;
    if (this.frameSht != null && this.frameSht.Skill_A4.Length != 0)
      skillA4 = this.frameSht.Skill_A4[0];
    this.SkillMap.Add(SkillIndex.Skill_A4, skillA4);
    int skillA5 = this.characterSht.Skill_A5;
    if (this.frameSht != null && this.frameSht.Skill_A5 > 0)
      skillA5 = this.frameSht.Skill_A5;
    this.SkillMap.Add(SkillIndex.Skill_A5, skillA5);
    int num2 = this.characterSht.Skill_R;
    if (this.frameSht != null && this.frameSht.FrameRSkill > 0)
      num2 = this.frameSht.FrameRSkill;
    this.SkillMap.Add(SkillIndex.Skill_R, num2);
    this.SkillMap.Add(SkillIndex.Skill_Jump, this.characterSht.Skill_J);
    this.SkillMap.Add(SkillIndex.Skill_Replace, this.characterSht.Skill_Replace);
    this.SkillMap.Add(SkillIndex.Skill_killReplace, num2);
    foreach (KeyValuePair<int, (int, int)> treeSkill in this.treeSkillMap)
    {
      SkillIndex key = (SkillIndex) treeSkill.Key;
      int skillID;
      if (this.TryGetTreeSkillID(this.treeSkillMap, key, out skillID))
        this.SkillMap[key] = skillID;
    }
  }

  public Dictionary<SkillIndex, int> GetAllSkill() => this.SkillMap;

  public bool GetSkillGroupIDByIndex(
    SkillIndex skillIndex,
    ref int index,
    out int skillId,
    out int timer)
  {
    skillId = 0;
    timer = 0;
    int skillGroupBaseId = this.GetSkillGroupBaseID(skillIndex);
    AllSkillSht allSkillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(skillGroupBaseId);
    if (allSkillSht == null || allSkillSht.SkillSwitchGroup.Length == 0 || allSkillSht.SkillSwitchGroup.Length == 1 && allSkillSht.SkillSwitchGroup[0] == 0 || allSkillSht.SkillSwitchGroup.Length <= index)
      return false;
    skillId = allSkillSht.SkillSwitchGroup[index];
    timer = allSkillSht.SkillSwitchTime;
    if (skillId == 0)
      return false;
    this.TryLoadSkillGroup(skillIndex, skillId);
    return true;
  }

  public int GetSkillGroupBaseID(SkillIndex skillIndex) => this.GetSkillID(skillIndex);

  public void TryLoadSkillGroup(SkillIndex skillIndex, int skillID)
  {
    if (Singleton<SkillManager>.GetInstance().HasSkill(skillID, (BeUnit) this))
      return;
    SkillUnitBase skillUnitBase = (SkillUnitBase) null;
    switch (skillIndex)
    {
      case SkillIndex.Skill_N:
        skillUnitBase = (SkillUnitBase) Singleton<SkillManager>.GetInstance().Create<ShootSkill>(skillID, (BeUnit) this);
        break;
      case SkillIndex.Skill_R:
        skillUnitBase = (SkillUnitBase) Singleton<SkillManager>.GetInstance().Create<EnergySkill>(skillID, (BeUnit) this);
        int[] oriTeam1 = Singleton<TeamManager>.GetInstance().GetOriTeam();
        for (int index = 0; index < oriTeam1.Length; ++index)
        {
          if (this.excelID == oriTeam1[index])
          {
            if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
            {
              skillUnitBase = (SkillUnitBase) Singleton<SkillManager>.GetInstance().Create<MultiRSkill>(skillID, (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit);
              if (skillUnitBase != null)
                skillUnitBase.RuntimeType = TeamManager.Skill_R_Array[index];
            }
            else
            {
              skillUnitBase = (SkillUnitBase) Singleton<SkillManager>.GetInstance().Create<RSKill>(skillID, (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit);
              if (skillUnitBase != null)
                skillUnitBase.RuntimeType = TeamManager.Skill_R_Array[index];
            }
          }
        }
        break;
      case SkillIndex.Skill_A1:
      case SkillIndex.Skill_A4:
      case SkillIndex.Skill_A5:
      case SkillIndex.Skill_ExitTransform:
        skillUnitBase = (SkillUnitBase) Singleton<SkillManager>.GetInstance().Create<NormalSkill>(skillID, (BeUnit) this);
        break;
      case SkillIndex.Skill_QTE:
        skillUnitBase = (SkillUnitBase) Singleton<SkillManager>.GetInstance().Create<EnergySkill>(skillID, (BeUnit) this);
        int[] oriTeam2 = Singleton<TeamManager>.GetInstance().GetOriTeam();
        for (int index = 0; index < oriTeam2.Length; ++index)
        {
          if (this.excelID == oriTeam2[index])
          {
            if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
            {
              skillUnitBase = (SkillUnitBase) Singleton<SkillManager>.GetInstance().Create<MultiQTESkill>(skillID, (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit);
              if (skillUnitBase != null)
                skillUnitBase.RuntimeType = TeamManager.Skill_QTE[index];
            }
            else
            {
              skillUnitBase = (SkillUnitBase) Singleton<SkillManager>.GetInstance().Create<QteSkill>(skillID, (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit);
              if (skillUnitBase != null)
                skillUnitBase.RuntimeType = TeamManager.Skill_QTE[index];
            }
          }
        }
        break;
      case SkillIndex.Skill_AC:
        skillUnitBase = (SkillUnitBase) Singleton<SkillManager>.GetInstance().Create<ReloadSkill>(skillID, (BeUnit) this);
        break;
      default:
        LogManager.LogError($"未支持类型{skillIndex}");
        break;
    }
    if (skillUnitBase == null)
      return;
    skillUnitBase.RuntimeType = skillIndex;
  }

  public int[] GetSkillA4()
  {
    if (this.frameSht != null)
      return this.frameSht.Skill_A4;
    LogManager.LogError($"framesht == null {this.ExcelID}");
    return (int[]) null;
  }

  public int[] GetFrameSkillN()
  {
    if (this.frameSht != null)
      return this.frameSht.Switch_Skill_N;
    LogManager.LogError($"framesht == null {this.ExcelID}");
    return (int[]) null;
  }

  public int GetDoubleJumpSkill()
  {
    if (this.frameSht != null)
      return this.frameSht.DoublJumpSkill;
    LogManager.LogError($"framesht == null {this.ExcelID}");
    return 0;
  }

  public int GeChargeJumpSkill()
  {
    if (this.frameSht != null)
      return this.frameSht.ChargeJump;
    LogManager.LogError($"framesht == null {this.ExcelID}");
    return 0;
  }

  public int GetSkillID(SkillIndex skillIndex) => this.InternalGetSkillID(skillIndex);

  public int GetSkillLv(AllSkillSht skillSht, SkillIndex skillIndex)
  {
    Dictionary<int, (int, int)> treeSkillMap = this.treeSkillMap;
    // ISSUE: explicit non-virtual call
    if ((treeSkillMap != null ? ((treeSkillMap.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (KeyValuePair<int, (int, int)> treeSkill in this.treeSkillMap)
      {
        if (treeSkill.Value.Item1 != 0)
        {
          FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(treeSkill.Value.Item1);
          if (frameSkillTreeSht != null && frameSkillTreeSht.LinkSkillID == skillSht.ID)
            return treeSkill.Value.Item2;
        }
      }
    }
    return this.characterSht.CampType == CampType.Mecha ? skillSht.GetSkillLvByFrame(this.frameRank) : 1;
  }

  private bool TryGetTreeSkillID(
    Dictionary<int, (int, int)> map,
    SkillIndex skillIndex,
    out int skillID)
  {
    skillID = 0;
    (int, int) tuple;
    if (map != null && map.TryGetValue((int) skillIndex, out tuple))
    {
      FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(tuple.Item1);
      if (frameSkillTreeSht != null)
      {
        skillID = frameSkillTreeSht.LinkSkillID;
        return true;
      }
    }
    return false;
  }

  private int InternalGetSkillID(SkillIndex skillIndex)
  {
    int skillId;
    if (this.SkillMap != null && this.SkillMap.TryGetValue(skillIndex, out skillId))
      return skillId;
    if (this.characterSht == null)
      this.characterSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(this.excelID);
    switch (skillIndex)
    {
      case SkillIndex.Skill_N:
        WeaponSht weaponSht1 = this.weaponSht;
        return weaponSht1 == null ? 0 : weaponSht1.SkillN1;
      case SkillIndex.Skill_R:
        if (this.frameSht != null && this.frameSht.FrameRSkill > 0)
          return this.frameSht.FrameRSkill;
        FrameSht frameSkillR1 = TeamManager.GetFrameSkillR(this);
        return frameSkillR1 != null && frameSkillR1.FrameRSkill > 0 ? frameSkillR1.FrameRSkill : this.characterSht.Skill_R;
      case SkillIndex.Skill_A1:
        if (this.frameSht != null && this.frameSht.FrameASkill > 0)
          return this.frameSht.FrameASkill;
        FrameSht frameSkillR2 = TeamManager.GetFrameSkillR(this);
        return frameSkillR2 != null && frameSkillR2.FrameASkill > 0 ? frameSkillR2.FrameASkill : this.characterSht.Skill_A1;
      case SkillIndex.Skill_A4:
        return this.GetSkillA4Id(false);
      case SkillIndex.Skill_QTE:
        return this.frameSht != null && this.frameSht.FrameRSkill > 0 ? this.frameSht.ExecuteQTE : 0;
      case SkillIndex.Temp2:
        return 0;
      case SkillIndex.Skill_P1:
        if (this.frameSht != null && this.frameSht.Skill_P1 > 0)
          return this.frameSht.Skill_P1;
        FrameSht frameSkillR3 = TeamManager.GetFrameSkillR(this);
        return frameSkillR3 != null && frameSkillR3.Skill_P1 > 0 ? frameSkillR3.Skill_P1 : this.characterSht.Skill_P1;
      case SkillIndex.Skill_Team_QTE1:
      case SkillIndex.Skill_Team_QTE2:
      case SkillIndex.Skill_T1:
      case SkillIndex.Skill_T2:
      case SkillIndex.Skill_R1:
      case SkillIndex.Skill_R2:
      case SkillIndex.Skill_T3:
      case SkillIndex.Skill_R3:
        return Singleton<TeamManager>.GetInstance().GetTeamSkill(skillIndex);
      case SkillIndex.Skill_Jump:
        return this.characterSht.Skill_J;
      case SkillIndex.Skill_Replace:
        return this.characterSht.Skill_Replace;
      case SkillIndex.Skill_N2:
        WeaponSht weaponSht2 = this.weaponSht;
        return weaponSht2 == null ? 0 : weaponSht2.SkillN2;
      case SkillIndex.Skill_AC:
        WeaponSht weaponSht3 = this.weaponSht;
        return weaponSht3 == null ? 0 : weaponSht3.Skill_AC;
      case SkillIndex.Skill_A5:
        if (this.frameSht != null && this.frameSht.Skill_A5 > 0)
          return this.frameSht.Skill_A5;
        FrameSht frameSkillR4 = TeamManager.GetFrameSkillR(this);
        return frameSkillR4 != null && frameSkillR4.Skill_A5 > 0 ? frameSkillR4.Skill_A5 : this.characterSht.Skill_A5;
      case SkillIndex.Skill_DoubleJump:
        return this.frameSht != null ? this.frameSht.DoublJumpSkill : 0;
      case SkillIndex.Skill_ChargeJump:
        return this.frameSht != null ? this.frameSht.ChargeJump : 0;
      case SkillIndex.Skill_ExitTransform:
        return this.frameSht != null ? this.frameSht.QutHenshin : 0;
      default:
        return 0;
    }
  }

  public int GetSkillA4Id(bool inAim)
  {
    if (this.frameSht == null)
      this.frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(this.frameID);
    if (this.frameSht == null)
    {
      LogManager.LogError($"framesht == null {this.ExcelID}");
      return 0;
    }
    if (this.frameSht.Skill_A4.Length == 0)
    {
      LogManager.LogError($"framesht Skill_A4 Length == 0 {this.ExcelID}");
      return 0;
    }
    if (this.frameSht.Skill_A4.Length == 1)
    {
      if (this.frameSht.Skill_A4[0] != 0)
        return this.frameSht.Skill_A4[0];
      LogManager.LogError($"framesht Skill_A4 id == 0 {this.ExcelID}");
      return 0;
    }
    if (this.frameSht.Skill_A4.Length != 2)
      return 0;
    int skillA4Id;
    if (this.SkillMap != null && this.SkillMap.TryGetValue(SkillIndex.Skill_A4, out skillA4Id))
    {
      if (skillA4Id != this.frameSht.Skill_A4[0])
        return skillA4Id;
      return !inAim ? this.frameSht.Skill_A4[0] : this.frameSht.Skill_A4[1];
    }
    return !inAim ? this.frameSht.Skill_A4[0] : this.frameSht.Skill_A4[1];
  }

  public SkillIndex GetSkillTypeByID(int skillID)
  {
    foreach (KeyValuePair<SkillIndex, int> skill in this.SkillMap)
    {
      if (skill.Value == skillID)
        return skill.Key;
    }
    return Singleton<TeamManager>.GetInstance().GetSkillTypeByID(skillID);
  }

  public override void BeHit(DamageProcessInfo damageProcessInfo)
  {
    base.BeHit(damageProcessInfo);
    this.ShowGloss();
  }

  protected override bool TakeDamage(DamageProcessInfo damageProcessInfo)
  {
    int num = base.TakeDamage(damageProcessInfo) ? 1 : 0;
    Singleton<AudioManager>.GetInstance().PlayCharacterBeHitVoice(61250296, this.excelID, this.beObject.gameObject);
    if (this != Singleton<CharacterManager>.instance.Character)
      return num != 0;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<DamageProcessInfo>("GameEventBeHitEffect", damageProcessInfo);
    return num != 0;
  }

  protected override bool TryGetTextPos(DamageProcessInfo damageProcessInfo, out Vector3 textPos)
  {
    textPos = Vector3.zero;
    int num = damageProcessInfo.hurtBox.ShowOrHideDamageText() ? 1 : 0;
    if (num == 0)
      return num != 0;
    textPos = this.beObject.HurtBox.GetPosition() + new Vector3(0.0f, 1.8f, 0.0f);
    return num != 0;
  }

  protected void ShowGloss()
  {
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      return;
    this.beObject.SetVfx(SkinRender.ShaderVfxType.BeHitRimLighting);
  }

  public override void InitAttr()
  {
    this.InitAttr<CharacterAttr>();
    this.beObject.SyncAttrToAbility();
  }

  protected override void OnAttrValueChange(int attr, float finalValue, float changedValue)
  {
    AttributeType attr1 = (AttributeType) attr;
    switch (attr1)
    {
      case AttributeType.GravityCorrectionFix:
        this.beObject.CharacterLocomotion.SetGravityCorrectionFix(finalValue);
        break;
      case AttributeType.TimeStretch:
        this.beObject.UpdateTimeScale(finalValue * (this.IgnoreGlobalTimeScale ? 1f : GameGlobalManager.GlobalTimeScale));
        break;
      case AttributeType.CurAmmo:
        if ((double) this.GetAttrValue(AttributeType.MaxAmmo, AttributeStateType.Final, false) > 0.0)
          this.beObject.TryStartReload((double) finalValue < 1.0);
        this.AddLuaDirty(LuaDirty.Ammo);
        break;
      case AttributeType.MaxAmmo:
        this.AddLuaDirty(LuaDirty.Ammo);
        break;
    }
    if ((UnityEngine.Object) this.beObject != (UnityEngine.Object) null)
      this.beObject.SyncAttrToAbility(attr1);
    base.OnAttrValueChange(attr, finalValue, changedValue);
  }

  protected override void OnGameGlobalTimeScale()
  {
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null || (UnityEngine.Object) this.beObject.CharacterLocomotion == (UnityEngine.Object) null)
      return;
    this.beObject.UpdateTimeScale(this.IgnoreGlobalTimeScale ? 1f : GameGlobalManager.GlobalTimeScale);
  }

  public bool TrySendReportAttr(AttributeType attr)
  {
    C_ReportAttr msg = new C_ReportAttr();
    msg.NetworkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) this);
    int precisionLevel = BeUnitAttrExFunc.GetPrecisionLevel(BeUnitAttrExFunc.GetAttributeValueType((int) attr));
    switch (attr)
    {
      case AttributeType.MaxHp:
        float attrValue1 = this.GetAttrValue(attr, AttributeStateType.Final, false);
        msg.Attrs.Add((int) attr);
        msg.Attrs.Add((int) attrValue1);
        CharacterAttr attr1 = this.Attr as CharacterAttr;
        msg.Attrs.Add(-(int) attr);
        msg.Attrs.Add((int) attr1.CalValue((int) attr, AttributeStateType.Base, false));
        RoomManagerDemo.SendMultiplayerWaitingMsg<C_ReportAttr>(msg);
        break;
      case AttributeType.CurEnergy:
        float attrValue2 = this.GetAttrValue(attr, AttributeStateType.Final, false);
        msg.Attrs.Add((int) attr);
        msg.Attrs.Add(attrValue2.ToPrecision(precisionLevel));
        RoomManagerDemo.SendMultiplayerWaitingMsg<C_ReportAttr>(msg);
        break;
    }
    return false;
  }

  public int GetCharacterFrameSuitID()
  {
    if (!(this.Attr is CharacterAttr attr))
      return 0;
    ItemData itemData;
    FriendCampUnitType characterType;
    attr.GetTargetIDWithCampType(out itemData, out characterType);
    FrameSuitSht unitSkinPrefab = Singleton<FriendlyUnitAttributeService>.instance.GetUnitSkinPrefab(itemData, characterType);
    return unitSkinPrefab == null ? 0 : unitSkinPrefab.ID;
  }

  public bool ChangeCharacterFrameSuitID(int frameSuitID)
  {
    if (!(this.Attr is CharacterAttr attr))
      return false;
    ItemData itemData;
    attr.GetTargetIDWithCampType(out itemData, out FriendCampUnitType _);
    itemData.CurrentSkin = frameSuitID;
    return true;
  }
}
