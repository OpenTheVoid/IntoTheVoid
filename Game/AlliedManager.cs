// Decompiled with JetBrains decompiler
// Type: AlliedManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Google.Protobuf.Collections;
using MEC;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityEngine;

#nullable disable
public class AlliedManager : BeUnitManager<AlliedUnit, AlliedManager>
{
  public List<AlliedUnit> ServantList = new List<AlliedUnit>();
  public Dictionary<int, ItemData> towerSeqUnitDict;
  private static readonly Vector3[] SpawnPositions = new Vector3[4]
  {
    new Vector3(-4f, 0.0f, 0.0f),
    new Vector3(-2f, 0.0f, -3f),
    new Vector3(2f, 0.0f, -3f),
    new Vector3(4f, 0.0f, 0.0f)
  };
  private ScriptableObjectGroup<int, AlliedAsset> _surfaceGroup = new ScriptableObjectGroup<int, AlliedAsset>();

  public AlliedUnit PreloadAllied(int alliedLevelID)
  {
    AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(alliedLevelID);
    if (alliedLevelSht == null)
      return (AlliedUnit) null;
    AlliedUnit alliedUnit = this.Create<AlliedUnit>(alliedLevelSht.AlliedID);
    alliedUnit.AlliedLevelID = alliedLevelID;
    return alliedUnit;
  }

  protected override void OnExit()
  {
    base.OnExit();
    this._surfaceGroup?.Unload();
  }

  public void CreateServant()
  {
    this.ServantList.Clear();
    ItemData[] servantData = Singleton<LevelManager>.GetInstance().levelServantData?.GetServantData();
    if (LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) servantData))
      return;
    for (int index = 0; index < servantData.Length; ++index)
    {
      ItemData itemData = servantData[index];
      if (itemData != null)
      {
        Vector3 posAroundCharacter = this.GetAlliedRandomPosAroundCharacter(index);
        this.ServantList.Add(this.Create(Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(itemData.ItemID).LinkID, Singleton<CharacterManager>.GetInstance().CharacterObj.gameObject.transform.position + posAroundCharacter, Quaternion.identity, level: itemData.LevelLv));
      }
    }
  }

  public Vector3 GetAlliedRandomPosAroundCharacter(int index)
  {
    CharacterManager instance = Singleton<CharacterManager>.GetInstance();
    Vector3 right = Vector3.right;
    Vector3 forward = Vector3.forward;
    if (instance != null && (UnityEngine.Object) instance.CharacterObj != (UnityEngine.Object) null && (UnityEngine.Object) instance.CharacterObj.gameObject != (UnityEngine.Object) null && (UnityEngine.Object) instance.CharacterObj.gameObject.transform != (UnityEngine.Object) null)
    {
      right = instance.CharacterObj.gameObject.transform.right;
      forward = instance.CharacterObj.gameObject.transform.forward;
    }
    Vector3 posAroundCharacter;
    if (AlliedManager.SpawnPositions.Length > index)
    {
      Vector3 spawnPosition = AlliedManager.SpawnPositions[index];
      posAroundCharacter = spawnPosition.x * right + spawnPosition.z * forward;
    }
    else
    {
      posAroundCharacter = Vector3.zero;
      LogManager.LogError("随从生成位置错误, 配置长度不够>>>>>>>>>>>>>>>>>>>>");
    }
    return posAroundCharacter;
  }

  public Vector3 GetPetRandomPosAroundCharacter()
  {
    return this.GetAlliedRandomPosAroundCharacter(UnityEngine.Random.Range(0, AlliedManager.SpawnPositions.Length));
  }

  public AlliedUnit Create(
    int alliedLevelID,
    Vector3 bornPos,
    Quaternion rot,
    BeUnit caster = null,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null,
    int level = 1)
  {
    AlliedUnit alliedAsync = this.CreateAlliedAsync(alliedLevelID, bornPos, rot, caster, callBack, level: level);
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() || !caster.IsLocalPlayer())
      return alliedAsync;
    RoomManagerDemo.SendActionSubMsg<CS_CreateAlliedEntity>(new CS_CreateAlliedEntity()
    {
      CreatorNetId = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedId(caster),
      AlliedEntityId = alliedLevelID
    });
    return alliedAsync;
  }

  public AlliedUnit CreateAlliedAsync(
    int alliedLevelID,
    Vector3 bornPos,
    Quaternion rot,
    BeUnit caster = null,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null,
    bool visible = true,
    int level = 1,
    bool fromSvr = false)
  {
    if (!GlobalConfig.instance.creatDrone)
      return (AlliedUnit) null;
    if (alliedLevelID == 0)
      return (AlliedUnit) null;
    AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(alliedLevelID);
    if (alliedLevelSht == null)
      return (AlliedUnit) null;
    int alliedId = alliedLevelSht.AlliedID;
    AlliedSht alliedSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedSht>(alliedId);
    if (alliedSht == null)
    {
      LogManager.LogError($" [AlliedSht] 找不到id : [{alliedId}]");
      return (AlliedUnit) null;
    }
    AlliedUnit alliedAsync = this.Create<AlliedUnit>(alliedId);
    alliedAsync.ExcelID = alliedId;
    alliedAsync.AlliedLevel = level;
    alliedAsync.AlliedLevelID = alliedLevelID;
    alliedAsync.BornPos = bornPos;
    alliedAsync.BornQuaternion = rot;
    alliedAsync.OriginalCreator = caster;
    alliedAsync.fromSvr = fromSvr;
    alliedAsync.SuccessCallBack = (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
    {
      TPS.RunTime.CreateBeObjectSuccessCallback objectSuccessCallback = callBack;
      if (objectSuccessCallback != null)
        objectSuccessCallback(beObject);
      beObject.AfterBorn();
    });
    EntityExtension.ShowAllied(alliedLevelID, alliedAsync);
    this.OnCreateAlliedBefore(bornPos, alliedSht, alliedAsync, visible).Forget();
    return alliedAsync;
  }

  public PetUnit CreatePetAsync(
    int petID,
    bool petLight,
    float scale,
    int colorIndex,
    Vector3 pos,
    PetAppearanceSht bodyAppearanceSht,
    List<PetAppearanceSht> otherPetAppearanceSht,
    BeUnit caster = null,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null,
    bool visible = true,
    int level = 1)
  {
    if (petID == 0)
      return (PetUnit) null;
    PetSht petSht = Singleton<ExcelDataLoader>.GetInstance().Get<PetSht>(petID);
    if (petSht == null)
      return (PetUnit) null;
    if (bodyAppearanceSht == null || LinqExtensions.IsNullOrEmpty<PetAppearanceSht>((IList<PetAppearanceSht>) otherPetAppearanceSht))
    {
      LogManager.LogError("bodyAppearanceSht==null || otherPetAppearanceSht.IsNullOrEmpty");
      return (PetUnit) null;
    }
    int linkAlliedlevelId = petSht.LinkAlliedlevelID;
    AlliedLevelSht alliedLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedLevelSht>(linkAlliedlevelId);
    if (alliedLevelSht == null)
      return (PetUnit) null;
    int alliedId = alliedLevelSht.AlliedID;
    AlliedSht alliedSht = Singleton<ExcelDataLoader>.GetInstance().Get<AlliedSht>(alliedId);
    if (alliedSht == null)
    {
      LogManager.LogError($" [AlliedSht] 找不到id : [{alliedId}]");
      return (PetUnit) null;
    }
    PetUnit beUnit = this.Create<PetUnit>(alliedId);
    beUnit.PetSht = petSht;
    beUnit.BodyAppearanceSht = bodyAppearanceSht;
    beUnit.OtherPetAppearanceSht = otherPetAppearanceSht;
    beUnit.ExcelID = alliedId;
    beUnit.AlliedLevel = level;
    beUnit.AlliedLevelID = linkAlliedlevelId;
    beUnit.PetID = petID;
    beUnit.BornPos = pos;
    beUnit.BornQuaternion = Singleton<CharacterManager>.instance.CharacterObj.transform.rotation;
    beUnit.OriginalCreator = caster;
    beUnit.Light = petLight;
    beUnit.Scale = scale;
    beUnit.ColorIndex = colorIndex;
    beUnit.SuccessCallBack = (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
    {
      TPS.RunTime.CreateBeObjectSuccessCallback objectSuccessCallback = callBack;
      if (objectSuccessCallback != null)
        objectSuccessCallback(beObject);
      beObject.AfterBorn();
    });
    EntityExtension.ShowPet(alliedSht, beUnit);
    this.OnCreateAlliedBefore(pos, alliedSht, (AlliedUnit) beUnit, visible).Forget();
    return beUnit;
  }

  public PetUnit CreateNewPetByLevelPetData(Vector3 pos)
  {
    if (Singleton<LevelManager>.instance.levelPetData == null)
      return (PetUnit) null;
    int id = Singleton<LevelManager>.instance.levelPetData.petSht.ID;
    PetItemData petItemData1 = Singleton<LevelManager>.instance.levelPetData.petItemData;
    bool petLight = petItemData1 != null && petItemData1.Light;
    PetAppearanceSht bodyAppearance = Singleton<LevelManager>.instance.levelPetData.bodyAppearance;
    int colorIndex = Singleton<LevelManager>.instance.levelPetData.colorIndex;
    PetItemData petItemData2 = Singleton<LevelManager>.instance.levelPetData.petItemData;
    float scale = petItemData2 != null ? petItemData2.Scale : 1f;
    List<PetAppearanceSht> otherAppearance = Singleton<LevelManager>.instance.levelPetData.otherAppearance;
    return Singleton<AlliedManager>.instance.CreatePetAsync(id, petLight, scale, colorIndex, pos, bodyAppearance, otherAppearance, (BeUnit) Singleton<CharacterManager>.instance.Character);
  }

  public void ReleaseLevelPetObj()
  {
    if (Singleton<LevelManager>.instance.levelPetData == null)
      return;
    Singleton<AlliedManager>.instance.GetValidPetUnit()?.OnDestroy();
    Singleton<LevelManager>.instance.ReleaseLevelPet();
  }

  private async UniTask BornEffect(
    Vector3 spawnerPos,
    AlliedSht alliedSht,
    AlliedUnit alliedUnit,
    AlliedAsset objectAsset)
  {
    int bornEffect = objectAsset.bornEffect;
    int bornTime = objectAsset.bornTime;
    float bornScale = objectAsset.bornScale;
    bool scaleWithEnemy = objectAsset.scaleWithEnemy;
    if (bornEffect != 0)
    {
      CommonEntityObject bornObj = (CommonEntityObject) null;
      bornObj = (await EntityExtension.ShowCommonEntityAsync(bornEffect)).Logic as CommonEntityObject;
      if ((bool) (UnityEngine.Object) bornObj)
      {
        bornObj.transform.position = spawnerPos;
        if (scaleWithEnemy)
          bornObj.transform.localScale = alliedSht.Size * Vector3.one;
        bornObj.transform.localScale *= bornScale;
      }
      Timing.CallDelayed(10f, (Action) (() =>
      {
        if (!((UnityEngine.Object) bornObj != (UnityEngine.Object) null))
          return;
        EntityExtension.HideCommonEntity((BaseObject) bornObj);
      }));
    }
    await UniTask.Delay(bornTime, cancellationToken: GameGlobalManager.Token.Token);
    alliedUnit.SetStateMachine("STATE_SPAWNING");
  }

  private async UniTask WarningEffect(
    Vector3 spawnerPos,
    AlliedSht AlliedSht,
    AlliedUnit AlliedUnit,
    AlliedAsset objectAsset)
  {
    int showEffect = objectAsset.showEffect;
    int showTime = objectAsset.showTime;
    float showScale = objectAsset.showScale;
    bool scaleWithEnemy = objectAsset.scaleWithEnemy;
    CommonEntityObject showEff = (CommonEntityObject) null;
    if (showEffect != 0)
    {
      showEff = (await EntityExtension.ShowCommonEntityAsync(showEffect)).Logic as CommonEntityObject;
      if ((bool) (UnityEngine.Object) showEff)
      {
        if (!AlliedUnit.Invalid())
          AlliedUnit.beObject.ChangeAIState(false);
        showEff.transform.position = spawnerPos;
        if (scaleWithEnemy)
          showEff.transform.localScale = AlliedSht.Size * Vector3.one;
        showEff.transform.localScale *= showScale;
        Timing.CallDelayed(10f, (Action) (() =>
        {
          if (!((UnityEngine.Object) showEff != (UnityEngine.Object) null))
            return;
          EntityExtension.HideCommonEntity((BaseObject) showEff);
        }));
      }
    }
    await UniTask.Delay(showTime, cancellationToken: GameGlobalManager.Token.Token);
    AlliedUnit.SetStateMachine("STATE_SPAWNING");
    if (!(bool) (UnityEngine.Object) showEff)
      ;
    else if (AlliedUnit.Invalid())
      ;
    else
      AlliedUnit.beObject.ChangeAIState(true);
  }

  public AlliedAsset GetData(int id) => this._surfaceGroup?.GetData(id);

  public void AddData(int id, AlliedAsset data) => this._surfaceGroup?.AddData(id, data);

  private async UniTaskVoid OnCreateAlliedBefore(
    Vector3 spawnerPos,
    AlliedSht alliedSht,
    AlliedUnit alliedUnit,
    bool visible = true)
  {
    if (!((UnityEngine.Object) this.GetData(alliedSht.ID) == (UnityEngine.Object) null))
      return;
    AlliedAsset alliedAsset = await ResourceManager.LoadAssetsAsync<AlliedAsset>(AssetPathUtility.GetAlliedAssetPath(alliedSht.ID));
    if (!((UnityEngine.Object) alliedAsset != (UnityEngine.Object) null))
      return;
    this.AddData(alliedSht.ID, alliedAsset);
    await this._OnCreateAlliedBefore(spawnerPos, alliedSht, alliedUnit, visible, alliedAsset);
  }

  private async Task _OnCreateAlliedBefore(
    Vector3 spawnerPos,
    AlliedSht alliedSht,
    AlliedUnit alliedUnit,
    bool visible,
    AlliedAsset objectAsset)
  {
    int bornTime = objectAsset.bornTime;
    int showTime = objectAsset.showTime;
    if (bornTime != -1)
      await this.BornEffect(spawnerPos, alliedSht, alliedUnit, objectAsset);
    if (showTime != -1)
      await this.WarningEffect(spawnerPos, alliedSht, alliedUnit, objectAsset);
    if (bornTime == -1)
      alliedUnit.SetBeUnitRoomState(visible);
    alliedUnit.SetStateMachine("STATE_IDLE");
  }

  public AlliedUnit CreateTower(
    int alliedLevelID,
    ItemData itemData,
    Vector3 bornPos,
    Quaternion rot,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null)
  {
    TPS.RunTime.CreateBeObjectSuccessCallback objectSuccessCallback = callBack;
    TPS.RunTime.CreateBeObjectSuccessCallback callBack1 = objectSuccessCallback != null ? objectSuccessCallback + new TPS.RunTime.CreateBeObjectSuccessCallback(this.AddModBuff) : new TPS.RunTime.CreateBeObjectSuccessCallback(this.AddModBuff);
    AlliedUnit alliedAsync = this.CreateAlliedAsync(alliedLevelID, bornPos, rot, (BeUnit) Singleton<CharacterManager>.instance.Character, callBack1);
    if (this.towerSeqUnitDict == null)
      this.towerSeqUnitDict = new Dictionary<int, ItemData>();
    this.towerSeqUnitDict[alliedAsync.UID] = itemData;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      Vector3 eulerAngles = rot.eulerAngles;
      CS_CreateTower msg = new CS_CreateTower()
      {
        CreatorNetId = Singleton<RoomManagerDemo>.instance.myNetworkedId,
        AlliedEntityId = alliedLevelID,
        Pos = new v3()
        {
          X = bornPos.x,
          Y = bornPos.y,
          Z = bornPos.z
        },
        Rot = new v3()
        {
          X = eulerAngles.x,
          Y = eulerAngles.y,
          Z = eulerAngles.z
        },
        SeqId = itemData != null ? itemData.SeqID : 0
      };
      Dictionary<int, int> battleModBuffs = Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs(itemData, out Dictionary<int, int> _, FriendCampUnitType.Tower);
      // ISSUE: explicit non-virtual call
      if (battleModBuffs != null && (battleModBuffs.Count) > 0)
      {
        foreach (KeyValuePair<int, int> keyValuePair in battleModBuffs)
          msg.ModBuffLayer[keyValuePair.Key] = keyValuePair.Value;
      }
      RoomManagerDemo.SendActionSubMsg<CS_CreateTower>(msg);
    }
    return alliedAsync;
  }

  public AlliedUnit CreateTowerFromSvr(
    int alliedLevelID,
    Vector3 bornPos,
    Quaternion rot,
    MapField<int, int> modBuffs,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null)
  {
    TPS.RunTime.CreateBeObjectSuccessCallback objectSuccessCallback = callBack;
    TPS.RunTime.CreateBeObjectSuccessCallback callBack1 = objectSuccessCallback != null ? objectSuccessCallback + new TPS.RunTime.CreateBeObjectSuccessCallback(AddBuff) : new TPS.RunTime.CreateBeObjectSuccessCallback(AddBuff);
    return this.CreateAlliedAsync(alliedLevelID, bornPos, rot, callBack: callBack1, fromSvr: true);

    void AddBuff(BeObject beObject)
    {
      if (!(bool) (UnityEngine.Object) beObject || beObject.beUnit.Invalid())
        return;
      AlliedUnit beUnit = (AlliedUnit) beObject.beUnit;
      if (modBuffs == null)
        return;
      foreach (KeyValuePair<int, int> modBuff in modBuffs)
        Singleton<BuffManager>.instance.AddBuff((IBuffTarget) beUnit, modBuff.Key, modBuff.Value);
    }
  }

  public AlliedUnit CreateServant(
    ItemData itemData,
    int alliedLevelID,
    Vector3 bornPos,
    Quaternion rot,
    BeUnit caster = null,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null,
    int level = 1)
  {
    TPS.RunTime.CreateBeObjectSuccessCallback objectSuccessCallback = callBack;
    TPS.RunTime.CreateBeObjectSuccessCallback callBack1 = objectSuccessCallback != null ? objectSuccessCallback + new TPS.RunTime.CreateBeObjectSuccessCallback(this.AddModBuff) : new TPS.RunTime.CreateBeObjectSuccessCallback(this.AddModBuff);
    AlliedUnit alliedAsync = this.CreateAlliedAsync(alliedLevelID, bornPos, rot, (BeUnit) Singleton<CharacterManager>.instance.Character, callBack1);
    if (this.towerSeqUnitDict == null)
      this.towerSeqUnitDict = new Dictionary<int, ItemData>();
    this.towerSeqUnitDict[alliedAsync.UID] = itemData;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      Vector3 eulerAngles = rot.eulerAngles;
      CS_CreateTower msg = new CS_CreateTower()
      {
        CreatorNetId = Singleton<RoomManagerDemo>.instance.myNetworkedId,
        AlliedEntityId = alliedLevelID,
        Pos = new v3()
        {
          X = bornPos.x,
          Y = bornPos.y,
          Z = bornPos.z
        },
        Rot = new v3()
        {
          X = eulerAngles.x,
          Y = eulerAngles.y,
          Z = eulerAngles.z
        },
        SeqId = itemData != null ? itemData.SeqID : 0
      };
      Dictionary<int, int> battleModBuffs = Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs(itemData, out Dictionary<int, int> _, FriendCampUnitType.Tower);
      // ISSUE: explicit non-virtual call
      if (battleModBuffs != null && (battleModBuffs.Count) > 0)
      {
        foreach (KeyValuePair<int, int> keyValuePair in battleModBuffs)
          msg.ModBuffLayer[keyValuePair.Key] = keyValuePair.Value;
      }
      RoomManagerDemo.SendActionSubMsg<CS_CreateTower>(msg);
    }
    return alliedAsync;
  }

  public bool GetTowerSeqID(int uid, out ItemData itemData)
  {
    itemData = (ItemData) null;
    Dictionary<int, ItemData> towerSeqUnitDict = this.towerSeqUnitDict;
    // ISSUE: explicit non-virtual call
    return towerSeqUnitDict != null && (towerSeqUnitDict.TryGetValue(uid, out itemData));
  }

  private void AddModBuff(BeObject beObject)
  {
    if (!(bool) (UnityEngine.Object) beObject || beObject.beUnit.Invalid())
      return;
    AlliedUnit beUnit = (AlliedUnit) beObject.beUnit;
    Dictionary<int, int> modData;
    Singleton<LevelManager>.instance.GetTowerModBuff(beUnit.AlliedLevelID, out modData);
    // ISSUE: explicit non-virtual call
    if (modData == null || (modData.Count) <= 0)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in modData)
      Singleton<BuffManager>.instance.AddBuff((IBuffTarget) beUnit, keyValuePair.Key, keyValuePair.Value);
  }

  protected override void LateUpdate(float timer)
  {
    this.Clean<AlliedUnit, AlliedManager>();
    base.LateUpdate(timer);
    this._surfaceGroup?.Update();
  }

  public AlliedUnit GetUnitByLevelID(int levelID, bool reverse = false)
  {
    return !reverse ? this.AllUnit.FirstOrDefault<AlliedUnit>((Func<AlliedUnit, bool>) (t => t.isReadyInit && !t.IsDead && t.AlliedLevelID == levelID)) : this.AllUnit.LastOrDefault<AlliedUnit>((Func<AlliedUnit, bool>) (t => t.isReadyInit && !t.IsDead && t.AlliedLevelID == levelID));
  }

  public AlliedUnit GetUnitByLevelID(int levelID, BeUnitQueryFilter filter)
  {
    if (filter.Reverse)
    {
      for (int index = this.AllUnit.Count - 1; index >= 0; --index)
      {
        AlliedUnit unit = this.AllUnit[index];
        if (unit.AlliedLevelID == levelID && filter.Matches((BeUnit) unit))
          return unit;
      }
    }
    else
    {
      foreach (AlliedUnit unit in this.AllUnit)
      {
        if (unit.AlliedLevelID == levelID && filter.Matches((BeUnit) unit))
          return unit;
      }
    }
    return (AlliedUnit) null;
  }

  public List<BeUnit> GetBeUnitListByLevelID(int excelID, bool ignoreDead = true)
  {
    List<BeUnit> unitListByLevelId = new List<BeUnit>();
    for (int index = 0; index < this.AllUnit.Count; ++index)
    {
      if (this.AllUnit[index].AlliedLevelID == excelID && ignoreDead & !this.AllUnit[index].IsDead)
        unitListByLevelId.Add((BeUnit) this.AllUnit[index]);
    }
    return unitListByLevelId;
  }

  public bool GetBeUnitListByLevelID(List<BeUnit> list, int levelID, BeUnitQueryFilter filter)
  {
    bool unitListByLevelId = false;
    foreach (AlliedUnit unit in this.AllUnit)
    {
      if (unit.AlliedLevelID == levelID && filter.Matches((BeUnit) unit))
      {
        list.Add((BeUnit) unit);
        unitListByLevelId = true;
      }
    }
    return unitListByLevelId;
  }

  public PetUnit GetValidPetUnit()
  {
    if (this.AllUnit == null || this.AllUnit.Count == 0)
      return (PetUnit) null;
    foreach (AlliedUnit alliedUnit in this.AllUnit)
    {
      if (alliedUnit is PetUnit validPetUnit && !validPetUnit.Invalid())
        return validPetUnit;
    }
    return (PetUnit) null;
  }

  protected override void Clear()
  {
    base.Clear();
    this.towerSeqUnitDict?.Clear();
  }
}
