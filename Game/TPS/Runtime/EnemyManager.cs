// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.CustomData;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UniRx.Async;
using Unity.Profiling;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EnemyManager : BeUnitManager<EnemyUnit, EnemyManager>, IUnitEnterOrExitRoom
{
  private const int RateWaitFrame = 2;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("EnemyManagerLateUpdate");
  private CustomStrategy _aiStrategy;
  private Dictionary<int, List<EnemyUnit>> _enemyunitsPreload;
  private Dictionary<Behaviour, float> _rateDict;
  private ScriptableObjectGroup<int, ExternalBehavior> _behavior = new ScriptableObjectGroup<int, ExternalBehavior>();
  private readonly ScriptableObjectGroup<int, EnemyAsset> _enemyAssetGroup = new ScriptableObjectGroup<int, EnemyAsset>();

  public void SetBeUnitRoomState(RoomBase room, bool visible)
  {
    if (room == null)
      return;
    foreach (EnemyUnit unit in this.AllUnit)
    {
      if (unit != null && !unit.Invalid() && !visible && unit.RoomBase != null && !this.IsIgnoreWhenRoomChange(unit))
        unit.SetBeUnitRoomState(room, false);
    }
  }

  private bool IsIgnoreWhenRoomChange(EnemyUnit unit)
  {
    if (unit.RoomBase.IsCrossRoomUnit((BeUnit) unit))
      return true;
    if (!unit.GetComp<StalkerComp>(out StalkerComp _))
      return false;
    unit.beObject.ChangeAIState(false);
    return true;
  }

  public override void Init()
  {
    base.Init();
    ConsiderationData.evaStrategy = (IEvaluationStrategy) new CustomStrategy();
    this._enemyunitsPreload = new Dictionary<int, List<EnemyUnit>>();
  }

  public override void UnInit()
  {
    base.UnInit();
    ConsiderationData.evaStrategy = (IEvaluationStrategy) null;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    this._rateDict = new Dictionary<Behaviour, float>(17);
    this.CalculateEnemyConsiderationRate().Forget();
    Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase, bool>("BackOrExitRoom", new Action<RoomBase, bool>(this.SetBeUnitRoomState));
  }

  protected override void OnExit()
  {
    base.OnExit();
    this._enemyAssetGroup?.Unload();
    this._rateDict?.Clear();
    this._enemyunitsPreload?.Clear();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase, bool>("BackOrExitRoom", new Action<RoomBase, bool>(this.SetBeUnitRoomState));
    this._behavior?.Unload();
  }

  protected override void RemoveAllUnit()
  {
    if (this.AllUnit == null)
      return;
    for (int index = this.AllUnit.Count - 1; index >= 0; --index)
      this.Remove(this.AllUnit[index]);
  }

  protected override void LateUpdate(float timer)
  {
    using (EnemyManager.s_PreparePerfMarker.Auto())
    {
      this.Clean<EnemyUnit, EnemyManager>(5);
      base.LateUpdate(timer);
      this._behavior?.Update();
      this._enemyAssetGroup?.Update();
    }
  }

  public EnemyUnit CreatUnit(int excelID) => this.Create<EnemyUnit>(excelID);

  public EnemyUnit PreLoadUnit(int excelID)
  {
    EnemyUnit enemyUnit = this.Create<EnemyUnit>(excelID);
    List<EnemyUnit> enemyUnitList1;
    if (this._enemyunitsPreload.TryGetValue(excelID, out enemyUnitList1))
    {
      enemyUnitList1.Add(enemyUnit);
    }
    else
    {
      List<EnemyUnit> enemyUnitList2 = new List<EnemyUnit>()
      {
        enemyUnit
      };
      this._enemyunitsPreload[excelID] = enemyUnitList2;
    }
    return enemyUnit;
  }

  protected override void AddUnit(EnemyUnit unit)
  {
    if (unit.ExcelID == EnvironmentManager.EnvironmentExcelID)
      return;
    base.AddUnit(unit);
  }

  public EnemyUnit CreateEnemyAsync(
    int id,
    Vector3 spawnerPos,
    bool isEliteEnemy = false,
    RoomBase roomBase = null,
    object userdata = null,
    CreateBeObjectSuccessCallback CallBack = null,
    int enemyLv = 1,
    bool visible = true,
    bool needAStarProjecting = true)
  {
    EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(id);
    if (enemyLevelSht == null)
    {
      LogManager.LogError($"[EnemyLevelSht] 找不到id : [{id}]");
      return (EnemyUnit) null;
    }
    EnemySht enemySht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemySht>(enemyLevelSht.EnemyID);
    if (enemySht == null)
    {
      LogManager.LogError($" [EnemyLevelSht] [EnemySht] 找不到id : [{enemyLevelSht.EnemyID}]");
      return (EnemyUnit) null;
    }
    isEliteEnemy = enemyLevelSht.EnmType == EnmType.Elite;
    if (id != EnvironmentManager.EnvironmentLevelID & needAStarProjecting)
      spawnerPos = EnemyManager.CheckSpawnerPos(spawnerPos, enemyLevelSht.Fly == 1);
    EnemyUnit enemyUnit = this.CreatUnit(enemySht.ID);
    enemyUnit.RoomBase = roomBase ?? Singleton<MapManager>.instance.activeRoom;
    enemyUnit.EnemyLevelID = id;
    if (isEliteEnemy)
      enemyUnit.AddFlag(AIFlag.Elite);
    else
      enemyUnit.RemoveFlag(AIFlag.Elite);
    enemyUnit.SuccessCallBack = (CreateBeObjectSuccessCallback) (beObject =>
    {
      CreateBeObjectSuccessCallback objectSuccessCallback = CallBack;
      if (objectSuccessCallback != null)
        objectSuccessCallback(beObject);
      enemyUnit.InternalSetVisible(enemyUnit.objectIsNull);
    });
    enemyUnit.BornPos = spawnerPos;
    enemyUnit.Userdata = userdata;
    enemyUnit.EmyLv = enemyLv;
    EntityExtension.ShowEnemy(enemySht.ID, enemyUnit);
    this.OnCreateEnemyBefore(spawnerPos, enemySht, enemyUnit, visible).Forget();
    return enemyUnit;
  }

  public static bool AssertEnemy(EnemyUnit beEnemy)
  {
    return beEnemy == null || beEnemy.IsDead || (UnityEngine.Object) beEnemy.beObject == (UnityEngine.Object) null || !beEnemy.beObject.gameObject.activeSelf || beEnemy.HasState(StateFlag.BInvisible);
  }

  public EnemyUnit GetUnitByLevelID(int levelID, bool reverse = false)
  {
    return !reverse ? this.AllUnit.FirstOrDefault<EnemyUnit>((Func<EnemyUnit, bool>) (t => t.isReadyInit && !t.IsDead && t.EnemyLevelID == levelID)) : this.AllUnit.LastOrDefault<EnemyUnit>((Func<EnemyUnit, bool>) (t => t.isReadyInit && !t.IsDead && t.EnemyLevelID == levelID));
  }

  public EnemyUnit GetUnitByLevelID(int levelID, BeUnitQueryFilter filter)
  {
    if (filter.Reverse)
    {
      for (int index = this.AllUnit.Count - 1; index >= 0; --index)
      {
        EnemyUnit unit = this.AllUnit[index];
        if (unit.EnemyLevelID == levelID && filter.Matches((BeUnit) unit))
          return unit;
      }
    }
    else
    {
      foreach (EnemyUnit unit in this.AllUnit)
      {
        if (unit.EnemyLevelID == levelID && filter.Matches((BeUnit) unit))
          return unit;
      }
    }
    return (EnemyUnit) null;
  }

  public List<BeUnit> GetBeUnitListByLevelID(int levelID, bool ignoreDead)
  {
    List<BeUnit> unitListByLevelId = new List<BeUnit>();
    for (int index = 0; index < this.AllUnit.Count; ++index)
    {
      if (this.AllUnit[index].EnemyLevelID == levelID && ignoreDead & !this.AllUnit[index].IsDead)
        unitListByLevelId.Add((BeUnit) this.AllUnit[index]);
    }
    return unitListByLevelId;
  }

  public bool GetBeUnitListByLevelID(List<BeUnit> list, int levelID, BeUnitQueryFilter filter)
  {
    bool unitListByLevelId = false;
    foreach (EnemyUnit unit in this.AllUnit)
    {
      if (unit.EnemyLevelID == levelID && filter.Matches((BeUnit) unit))
      {
        list.Add((BeUnit) unit);
        unitListByLevelId = true;
      }
    }
    return unitListByLevelId;
  }

  public bool GetBeUnitListByLevelID(List<BeUnit> beUnits, int levelID, bool ignoreDead = true)
  {
    return this.GetBeUnitListByLevelID(beUnits, levelID, new BeUnitQueryFilter()
    {
      IgnoreDead = ignoreDead
    });
  }

  public List<EnemyObject> EnemyCompanySeek(EnemyObject alpha, float maxRadius)
  {
    if ((UnityEngine.Object) alpha == (UnityEngine.Object) null)
      return (List<EnemyObject>) null;
    if (this.AllUnit.Count == 0)
      return (List<EnemyObject>) null;
    List<EnemyObject> enemyObjectList = new List<EnemyObject>();
    int id = alpha.beUnit.EnemySht.ID;
    Vector3 position = alpha.transform.position;
    foreach (EnemyUnit beEnemy in this.AllUnit)
    {
      if (!EnemyManager.AssertEnemy(beEnemy) && beEnemy.EnemySht.ID == id && !beEnemy.HasFlag(AIFlag.Alpha) && beEnemy.UID != alpha.beUnit.UID && (double) Vector3.Distance(beEnemy.beObject.GetNormalPointPos() + Vector3.up, position) <= (double) maxRadius)
        enemyObjectList.Add(beEnemy.beObject);
    }
    return enemyObjectList;
  }

  public BeObject DroneTryFindTarget(Vector3 originPos, float maxDistance, bool cameraLookPriority = false)
  {
    if (this.AllUnit.Count == 0)
      return (BeObject) null;
    float num1 = 0.0f;
    BeObject beObject1 = (BeObject) null;
    float num2 = 0.0f;
    BeObject beObject2 = (BeObject) null;
    foreach (EnemyUnit beEnemy in this.AllUnit)
    {
      if (!EnemyManager.AssertEnemy(beEnemy))
      {
        Vector3 vector3 = beEnemy.beObject.GetNormalPointPos() + Vector3.up;
        float distance = Vector3.Distance(vector3, originPos);
        if ((double) distance <= (double) maxDistance)
        {
          if (cameraLookPriority && Utility.IsPossiblyVisible(vector3))
          {
            float enemySeek = FormulaCalculate.GetEnemySeek((double) (int) beEnemy.GetAttrValue(AttributeType.Threat, AttributeStateType.Final, false), (double) distance, 0.0);
            if ((double) enemySeek > (double) num2)
            {
              num2 = enemySeek;
              beObject2 = (BeObject) beEnemy.beObject;
            }
          }
          if (!((UnityEngine.Object) beObject2 != (UnityEngine.Object) null))
          {
            float enemySeek = FormulaCalculate.GetEnemySeek((double) (int) beEnemy.GetAttrValue(AttributeType.Threat, AttributeStateType.Final, false), (double) distance, 0.0);
            if ((double) enemySeek > (double) num1)
            {
              num1 = enemySeek;
              beObject1 = (BeObject) beEnemy.beObject;
            }
          }
        }
      }
    }
    return cameraLookPriority && (UnityEngine.Object) beObject2 != (UnityEngine.Object) null ? beObject2 : beObject1;
  }

  public void ClearEnemies()
  {
    foreach (BaseUnit baseUnit in this.AllUnit)
      baseUnit.OnDestroy();
    this.AllUnit.Clear();
  }

  public void DoDieNoReward(Func<EnemyUnit, bool> filterAct = null)
  {
    foreach (EnemyUnit enemyUnit in this.AllUnit)
    {
      if (filterAct == null || !filterAct(enemyUnit))
        enemyUnit.NoTriggerDying();
    }
  }

  public float GetEnemyConsiderationRate(Behaviour behaviour)
  {
    float num;
    return this._rateDict == null || !this._rateDict.TryGetValue(behaviour, out num) ? 1f : num;
  }

  private async UniTaskVoid CalculateEnemyConsiderationRate()
  {
    EnemyManager enemyManager = this;
    while (!FightDataManager.FightIsEnd())
    {
      UniTask.SwitchToTaskPool();
      if (!LinqExtensions.IsNullOrEmpty<EnemyUnit>((IList<EnemyUnit>) enemyManager.AllUnit) && enemyManager._rateDict != null)
      {
        for (int index = 0; index < enemyManager.AllUnit.Count; ++index)
        {
          EnemyUnit enemyUnit = enemyManager.AllUnit[index];
          if (!enemyUnit.Invalid() && (bool) (UnityEngine.Object) enemyUnit.beObject.behaviorTree && enemyUnit.beObject.behaviorTree.enabled && (bool) (UnityEngine.Object) enemyUnit.beObject.ObjectConfig)
          {
            AnimationCurve rateCurve = enemyUnit.beObject.ObjectConfig.rateCurve;
            if (rateCurve != null)
            {
              Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
              if ((bool) (UnityEngine.Object) mainCamera && mainCamera.isActiveAndEnabled)
              {
                float magnitude = (mainCamera.transform.position - enemyUnit.beObject.transform.position).magnitude;
                float num = rateCurve.Evaluate(magnitude);
                enemyManager._rateDict[(Behaviour) enemyUnit.beObject.behaviorTree] = num;
              }
            }
          }
        }
      }
      int num1 = await UniTask.DelayFrame(2, cancellationToken: GameGlobalManager.Token.Token);
    }
  }

  private async UniTaskVoid OnCreateEnemyBefore(
    Vector3 spawnerPos,
    EnemySht enemySht,
    EnemyUnit enemyUnit,
    bool visible)
  {
    EnemyAsset enemyAsset = this.GetData(enemySht.ID);
    if ((UnityEngine.Object) enemyAsset == (UnityEngine.Object) null)
    {
      enemyAsset = await ResourceManager.LoadAssetsAsync<EnemyAsset>(AssetPathUtility.GetEnemyAssetPath(enemySht.ID));
      this.AddData(enemySht.ID, enemyAsset);
    }
    await EnemyManager._OnCreateEnemyBefore(spawnerPos, enemySht, enemyUnit, visible, enemyAsset);
  }

  private static async Task _OnCreateEnemyBefore(
    Vector3 spawnerPos,
    EnemySht enemySht,
    EnemyUnit enemyUnit,
    bool visible,
    EnemyAsset objectAsset)
  {
    int bornTime = objectAsset.bornTime;
    int showTime = objectAsset.showTime;
    if (visible)
    {
      if (objectAsset.bornAudio != 0)
        Singleton<AudioManager>.instance.PlayEnemySpawnVoice(objectAsset.bornAudio, enemySht.ID, (UnityEngine.Object) enemyUnit?.beObject != (UnityEngine.Object) null ? enemyUnit.beObject.gameObject : (GameObject) null);
      if (bornTime != -1)
      {
        await EffectTools.EnemyBornEffect(spawnerPos, enemySht, enemyUnit, objectAsset);
        enemyUnit.OnSpawning();
        enemyUnit.SetBeUnitRoomState(Singleton<MapManager>.instance.activeRoom, visible);
      }
      else
        enemyUnit.OnSpawning();
      if (showTime != -1)
        await EffectTools.EnemyWarningEffect(spawnerPos, enemySht, enemyUnit, objectAsset);
    }
    if (bornTime == -1)
      enemyUnit.SetBeUnitRoomState(Singleton<MapManager>.instance.activeRoom, visible);
    enemyUnit.OnBornAfter();
  }

  private static Vector3 CheckSpawnerPos(Vector3 spawnerPos, bool isFly)
  {
    if ((UnityEngine.Object) AstarPath.active != (UnityEngine.Object) null)
      spawnerPos = spawnerPos.AstarPosFixed(isFly);
    return spawnerPos;
  }

  public ExternalBehavior GetBehaviorData(int id) => this._behavior?.GetData(id);

  public void AddBehaviorData(int id, ExternalBehavior data) => this._behavior?.AddData(id, data);

  public EnemyAsset GetData(int id) => this._enemyAssetGroup?.GetData(id);

  public void AddData(int id, EnemyAsset data) => this._enemyAssetGroup?.AddData(id, data);
}
