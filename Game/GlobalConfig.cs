// Decompiled with JetBrains decompiler
// Type: GlobalConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Linq;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
[Serializable]
public class GlobalConfig : SerializedScriptableObject
{
  private static int _UID = 1;
  private static GlobalConfig m_instance;
  public GlobalConfig.DevelopmentType devType;
  public XluaConfig xluaConfig;
  public static GlobalConfig.LanguageType lType = GlobalConfig.LanguageType.Chinese;
  public string BuglyAppID = "a8698b385e";
  public bool settingFieldsIgnorePlatform;
  public bool useMobileKeyword;
  public bool reloadGameSetting;
  public bool resetSkillPos;
  public BuffOperator ShowBuffTrigger;
  public bool drawGizmos;
  public bool drawLine;
  public bool drawEntityPos;
  public bool drawEnemyMove;
  public bool breakMergeText;
  public int mapId = 46101001;
  public int characterId = 16100003;
  public int assistCharacters1 = 16100004;
  public int assistCharacters2 = 16100005;
  public int MechaID = 16100036;
  public int SupportID1;
  public int SupportID2;
  public int SupportID3;
  public int SupportID4;
  public bool bCameraShaker = true;
  public bool spawnerEnemy;
  public bool bOneShootMan;
  public bool InfiniteBullet;
  public bool InfiniteEnergy;
  public bool bFixedDamage;
  public int shootDamage;
  public bool falterShoot;
  public bool bInvincible;
  public bool bResurgence;
  public bool NoSkillCoolDown;
  public bool bEnemyShowUID;
  public int DynamicCount = 20000;
  public bool runtimeDynamic;
  public bool creatDrone = true;
  public bool recastGraph;
  public bool showTokenDesire;
  public bool bOpenAntiSDK;
  public APPCofing.ChannelType loginChannel;
  public bool dontUsePCAssetInEditor;
  public const int ErrorId = 9999999;

  public static int GetUid() => GlobalConfig._UID++;

  private static string Path => "Data/Scriptables/GlobalConfigData/";

  public static GlobalConfig instance
  {
    get
    {
      if ((UnityEngine.Object) GlobalConfig.m_instance == (UnityEngine.Object) null)
        GlobalConfig.m_instance = ResourceManager.LoadAssetSync<GlobalConfig>("Assets/Resources/Data/Scriptables/GlobalConfigData/GlobalConfig.asset");
      return GlobalConfig.m_instance;
    }
  }

  public static LogConfig LogConfigRef => LogConfig.instance;

  private static IEnumerable GetAllMapId() => (IEnumerable) new ValueDropdownList<int>();

  private static IEnumerable GetAllCharacterId()
  {
    ValueDropdownList<int> allCharacterId = new ValueDropdownList<int>();
    if (!Singleton<ExcelDataLoader>.HasInstance())
      return (IEnumerable) allCharacterId;
    foreach (CharacterSht characterSht in Singleton<ExcelDataLoader>.instance.GetList<CharacterSht>())
      allCharacterId.Add($"{characterSht.NAME}_{characterSht.ID}", characterSht.ID);
    allCharacterId.Add("无角色", 0);
    return (IEnumerable) allCharacterId;
  }

  private void ChangeCharacterId()
  {
    if (!Application.isPlaying)
      return;
    if (Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(this.characterId, true) == null)
      Singleton<TeamManager>.GetInstance().PreloadCharacter(this.characterId);
    else
      Singleton<TeamManager>.GetInstance().NormalChangeCharacter(this.characterId);
  }

  private static IEnumerable GetAllSupportId()
  {
    ValueDropdownList<int> allSupportId = new ValueDropdownList<int>();
    if (!Singleton<ExcelDataLoader>.HasInstance())
      return (IEnumerable) allSupportId;
    foreach (SupportSht supportSht in Singleton<ExcelDataLoader>.instance.GetList<SupportSht>())
      allSupportId.Add($"{supportSht.Name}_{supportSht.ID}", supportSht.ID);
    allSupportId.Add("无", 0);
    return (IEnumerable) allSupportId;
  }

  private void ShowEnemyUID()
  {
  }

  private void ResurgenceChanged()
  {
    if (this.bResurgence)
    {
      SelfUnit character = Singleton<CharacterManager>.instance.Character;
      if (character == null)
        return;
      character.AddState(StateFlag.Resurgence);
    }
    else
    {
      SelfUnit character = Singleton<CharacterManager>.instance.Character;
      if (character == null)
        return;
      character.RemoveState(StateFlag.Resurgence);
    }
  }

  private void InvincibleChanged()
  {
    if (this.bInvincible)
      GlobalSystemState.AddFlag(GlobalSystemFlag.CharacterInvincible);
    else
      GlobalSystemState.RemoveFlag(GlobalSystemFlag.CharacterInvincible);
  }

  private static IEnumerable GetDroneId()
  {
    ValueDropdownList<int> droneId = new ValueDropdownList<int>();
    foreach (AlliedSht alliedSht in Singleton<ExcelDataLoader>.instance.GetList<AlliedSht>())
      droneId.Add(alliedSht.ShowName, alliedSht.ID);
    return (IEnumerable) droneId;
  }

  private static IEnumerable GetDroneBuff()
  {
    ValueDropdownList<int> droneBuff = new ValueDropdownList<int>();
    foreach (BuffSht buffSht in Singleton<ExcelDataLoader>.instance.GetList<BuffSht>().Where<BuffSht>((Func<BuffSht, bool>) (sht => sht.EditorPath == "Drone")))
      droneBuff.Add(buffSht.NAME + buffSht.ID.ToString(), buffSht.ID);
    return (IEnumerable) droneBuff;
  }

  public void Reset()
  {
    this.drawGizmos = false;
    this.drawLine = false;
    this.drawEntityPos = false;
    this.bCameraShaker = true;
    this.spawnerEnemy = true;
    this.bOneShootMan = false;
    this.InfiniteBullet = false;
    this.InfiniteEnergy = false;
    this.bFixedDamage = false;
    this.bInvincible = false;
    this.bResurgence = false;
    this.NoSkillCoolDown = false;
    this.bEnemyShowUID = false;
  }

  public XluaConfig GetXluaConfig()
  {
    if (!(bool) (UnityEngine.Object) this.xluaConfig)
      this.xluaConfig = ResourceManager.LoadAssetSync<XluaConfig>("Assets/Resources/Data/Scriptables/GlobalConfigData/XluaConfig.asset");
    return this.xluaConfig;
  }

  public enum LanguageType
  {
    Chinese,
    English,
    Japanese,
  }

  public enum DevelopmentType
  {
    Development,
    Release,
  }
}
