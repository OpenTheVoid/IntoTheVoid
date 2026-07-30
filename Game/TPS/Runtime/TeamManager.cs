// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TeamManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Opsive.Shared.Events;
using Pathfinding;
using Protos;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPS.RunTime.Battle;
using TPS.RunTime.Level;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class TeamManager : BeUnitManager<TeamUnit, TeamManager>
{
  private const int CharacterMaxCount = 2;
  public static SkillIndex[] Skill_T_Array = new SkillIndex[3]
  {
    SkillIndex.Skill_T1,
    SkillIndex.Skill_T2,
    SkillIndex.Skill_T3
  };
  public static SkillIndex[] Skill_R_Array = new SkillIndex[3]
  {
    SkillIndex.Skill_R1,
    SkillIndex.Skill_R2,
    SkillIndex.Skill_R3
  };
  public static SkillIndex[] Skill_QTE = new SkillIndex[2]
  {
    SkillIndex.Skill_Team_QTE1,
    SkillIndex.Skill_Team_QTE2
  };
  public static string[] Skill_QTE_String = new string[2]
  {
    "Skill_Team_QTE1",
    "Skill_Team_QTE2"
  };
  private static readonly Dictionary<SkillIndex, int> SkillTInverseMap = new Dictionary<SkillIndex, int>()
  {
    {
      SkillIndex.Skill_T1,
      0
    },
    {
      SkillIndex.Skill_T2,
      1
    },
    {
      SkillIndex.Skill_T3,
      2
    }
  };
  private static readonly Dictionary<SkillIndex, int> SkillRInverseMap = new Dictionary<SkillIndex, int>()
  {
    {
      SkillIndex.Skill_R1,
      0
    },
    {
      SkillIndex.Skill_R2,
      1
    },
    {
      SkillIndex.Skill_R3,
      2
    }
  };
  private static readonly Dictionary<SkillIndex, int> SkillQTEInverseMap = new Dictionary<SkillIndex, int>()
  {
    {
      SkillIndex.Skill_Team_QTE1,
      0
    },
    {
      SkillIndex.Skill_Team_QTE2,
      1
    }
  };
  private readonly float mRecordInterval = 0.5f;
  private int[] _characterTeam;
  private List<int> _characterTeamList;
  private CacheCharacterData _context;
  private int _loadCharacterIndex;
  private IChangeCharacterInterface _onChangeCharacterInterface;
  private Action ChangeEvent;
  private Action<CharacterUnit> ChangeTeamEvent;
  private Dictionary<int, CharacterUnit> cityLoadCharacter;
  private float counter;
  private bool isRespawning;
  private Vector3 lastGoodPostion;
  private CoroutineHandle respawnTimer;
  public CharacterUnit[] AllCharacter;
  private Queue<Action> _pendingChangeActions = new Queue<Action>();
  private bool _isChangingCharacter;
  private int _currentProcessingSeqID;
  private int _currentProcessingSeqID2;
  private int _currentProcessingMechaSeqID;
  private bool _isProcessingChangeCharacter;
  private Dictionary<int, float> _supportItemCooldowns = new Dictionary<int, float>();

  public int MechaSkillID { get; private set; }

  public int MechaID { get; private set; }

  public TeamUnit TeamUnit { get; set; }

  public int[] SkillTArray { get; set; }

  public int[] SkillQTEArray { get; set; }

  public int[] SkillRArray { get; set; }

  public int LastCharacterID { get; set; }

  public void RefreshTeam(int index, CharacterUnit characterUnit)
  {
    this.AllCharacter[index] = characterUnit;
  }

  public void AddCharacter(CharacterUnit characterUnit)
  {
    for (int index = 0; index < this.AllCharacter.Length; ++index)
    {
      if (this.AllCharacter[index] == null)
      {
        this.AllCharacter[index] = characterUnit;
        if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
        {
          int id = Singleton<TeamManager>.GetInstance().SkillRArray[index];
          SkillUnitBase outSkillUnit;
          if (Singleton<SkillManager>.GetInstance().TryGetSkill(id, (BeUnit) Singleton<TeamManager>.GetInstance().TeamUnit, out outSkillUnit))
          {
            if (outSkillUnit is MultiRSkill multiRskill)
              multiRskill._characterUnit = characterUnit;
            if (outSkillUnit is MultiQTESkill multiQteSkill)
              multiQteSkill._characterUnit = characterUnit;
          }
        }
      }
    }
  }

  public override void Init()
  {
    this._context = new CacheCharacterData();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("EnterRoom", new Action<int>(this.OnEnterRoom));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit>("OnDyingBefore", new Action<CharacterUnit>(this.CacheCharacterRelicBuffs));
    base.Init();
  }

  public override void UnInit()
  {
    this._context.Reset();
    this._context = (CacheCharacterData) null;
    Timing.KillCoroutines(this.respawnTimer);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("EnterRoom", new Action<int>(this.OnEnterRoom));
    Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit>("OnDyingBefore", new Action<CharacterUnit>(this.CacheCharacterRelicBuffs));
    base.UnInit();
  }

  public override void OnEnter()
  {
    this._isChangingCharacter = false;
    this.InitCharacterID();
    base.OnEnter();
  }

  protected override void OnExit()
  {
    this.TeamUnit?.OnDestroy();
    this.TeamUnit = (TeamUnit) null;
    this.cityLoadCharacter?.Clear();
    base.OnExit();
  }

  private void InitTeamUnit(int excelID)
  {
    this.TeamUnit = this.Create<TeamUnit>(excelID);
    this.TeamUnit.OnInit();
    this.TeamUnit.OnCreate();
  }

  public float GetTeamValue(int attr)
  {
    TeamUnit teamUnit = this.TeamUnit;
    // ISSUE: explicit non-virtual call
    return teamUnit == null ? 0.0f : (teamUnit.GetAttrValue((AttributeType) attr, AttributeStateType.Final, false));
  }

  public void AddRawValue(BeUnit holder, int attr, int rawValue, AttributeStateType type = AttributeStateType.Base)
  {
    this.TeamUnit?.SetCurAttrHolder(holder);
    this.TeamUnit?.AddAttrValue((AttributeType) attr, (float) rawValue);
  }

  public List<int> GetAllCharacterID() => this._characterTeamList;

  public int GetCharacterID(int index)
  {
    return index >= this._characterTeam.Length ? 0 : this._characterTeam[index];
  }

  public CharacterUnit GetStandbyCharacter()
  {
    if (this._characterTeam.Length <= 1)
      return (CharacterUnit) null;
    foreach (int excelID in this._characterTeam)
    {
      if (excelID != Singleton<CharacterManager>.GetInstance().characterID)
        return Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(excelID, true);
    }
    return (CharacterUnit) null;
  }

  public int[] GetOriTeam() => this._characterTeam;

  public int GetSupportCharacterID(SkillIndex skillIndex)
  {
    int index;
    switch (skillIndex)
    {
      case SkillIndex.Skill_T1:
      case SkillIndex.Skill_R1:
        index = 0;
        break;
      case SkillIndex.Skill_T2:
      case SkillIndex.Skill_R2:
        index = 1;
        break;
      case SkillIndex.Skill_T3:
      case SkillIndex.Skill_R3:
        index = 2;
        break;
      default:
        return 0;
    }
    return this.GetCharacterID(index);
  }

  public SkillIndex GetSkillTypeByID(int skillID)
  {
    for (int index = 0; index < this.SkillRArray.Length; ++index)
    {
      if (this.SkillRArray[index] == skillID)
        return TeamManager.Skill_R_Array[index];
    }
    for (int index = 0; index < this.SkillTArray.Length; ++index)
    {
      if (this.SkillTArray[index] == skillID)
        return TeamManager.Skill_T_Array[index];
    }
    return SkillIndex.Null;
  }

  public void ReplaceSkillR(SkillIndex skillIndex, int skillID)
  {
    int index;
    if (TeamManager.SkillRInverseMap.TryGetValue(skillIndex, out index))
      this.SkillRArray[index] = skillID;
    else
      LogManager.LogError($"SkillRInverseMap 不存在 {skillIndex} ");
  }

  public void ReplaceSkillQTE(SkillIndex skillIndex, int skillID)
  {
    int index;
    if (TeamManager.SkillQTEInverseMap.TryGetValue(skillIndex, out index))
      this.SkillQTEArray[index] = skillID;
    else
      LogManager.LogError($"SkillQTEInverseMap 不存在 {skillIndex} ");
  }

  public SkillIndex GetSkillTypeByCharacterID(int characterID)
  {
    for (int index = 0; index < this._characterTeam.Length; ++index)
    {
      if (this._characterTeam[index] == characterID)
        return TeamManager.Skill_R_Array[index];
    }
    return SkillIndex.Null;
  }

  public SkillIndex GetSkillQTETypeByCharacterID(int characterID)
  {
    for (int index = 0; index < this._characterTeam.Length; ++index)
    {
      if (this._characterTeam[index] == characterID)
        return TeamManager.Skill_QTE[index];
    }
    return SkillIndex.Null;
  }

  public int GetTeamSkill(SkillIndex skillIndex)
  {
    switch (skillIndex)
    {
      case SkillIndex.Skill_Team_QTE1:
      case SkillIndex.Skill_Team_QTE2:
        return this.SkillQTEArray[TeamManager.SkillQTEInverseMap[skillIndex]];
      case SkillIndex.Skill_T1:
      case SkillIndex.Skill_T2:
      case SkillIndex.Skill_T3:
        return this.SkillTArray[TeamManager.SkillTInverseMap[skillIndex]];
      case SkillIndex.Skill_R1:
      case SkillIndex.Skill_R2:
      case SkillIndex.Skill_R3:
        return this.SkillTArray[TeamManager.SkillRInverseMap[skillIndex]];
      default:
        LogManager.LogError($"获取类型失败 {skillIndex} 不属于团队技能");
        return 0;
    }
  }

  public CharacterUnit GetChangeCharacterBySkillIndex(SkillIndex skillIndex)
  {
    return Singleton<CharacterManager>.instance.GetUnitByExcelID(this.GetChangeCharacterIDBySkillIndex(skillIndex), true);
  }

  public int GetChangeCharacterIDBySkillIndex(SkillIndex skillIndex)
  {
    switch (skillIndex)
    {
      case SkillIndex.Skill_Team_QTE1:
      case SkillIndex.Skill_Team_QTE2:
        return this.GetCharacterID(TeamManager.SkillQTEInverseMap[skillIndex]);
      case SkillIndex.Skill_T1:
      case SkillIndex.Skill_T2:
      case SkillIndex.Skill_T3:
        return this.GetCharacterID(TeamManager.SkillTInverseMap[skillIndex]);
      case SkillIndex.Skill_R1:
      case SkillIndex.Skill_R2:
      case SkillIndex.Skill_R3:
        return this.GetCharacterID(TeamManager.SkillRInverseMap[skillIndex]);
      default:
        return 0;
    }
  }

  public void ChangeNextCharacter()
  {
    bool flag = false;
    foreach (int characterId in this._characterTeam)
    {
      flag = this.NormalChangeCharacter(characterId);
      if (flag)
        break;
    }
    if (flag || RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return;
    int attrValue = (int) this.TeamUnit.GetAttrValue(AttributeType.ResurrectCount, AttributeStateType.Final, false);
    if (attrValue > 0)
    {
      long num = DateTimeOffset.Now.ToUnixTimeSeconds() + 20L;
      GlobalEvent.DispatchEvent("MultiplayerSelfDeadEvent", (object) new S_PlayerDead()
      {
        RemainCount = attrValue,
        WillDieTimestamp = num
      });
    }
    else
      QuestEvent.Defeat(new ValuePars());
  }

  public void ResurrectCharacterByIndex(int index)
  {
    this.ResurrectCharacter(Singleton<TeamManager>.GetInstance().GetCharacterID(index));
  }

  public void ResurrectCharacter(int characterID)
  {
    CharacterUnit characterUnit = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterID, true);
    if (characterUnit == null)
      characterUnit = (CharacterUnit) Singleton<CharacterManager>.GetInstance().CreatCharacterUnit<SelfUnit>(characterID);
    else if (!characterUnit.IsDead)
      return;
    characterUnit.Resurrect();
  }

  public bool CheckCharacter(int characterID)
  {
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterID, true);
    return unitByExcelId != null && !unitByExcelId.IsDead && !unitByExcelId.HasState(StateFlag.BlockSkillRePlace);
  }

  public bool SkillChangeCharacter(int characterId, SkillIndex skillIndex = SkillIndex.Null)
  {
    if (!this.CheckCharacter(characterId))
      return false;
    this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.Skill);
    this._onChangeCharacterInterface?.BeforeChangeCharacter(this._context);
    return this._ChangeCharacter(characterId, skillIndex);
  }

  public bool SupportSkillChangeCharacter(int characterId, SkillIndex skillIndex = SkillIndex.Null)
  {
    if (!this.CheckCharacter(characterId))
      return false;
    this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.SupportSkill);
    this._onChangeCharacterInterface?.BeforeChangeCharacter(this._context);
    this._context.Reset();
    this.LastCharacterID = Singleton<CharacterManager>.GetInstance().characterID;
    SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
    if (character != null)
    {
      this._onChangeCharacterInterface?.OnBeforeChangeCharacterEvent(this._context, (CharacterUnit) character);
      this._onChangeCharacterInterface?.ExecuteEventCharacterExit((CharacterUnit) character);
    }
    CharacterUnit nextCharacterUnit = TeamManager.TryGetNextCharacterUnit(characterId);
    if (nextCharacterUnit == null)
      return false;
    this._OnNextCharacterEnter(skillIndex, nextCharacterUnit);
    return true;
  }

  public void ResetMechaData(int mechaID)
  {
    if (Singleton<CharacterManager>.GetInstance().characterID == this.MechaID)
      this.MechaExit();
    this.MechaID = mechaID;
    if (this.MechaID != 0)
    {
      CharacterSht characterSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(this.MechaID);
      if (characterSht != null)
        this.MechaSkillID = characterSht.Skill_Replace;
    }
    if (this.MechaSkillID != 0)
    {
      foreach (int characterTeam in this._characterTeamList)
        Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterTeam, true)?.AddMechSkill(this.MechaSkillID);
    }
    Singleton<TeamManager>.GetInstance().ReplaceOrAddMech(mechaID);
  }

  public void MechaExit() => this.ChangeLastCharacter();

  public void ChangeLastCharacter()
  {
    if (this.LastCharacterID == Singleton<CharacterManager>.GetInstance().characterID)
      return;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      RoomManagerDemo.SendActionSubMsg<CS_SwitchChara>(new CS_SwitchChara()
      {
        PlayerId = Singleton<CharacterManager>.instance.accountData.uid,
        CharacterId = this.LastCharacterID
      });
    this.NormalChangeCharacter(this.LastCharacterID);
  }

  public void CreateAndChangeCharacter(int characterId, Action CallBack = null)
  {
    if (characterId <= 0 || characterId == Singleton<CharacterManager>.GetInstance().characterID)
    {
      if (CallBack == null)
        return;
      CallBack();
    }
    else
    {
      this.ChangeEvent = CallBack;
      if (!this.CheckCharacter(characterId))
      {
        if (Singleton<LevelManager>.instance.GetPreCharacter(characterId) != null)
          Singleton<CharacterManager>.GetInstance().CreatCharacterUnit<TempCharacterUnit>(characterId);
        else
          Singleton<CharacterManager>.GetInstance().CreatCharacterUnit<SelfUnit>(characterId);
      }
      this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.Town);
      this._ChangeCharacter(characterId);
    }
  }

  public void CreateAndChangeCityCharacterByFrame(int frameID, Action CallBack = null)
  {
    SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
    if (frameID <= 0)
    {
      if (CallBack == null)
        return;
      CallBack();
    }
    else
    {
      FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID);
      if (frameSht == null)
        return;
      CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(frameSht.Character);
      if (characterSht == null)
        return;
      this.ChangeEvent = CallBack;
      this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.Town);
      this._ChangeCharacter(characterSht.ID);
    }
  }

  public bool NormalChangeCharacter(int characterId)
  {
    if (!this.CheckCharacter(characterId))
      return false;
    this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.Normal);
    return this._ChangeCharacter(characterId);
  }

  public void ChangeCharacterId(int characterID)
  {
    ItemData itemData1 = (ItemData) null;
    int frameID = 0;
    int id = 0;
    int weaponID = 0;
    foreach (ItemData itemData2 in GameEntry.Lua.GetItemsByItemType(ItemType.Frame))
    {
      ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(itemData2.ItemID);
      FrameSht frameSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSht>(itemSht.LinkID);
      if (frameSht.Character == characterID)
      {
        frameID = frameSht.ID;
        itemData1 = itemData2;
        id = itemData2.WeaponSeqID;
        break;
      }
    }
    if (itemData1 == null)
      return;
    Singleton<LevelManager>.instance.AddOtherPlayerData(characterID, itemData1);
    int index1 = -1;
    for (int index2 = 0; index2 < this._characterTeam.Length; ++index2)
    {
      if (this._characterTeam[index2] == Singleton<CharacterManager>.GetInstance().characterID)
      {
        index1 = index2;
        break;
      }
    }
    if (index1 < 0)
      return;
    ItemData bagItemData = GameEntry.Lua.GetBagItemData(id, ItemType.Weapon);
    if (bagItemData != null)
      weaponID = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(bagItemData.ItemID).LinkID;
    this.ReplaceTeamCharacter(index1, characterID, frameID, weaponID);
  }

  public void ChangeTrainingCharacter(int seqID, int seqID2, int mechaSeqID, int petSeqID)
  {
    if (!(Singleton<LevelManager>.instance.levelInterface is LevelTrainingManager) || this._isProcessingChangeCharacter && this._currentProcessingSeqID == seqID && this._currentProcessingSeqID2 == seqID2 && this._currentProcessingMechaSeqID == mechaSeqID)
      return;
    this._currentProcessingSeqID = seqID;
    this._currentProcessingSeqID2 = seqID2;
    this._currentProcessingMechaSeqID = mechaSeqID;
    this._isProcessingChangeCharacter = true;
    if (seqID == 0)
    {
      seqID = seqID2;
      seqID2 = 0;
    }
    this.ChangePetData(petSeqID);
    int num = this.ChangeMechaData(mechaSeqID) ? 1 : 0;
    bool flag1 = this.ChangeIndex0Data(seqID);
    bool flag2 = this.ChangeIndex1Data(seqID2);
    this._pendingChangeActions.Clear();
    if (num != 0)
      this._pendingChangeActions.Enqueue(new Action(this.ExecuteChangeMecha));
    else
      Singleton<CharacterManager>.GetInstance().GetMechaUnit()?.RefreshTrainingMechUnitData(mechaSeqID);
    if (flag1)
      this._pendingChangeActions.Enqueue(new Action(this.ExecuteChangeIndex0));
    else
      this.GetCharacterUnitBySeqID(seqID)?.RefreshTrainingUnitData(seqID);
    if (flag2)
    {
      if (flag1)
        this._pendingChangeActions.Enqueue(new Action(this.ExecuteChangeIndex1InBattle));
      else
        this._pendingChangeActions.Enqueue(new Action(this.ExecuteChangeIndex1));
    }
    else
      this.GetCharacterUnitBySeqID(seqID2)?.RefreshTrainingUnitData(seqID2);
    this.ProcessNextChangeAction();
  }

  private void HandleCharacterExit(int index)
  {
    CharacterUnit characterUnit = this.AllCharacter[index];
    if (characterUnit != null)
    {
      if (Singleton<CharacterManager>.GetInstance().characterID == characterUnit.ExcelID)
      {
        for (int index1 = 0; index1 < this._characterTeam.Length; ++index1)
        {
          if (index1 != index && this._characterTeam[index1] != 0 && this.CheckCharacter(this._characterTeam[index1]))
          {
            this.NormalChangeCharacter(this._characterTeam[index1]);
            break;
          }
        }
      }
      EntityExtension.SetTrainPlayerEntityGroupExpire(characterUnit.beObject.Entity.EntityGroup.Name, 10f, 10f);
      characterUnit.SetDead(false);
      Singleton<CharacterManager>.GetInstance().ForceClean<CharacterUnit, CharacterManager>();
      this.AllCharacter[index] = (CharacterUnit) null;
    }
    this._characterTeam[index] = 0;
    this._characterTeamList = ((IEnumerable<int>) this._characterTeam).ToList<int>();
    this.UpdateCharacterSkills(index, 0);
  }

  private CharacterUnit GetCharacterUnitBySeqID(int seqID)
  {
    if (seqID == 0)
      return (CharacterUnit) null;
    ItemData bagItemData = GameEntry.Lua.GetBagItemData(seqID, ItemType.Frame);
    if (bagItemData == null)
      return (CharacterUnit) null;
    ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(bagItemData.ItemID);
    int character = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSht>(itemSht.LinkID).Character;
    return Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(character, true);
  }

  private bool ChangeMechaData(int mechaSeqID)
  {
    LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
    if (levelMechaData != null)
    {
      if (mechaSeqID == 0)
      {
        this.MechaSkillID = 0;
        this.MechaID = 0;
        return true;
      }
      ItemData itemData;
      levelMechaData.GetMechaData(out itemData);
      if (itemData != null && itemData.SeqID == mechaSeqID)
        return false;
    }
    else if (mechaSeqID == 0)
    {
      this.MechaSkillID = 0;
      return false;
    }
    ItemData bagItemData = GameEntry.Lua.GetBagItemData(mechaSeqID, ItemType.Mecha);
    if (bagItemData == null)
      return false;
    Singleton<LevelManager>.instance.SetMechaSquad(new Dictionary<int, ItemData>()
    {
      {
        1,
        bagItemData
      }
    });
    ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(bagItemData.ItemID);
    this.MechaID = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSht>(itemSht.LinkID).Character;
    if (this.MechaID != 0)
    {
      CharacterSht characterSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(this.MechaID);
      if (characterSht != null)
        this.MechaSkillID = characterSht.Skill_Replace;
    }
    else
      this.MechaSkillID = 0;
    return true;
  }

  public bool ChangePetData(int petSeqID)
  {
    LevelPetData levelPetData = Singleton<LevelManager>.instance.levelPetData;
    PetUnit validPetUnit = Singleton<AlliedManager>.instance.GetValidPetUnit();
    if (levelPetData != null)
    {
      if (levelPetData.petItemData.SeqID == petSeqID)
        return false;
      if (petSeqID == 0)
      {
        Singleton<AlliedManager>.instance.ReleaseLevelPetObj();
        Singleton<CharacterManager>.instance.mainPosPetSeqID = 0;
        return true;
      }
    }
    PetItemData generalItemData = GameEntry.Lua.GetGeneralItemData<PetItemData>(petSeqID, ItemType.Pet);
    if (generalItemData == null)
      return false;
    Vector3 pos = Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position + Singleton<AlliedManager>.instance.GetPetRandomPosAroundCharacter();
    if ((UnityEngine.Object) validPetUnit?.beObject != (UnityEngine.Object) null)
      pos = validPetUnit.beObject.transform.position;
    Singleton<CharacterManager>.instance.mainPosPetSeqID = petSeqID;
    Singleton<AlliedManager>.instance.ReleaseLevelPetObj();
    Singleton<LevelManager>.instance.SetLevelPet(generalItemData);
    Singleton<AlliedManager>.instance.CreateNewPetByLevelPetData(pos);
    return true;
  }

  private void ProcessNextChangeAction()
  {
    if (this._isChangingCharacter || this._pendingChangeActions.Count == 0)
    {
      if (this._pendingChangeActions.Count != 0)
        return;
      this.ClearChangeCharacterProcessing();
    }
    else
      this._pendingChangeActions.Dequeue()();
  }

  private bool ChangeIndex0Data(int seqID)
  {
    if (seqID == 0)
    {
      if (this._characterTeam[0] != 0)
        this.HandleCharacterExit(0);
      return false;
    }
    ItemData bagItemData1 = GameEntry.Lua.GetBagItemData(seqID, ItemType.Frame);
    if (bagItemData1 == null)
      return false;
    ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(bagItemData1.ItemID);
    FrameSht frameSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSht>(itemSht.LinkID);
    int character = frameSht.Character;
    Singleton<LevelManager>.instance.AddOtherPlayerData(character, bagItemData1);
    ItemData bagItemData2 = GameEntry.Lua.GetBagItemData(bagItemData1.WeaponSeqID, ItemType.Weapon);
    if (bagItemData2 == null)
      return false;
    int linkId = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(bagItemData2.ItemID).LinkID;
    return this.ReplaceTeamCharacter(0, character, frameSht.ID, linkId, seqID);
  }

  private bool ChangeIndex1Data(int seqID)
  {
    if (seqID == 0)
    {
      if (this._characterTeam[1] != 0)
        this.HandleCharacterExit(1);
      return false;
    }
    ItemData bagItemData1 = GameEntry.Lua.GetBagItemData(seqID, ItemType.Frame);
    if (bagItemData1 == null)
      return false;
    ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(bagItemData1.ItemID);
    FrameSht frameSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSht>(itemSht.LinkID);
    int character = frameSht.Character;
    Singleton<LevelManager>.instance.AddOtherPlayerData(character, bagItemData1);
    ItemData bagItemData2 = GameEntry.Lua.GetBagItemData(bagItemData1.WeaponSeqID, ItemType.Weapon);
    if (bagItemData2 == null)
      return false;
    int linkId = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(bagItemData2.ItemID).LinkID;
    return this.ReplaceTeamCharacter(1, character, frameSht.ID, linkId, seqID);
  }

  private void ExecuteChangeMecha()
  {
    Singleton<TeamManager>.GetInstance().ReplaceOrAddMech(this.MechaID);
    this.ProcessNextChangeAction();
  }

  public void ChangeTempCharacter(int preinstallID)
  {
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterPreinstallSht>(preinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"找不到临时角色配置 id={preinstallID}");
    }
    else
    {
      ItemData itemData = new ItemData();
      itemData.ItemID = characterPreinstallSht.ItemID;
      itemData.Rank = characterPreinstallSht.FrameLevel;
      itemData.PreinstallID = preinstallID;
      itemData.SeqID = 0;
      FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(characterPreinstallSht.ItemID);
      int character = shtByItemLinkId.Character;
      Singleton<LevelManager>.instance.AddOtherPlayerData(character, itemData);
      int id = characterPreinstallSht.WeaponItemID > 0 ? ExcelUtility.GetShtByItemLinkID<WeaponSht>(characterPreinstallSht.WeaponItemID).ID : 0;
      Singleton<TeamManager>.GetInstance().ChangeTempCharacterIndex0(0, character, shtByItemLinkId.ID, id);
      if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        return;
      Singleton<RoomManagerDemo>.instance.ChangeTempCharacter(preinstallID);
    }
  }

  public void ExitTempCharacter(bool isImmediateExit, bool isStay)
  {
    ItemData dataByCharacterId = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(Singleton<TeamManager>.instance.LastCharacterID);
    Singleton<TeamManager>.GetInstance().ChangeIndex0Data(dataByCharacterId.SeqID);
    Singleton<TeamManager>.GetInstance().ExecuteChangeIndex0();
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return;
    Singleton<RoomManagerDemo>.instance.ExitTempCharacter();
  }

  public void ChangeTempCharacterIndex0(int index, int newCharacterID, int frameID, int weaponID)
  {
    this.ReplaceTeamCharacter(index, newCharacterID, frameID, weaponID);
    int characterId = this._characterTeam[0];
    CharacterUnit characterUnit = this.AllCharacter[0];
    this._isChangingCharacter = true;
    this.ChangeTeamEvent = (Action<CharacterUnit>) (next =>
    {
      this._isChangingCharacter = false;
      this.ProcessNextChangeAction();
      this.RefreshTeam(0, next);
    });
    CharacterUnit currentChara = this.AllCharacter[0];
    this.ChangeTemp(characterId, characterUnit.frameID, true, currentChara);
  }

  private void ExecuteChangeIndex0()
  {
    int characterId = this._characterTeam[0];
    CharacterUnit characterUnit = this.AllCharacter[0];
    this._isChangingCharacter = true;
    this.ChangeTeamEvent = (Action<CharacterUnit>) (next =>
    {
      this._isChangingCharacter = false;
      this.ProcessNextChangeAction();
      this.RefreshTeam(0, next);
    });
    CharacterUnit currentChara = this.AllCharacter[0];
    this.ChangeTeam(characterId, characterUnit.frameID, true, currentChara);
  }

  private void ExecuteChangeIndex1InBattle()
  {
    int characterId = this._characterTeam[1];
    CharacterUnit characterUnit = this.AllCharacter[1];
    this._isChangingCharacter = true;
    this.ChangeTeamEvent = (Action<CharacterUnit>) (next =>
    {
      this._isChangingCharacter = false;
      this.ProcessNextChangeAction();
      this.RefreshTeam(1, next);
    });
    CharacterUnit currentChara = this.AllCharacter[1];
    if (this.AllCharacter.Length == 2 && this.AllCharacter[0] == this.AllCharacter[1])
      currentChara = (CharacterUnit) null;
    if (characterId == 0)
      return;
    this.ChangeTeam(characterId, characterUnit != null ? characterUnit.frameID : -1, true, currentChara);
  }

  private void ExecuteChangeIndex1()
  {
    int characterId = this._characterTeam[1];
    CharacterUnit characterUnit = this.AllCharacter[1];
    this._isChangingCharacter = true;
    this.ChangeTeamEvent = (Action<CharacterUnit>) (next =>
    {
      this._isChangingCharacter = false;
      this.ProcessNextChangeAction();
      this.RefreshTeam(1, next);
    });
    CharacterUnit currentChara = this.AllCharacter[1];
    if (this.AllCharacter.Length == 2 && this.AllCharacter[0] == this.AllCharacter[1])
      currentChara = (CharacterUnit) null;
    if (characterId == 0)
      return;
    this.ChangeTeam(characterId, characterUnit != null ? characterUnit.frameID : -1, false, currentChara);
  }

  private void ClearChangeCharacterProcessing()
  {
    this._currentProcessingSeqID = 0;
    this._currentProcessingSeqID2 = 0;
    this._currentProcessingMechaSeqID = 0;
    this._isProcessingChangeCharacter = false;
  }

  public bool PreloadCharacter(int characterId)
  {
    int index = this._loadCharacterIndex;
    this.ChangeTeamEvent = (Action<CharacterUnit>) (next => this.RefreshTeam(index, next));
    this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.Preload);
    return this._ChangeCharacter(characterId);
  }

  public bool ReplaceCharacterFrame(int characterId, int frameID)
  {
    Singleton<AudioManager>.GetInstance().ResetDic();
    if (this.MechaID == characterId)
    {
      this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.Normal);
      return this._ChangeCharacter(characterId);
    }
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.instance.GetUnitByExcelID(characterId, true);
    if (unitByExcelId.Invalid())
      return false;
    unitByExcelId.ReplaceFrameID(frameID);
    unitByExcelId.beObject.RecycleModelSlot();
    this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.ReplaceFrame);
    return this._ChangeCharacter(characterId);
  }

  public bool ReplacePreinstallCharaFrame(int characterId, int preinstallID)
  {
    Singleton<AudioManager>.GetInstance().ResetDic();
    if (this.MechaID == characterId)
    {
      this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.Normal);
      return this._ChangeCharacter(characterId);
    }
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.instance.GetUnitByExcelID(characterId, true);
    if (unitByExcelId.Invalid())
      return false;
    int frameShtID;
    if (!AttributeCalculateUtility.GetPreinstallFrameData(preinstallID, out frameShtID, out int _, out int _, out int _))
    {
      LogManager.LogError($"临时角色换战甲失败,preinstallID={preinstallID}");
      return false;
    }
    unitByExcelId.ReplacePreinstallFrame(preinstallID, frameShtID);
    unitByExcelId.beObject.RecycleModelSlot();
    this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.ReplaceFrame);
    return this._ChangeCharacter(characterId);
  }

  private IChangeCharacterInterface SelectChangeInterface(LoadCharacterType loadType)
  {
    switch (loadType)
    {
      case LoadCharacterType.Normal:
        return (IChangeCharacterInterface) new TPS.RunTime.NormalChangeCharacter();
      case LoadCharacterType.Preload:
        return (IChangeCharacterInterface) new TPS.RunTime.PreloadCharacter();
      case LoadCharacterType.Town:
        return (IChangeCharacterInterface) new TownChangeCharacter();
      case LoadCharacterType.Skill:
        return (IChangeCharacterInterface) new TPS.RunTime.SkillChangeCharacter();
      case LoadCharacterType.SupportSkill:
        return (IChangeCharacterInterface) new TPS.RunTime.SupportSkillChangeCharacter();
      case LoadCharacterType.ReplaceFrame:
        return (IChangeCharacterInterface) new ReplaceFrame();
      case LoadCharacterType.ReplaceMech:
        return (IChangeCharacterInterface) new ReplaceMech();
      case LoadCharacterType.TrainingIndex0:
        return (IChangeCharacterInterface) new TrainingIndex0ChangeCharacter();
      case LoadCharacterType.TrainingIndex1:
        return (IChangeCharacterInterface) new TrainingIndex0ChangeCharacter();
      default:
        return (IChangeCharacterInterface) new TPS.RunTime.NormalChangeCharacter();
    }
  }

  private bool _ChangeCharacter(
    int characterId,
    SkillIndex skillIndex = SkillIndex.Null,
    int frameID = -1,
    CharacterUnit lastCharac = null)
  {
    this._context.Reset();
    this.LastCharacterID = Singleton<CharacterManager>.GetInstance().characterID;
    SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
    if (character != null)
    {
      this._onChangeCharacterInterface?.OnBeforeChangeCharacterEvent(this._context, (CharacterUnit) character);
      this._onChangeCharacterInterface?.ExecuteEventCharacterExit((CharacterUnit) character);
      this._onChangeCharacterInterface?.ExecuteEventLastCharacterExit(lastCharac);
    }
    CharacterUnit nextCharacterUnit = TeamManager.TryGetNextCharacterUnit(characterId, frameID);
    if (nextCharacterUnit == null)
      return false;
    this._onChangeCharacterInterface?.UpdateCharacterID(characterId, nextCharacterUnit);
    nextCharacterUnit.SuccessCallBack = this.OnNextCharacterEnter(skillIndex, nextCharacterUnit);
    nextCharacterUnit.SuccessLoadObjectCallBack = this.OnSuccessLoadObjectCallBack(skillIndex, nextCharacterUnit);
    this._onChangeCharacterInterface?.ShowPrefab(characterId, skillIndex, nextCharacterUnit);
    return true;
  }

  private CreateBeObjectSuccessCallback OnNextCharacterEnter(
    SkillIndex skillIndex,
    CharacterUnit nextCharacter)
  {
    return (CreateBeObjectSuccessCallback) (_ => this._OnNextCharacterEnter(skillIndex, nextCharacter));
  }

  private CreateBeObjectSuccessCallback OnSuccessLoadObjectCallBack(
    SkillIndex skillIndex,
    CharacterUnit nextCharacter)
  {
    return (CreateBeObjectSuccessCallback) (_ => this._OnSuccessLoadObjectCallBack(skillIndex, nextCharacter));
  }

  private void _OnSuccessLoadObjectCallBack(SkillIndex skillIndex, CharacterUnit nextCharacter)
  {
    this._onChangeCharacterInterface?.SuccessLoadObjectCallBack(nextCharacter);
  }

  private void _OnNextCharacterEnter(SkillIndex skillIndex, CharacterUnit nextCharacter)
  {
    this._onChangeCharacterInterface?.ShowPrefabAfter(nextCharacter);
    this._onChangeCharacterInterface?.OnChangeCharacterAbility(nextCharacter);
    this._onChangeCharacterInterface?.OnAfterChangeCharacterEvent(this._context, nextCharacter);
    this._onChangeCharacterInterface?.PlayerChangeCharacterSkill(nextCharacter, skillIndex, true);
    this._onChangeCharacterInterface?.OnLoadCharacterSuccessCallBack(nextCharacter);
    Action changeEvent = this.ChangeEvent;
    if (changeEvent != null)
      changeEvent();
    this.ChangeEvent = (Action) null;
    Action<CharacterUnit> changeTeamEvent = this.ChangeTeamEvent;
    this.ChangeTeamEvent = (Action<CharacterUnit>) null;
    if (changeTeamEvent == null)
      return;
    changeTeamEvent(nextCharacter);
  }

  private static CharacterUnit TryGetNextCharacterUnit(int characterId, int frameID = -1)
  {
    if (Singleton<LevelManager>.instance.GetPreCharacter(characterId) != null)
      return (CharacterUnit) Singleton<CharacterManager>.GetInstance().CreatCharacterUnit<TempCharacterUnit>(characterId);
    LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
    return (levelMechaData != null ? (levelMechaData.GetPreMecha(characterId, out int _) ? 1 : 0) : 0) != 0 ? (CharacterUnit) Singleton<CharacterManager>.GetInstance().CreatCharacterUnit<TempMechaUnit>(characterId) : (CharacterUnit) Singleton<CharacterManager>.GetInstance().CreatCharacterUnit<SelfUnit>(characterId, frameID);
  }

  public void CacheCharacterRelicBuffs(CharacterUnit character)
  {
    this._context.CacheCharacterRelicBuffs(character);
  }

  public bool PreLoadMech()
  {
    if (this.MechaID <= 0 || Singleton<CharacterManager>.GetInstance().GetMechaUnit() != null)
      return false;
    this.PreloadCharacter(this.MechaID);
    return true;
  }

  public bool ReplaceOrAddMech(int mechID)
  {
    this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.ReplaceMech);
    return this._ChangeCharacter(mechID);
  }

  public bool ChangeCharacter(int characterId)
  {
    this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.Normal);
    return this._ChangeCharacter(characterId);
  }

  public bool ChangeTeam(int characterId, int frameID, bool inbattle, CharacterUnit currentChara = null)
  {
    this._onChangeCharacterInterface = !inbattle ? this.SelectChangeInterface(LoadCharacterType.TrainingIndex1) : this.SelectChangeInterface(LoadCharacterType.TrainingIndex0);
    return this._ChangeCharacter(characterId, frameID: frameID, lastCharac: currentChara);
  }

  public bool ChangeTemp(int characterId, int frameID, bool inbattle, CharacterUnit currentChara = null)
  {
    this._onChangeCharacterInterface = this.SelectChangeInterface(LoadCharacterType.Temp);
    return this._ChangeCharacter(characterId, frameID: frameID, lastCharac: currentChara);
  }

  public bool PreLoadTeam()
  {
    if (this.PreLoadMech())
      return false;
    while (this._loadCharacterIndex >= 0 && this._characterTeam[this._loadCharacterIndex] == 0)
      --this._loadCharacterIndex;
    if (this._loadCharacterIndex < 0)
      return true;
    if (this.PreloadCharacter(this._characterTeam[this._loadCharacterIndex]))
      --this._loadCharacterIndex;
    return false;
  }

  public CharacterUnit GetMechaUnit()
  {
    int mechaId = Singleton<TeamManager>.GetInstance().MechaID;
    return mechaId != 0 ? Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(mechaId, true) : (CharacterUnit) null;
  }

  private void InitCharacterID()
  {
    int length = 2;
    this._loadCharacterIndex = length - 1;
    this._characterTeam = new int[length];
    this.SkillTArray = new int[length];
    this.SkillRArray = new int[length];
    this.SkillQTEArray = new int[length];
    this.AllCharacter = new CharacterUnit[length];
    LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
    // ISSUE: explicit non-virtual call
    this.MechaID = levelMechaData != null ? (levelMechaData.GetMechaID()) : 0;
    if (this.MechaID != 0)
    {
      CharacterSht characterSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(this.MechaID);
      if (characterSht != null)
        this.MechaSkillID = characterSht.Skill_Replace;
    }
    else
      this.MechaSkillID = 0;
    int battleMainCharacterId = Singleton<LevelManager>.instance.GetBattleMainCharacterID();
    int num = Singleton<LevelManager>.instance.GetBattleSupport1CharacterID();
    if (num == battleMainCharacterId)
      num = 0;
    Singleton<CharacterManager>.GetInstance().characterID = battleMainCharacterId;
    this._characterTeam[0] = battleMainCharacterId;
    this._characterTeam[1] = num;
    this._characterTeamList = ((IEnumerable<int>) this._characterTeam).ToList<int>();
    for (int index = 0; index < length; ++index)
    {
      int key = this._characterTeam[index];
      if (key == 0)
      {
        this.SkillRArray[index] = 0;
        this.SkillTArray[index] = 0;
        this.SkillQTEArray[index] = 0;
      }
      else
      {
        CharacterSht characterSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(key);
        this.SkillRArray[index] = characterSht.Skill_R;
        this.SkillTArray[index] = characterSht.Skill_Replace;
        FrameSht frameSkillR = TeamManager.GetFrameSkillR(characterSht);
        if (frameSkillR != null && frameSkillR.FrameRSkill > 0)
          this.SkillRArray[index] = frameSkillR.FrameRSkill;
        if (frameSkillR != null && frameSkillR.ExecuteQTE > 0)
          this.SkillQTEArray[index] = frameSkillR.ExecuteQTE;
        int skillTreeID_R;
        int skilTreeID_QTE;
        this.GetTreeSkillMap(characterSht.ID, out skillTreeID_R, out skilTreeID_QTE);
        if (skillTreeID_R > 0)
          this.SkillRArray[index] = skillTreeID_R;
        if (skilTreeID_QTE > 0)
          this.SkillQTEArray[index] = skilTreeID_QTE;
      }
    }
    if (!LevelManager.InCity)
      this.InitTeamUnit(battleMainCharacterId);
    this.InitSupportItemCooldowns();
  }

  private void InitSupportItemCooldowns() => this._supportItemCooldowns?.Clear();

  public static FrameSht GetFrameSkillR(CharacterSht characterSht)
  {
    FrameSht frameSkillR = (FrameSht) null;
    if (Singleton<LevelManager>.instance.battleModeType != BattleModeType.InFullyBattle)
    {
      int defaultFrame = characterSht.DefaultFrame;
      if (defaultFrame > 0)
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(defaultFrame);
        if (itemSht != null)
          frameSkillR = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(itemSht.LinkID);
      }
    }
    else
    {
      ItemData itemData = (ItemData) null;
      FriendCampUnitType characterType;
      if (characterSht.ID == Singleton<TeamManager>.instance.MechaID)
      {
        LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
        characterType = (levelMechaData != null ? (levelMechaData.GetPreMecha(characterSht.ID, out int _) ? 1 : 0) : 0) != 0 ? FriendCampUnitType.TempMechaCharacter : FriendCampUnitType.MechaCharacter;
        if (Singleton<LevelManager>.instance.levelMechaData != null)
          Singleton<LevelManager>.instance.levelMechaData.GetMechaData(out itemData);
      }
      else
      {
        itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(characterSht.ID);
        if (itemData == null)
        {
          LogManager.LogError($"Bug !! Dont Find ItemData by CharacterID={characterSht.ID}");
          return (FrameSht) null;
        }
        characterType = itemData.ItemDataToCharacterFriendCampType();
      }
      int frameShtID;
      Singleton<FriendlyUnitAttributeService>.instance.GetUnitFrameData(itemData, out frameShtID, out int _, out int _, out int _, characterType);
      frameSkillR = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameShtID);
    }
    return frameSkillR;
  }

  public static FrameSht GetFrameSkillR(CharacterUnit unit)
  {
    CharacterSht characterSht = unit.characterSht;
    FrameSht frameSkillR = (FrameSht) null;
    if (Singleton<LevelManager>.instance.battleModeType != BattleModeType.InFullyBattle)
    {
      int defaultFrame = characterSht.DefaultFrame;
      if (defaultFrame > 0)
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(defaultFrame);
        if (itemSht != null)
          frameSkillR = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(itemSht.LinkID);
      }
    }
    else
    {
      ItemData itemData = (ItemData) null;
      FriendCampUnitType characterType;
      if (characterSht.ID == Singleton<TeamManager>.instance.MechaID)
      {
        LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
        characterType = (levelMechaData != null ? (levelMechaData.GetPreMecha(characterSht.ID, out int _) ? 1 : 0) : 0) != 0 ? FriendCampUnitType.TempMechaCharacter : FriendCampUnitType.MechaCharacter;
        if (Singleton<LevelManager>.instance.levelMechaData != null)
          Singleton<LevelManager>.instance.levelMechaData.GetMechaData(out itemData);
      }
      else
      {
        itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) unit);
        if (itemData == null)
        {
          LogManager.LogError($"Bug !! Dont Find ItemData by CharacterID={characterSht.ID}");
          return (FrameSht) null;
        }
        characterType = itemData.ItemDataToCharacterFriendCampType();
      }
      int frameShtID;
      Singleton<FriendlyUnitAttributeService>.instance.GetUnitFrameData(itemData, out frameShtID, out int _, out int _, out int _, characterType);
      frameSkillR = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameShtID);
    }
    return frameSkillR;
  }

  public void UpdateLastPos()
  {
    if ((UnityEngine.Object) Singleton<CharacterManager>.GetInstance().CharacterObj == (UnityEngine.Object) null)
      return;
    this.counter += Time.deltaTime;
    if ((double) this.counter < (double) this.mRecordInterval)
      return;
    this.counter -= this.mRecordInterval;
    this.SaveLastPos();
  }

  private void SaveLastPos()
  {
    if ((UnityEngine.Object) AstarPath.active != (UnityEngine.Object) null)
    {
      NavGraph floorNavGraph = Singleton<MapManager>.instance.activeRoom?.floorNavGraph;
      Vector3 position = Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position;
      NNInfo nnInfo = floorNavGraph != null ? floorNavGraph.GetNearest(position, (NNConstraint) null) : AstarPath.active.GetNearest(Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position);
      GraphNode node = nnInfo.node;
      if ((node != null ? (node.Walkable ? 1 : 0) : 0) == 0)
        return;
      this.lastGoodPostion = nnInfo.position + new Vector3(0.0f, 2f, 0.0f);
    }
    else
      this.lastGoodPostion = Singleton<CharacterManager>.GetInstance().CharacterObj.transform.position + new Vector3(0.0f, 2f, 0.0f);
  }

  public bool TryDelayRespawn(float delayTime, bool canInput = true)
  {
    if (this.isRespawning || Singleton<MapManager>.instance.inChangingRoom)
      return false;
    this.isRespawning = true;
    Timing.KillCoroutines(this.respawnTimer);
    Vector3 lastGoodPos = this.GetLastPosition();
    if (!canInput)
    {
      SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
      if (character != null)
        character.AddState(StateFlag.UnArm | StateFlag.BlockInputMove | StateFlag.InMoving);
    }
    this.respawnTimer = Timing.CallDelayed(delayTime, (Action) (() =>
    {
      this.isRespawning = false;
      SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
      if (!((UnityEngine.Object) character?.beObject != (UnityEngine.Object) null))
        return;
      if (!canInput)
        character.RemoveState(StateFlag.UnArm | StateFlag.BlockInputMove | StateFlag.InMoving);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector3>((object) character.beObject.gameObject, "OnCharacterFallRespawnForce", lastGoodPos);
    }));
    return true;
  }

  public void CancelDelayRespawn()
  {
    this.isRespawning = false;
    Timing.KillCoroutines(this.respawnTimer);
  }

  public Vector3 GetLastPosition() => this.lastGoodPostion;

  public void TeamInvincible(bool value)
  {
    foreach (CharacterUnit self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      if (self != null && !self.IsDead)
      {
        if (value)
          self.AddState(StateFlag.Invincible);
        else
          self.RemoveState(StateFlag.Invincible);
      }
    }
  }

  private void OnEnterRoom(int roomID) => this.SaveLastPos();

  public bool ReplaceTeamCharacter(
    int index,
    int newCharacterID,
    int frameID,
    int weaponID,
    int seqID = 0)
  {
    if (index < 0 || index >= this._characterTeam.Length)
    {
      LogManager.LogError($"替换角色失败：索引 {index} 超出范围");
      return false;
    }
    int num1 = this._characterTeam[index];
    this._characterTeam[index] = newCharacterID;
    this._characterTeamList = ((IEnumerable<int>) this._characterTeam).ToList<int>();
    this.UpdateWeaponIfNeed(seqID);
    this.UpdateCharacterSkills(index, newCharacterID);
    CharacterUnit characterUnit = this.AllCharacter[index];
    int num2 = newCharacterID;
    int num3 = num1 != num2 ? 1 : 0;
    bool flag1 = false;
    if (characterUnit != null)
      flag1 = characterUnit.frameID != frameID;
    int num4 = this.NeedChangeTrainingCharacter(newCharacterID) ? 1 : 0;
    bool flag2 = (num3 | num4 | (flag1 ? 1 : 0)) != 0;
    return newCharacterID == 0 | flag2;
  }

  private bool NeedChangeTrainingCharacter(int charaID)
  {
    if (!(Singleton<LevelManager>.instance.levelInterface is LevelTrainingManager levelInterface))
      return false;
    ItemData dataByCharacterId = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(charaID);
    return dataByCharacterId == null || levelInterface.ExistFlag(CharaSystemAttrChangeType.SkillChange, dataByCharacterId.SeqID);
  }

  private void UpdateWeaponIfNeed(int seqID)
  {
    if (seqID <= 0)
      return;
    this.GetCharacterUnitBySeqID(seqID)?.RefreshTrainingWeaponData(seqID);
  }

  private void UpdateCharacterSkills(int index, int characterID)
  {
    if (characterID == 0)
    {
      this.SkillRArray[index] = 0;
      this.SkillTArray[index] = 0;
      this.SkillQTEArray[index] = 0;
      this.SkillRArray[index] = 0;
      this.SkillQTEArray[index] = 0;
    }
    else
    {
      CharacterSht characterSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(characterID);
      if (characterSht == null)
      {
        LogManager.LogError($"更新角色技能失败：找不到角色配置 ID={characterID}");
        return;
      }
      this.SkillRArray[index] = characterSht.Skill_R;
      this.SkillTArray[index] = characterSht.Skill_Replace;
      this.SkillQTEArray[index] = 0;
      this.TeamUnit.ReplaceSkill<ExchangeSkill>(TeamManager.Skill_T_Array[index], characterSht.Skill_Replace);
      int skillTreeID_R;
      int skilTreeID_QTE;
      this.GetTreeSkillMap(characterSht.ID, out skillTreeID_R, out skilTreeID_QTE);
      FrameSht frameSkillR = TeamManager.GetFrameSkillR(characterSht);
      if (frameSkillR != null)
      {
        if (skillTreeID_R > 0 || frameSkillR.FrameRSkill > 0)
        {
          int skillID = skillTreeID_R > 0 ? skillTreeID_R : frameSkillR.FrameRSkill;
          this.SkillRArray[index] = skillID;
          this.TeamUnit.ReplaceSkill<RSKill>(TeamManager.Skill_R_Array[index], skillID);
        }
        if (skilTreeID_QTE > 0 || frameSkillR.ExecuteQTE > 0)
        {
          int skillID = skilTreeID_QTE > 0 ? skilTreeID_QTE : frameSkillR.ExecuteQTE;
          this.SkillQTEArray[index] = skillID;
          this.TeamUnit.ReplaceSkill<QteSkill>(TeamManager.Skill_QTE[index], skillID);
        }
      }
    }
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterID, true);
    if (unitByExcelId == null)
      return;
    if (this.MechaSkillID != 0 && !unitByExcelId.IsDead)
      unitByExcelId.AddMechSkill(this.MechaSkillID);
    this.RefreshCharacterSkills(unitByExcelId);
    if (characterID != 0 && characterID != Singleton<CharacterManager>.GetInstance().characterID)
      return;
    Singleton<SkillManager>.GetInstance().OnChangeCharacterSkill(unitByExcelId, SkillBindFlag.BindBtn);
  }

  private void GetTreeSkillMap(int charaID, out int skillTreeID_R, out int skilTreeID_QTE)
  {
    skillTreeID_R = skilTreeID_QTE = 0;
    var dictionary = IDictionaryPool<int, (int, int)>.Get();
    try
    {
      Singleton<LevelManager>.instance.GetCharaAllTreeSkillsByCharacterID(charaID, dictionary);
      (int, int) valueTuple1;
      if (dictionary.TryGetValue(2, out valueTuple1))
      {
        FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(valueTuple1.Item1);
        if (frameSkillTreeSht != null && frameSkillTreeSht.LinkSkillID > 0)
          skillTreeID_R = frameSkillTreeSht.LinkSkillID;
      }
      (int, int) valueTuple2;
      if (!dictionary.TryGetValue(6, out valueTuple2))
        return;
      FrameSkillTreeSht frameSkillTreeSht1 = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(valueTuple2.Item1);
      if (frameSkillTreeSht1 == null || frameSkillTreeSht1.LinkSkillID <= 0)
        return;
      skilTreeID_QTE = frameSkillTreeSht1.LinkSkillID;
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.ToString());
    }
    finally
    {
      IDictionaryPool<int, (int, int)>.Release(dictionary);
    }
  }

  private void RefreshCharacterSkills(CharacterUnit characterUnit)
  {
    if (characterUnit == null)
      return;
    int excelId = characterUnit.ExcelID;
    if (excelId == 0)
      return;
    int index1 = -1;
    for (int index2 = 0; index2 < this._characterTeam.Length; ++index2)
    {
      if (this._characterTeam[index2] == excelId)
      {
        index1 = index2;
        break;
      }
    }
    if (index1 == -1)
      return;
    int id1 = this.SkillRArray[index1];
    SkillUnitBase outSkillUnit1;
    if (id1 > 0 && this.TeamUnit != null && Singleton<SkillManager>.GetInstance().TryGetSkill(id1, (BeUnit) this.TeamUnit, out outSkillUnit1) && outSkillUnit1 is MultiRSkill multiRskill)
    {
      CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(excelId, true);
      if (unitByExcelId != null)
        multiRskill._characterUnit = unitByExcelId;
    }
    int id2 = this.SkillTArray[index1];
    if (id2 > 0 && this.TeamUnit != null)
      Singleton<SkillManager>.GetInstance().TryGetSkill(id2, (BeUnit) this.TeamUnit, out SkillUnitBase _);
    int skillQte = this.SkillQTEArray[index1];
    SkillUnitBase outSkillUnit2;
    if (skillQte <= 0 || this.TeamUnit == null || !Singleton<SkillManager>.GetInstance().TryGetSkill(skillQte, (BeUnit) this.TeamUnit, out outSkillUnit2) || !(outSkillUnit2 is MultiQTESkill multiQteSkill))
      return;
    CharacterUnit unitByExcelId1 = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(excelId, true);
    if (unitByExcelId1 == null)
      return;
    multiQteSkill._characterUnit = unitByExcelId1;
  }

  public bool IsSupportItemInCooldown(int alliedLevelID)
  {
    float num;
    return !GlobalConfig.instance.NoSkillCoolDown && this._supportItemCooldowns.TryGetValue(alliedLevelID, out num) && (double) Singleton<FightDataManager>.GetInstance().BattleTime < (double) num;
  }

  public void SetSupportItemCooldown(int alliedLevelID, float duration)
  {
    if ((double) duration <= 0.0)
      return;
    this._supportItemCooldowns[alliedLevelID] = Singleton<FightDataManager>.GetInstance().BattleTime + duration;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float>("SupportCd", alliedLevelID, duration);
  }
}
