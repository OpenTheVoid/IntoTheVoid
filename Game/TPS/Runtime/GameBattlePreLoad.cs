// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameBattlePreLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using GameFramework.PreLoad;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPS.RunTime.Battle;
using TPS.RunTime.Level;
using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime;

public class GameBattlePreLoad : OnPreLoadBase
{
  private Dictionary<int, int> _loadedEntitiesTracker = new Dictionary<int, int>();
  private Dictionary<int, int> _loadedEffectsTracker = new Dictionary<int, int>();
  private static readonly Dictionary<int, int> EffectPreLoadDict = PreLoadConfig.BattleEffectPreload;

  protected override void CollectEffect(int id, int count) => base.CollectEffect(id, count);

  protected override void CollectEntity(int id, int count)
  {
    base.CollectEntity(id, count);
    UniRx.Async.UniTaskExtensions.Forget(this.PreloadEntityData(id));
  }

  protected override void CollectCommonEntity(int id, int count, string groupName = "CommonEntity")
  {
    base.CollectCommonEntity(id, count);
  }

  public GameBattlePreLoad()
  {
    // ISSUE: method pointer
    this.StartLoadEvent = (GameFrameworkAction<float>) Delegate.Combine((Delegate) this.StartLoadEvent, (Delegate) new GameFrameworkAction<float>(this.UIStartLoad));
    // ISSUE: method pointer
    this.LoadingEvent = (GameFrameworkAction<float>) Delegate.Combine((Delegate) this.LoadingEvent, (Delegate) new GameFrameworkAction<float>(this.UILoading));
    this.StartLoadEvent.Invoke(0.0f);
  }

  protected override void StartLoad()
  {
    base.StartLoad();
    PreloadCoordinator.Instance.BeginScope(Singleton<LevelManager>.instance.levelID.ToString());
    GameBattlePreLoad.CollectBefore();
    this.AsyncCollect();
  }

  private static void CollectBefore()
  {
    Singleton<URPRenderManager>.GetInstance().EnemyVFXEnable(false);
    DynamicParamsPool.InitPoolBase();
  }

  protected async UniTask AsyncCollect()
  {
    this.ResetEffectsTracker();
    this.ResetEntitiesTracker();
    this.CollectOtherCommonEntity();
    this.CollectEffects(GameBattlePreLoad.EffectPreLoadDict);
    this.CollectShieldEffects();
    this.CollectCharacterAsset();
    this.CollectRoom();
  }

  private async UniTask CollectRoom()
  {
    Singleton<MapManager>.instance.SyncLoadAllEmyGroupAsset();
    Dictionary<int, int> emyIDNumDic = IDictionaryPool<int, int>.Get();
    if (Singleton<MapManager>.instance.GetPreLoadMapAllRoomEmys(emyIDNumDic))
    {
      Dictionary<int, int> dictionary = emyIDNumDic;
      // ISSUE: explicit non-virtual call
      if ((dictionary != null ? ((dictionary.Count) > 0 ? 1 : 0) : 0) == 0)
      {
        emyIDNumDic = (Dictionary<int, int>) null;
      }
      else
      {
        foreach (KeyValuePair<int, int> keyValuePair in emyIDNumDic)
        {
          int count = Mathf.Min(PreLoadConfig.MinEnemyPreloadCount, keyValuePair.Value);
          EnemyLevelSht enemyLvSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(keyValuePair.Key);
          if (enemyLvSht != null)
          {
            int num = await UniTask.DelayFrame(0);
            await this.PreloadEnemyAsync(count, enemyLvSht);
            enemyLvSht = (EnemyLevelSht) null;
          }
        }
        await this.CollectRoomAsync(emyIDNumDic);
        IDictionaryPool<int, int>.Release(emyIDNumDic);
        emyIDNumDic = (Dictionary<int, int>) null;
      }
    }
    else
    {
      IDictionaryPool<int, int>.Release(emyIDNumDic);
      emyIDNumDic = (Dictionary<int, int>) null;
    }
  }

  private async UniTask CollectRoomAsync(Dictionary<int, int> emyIDNumDic)
  {
    int processCount = 0;
    foreach (KeyValuePair<int, int> keyValuePair in emyIDNumDic)
    {
      EnemyLevelSht enemyLvSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(keyValuePair.Key);
      if (enemyLvSht == null)
      {
        LogManager.LogError($"@策划 获取不到怪物 EnemyLevelSht iD={keyValuePair.Key}");
      }
      else
      {
        await this.PreloadEnemyAsync(Mathf.Min(1, keyValuePair.Value), enemyLvSht);
        ++processCount;
        if (processCount % 10 == 0)
        {
          int num = await UniTask.DelayFrame(0);
        }
      }
    }
  }

  private async UniTask PreloadEnemyAsync(int count, EnemyLevelSht enemyLvSht)
  {
    GameBattlePreLoad gameBattlePreLoad = this;
    PreloadCoordinator.Instance.RegisterEnemy(enemyLvSht.EnemyID, count);
    for (int index = 0; index < count; ++index)
    {
      EnemyUnit beUnit = Singleton<EnemyManager>.GetInstance().PreLoadUnit(enemyLvSht.EnemyID);
      beUnit.EnemyLevelID = enemyLvSht.ID;
      if (EntityExtension.PreloadEnemy(beUnit))
      {
        gameBattlePreLoad.preloadEntity.Add(beUnit.UID, (Entity) null);
        PreloadCoordinator.Instance.RegisterInstance(PreloadResourceType.Enemy, enemyLvSht.EnemyID, beUnit.UID);
      }
      gameBattlePreLoad.LoadEnemyScript(beUnit);
    }
  }

  private void CollectOtherCommonEntity()
  {
    for (int index = 0; index < PreLoadConfig.FixedCommonEntityIDs.Length; ++index)
      this.CollectCommonEntitySmart(PreLoadConfig.FixedCommonEntityIDs[index], PreLoadConfig.FixedCommonEntityCounts[index]);
  }

  private void CollectCharacterAsset()
  {
    int[] allCharacter;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      allCharacter = new int[1]
      {
        Singleton<LevelManager>.instance.GetBattleMainCharacterID()
      };
    else
      allCharacter = new int[3]
      {
        Singleton<LevelManager>.instance.GetBattleMainCharacterID(),
        Singleton<LevelManager>.instance.GetBattleSupport1CharacterID(),
        Singleton<LevelManager>.instance.GetBattleSupport2CharacterID()
      };
    foreach (int num in allCharacter)
    {
      if (num > 0)
        this.LoadCharacterScript(Singleton<LevelManager>.instance.GetPreCharacter(num) != null ? (CharacterUnit) Singleton<CharacterManager>.GetInstance().CreatCharacterUnit<TempCharacterUnit>(num) : (CharacterUnit) Singleton<CharacterManager>.GetInstance().CreatCharacterUnit<SelfUnit>(num));
    }
    ItemData itemData = (ItemData) null;
    LevelMechaData levelMechaData = Singleton<LevelManager>.instance.levelMechaData;
    // ISSUE: explicit non-virtual call
    if ((levelMechaData != null ? ((levelMechaData.GetMechaData(out itemData)) ? 1 : 0) : 0) != 0)
    {
      FriendCampUnitType characterType = Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle ? FriendCampUnitType.TestMechaCharacter : (itemData.SeqID <= 0 ? FriendCampUnitType.TempMechaCharacter : FriendCampUnitType.MechaCharacter);
      int mechaId = Singleton<LevelManager>.instance.levelMechaData.GetMechaID();
      int weaponID;
      Singleton<FriendlyUnitAttributeService>.instance.GetUnitWeaponData(itemData, out weaponID, out int _, out int _, out int _, out int _, characterType);
      string assetPath = AssetPathUtility.GetCharacterAssetPath(mechaId);
      if (!string.IsNullOrEmpty(assetPath))
      {
        CharacterAsset data1 = Singleton<CharacterManager>.GetInstance().GetData(assetPath);
        if ((UnityEngine.Object) data1 != (UnityEngine.Object) null)
          this.OnCollectAllAsset(data1);
        else
          ResourceManager.LoadAsset<CharacterAsset>(assetPath, (CallBack<CharacterAsset>) (data =>
          {
            Singleton<CharacterManager>.GetInstance().AddData(assetPath, data);
            this.OnCollectAllAsset(data);
          }));
      }
      string weaponAssetPath = AssetPathUtility.GetWeaponAssetPath(weaponID);
      if (!string.IsNullOrEmpty(weaponAssetPath))
        ResourceManager.LoadAsset<WeaponAsset>(weaponAssetPath, new CallBack<WeaponAsset>(this.OnCollectWeaponAsset));
    }
    int[] alliedPreload = Singleton<LevelManager>.instance.levelSht?.AlliedPreload;
    if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) alliedPreload))
    {
      foreach (int num in alliedPreload)
      {
        if (Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(num) != null)
        {
          PreloadCoordinator.Instance.RegisterAllied(num, 1);
          AlliedUnit beUnit = Singleton<AlliedManager>.instance.PreloadAllied(num);
          if (EntityExtension.PreloadAllied(beUnit))
          {
            this.preloadEntity.Add(beUnit.UID, (Entity) null);
            PreloadCoordinator.Instance.RegisterInstance(PreloadResourceType.Allied, num, beUnit.UID);
          }
        }
      }
    }
    this.CollectCharacterModAsset(allCharacter);
  }

  private void CollectCharacterModAsset(int[] allCharacter)
  {
    ResourceManager.LoadAsset<ModPreloadAsset>("Assets/ABResources/Data/Scriptables/ModPreloadData/ModPreloadAsset.asset", (CallBack<ModPreloadAsset>) (modAsset =>
    {
      if ((UnityEngine.Object) modAsset == (UnityEngine.Object) null)
        return;
      foreach (int characterID in allCharacter)
      {
        if (characterID > 0)
        {
          ItemData dataByCharacterId = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(characterID);
          if (dataByCharacterId != null)
          {
            FriendCampUnitType characterFriendCampType = dataByCharacterId.ItemDataToCharacterFriendCampType();
            Dictionary<int, int> modLvDict;
            Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs(dataByCharacterId, out modLvDict, characterFriendCampType);
            if (modLvDict != null)
            {
              foreach (int key in modLvDict.Keys)
              {
                ModPreloadAsset.ModPreloadData modPreloadData;
                if (modAsset.modPreloadDic.TryGetValue(key, out modPreloadData))
                {
                  this.CollectFrameCommonEntity(key, modPreloadData.commonEntityDic);
                  this.CollectFrameEntities(key, modPreloadData.entityDic);
                  this.CollectFrameEffects(key, modPreloadData.resDic);
                }
              }
            }
          }
        }
      }
    }));
  }

  private void LoadCharacterScript(CharacterUnit beUnit)
  {
    int excelId = beUnit.ExcelID;
    ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) beUnit);
    ItemData preCharacter = Singleton<LevelManager>.instance.GetPreCharacter(excelId);
    int num1 = preCharacter != null ? preCharacter.PreinstallID : excelId;
    FriendCampUnitType characterType = preCharacter != null ? FriendCampUnitType.TempCharacter : FriendCampUnitType.NormalCharacter;
    if (beUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
      characterType = itemDataByCharacter.SeqID > 0 ? FriendCampUnitType.MechaCharacter : FriendCampUnitType.TempCharacter;
    int weaponID;
    Singleton<FriendlyUnitAttributeService>.instance.GetUnitWeaponData(itemDataByCharacter, out weaponID, out int _, out int _, out int _, out int _, characterType);
    int frameShtID;
    bool unitFrameData = Singleton<FriendlyUnitAttributeService>.instance.GetUnitFrameData(itemDataByCharacter, out frameShtID, out int _, out int _, out int _, characterType);
    string assetPath = AssetPathUtility.GetCharacterAssetPath(beUnit.ExcelID);
    if (!string.IsNullOrEmpty(assetPath))
    {
      CharacterAsset data1 = Singleton<CharacterManager>.GetInstance().GetData(assetPath);
      if ((UnityEngine.Object) data1 != (UnityEngine.Object) null)
        this.OnCollectAllAsset(data1);
      else
        ResourceManager.LoadAsset<CharacterAsset>(assetPath, (CallBack<CharacterAsset>) (data =>
        {
          Singleton<CharacterManager>.GetInstance().AddData(assetPath, data);
          this.OnCollectAllAsset(data);
        }));
    }
    string weaponAssetPath = AssetPathUtility.GetWeaponAssetPath(weaponID);
    if (!string.IsNullOrEmpty(weaponAssetPath))
      ResourceManager.LoadAsset<WeaponAsset>(weaponAssetPath, new CallBack<WeaponAsset>(this.OnCollectWeaponAsset));
    FrameSuitSht frameSuit = Singleton<FriendlyUnitAttributeService>.instance.GetUnitSkinPrefab(itemDataByCharacter, characterType);
    if (frameSuit != null && unitFrameData)
    {
      string frameAssetPath = AssetPathUtility.GetFrameAssetPath(frameShtID);
      if (!string.IsNullOrEmpty(frameAssetPath))
        ResourceManager.LoadAsset<FrameAsset>(frameAssetPath, (CallBack<FrameAsset>) (data => this.OnCollectFrameAsset(data, frameSuit.ID)));
    }
    List<int> intList = new List<int>();
    if (!unitFrameData)
      return;
    FrameSht frameSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSht>(frameShtID);
    if (frameSht == null)
      return;
    intList.AddRange((IEnumerable<int>) frameSht.Skill_A4);
    intList.Add(frameSht.DoublJumpSkill);
    intList.Add(frameSht.ExecuteQTE);
    int skillID1;
    if (this.TryGetTreeSkillID(frameSht.DefSkill_A5, out skillID1))
      intList.Add(skillID1);
    int skillID2;
    if (this.TryGetTreeSkillID(frameSht.DefSkill_R, out skillID2))
      intList.Add(skillID2);
    int skillID3;
    if (this.TryGetTreeSkillID(frameSht.DefSkill_A, out skillID3))
      intList.Add(skillID3);
    int skillID4;
    if (this.TryGetTreeSkillID(frameSht.DefSkill_P, out skillID4))
      intList.Add(skillID4);
    int count = intList.Count;
    for (int index = 0; index < count; ++index)
    {
      int num2 = intList[index];
      AllSkillSht allSkillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(intList[index]);
      if (allSkillSht != null)
        intList.AddRange((IEnumerable<int>) allSkillSht.SkillSwitchGroup);
    }
  }

  private bool TryGetTreeSkillID(int skillTreeID, out int skillID)
  {
    FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(skillTreeID);
    if (frameSkillTreeSht != null)
    {
      skillID = frameSkillTreeSht.LinkSkillID;
      return true;
    }
    skillID = 0;
    return false;
  }

  private void OnCollectAllAsset(CharacterAsset asset)
  {
    this.LoadAssetCommonEntity(asset);
    this.LoadAssetEffect(asset);
    this.LoadEntityDic(asset);
  }

  private void LoadAssetCommonEntity(CharacterAsset asset)
  {
    if (asset.commonEntityDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.commonEntityDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectCommonEntitySmart(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[PreloadCommonEntityEntity] CharacterAsset {asset.id} asset.resDic error:{ex}");
      }
    }
  }

  private void LoadAssetEffect(CharacterAsset asset)
  {
    if (asset.resDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.resDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectEffectSmart(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[PreloadEffect] CharacterAsset {asset.id} asset.resDic error:{ex}");
      }
    }
  }

  private void LoadEntityDic(CharacterAsset asset)
  {
    if (asset.entityDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.entityDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectEntitySmart(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[PreloadEntity] CharacterAsset {asset.id} asset.resDic error:{ex}");
      }
    }
  }

  private void OnCollectFrameAsset(FrameAsset asset, int suitFrameID)
  {
    UniRx.Async.UniTaskExtensions.Forget(this.CollectBuffData(asset.id, asset.BuffData));
    if (suitFrameID == 0)
    {
      this.CollectFrameCommonEntity(asset.id, asset.commonEntityDic);
      this.CollectFrameEffects(asset.id, asset.resDic);
      this.CollectFrameEntities(asset.id, asset.entityDic);
      this.CollectFrameAllied(asset.id, asset.alliedDic);
    }
    else
    {
      this.CollectFrameEffects(asset.id, this.GetSuitableDictionary<int, int>(asset.SuitResDic, suitFrameID, asset.resDic));
      this.CollectFrameEntities(asset.id, this.GetSuitableDictionary<int, int>(asset.SuitEntityDic, suitFrameID, asset.entityDic));
      this.CollectFrameAllied(asset.id, this.GetSuitableDictionary<int, int>(asset.SuitAlliedDic, suitFrameID, asset.alliedDic));
    }
  }

  private Dictionary<TKey, TValue> GetSuitableDictionary<TKey, TValue>(
    Dictionary<int, Dictionary<TKey, TValue>> suitDic,
    int suitFrameID,
    Dictionary<TKey, TValue> defaultDic)
  {
    Dictionary<TKey, TValue> dictionary;
    return suitDic == null || !suitDic.TryGetValue(suitFrameID, out dictionary) ? defaultDic : dictionary;
  }

  private void CollectFrameCommonEntity(int assetID, Dictionary<int, int> dic)
  {
    if (dic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in dic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectCommonEntitySmart(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[CollectFrameCommonEntity] FrameAsset {assetID}  error:{ex}");
      }
    }
  }

  private void CollectFrameEffects(int assetID, Dictionary<int, int> dic)
  {
    if (dic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in dic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectEffectSmart(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[CollectFrameEffects] FrameAsset {assetID}  error:{ex}");
      }
    }
  }

  private void CollectFrameEntities(int assetID, Dictionary<int, int> dic)
  {
    if (dic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in dic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectEntitySmart(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[CollectFrameEntities] FrameAsset {assetID}  error:{ex}");
      }
    }
  }

  private async UniTask PreloadEntityData(int id)
  {
    try
    {
      int num = await Singleton<EntityManager>.GetInstance().PreLoad(id) ? 1 : 0;
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[PreloadEntityData] id {id}  error:{ex}");
    }
  }

  private async UniTask CollectSkillData(int assetID, int[] array)
  {
    if (array == null)
      return;
    int[] numArray = array;
    for (int index = 0; index < numArray.Length; ++index)
    {
      int excelID = numArray[index];
      try
      {
        int num = await Singleton<SkillManager>.GetInstance().PreLoad(excelID) ? 1 : 0;
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[CollectSkillData] FrameAsset {assetID}  error:{ex}");
      }
    }
    numArray = (int[]) null;
  }

  private async UniTask CollectBuffData(int assetID, int[] array)
  {
    if (array == null)
      return;
    int[] numArray = array;
    for (int index = 0; index < numArray.Length; ++index)
    {
      int excelID = numArray[index];
      try
      {
        int num = await Singleton<BuffManager>.GetInstance().PreLoad(excelID) ? 1 : 0;
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[CollectBuffDatas] FrameAsset {assetID} asset.buffDic error:{ex}");
        throw;
      }
    }
    numArray = (int[]) null;
  }

  private void CollectFrameAllied(int assetID, Dictionary<int, int> dic)
  {
    if (dic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in dic)
    {
      int num1;
      int num2;
      keyValuePair.Deconstruct(out num1, out num2);
      int num3 = num1;
      int count = num2;
      try
      {
        if (Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(num3) != null)
        {
          PreloadCoordinator.Instance.RegisterAllied(num3, count);
          for (int index = 0; index < count; ++index)
          {
            AlliedUnit beUnit = Singleton<AlliedManager>.instance.PreloadAllied(num3);
            if (EntityExtension.PreloadAllied(beUnit))
            {
              this.preloadEntity.Add(beUnit.UID, (Entity) null);
              PreloadCoordinator.Instance.RegisterInstance(PreloadResourceType.Allied, num3, beUnit.UID);
            }
          }
        }
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[CollectFrameAllied] FrameAsset {assetID}  error:{ex}");
      }
    }
  }

  private void OnCollectWeaponAsset(WeaponAsset asset)
  {
    this.CollectWeaponAssetEffects(asset);
    this.CollectWeaponEntities(asset);
    this.CollectDecal(asset.surfaceIDArray);
  }

  private void CollectWeaponAssetEffects(WeaponAsset weaponAsset)
  {
    if ((UnityEngine.Object) weaponAsset == (UnityEngine.Object) null || weaponAsset.resDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in weaponAsset.resDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      if (key != 0)
      {
        try
        {
          this.CollectEffectSmart(key, count);
        }
        catch (Exception ex)
        {
          LogManager.LogError($"[CollectWeaponAssetEffects] WeaponAsset {weaponAsset.id}  error:{ex}");
          throw;
        }
      }
    }
  }

  private void CollectWeaponEntities(WeaponAsset asset)
  {
    if ((UnityEngine.Object) asset == (UnityEngine.Object) null || asset.entityDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.entityDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      if (key != 0)
      {
        try
        {
          this.CollectEntitySmart(key, count);
        }
        catch (Exception ex)
        {
          LogManager.LogError($"[CollectWeaponEntities] WeaponAsset {asset.id}  error:{ex}");
        }
      }
    }
  }

  private void CollectDecal(int[] surfaceIDArray)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) surfaceIDArray))
      return;
    foreach (int surfaceId in surfaceIDArray)
    {
      int surfaceID = surfaceId;
      if (surfaceID != 0)
      {
        SurfaceAsset data = Singleton<SurfaceManager>.GetInstance().GetData(surfaceID);
        if ((UnityEngine.Object) data == (UnityEngine.Object) null)
        {
          ResourceManager.LoadAsset<SurfaceAsset>(AssetPathUtility.GetSurfaceIDFullPath(surfaceID), (CallBack<SurfaceAsset>) (asset =>
          {
            Singleton<SurfaceManager>.GetInstance().AddData(surfaceID, asset);
            if (asset.sceneDecalDic == null || asset.sceneDecalDic.Count < 1)
              return;
            foreach (SurfaceAsset.SurfaceData surfaceData in asset.sceneDecalDic.Select<KeyValuePair<SurfaceType, List<SurfaceAsset.SurfaceData>>, List<SurfaceAsset.SurfaceData>>((Func<KeyValuePair<SurfaceType, List<SurfaceAsset.SurfaceData>>, List<SurfaceAsset.SurfaceData>>) (pair => pair.Value)).Where<List<SurfaceAsset.SurfaceData>>((Func<List<SurfaceAsset.SurfaceData>, bool>) (surfaceDataList => !LinqExtensions.IsNullOrEmpty<SurfaceAsset.SurfaceData>((IList<SurfaceAsset.SurfaceData>) surfaceDataList))).SelectMany<List<SurfaceAsset.SurfaceData>, SurfaceAsset.SurfaceData>((Func<List<SurfaceAsset.SurfaceData>, IEnumerable<SurfaceAsset.SurfaceData>>) (surfaceDataList => (IEnumerable<SurfaceAsset.SurfaceData>) surfaceDataList)))
              this.CollectCommonEntitySmart(surfaceData.ResID, PreLoadConfig.DefaultDecalCount);
          }));
        }
        else
        {
          if (data.sceneDecalDic == null || data.sceneDecalDic.Count < 1)
            break;
          foreach (SurfaceAsset.SurfaceData surfaceData in data.sceneDecalDic.Select<KeyValuePair<SurfaceType, List<SurfaceAsset.SurfaceData>>, List<SurfaceAsset.SurfaceData>>((Func<KeyValuePair<SurfaceType, List<SurfaceAsset.SurfaceData>>, List<SurfaceAsset.SurfaceData>>) (pair => pair.Value)).Where<List<SurfaceAsset.SurfaceData>>((Func<List<SurfaceAsset.SurfaceData>, bool>) (surfaceDataList => !LinqExtensions.IsNullOrEmpty<SurfaceAsset.SurfaceData>((IList<SurfaceAsset.SurfaceData>) surfaceDataList))).SelectMany<List<SurfaceAsset.SurfaceData>, SurfaceAsset.SurfaceData>((Func<List<SurfaceAsset.SurfaceData>, IEnumerable<SurfaceAsset.SurfaceData>>) (surfaceDataList => (IEnumerable<SurfaceAsset.SurfaceData>) surfaceDataList)))
            this.CollectCommonEntitySmart(surfaceData.ResID, PreLoadConfig.DefaultDecalCount);
        }
      }
    }
  }

  private void CollectEffectSmart(int id, int count)
  {
    if (id <= 0)
      return;
    int num;
    if (this._loadedEffectsTracker.TryGetValue(id, out num))
    {
      if (num >= count)
        return;
      count = Mathf.Min(PreLoadConfig.MaxEffectPreloadCount, count) - num;
      if (count <= 0)
        return;
    }
    try
    {
      int count1 = Mathf.Min(PreLoadConfig.MaxEffectPreloadCount, count);
      this.CollectEffect(id, count1);
      this._loadedEffectsTracker[id] = this._loadedEffectsTracker.TryGetValue(id, out num) ? num + count1 : count1;
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[CollectEffectSmart] 特效ID: {id}, 数量: {count}, 错误: {ex}");
    }
  }

  private void ResetEffectsTracker()
  {
    if (this._loadedEffectsTracker != null)
      this._loadedEffectsTracker.Clear();
    else
      this._loadedEffectsTracker = new Dictionary<int, int>();
  }

  private void ResetEntitiesTracker()
  {
    if (this._loadedEntitiesTracker != null)
      this._loadedEntitiesTracker.Clear();
    else
      this._loadedEntitiesTracker = new Dictionary<int, int>();
  }

  private void CollectEntitySmart(int id, int count)
  {
    if (id <= 0)
      return;
    int num;
    if (this._loadedEntitiesTracker.TryGetValue(id, out num))
    {
      if (num >= count)
        return;
      count = Mathf.Min(PreLoadConfig.MaxCommonEntityPreloadCount, count) - num;
      if (count <= 0)
        return;
    }
    try
    {
      int count1 = Mathf.Min(PreLoadConfig.MaxCommonEntityPreloadCount, count);
      this.CollectEntity(id, count1);
      this._loadedEntitiesTracker[id] = this._loadedEntitiesTracker.TryGetValue(id, out num) ? num + count1 : count1;
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[CollectEntitySmart] 实体ID: {id}, 数量: {count}, 错误: {ex}");
    }
  }

  private void CollectCommonEntitySmart(int id, int count)
  {
    if (id <= 0)
      return;
    int num;
    if (this._loadedEntitiesTracker.TryGetValue(id, out num))
    {
      if (num >= count)
        return;
      count = Mathf.Min(PreLoadConfig.MaxCommonEntityPreloadCount, count) - num;
      if (count <= 0)
        return;
    }
    try
    {
      int count1 = Mathf.Min(PreLoadConfig.MaxCommonEntityPreloadCount, count);
      this.CollectCommonEntity(id, count1, "CommonEntity");
      this._loadedEntitiesTracker[id] = this._loadedEntitiesTracker.TryGetValue(id, out num) ? num + count1 : count1;
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[CollectCommonEntitySmart] 通用实体ID: {id}, 数量: {count}, 错误: {ex}");
    }
  }

  protected override void OnCollectEnemyAsset(EnemyAsset asset)
  {
    this.CollectCommonEntity(asset);
    this.CollectEffectsSmart(asset);
    this.CollectBuffDatas(asset);
    this.CollectEntities(asset);
    this.CollectBornEffectEntity(asset);
    this.CollectShowEffectEntity(asset);
  }

  private void CollectEffectsSmart(EnemyAsset asset)
  {
    if (asset.resDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.resDic)
      this.CollectEffectSmart(keyValuePair.Key, keyValuePair.Value);
    if (asset.normalDeadEffect != null)
      this.CollectEffectSmart(asset.normalDeadEffect.boomEffectID, PreLoadConfig.SingleEffectCount);
    if (asset.FalterDeadEffect != null)
      this.CollectEffectSmart(asset.FalterDeadEffect.boomEffectID, PreLoadConfig.SingleEffectCount);
    if (asset.FlyDeadEffect != null)
      this.CollectEffectSmart(asset.FlyDeadEffect.boomEffectID, PreLoadConfig.SingleEffectCount);
    if (asset.NormalDestroyEffect != null)
      this.CollectEffectSmart(asset.NormalDestroyEffect.boomEffectID, PreLoadConfig.SingleEffectCount);
    if (asset.FalterDestroyEffect != null)
      this.CollectEffectSmart(asset.FalterDestroyEffect.boomEffectID, PreLoadConfig.SingleEffectCount);
    if (asset.FlyDestroyEffect == null)
      return;
    this.CollectEffectSmart(asset.FlyDestroyEffect.boomEffectID, PreLoadConfig.SingleEffectCount);
  }

  private void CollectShowEffectEntity(EnemyAsset asset)
  {
    try
    {
      this.CollectCommonEntitySmart(asset.showEffect, PreLoadConfig.SingleEffectCount);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[PreloadEffect] EnemyAsset{asset.id} CollectShowEffectEntity {asset.showEffect} error:{ex}");
    }
  }

  private void CollectBornEffectEntity(EnemyAsset asset)
  {
    try
    {
      this.CollectCommonEntitySmart(asset.bornEffect, PreLoadConfig.SingleEffectCount);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[PreloadEffect] EnemyAsset {asset.id}CollectBornEffect  normalDeadEffect  {asset.bornEffect} rror:{ex}");
    }
  }

  private void CollectEntities(EnemyAsset asset)
  {
    if (asset.entityDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.entityDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectEntitySmart(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[PreloadEntity] EnemyAsset {asset.id} asset.entityDic error:{ex}");
      }
    }
  }

  private void CollectCommonEntity(EnemyAsset asset)
  {
    if (asset.commonEntityDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.commonEntityDic)
    {
      int key = keyValuePair.Key;
      int count = keyValuePair.Value;
      try
      {
        this.CollectCommonEntitySmart(key, count);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[PreloadCommonEntity] EnemyAsset {asset.id} asset.commonEntityDic error:{ex}");
        throw;
      }
    }
  }

  private void CollectBuffDatas(EnemyAsset asset)
  {
    if (asset.dbuffDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in asset.dbuffDic)
    {
      try
      {
        int key = keyValuePair.Key;
        DBuffData dSkillData = ResourceManager.LoadAssetSync<DBuffData>(AssetPathUtility.GetBuffScriptablePath(key));
        if (!((UnityEngine.Object) dSkillData == (UnityEngine.Object) null))
          Singleton<BuffManager>.GetInstance().AddData(key, dSkillData);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[CollectBuffDatas] EnemyAsset {asset.id} asset.dbuffDic error:{ex}");
        throw;
      }
    }
  }

  private void CollectEffects(Dictionary<int, int> resDic)
  {
    if (resDic == null)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in resDic)
      this.CollectEffectSmart(keyValuePair.Key, keyValuePair.Value);
  }

  private void CollectShieldEffects()
  {
    foreach (int shieldEffectId in PreLoadConfig.ShieldEffectIDs)
      this.CollectEffectSmart(shieldEffectId, PreLoadConfig.ShieldEffectPreloadCount);
  }
}
