// Decompiled with JetBrains decompiler
// Type: TPSFramework.EntityExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Entity;
using CODEROR.Scripts.Manager;
using GameFramework;
using GameFramework.Entity;
using MEC;
using System;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPS.RunTime.Battle;
using TPS.UI;
using TPSData;
using UGFExtensions.Await;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;
using UnityGameFramework.Editor;

#nullable disable
namespace TPSFramework;

public static class EntityExtension
{
  public const string EffectGroup = "EffectGroup";
  private static int serialId;

  public static void ShowPet(AlliedSht alliedSht, PetUnit beUnit)
  {
    string groupName = EntityExtension.CheckEnemyGroup();
    EntityExtension.ShowBeObject<AlliedObject>(alliedSht.Prefab, (BeUnit) beUnit, groupName);
  }

  public static void ShowAllied(int id, AlliedUnit beUnit)
  {
    AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(id);
    if (alliedLevelSht == null)
    {
      LogManager.LogError($"[AlliedLevelSht] 找不到id : [{id}]");
    }
    else
    {
      int alliedId = alliedLevelSht.AlliedID;
      AlliedSht alliedSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedSht>(alliedId);
      if (alliedSht == null)
      {
        LogManager.LogError($"[AlliedSht] 找不到id : [{id}]");
      }
      else
      {
        string groupName = EntityExtension.CheckEnemyGroup();
        EntityExtension.ShowBeObject<AlliedObject>(alliedSht.Prefab, (BeUnit) beUnit, groupName);
      }
    }
  }

  public static void ShowSummoned(int id, SummonedUnit beUnit)
  {
    SummonedSht summonedSht = Singleton<ExcelDataLoader>.GetInstance().Get<SummonedSht>(id);
    if (summonedSht == null)
    {
      LogManager.LogError($"[SummonedSht] 找不到id : [{id}]");
    }
    else
    {
      string str = "SummonedUnitGroup";
      if (!GameEntry.Entity.HasEntityGroup(str))
        GameEntry.Entity.AddEntityGroup(str, 10f, 100, 60f, 0);
      EntityExtension.ShowBeObject<SummonedObject>(summonedSht.Prefab, (BeUnit) beUnit, str);
    }
  }

  public static void ShowInteractiveUnit(int id, InteractiveUnit beUnit)
  {
    InteractionSht interactionSht = Singleton<ExcelDataLoader>.GetInstance().Get<InteractionSht>(id);
    if (interactionSht == null)
    {
      LogManager.LogError($"[InteractionSht] 找不到id : [{id}]");
    }
    else
    {
      string str = "InteractiveUnitGroup";
      if (!GameEntry.Entity.HasEntityGroup(str))
        GameEntry.Entity.AddEntityGroup(str, 10f, 100, 60f, 0);
      EntityExtension.ShowBeObject<InteractiveObject>(interactionSht.Prefab, (BeUnit) beUnit, str);
    }
  }

  public static void ShowEnemy(int id, EnemyUnit beUnit)
  {
    EnemySht enemySht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemySht>(id);
    if (enemySht == null)
    {
      LogManager.LogError($"[EnemySht] 找不到id : [{id}]");
    }
    else
    {
      string groupName = id == EnvironmentManager.EnvironmentExcelID ? EntityExtension.CheckEnvironmentGroup() : EntityExtension.CheckEnemyGroup();
      EntityExtension.ShowBeObject<EnemyObject>(enemySht.Prefab, (BeUnit) beUnit, groupName);
    }
  }

  public static void ShowCharacter(int id, SelfUnit beUnit)
  {
    string entityGroupName = EntityExtension.CheckPlayerGroup(id, beUnit.UID);
    int prefabID;
    if (!EntityExtension.GetLoadCharacterData(id, (CharacterUnit) beUnit, out prefabID))
      return;
    string resFullPath = AssetPathUtility.GetResFullPath(prefabID);
    GameEntry.Entity.ShowEntity(beUnit.UID, typeof (SelfObject), resFullPath, entityGroupName, (object) beUnit);
  }

  public static void ShowBattleCharacter(int id, SelfUnit beUnit)
  {
    string entityGroupName = EntityExtension.CheckBattlePlayerGroup(id, beUnit.UID);
    int prefabID;
    if (!EntityExtension.GetLoadCharacterData(id, (CharacterUnit) beUnit, out prefabID))
      return;
    string resFullPath = AssetPathUtility.GetResFullPath(prefabID);
    GameEntry.Entity.ShowEntity(beUnit.UID, typeof (SelfObject), resFullPath, entityGroupName, (object) beUnit);
  }

  public static void ShowCityCharacter(int id, SelfUnit beUnit)
  {
    string entityGroupName = EntityExtension.CheckCityPlayerGroup(id, beUnit.UID);
    int prefabID;
    if (!EntityExtension.GetLoadCharacterData(id, (CharacterUnit) beUnit, out prefabID))
      return;
    string resFullPath = AssetPathUtility.GetResFullPath(prefabID);
    GameEntry.Entity.ShowEntity(beUnit.UID, typeof (SelfObject), resFullPath, entityGroupName, (object) beUnit);
  }

  public static void ShowBattlePlayer(int id, PlayerUnit beUnit)
  {
    string entityGroupName = EntityExtension.CheckBattlePlayerGroup(id, beUnit.UID);
    int prefabID;
    if (!EntityExtension.GetLoadCharacterData(id, (CharacterUnit) beUnit, out prefabID))
      return;
    string resFullPath = AssetPathUtility.GetResFullPath(prefabID);
    GameEntry.Entity.ShowEntity(beUnit.UID, typeof (PlayerObject), resFullPath, entityGroupName, (object) beUnit);
  }

  public static void ShowCityPlayer(int id, PlayerUnit beUnit)
  {
    string entityGroupName = EntityExtension.CheckCityPlayerGroup(id, beUnit.UID);
    int prefabID;
    if (!EntityExtension.GetLoadCharacterData(id, (CharacterUnit) beUnit, out prefabID))
      return;
    string resFullPath = AssetPathUtility.GetResFullPath(prefabID);
    GameEntry.Entity.ShowEntity(beUnit.UID, typeof (PlayerObject), resFullPath, entityGroupName, (object) beUnit);
  }

  private static bool GetLoadCharacterData(int id, CharacterUnit beUnit, out int prefabID)
  {
    prefabID = 0;
    CharacterSht characterSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(id);
    if (characterSht == null)
    {
      LogManager.LogError($"[CharacterSht] 找不到id : [{id}]");
      return false;
    }
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
    {
      if (beUnit.frameSht != null)
      {
        FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(beUnit.frameSht.DefaultSuit);
        if (shtByItemLinkId != null)
          prefabID = shtByItemLinkId.Prefab;
      }
      else
      {
        FrameSht shtByItemLinkId1 = ExcelUtility.GetShtByItemLinkID<FrameSht>(characterSht.DefaultFrame);
        if (shtByItemLinkId1 != null)
        {
          FrameSuitSht shtByItemLinkId2 = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(shtByItemLinkId1.DefaultSuit);
          if (shtByItemLinkId2 != null)
            prefabID = shtByItemLinkId2.Prefab;
        }
      }
      return prefabID > 0;
    }
    ItemData itemData = (ItemData) null;
    FriendCampUnitType characterType;
    if (beUnit.ExcelID == Singleton<TeamManager>.instance.MechaID)
    {
      Singleton<LevelManager>.instance.levelMechaData.GetMechaData(out itemData);
      characterType = itemData.SeqID > 0 ? FriendCampUnitType.MechaCharacter : FriendCampUnitType.TempMechaCharacter;
    }
    else if (beUnit.IsNetworkedMecha())
    {
      characterType = FriendCampUnitType.MechaCharacter;
      itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) beUnit);
    }
    else
    {
      itemData = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) beUnit);
      characterType = itemData == null || !itemData.IsNetworkedPlayer ? (itemData == null || itemData.SeqID <= 0 ? FriendCampUnitType.TempCharacter : FriendCampUnitType.NormalCharacter) : FriendCampUnitType.NetworkedPlayer;
    }
    FrameSuitSht unitSkinPrefab = Singleton<FriendlyUnitAttributeService>.instance.GetUnitSkinPrefab(itemData, characterType);
    prefabID = unitSkinPrefab == null ? characterSht.Prefab : (!LevelManager.InCity || unitSkinPrefab.PrefabCity <= 0 ? unitSkinPrefab.Prefab : unitSkinPrefab.PrefabCity);
    return true;
  }

  private static string GetSkeletonPath(string meshObjPath)
  {
    int length = meshObjPath.LastIndexOf("_", StringComparison.Ordinal);
    if (length < 0)
      length = meshObjPath.LastIndexOf(".", StringComparison.Ordinal);
    return meshObjPath.Substring(0, length) + "_Skeleton.prefab";
  }

  public static void ShowBeObject<T>(int resID, BeUnit beUnit, string groupName) where T : BeObject
  {
    if (resID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
    }
    else
    {
      string resFullPath = AssetPathUtility.GetResFullPath(resID);
      GameEntry.Entity.ShowEntity(beUnit.UID, typeof (T), resFullPath, groupName, (object) beUnit);
    }
  }

  public static bool PreloadEnemy(EnemyUnit beUnit)
  {
    int excelId = beUnit.ExcelID;
    EnemySht enemySht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemySht>(excelId);
    if (enemySht == null)
    {
      LogManager.LogError($"[EnemySht] 找不到id : [{excelId}]");
      return false;
    }
    string groupName = EntityExtension.CheckEnemyGroup();
    EntityExtension.PreloadBeObject<EnemyObject>(enemySht.Prefab, (BeUnit) beUnit, groupName);
    return true;
  }

  public static bool PreloadAllied(AlliedUnit beUnit)
  {
    int excelId = beUnit.ExcelID;
    AlliedSht alliedSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedSht>(excelId);
    if (alliedSht == null)
    {
      LogManager.LogError($"[AlliedSht] 找不到id : [{excelId}]");
      return false;
    }
    string groupName = EntityExtension.CheckEnemyGroup();
    EntityExtension.PreloadBeObject<AlliedObject>(alliedSht.Prefab, (BeUnit) beUnit, groupName);
    return true;
  }

  public static CoroutineHandle ShowEntityDelay(EntityUnit entity, float timer)
  {
    return Timing.CallDelayed(timer, (Action) (() => EntityExtension.ShowEntity(entity)));
  }

  public static void ShowEntity(EntityUnit entity)
  {
    string path = AssetPathUtility.GetEntityFullPath((EntitySht) Singleton<ExcelDataLoader>.GetInstance().Get(entity.ExcelID, typeof (EntitySht)));
    if (!(bool) (UnityEngine.Object) Singleton<EntityManager>.GetInstance().GetData(entity.ExcelID))
    {
      ResourceManager.LoadAsset<DEntityData>(AssetPathUtility.GetEntityScriptablePath(entity.ExcelID), (CallBack<DEntityData>) (resAsset =>
      {
        if (entity.UID == 0)
          return;
        Singleton<EntityManager>.GetInstance().AddData(entity.ExcelID, resAsset);
        if (entity.isDestroyed)
          return;
        string entityGroupName = EntityExtension.CheckEntityGroup(entity.ExcelID);
        GameEntry.Entity.ShowEntity(entity.UID, typeof (EntityObject), path, entityGroupName, (object) entity);
      }));
    }
    else
    {
      string entityGroupName = EntityExtension.CheckEntityGroup(entity.ExcelID);
      GameEntry.Entity.ShowEntity(entity.UID, typeof (EntityObject), path, entityGroupName, (object) entity);
    }
  }

  public static int PreLoadEntity(int excelID)
  {
    string path;
    if (!EntityExtension.CheckEntity(excelID, out path))
      return 0;
    string resFullPath = AssetPathUtility.GetResFullPath(excelID, path);
    string entityGroupName = EntityExtension.CheckEntityGroup(excelID);
    int serialId = EntityExtension.GenerateSerialId();
    ResourceLoadInfo info = ResourceLoadMonitor.RecordLoadStart(resFullPath, typeof (GameObject), LoadType.Instantiate, LoadMode.Async);
    GameEntry.Entity.PreLoadEntity(serialId, typeof (EntityObject), resFullPath, entityGroupName, (object) null);
    ResourceLoadMonitor.RegisterInstantiateStart(serialId, info);
    return serialId;
  }

  public static bool CheckEntitySht(int excelID)
  {
    if ((EntitySht) Singleton<ExcelDataLoader>.GetInstance().Get(excelID, typeof (EntitySht)) == null)
      throw new GameFrameworkException($"[EntitySht] Can't Find It!! ID: {excelID}");
    return true;
  }

  public static bool CheckEntity(int excelID, out string path)
  {
    EntitySht entitySht = (EntitySht) Singleton<ExcelDataLoader>.GetInstance().Get(excelID, typeof (EntitySht));
    if (entitySht == null)
      throw new GameFrameworkException($"实体未配置预设体资源路径!!ID: {excelID}");
    if (entitySht.Prefab == 0)
      throw new GameFrameworkException("实体未配置预设体资源路径!!ID: " + entitySht.ID.ToString());
    path = "";
    if (!ResourceSheetMananger.GetPath(entitySht.Prefab, ref path))
      throw new GameFrameworkException($"@策划 [RES_LOADERROR] ---> entitySht ID: {entitySht.ID} ---> entitySht.Prefab.Value:{entitySht.Prefab}");
    return true;
  }

  public static EffectData ShowEffectEntity(
    int resID,
    EffectCompose compose,
    LoadSuccessesCallBack callBack,
    LoadSuccessesNextFrameCallBack nextFrameCallBack)
  {
    if (resID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (EffectData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int, string>("@策划 [RESLoad] not find @id:{0} @errorMsg:{1}", resID, compose.Error));
      return (EffectData) null;
    }
    if (string.IsNullOrEmpty(path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int, string>("@策划 [RESLoad] path is empty  @id:{0} @errorMsg:{1}", resID, compose.Error));
      return (EffectData) null;
    }
    path = AssetPathUtility.GetResFullPath(resID, path);
    int uid = EntityExtension.GenerateSerialId();
    EffectData data = EffectData.Acquire();
    data.Init(uid, resID, compose, callBack, nextFrameCallBack);
    if (!(bool) (UnityEngine.Object) Singleton<EffectManager>.GetInstance().GetData(resID))
      ResourceManager.LoadAsset<ResAsset>(AssetPathUtility.GetEffectScriptablePath(resID), (CallBack<ResAsset>) (resAsset =>
      {
        Singleton<EffectManager>.GetInstance().AddData(resID, resAsset);
        if (data.IsDestroy)
          return;
        EntityExtension.ShowEffectEntityInternal(uid, path, data);
      }));
    else
      EntityExtension.ShowEffectEntityInternal(uid, path, data);
    return data;
  }

  private static void ShowEffectEntityInternal(int uid, string path, EffectData data)
  {
    GameEntry.Entity.ShowEntity(uid, typeof (EffectObject), path, "EffectGroup", (object) data);
  }

  public static EffectData ShowEffectEntity(
    int resID,
    EffectCompose compose,
    LoadSuccessesNextFrameCallBack callBack)
  {
    if (resID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (EffectData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int, string>("@策划 [RESLoad] not find @id:{0} @error:{1}", resID, compose.Error));
      return (EffectData) null;
    }
    if (string.IsNullOrEmpty(path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int, string>("@策划 [RESLoad] path is empty  @id:{0} @error:{1}", resID, compose.Error));
      return (EffectData) null;
    }
    EffectData data = EffectData.Acquire();
    int uid = EntityExtension.GenerateSerialId();
    data.Init(uid, resID, compose, callBack);
    path = AssetPathUtility.GetResFullPath(resID, path);
    if (!(bool) (UnityEngine.Object) Singleton<EffectManager>.GetInstance().GetData(resID))
      ResourceManager.LoadAsset<ResAsset>(AssetPathUtility.GetEffectScriptablePath(resID), (CallBack<ResAsset>) (resAsset =>
      {
        Singleton<EffectManager>.GetInstance().AddData(resID, resAsset);
        if (data.IsDestroy)
          return;
        GameEntry.Entity.ShowEntity(uid, typeof (EffectObject), path, "EffectGroup", (object) data);
      }));
    else
      GameEntry.Entity.ShowEntity(uid, typeof (EffectObject), path, "EffectGroup", (object) data);
    return data;
  }

  private static async UniTask EffectCallBackFun(
    EffectObject effect,
    LoadSuccessesNextFrameCallBack callBack)
  {
    int num = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
    LoadSuccessesNextFrameCallBack nextFrameCallBack = callBack;
    if (nextFrameCallBack == null)
      return;
    nextFrameCallBack(effect);
  }

  public static EffectData PreloadEffectEntity(
    int resID,
    EffectCompose compose,
    LoadSuccessesNextFrameCallBack callBack = null)
  {
    string path;
    if (!EntityExtension.CheckEffectEntity(resID, out path))
      return (EffectData) null;
    string resFullPath = AssetPathUtility.GetResFullPath(resID, path);
    int serialId = EntityExtension.GenerateSerialId();
    EffectData userData = EffectData.Acquire();
    userData.PreLoad(serialId, resID, compose, callBack);
    string entityGroupName = EntityExtension.CheckEffectGroup();
    ResourceLoadInfo info = ResourceLoadMonitor.RecordLoadStart(resFullPath, typeof (GameObject), LoadType.Instantiate, LoadMode.Async);
    GameEntry.Entity.PreLoadEntity(serialId, typeof (EffectObject), resFullPath, entityGroupName, (object) userData);
    ResourceLoadMonitor.RegisterInstantiateStart(serialId, info);
    return userData;
  }

  public static bool CheckEffectEntity(int excelID)
  {
    if (excelID == 0)
      throw new GameFrameworkException("[CheckEffectEntity] error id == 0");
    string empty = string.Empty;
    if (!ResourceSheetMananger.GetPath(excelID, ref empty))
      throw new GameFrameworkException($"[CheckEffectEntity]  not find @id:{excelID}");
    if (string.IsNullOrEmpty(empty))
      throw new GameFrameworkException($"[CheckEffectEntity]  path is empty @id:{excelID}");
    return true;
  }

  public static bool CheckEffectEntity(int excelID, out string path)
  {
    if (excelID == 0)
      throw new GameFrameworkException("[CheckEffectEntity] error id == 0");
    path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      throw new GameFrameworkException($"[CheckEffectEntity]  not find @id:{excelID}");
    if (string.IsNullOrEmpty(path))
      throw new GameFrameworkException($"[CheckEffectEntity]  path is empty @id:{excelID}");
    return true;
  }

  public static CommonEntityData ShowCommonEntity(
    int excelID,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (CommonEntityData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (!string.IsNullOrEmpty(path))
      return EntityExtension.ShowCommonEntity(path, OnShowEntity);
    LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
    return (CommonEntityData) null;
  }

  public static CommonEntityData ShowCommonEntity(
    this EntityComponentBase entityComponent,
    int excelID,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError($"@策划 [实体组件] {entityComponent.m_Entity.ExcelID} error id == 0");
      return (CommonEntityData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>($"@策划 [实体组件] {entityComponent.m_Entity.ExcelID} not find @id:{0}", excelID));
    if (!string.IsNullOrEmpty(path))
      return EntityExtension.ShowCommonEntity(path, OnShowEntity);
    LogManager.LogError (GameFramework.Utility.Text.Format<int>($"@策划 [实体组件] {entityComponent.m_Entity.ExcelID} path is empty  @id:{0}", excelID));
    return (CommonEntityData) null;
  }

  public static CommonEntityData ShowCutSceneEntity(
    int excelID,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (CommonEntityData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (!string.IsNullOrEmpty(path))
      return EntityExtension.ShowCutSceneEntity(path, OnShowEntity);
    LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
    return (CommonEntityData) null;
  }

  public static ParentEntityData ShowParentEntity(
    int excelID,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (ParentEntityData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (!string.IsNullOrEmpty(path))
      return EntityExtension.ShowParentEntity(path, OnShowEntity);
    LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
    return (ParentEntityData) null;
  }

  public static SurfaceEntityData ShowSurface(
    int excelID,
    CreateSurfaceSuccessCallback OnShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (SurfaceEntityData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (!string.IsNullOrEmpty(path))
      return EntityExtension.ShowSurface(path, OnShowEntity);
    LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
    return (SurfaceEntityData) null;
  }

  public static ParentEntityData ShowParentEntity(
    string path,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckParentEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    ParentEntityData userData = ParentEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (ParentEntityObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static CommonEntityData ShowCommonEntity(
    string path,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckCommonEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (CommonEntityObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static CommonEntityData ShowCommonEntityByFullPath(
    string path,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckCommonEntityGroup();
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (CommonEntityObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static CommonEntityData ShowCutSceneEntity(
    string path,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckCutSceneGroup();
    path = AssetPathUtility.GetResFullPath(path);
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (CommonEntityObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static SurfaceEntityData ShowSurface(
    string path,
    CreateSurfaceSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckSurfaceGroup();
    path = AssetPathUtility.GetResFullPath(path);
    SurfaceEntityData userData = SurfaceEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (SurfaceObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static MapIconData ShowMapIcon(string path, CreateBeObjectSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckMapIconGroup();
    path = AssetPathUtility.GetResFullPath(path);
    MapIconData userData = MapIconData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (MapIconObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static BuffIconData ShowBuffIcon(string path, CreateBeObjectSuccessCallback onShowEntity = null)
  {
    string entityGroupName = EntityExtension.CheckBuffIConGroup();
    path = AssetPathUtility.GetResFullPath(path);
    BuffIconData userData = BuffIconData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), onShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (BuffIconObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static bool PreloadBuffIcon(string path, CreateBeObjectSuccessCallback onShowEntity = null)
  {
    string entityGroupName = EntityExtension.CheckBuffIConGroup();
    path = AssetPathUtility.GetResFullPath(path);
    BuffIconData userData = BuffIconData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), onShowEntity);
    GameEntry.Entity.PreLoadEntity(userData.Id, typeof (BuffIconObject), path, entityGroupName, (object) userData);
    return true;
  }

  public static DotIconData ShowDotIcon(string path, CreateBeObjectSuccessCallback onShowEntity = null)
  {
    string entityGroupName = EntityExtension.CheckDotIConGroup();
    path = AssetPathUtility.GetResFullPath(path);
    DotIconData userData = DotIconData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), onShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (DotIconObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static bool PreloadDotIcon(string path, CreateBeObjectSuccessCallback onShowEntity = null)
  {
    string entityGroupName = EntityExtension.CheckDotIConGroup();
    path = AssetPathUtility.GetResFullPath(path);
    DotIconData userData = DotIconData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), onShowEntity);
    GameEntry.Entity.PreLoadEntity(userData.Id, typeof (DotIconObject), path, entityGroupName, (object) userData);
    return true;
  }

  public static CommonEntityData Show3DUIEntity(
    int excelID,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (CommonEntityData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (!string.IsNullOrEmpty(path))
      return EntityExtension.Show3DUIEntity(path, OnShowEntity);
    LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
    return (CommonEntityData) null;
  }

  public static CommonEntityData ShowDialogueUIEntity(
    int excelID,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (CommonEntityData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (!string.IsNullOrEmpty(path))
      return EntityExtension.ShowDialogueUIEntity(path, OnShowEntity);
    LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
    return (CommonEntityData) null;
  }

  public static void CreateShowCharacter(int excelID, CreateBeObjectSuccessCallback OnShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
    }
    else
    {
      string entityPath = "";
      if (!ResourceSheetMananger.GetPath(excelID, ref entityPath))
        LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
      EntityExtension.Show3DUIEntity(entityPath, (CreateBeObjectSuccessCallback) (entityObj =>
      {
        if (!(bool) (UnityEngine.Object) entityObj)
        {
          LogManager.LogError($"load {entityPath} fail");
          CreateBeObjectSuccessCallback objectSuccessCallback = OnShowEntity;
          if (objectSuccessCallback == null)
            return;
          objectSuccessCallback((CommonEntityObject) null);
        }
        else
        {
          CreateBeObjectSuccessCallback objectSuccessCallback = OnShowEntity;
          if (objectSuccessCallback == null)
            return;
          objectSuccessCallback(entityObj);
        }
      }));
    }
  }

  public static CommonEntityData Show3DUIEntity(
    string path,
    CreateBeObjectSuccessCallback OnShowEntityNextFrame)
  {
    string entityGroupName = EntityExtension.Check3DUIEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntityNextFrame);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (CommonEntityObject), path, entityGroupName, 100, (object) userData);
    return userData;
  }

  public static UIObject3DItemData UIObject3DShowNormalEntity(
    UIObject3DItemData data,
    string path,
    CreateBeObjectSuccessCallback OnShowEntityNextFrame = null)
  {
    string entityGroupName = EntityExtension.CheckShowCharacter3DUIEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    GameEntry.Entity.ShowEntity(data.Id, typeof (UIObject3DItemObject), path, entityGroupName, 100, (object) data);
    return data;
  }

  public static UIObject3DCharacterData Show3DUICharacterObject(
    UIObject3DCharacterData data,
    string path)
  {
    string entityGroupName = EntityExtension.CheckShowCharacter3DUIEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    GameEntry.Entity.ShowEntity(data.Id, typeof (UIObject3DCharacterObject), path, entityGroupName, 100, (object) data);
    return data;
  }

  public static UIObject3DPetData Show3DUIPetObject(UIObject3DPetData data, string path)
  {
    string entityGroupName = EntityExtension.CheckShowPet3DUIEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    GameEntry.Entity.ShowEntity(data.Id, typeof (UIObject3DPetObject), path, entityGroupName, 100, (object) data);
    return data;
  }

  public static CommonAccessoryData ShowCommonAccessoryEntity(
    int resID,
    int suitID,
    int accessoryIndex,
    int frameCommonShtID,
    string path,
    string groupFlag,
    CreateBeObjectSuccessCallback OnShowEntityNextFrame = null)
  {
    string entityGroupName = EntityExtension.CheckCommonAccessoryUIEntityGroup(groupFlag);
    CommonAccessoryData commonAccessoryData = CommonEntityData.Acquire<CommonAccessoryData>();
    commonAccessoryData.ResID = resID;
    commonAccessoryData.SuitID = suitID;
    commonAccessoryData.CommonAccessoryIndex = accessoryIndex;
    commonAccessoryData.FrameAccShtID = frameCommonShtID;
    commonAccessoryData.Init(EntityExtension.GenerateSerialId(), OnShowEntityNextFrame);
    path = AssetPathUtility.GetResFullPath(path);
    GameEntry.Entity.ShowEntity(resID, typeof (CommonAccessoryEntityObject), path, entityGroupName, 100, (object) resID);
    return commonAccessoryData;
  }

  public static CommonAccessoryData ShowCommonAccessoryByFullPath(
    string path,
    int resID,
    int suitID,
    int accessoryType,
    int frameCommonShtID,
    int accessoryIndex,
    string groupFlag,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckCommonAccessoryUIEntityGroup(groupFlag);
    CommonAccessoryData userData = CommonEntityData.Acquire<CommonAccessoryData>();
    userData.ResID = resID;
    userData.SuitID = suitID;
    userData.CommonAccessoryIndex = accessoryIndex;
    userData.FrameAccShtID = frameCommonShtID;
    userData.AccessoryType = accessoryType;
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (CommonAccessoryEntityObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static CommonAccessoryData ShowExclusiveAccessoryByFullPath(
    string path,
    int suitID,
    int frameCommonShtID,
    int accessoryIndex,
    string groupFlag,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckExclusiveAccessoryUIEntityGroup(groupFlag);
    CommonAccessoryData userData = CommonEntityData.Acquire<CommonAccessoryData>();
    userData.ResID = userData.Id;
    userData.SuitID = suitID;
    userData.CommonAccessoryIndex = accessoryIndex;
    userData.FrameAccShtID = frameCommonShtID;
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (ExclusiveAccessoryEntityObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static CommonAppearanceData ShowPetAppearanceByFullPath(
    string path,
    int petID,
    int petAppearanceShtID,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckPetAppearanceUIEntityGroup();
    CommonAppearanceData userData = CommonEntityData.Acquire<CommonAppearanceData>();
    userData.petID = petID;
    userData.petAppearanceID = petAppearanceShtID;
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (PetAppearanceEntityObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static TeamCharacterData ShowTeamCharacterObject(
    int resID,
    TeamCharacterData teamCharacterData)
  {
    if (resID <= 0)
    {
      LogManager.LogError("@策划 [ShowTeamCharacterObject] error id == 0");
      return (TeamCharacterData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", resID));
    string resFullPath = AssetPathUtility.GetResFullPath(path);
    string entityGroupName = EntityExtension.Check3DUIEntityGroup();
    GameEntry.Entity.ShowEntity(teamCharacterData.Id, typeof (TeamEntityObj), resFullPath, entityGroupName, 100, (object) teamCharacterData);
    return teamCharacterData;
  }

  public static TeamPetData ShowTeamPetObject(int resID, TeamPetData teamPetData)
  {
    if (resID <= 0)
    {
      LogManager.LogError("@策划 [ShowTeamCharacterObject] error id == 0");
      return (TeamPetData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", resID));
    string resFullPath = AssetPathUtility.GetResFullPath(path);
    string entityGroupName = EntityExtension.Check3DUIEntityGroup();
    GameEntry.Entity.ShowEntity(teamPetData.Id, typeof (TeamPetObj), resFullPath, entityGroupName, 100, (object) teamPetData);
    return teamPetData;
  }

  public static CommonEntityData Show3DMapEntity(
    int excelID,
    CreateBeObjectSuccessCallback onShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (CommonEntityData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (string.IsNullOrEmpty(path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
      return (CommonEntityData) null;
    }
    string entityGroupName = EntityExtension.Check3DMapEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), onShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (CommonEntityObject), path, entityGroupName, 100, (object) userData);
    return userData;
  }

  public static ShopDisplayEntityData ShowShopDisplayObject(ShopDisplayEntityData data, string path)
  {
    string entityGroupName = EntityExtension.Check3DUIEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    GameEntry.Entity.ShowEntity(data.Id, typeof (ShopDisplayEntityObject), path, entityGroupName, 100, (object) data);
    return data;
  }

  public static CommonEntityData ShowDialogueUIEntity(
    string path,
    CreateBeObjectSuccessCallback OnShowEntity)
  {
    string entityGroupName = EntityExtension.CheckDialogueUIEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), OnShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (CommonEntityObject), path, entityGroupName, 100, (object) userData);
    return userData;
  }

  public static CommonEntityData ShowWeaponEntity(
    int excelID,
    CreateBeObjectSuccessCallback onShowEntity)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@[ShowWeaponEntity] excelID == 0");
      return (CommonEntityData) null;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [ShowWeaponEntity] ResourceSheet not find @id:{0}", excelID));
    if (string.IsNullOrEmpty(path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [ShowWeaponEntity] path is empty  @id:{0}", excelID));
      return (CommonEntityData) null;
    }
    string entityGroupName = EntityExtension.CheckWeaponEntityGroup();
    path = AssetPathUtility.GetResFullPath(path);
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), onShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (CommonEntityObject), path, entityGroupName, (object) userData);
    return userData;
  }

  public static CommonEntityData ShowAccessoryEntity(
    string assetPath,
    CreateBeObjectSuccessCallback onShowEntity)
  {
    if (string.IsNullOrEmpty(assetPath))
    {
      LogManager.LogError("@策划 [ShowAccessoryEntity] path is empty");
      return (CommonEntityData) null;
    }
    string entityGroupName = EntityExtension.CheckAccessoryEntityGroup();
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), onShowEntity);
    GameEntry.Entity.ShowEntity(userData.Id, typeof (CommonEntityObject), assetPath, entityGroupName, (object) userData);
    return userData;
  }

  public static void Set3DEntityGroupExpire(float expireTime, float releaseIntervalTime)
  {
    IEntityGroup entityGroup = GameEntry.Entity.GetEntityGroup("UI[3D]");
    if (entityGroup == null)
      return;
    entityGroup.InstanceAutoReleaseInterval = releaseIntervalTime;
    entityGroup.InstanceExpireTime = expireTime;
  }

  public static void SetTrainPlayerEntityGroupExpire(
    string groupName,
    float expireTime,
    float releaseIntervalTime)
  {
    IEntityGroup entityGroup = GameEntry.Entity.GetEntityGroup(groupName);
    if (entityGroup == null)
      return;
    entityGroup.InstanceAutoReleaseInterval = releaseIntervalTime;
    entityGroup.InstanceExpireTime = expireTime;
  }

  public static CommonEntityData PreloadCommonEntity(
    int resID,
    string groupName = "CommonEntity",
    CreateBeObjectSuccessCallback onShowEntity = null)
  {
    if (resID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return (CommonEntityData) null;
    }
    string resFullPath = AssetPathUtility.GetResFullPath(resID);
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId(), onShowEntity);
    groupName = !(groupName == "CommonEntity") ? EntityExtension.CheckGroup(groupName) : EntityExtension.CheckCommonEntityGroup();
    ResourceLoadInfo info = ResourceLoadMonitor.RecordLoadStart(resFullPath, typeof (GameObject), LoadType.Instantiate, LoadMode.Async);
    GameEntry.Entity.PreLoadEntity(userData.Id, typeof (CommonEntityObject), resFullPath, groupName, (object) userData);
    ResourceLoadMonitor.RegisterInstantiateStart(userData.Id, info);
    return userData;
  }

  public static void HideCommonEntity(BaseObject beObject)
  {
    if (!(bool) (UnityEngine.Object) beObject || !(bool) (UnityEngine.Object) beObject.Entity || !GameEntry.Entity.HasEntity(beObject.Entity.Id))
      return;
    GameEntry.Entity.HideEntity(beObject.Entity.Id);
  }

  public static void HideSurface(BaseObject beObject)
  {
    if (!(bool) (UnityEngine.Object) beObject || !(bool) (UnityEngine.Object) beObject.Entity || !GameEntry.Entity.HasEntity(beObject.Entity.Id))
      return;
    GameEntry.Entity.HideEntity(beObject.Entity.Id);
  }

  public static void HideUI3DObjectCharacter(BaseObject beObject)
  {
    if (!((UnityEngine.Object) beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) beObject.Entity != (UnityEngine.Object) null) || !GameEntry.Entity.HasEntity(beObject.Entity.Id) && !GameEntry.Entity.IsLoadingEntity(beObject.Entity.Id))
      return;
    DissolveScript componentInChildren1 = beObject.gameObject.GetComponentInChildren<DissolveScript>();
    if ((bool) (UnityEngine.Object) componentInChildren1)
      componentInChildren1.ResetDissollve();
    Animator componentInChildren2 = beObject.gameObject.GetComponentInChildren<Animator>();
    if ((bool) (UnityEngine.Object) componentInChildren2)
      componentInChildren2.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
    Singleton<CharacterManager>.instance.RecycleShowCharacterCommonAccessories(beObject.transform);
    Singleton<CharacterManager>.instance.RecycleShowCharacterWeapons(beObject);
    Singleton<CharacterManager>.instance.RecycleShowCharacterAccessories(beObject);
    GameEntry.Entity.HideEntity(beObject.Entity.Id);
  }

  public static void HideShowItemObject(BaseObject beObject)
  {
    GameEntry.Entity.HideEntity(beObject.Entity.Id);
  }

  public static void HideShowCharacterObject(BaseObject beObject)
  {
    if (!((UnityEngine.Object) beObject != (UnityEngine.Object) null) || !((UnityEngine.Object) beObject.Entity != (UnityEngine.Object) null) || !GameEntry.Entity.HasEntity(beObject.Entity.Id) && !GameEntry.Entity.IsLoadingEntity(beObject.Entity.Id))
      return;
    GameEntry.Entity.HideEntity(beObject.Entity.Id);
  }

  public static void HideCommonEntity(int uid)
  {
    if (!GameEntry.Entity.HasEntity(uid) && !GameEntry.Entity.IsLoadingEntity(uid))
      return;
    GameEntry.Entity.HideEntity(uid);
  }

  public static void SetEntityInstanceLocked(UnityGameFramework.Runtime.Entity entity, bool locked)
  {
    if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
      return;
    entity.EntityGroup?.SetEntityInstanceLocked((object) entity.gameObject, locked);
  }

  public static void SetEntityInstanceLocked(int entityID, bool locked)
  {
    UnityGameFramework.Runtime.Entity entity = GameEntry.Entity.GetEntity(entityID);
    if ((UnityEngine.Object) entity == (UnityEngine.Object) null)
      return;
    entity.EntityGroup?.SetEntityInstanceLocked((object) entity.gameObject, locked);
  }

  public static bool HideEntityWithLoading(int uid)
  {
    if (!GameEntry.Entity.HasEntity(uid) && !GameEntry.Entity.IsLoadingEntity(uid))
      return false;
    GameEntry.Entity.HideEntity(uid);
    return true;
  }

  public static void HideEntityWithLoading(UnityGameFramework.Runtime.Entity entity)
  {
    if (!((UnityEngine.Object) entity != (UnityEngine.Object) null))
      return;
    EntityExtension.HideEntityWithLoading(entity.Id);
  }

  public static void PreloadBeObject<T>(int resID, BeUnit beUnit, string groupName) where T : BeObject
  {
    if (resID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
    }
    else
    {
      string resFullPath = AssetPathUtility.GetResFullPath(resID);
      GameEntry.Entity.PreLoadEntity(beUnit.UID, typeof (T), resFullPath, groupName, (object) beUnit);
    }
  }

  public static string CheckEnemyGroup()
  {
    string entityGroupName = "EnemyGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 60f, 100, 60f, 0);
    return entityGroupName;
  }

  private static string CheckEnvironmentGroup()
  {
    string entityGroupName = "EnvironmentGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 6000f, 10, 60f, 0);
    return entityGroupName;
  }

  private static string CheckEntityGroup(int excelID)
  {
    string entityGroupFullPath = AssetPathUtility.GetEntityGroupFullPath(excelID);
    if (!GameEntry.Entity.HasEntityGroup(entityGroupFullPath))
      GameEntry.Entity.AddEntityGroup(entityGroupFullPath, 60f, 500, 60f, 0);
    return entityGroupFullPath;
  }

  private static string CheckPlayerGroup(int excelID, int uid)
  {
    string entityGroupName = GameFramework.Utility.Text.Format<int, int>("[PlayerGroup]{0}_{1}", excelID, uid);
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, (float) int.MaxValue, 1, (float) int.MaxValue, 0);
    return entityGroupName;
  }

  private static string CheckBattlePlayerGroup(int excelID, int uid)
  {
    string entityGroupName = GameFramework.Utility.Text.Format<int, int>("[BattlePlayerGroup]{0}_{1}", excelID, uid);
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 2f, 1, 10f, 0);
    return entityGroupName;
  }

  private static string CheckShowCityPlayerGroup()
  {
    string entityGroupName = "CityShowPlayerGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 20f, 1000, 30f, 0);
    return entityGroupName;
  }

  private static string CheckCityPlayerGroup(int excelID, int uid)
  {
    string entityGroupName = GameFramework.Utility.Text.Format<int, int>("[CityPlayerGroup]{0}_{1}", excelID, uid);
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 2f, 1, 30f, 0);
    return entityGroupName;
  }

  public static string CheckCommonEntityGroup()
  {
    string entityGroupName = "CommonEntity";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 20f, 1000, 30f, 0);
    return entityGroupName;
  }

  public static string CheckWeaponEntityGroup()
  {
    string entityGroupName = "WeaponEntity";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 5f, 30, 10f, 0);
    return entityGroupName;
  }

  public static string CheckAccessoryEntityGroup()
  {
    string entityGroupName = "AccessoryEntity";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 30f, 100, 60f, 0);
    return entityGroupName;
  }

  public static string CheckParentEntityGroup()
  {
    string entityGroupName = "ParentEntityGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 20f, 1000, 60f, 100);
    return entityGroupName;
  }

  public static string CheckCutSceneGroup()
  {
    string entityGroupName = "CutScene";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 1f, 10, 5f, 0);
    return entityGroupName;
  }

  public static string CheckSurfaceGroup()
  {
    string entityGroupName = "SurfaceGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 5f, 1000, 60f, 0);
    return entityGroupName;
  }

  public static string CheckMapIconGroup()
  {
    string entityGroupName = "MapIconGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 20f, 1000, 10f, 0);
    return entityGroupName;
  }

  public static string CheckBuffIConGroup()
  {
    string entityGroupName = "BuffIconGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 20f, 1000, 10f, 0);
    return entityGroupName;
  }

  public static string CheckDotIConGroup()
  {
    string entityGroupName = "DotIconGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 20f, 1000, 10f, 0);
    return entityGroupName;
  }

  public static string CheckGroup(string groupName)
  {
    if (!GameEntry.Entity.HasEntityGroup(groupName))
      GameEntry.Entity.AddEntityGroup(groupName, 5f, 1000, 60f, 0);
    return groupName;
  }

  public static string CheckMapGroup()
  {
    string entityGroupName = "MapGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 2f, 5, 5f, 0);
    return entityGroupName;
  }

  public static string CheckEffectGroup()
  {
    string entityGroupName = "EffectGroup";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 20f, 2000, 30f, 0);
    return entityGroupName;
  }

  public static void SetEffectGroupExpire(float expireTime, float releaseIntervalTime)
  {
    IEntityGroup entityGroup = GameEntry.Entity.GetEntityGroup("EffectGroup");
    if (entityGroup == null)
      return;
    entityGroup.InstanceAutoReleaseInterval = releaseIntervalTime;
    entityGroup.InstanceExpireTime = expireTime;
  }

  private static string CheckShowCharacter3DUIEntityGroup()
  {
    string entityGroupName = "ShowCharacter[3D]";
    int instanceCapacity = SystemInfo.systemMemorySize >= 4000 ? 20 : 5;
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 15f, instanceCapacity, 60f, 100);
    return entityGroupName;
  }

  private static string CheckShowPet3DUIEntityGroup()
  {
    string entityGroupName = "ShowPet[3D]";
    int instanceCapacity = SystemInfo.systemMemorySize >= 4000 ? 20 : 5;
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 15f, instanceCapacity, 60f, 100);
    return entityGroupName;
  }

  private static string Check3DUIEntityGroup()
  {
    if (!GameEntry.Entity.HasEntityGroup("UI[3D]"))
      GameEntry.Entity.AddEntityGroup("UI[3D]", 15f, 20, 60f, 100);
    return "UI[3D]";
  }

  private static string CheckCommonAccessoryUIEntityGroup(string groupFlag)
  {
    string entityGroupName = "CommonAccessoryEntityGroup@" + groupFlag;
    int instanceCapacity = SystemInfo.systemMemorySize >= 4000 ? 20 : 10;
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 15f, instanceCapacity, 60f, 100);
    return entityGroupName;
  }

  private static string CheckExclusiveAccessoryUIEntityGroup(string groupFlag)
  {
    string entityGroupName = "ExclusiveAccessoryEntityGroup@" + groupFlag;
    int instanceCapacity = SystemInfo.systemMemorySize >= 4000 ? 20 : 10;
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 15f, instanceCapacity, 60f, 100);
    return entityGroupName;
  }

  private static string CheckPetAppearanceUIEntityGroup()
  {
    string entityGroupName = "PetAppearanceEntityGroup";
    int instanceCapacity = SystemInfo.systemMemorySize >= 4000 ? 20 : 10;
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 15f, instanceCapacity, 60f, 100);
    return entityGroupName;
  }

  private static string Check3DMapEntityGroup()
  {
    string entityGroupName = "Map[3D]";
    if (!GameEntry.Entity.HasEntityGroup(entityGroupName))
      GameEntry.Entity.AddEntityGroup(entityGroupName, 15f, 20, 60f, 10);
    return entityGroupName;
  }

  private static string CheckDialogueUIEntityGroup()
  {
    if (!GameEntry.Entity.HasEntityGroup("DialogueUI"))
      GameEntry.Entity.AddEntityGroup("DialogueUI", float.MaxValue, 20, float.MaxValue, 100);
    return "DialogueUI";
  }

  public static int GenerateSerialId() => --EntityExtension.serialId;

  public static UniTask<UnityGameFramework.Runtime.Entity> ShowCommonEntityAsync(
    int excelID,
    string group = "CommonEntity")
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return new UniTask<UnityGameFramework.Runtime.Entity>();
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (string.IsNullOrEmpty(path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
      return new UniTask<UnityGameFramework.Runtime.Entity>();
    }
    group = !(group == "CommonEntity") ? EntityExtension.CheckGroup(group) : EntityExtension.CheckCommonEntityGroup();
    return EntityExtension.ShowCommonEntityAsync(path, group);
  }

  public static UniTask<UnityGameFramework.Runtime.Entity> Show3DUIEntityAsync(int excelID)
  {
    if (excelID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return new UniTask<UnityGameFramework.Runtime.Entity>();
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(excelID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", excelID));
    if (!string.IsNullOrEmpty(path))
      return EntityExtension.ShowCommonEntityAsync(path, EntityExtension.Check3DUIEntityGroup());
    LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", excelID));
    return new UniTask<UnityGameFramework.Runtime.Entity>();
  }

  public static UniTask<UnityGameFramework.Runtime.Entity> Show3DUIEntityAsync(string path)
  {
    if (!string.IsNullOrEmpty(path))
      return EntityExtension.ShowCommonEntityAsync(path, EntityExtension.Check3DUIEntityGroup());
    LogManager.LogError (GameFramework.Utility.Text.Format<string>("@策划 [RESLoad] path is empty  @id:{0}", path));
    return new UniTask<UnityGameFramework.Runtime.Entity>();
  }

  public static UniTask<UnityGameFramework.Runtime.Entity> ShowCommonEntityAsync(
    string path,
    string group)
  {
    path = AssetPathUtility.GetResFullPath(path);
    CommonEntityData userData = CommonEntityData.Acquire();
    userData.Init(EntityExtension.GenerateSerialId());
    return GameEntry.Entity.ShowEntityAsync(userData.Id, typeof (CommonEntityObject), path, group, 0, (object) userData);
  }
}
