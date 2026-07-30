// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RoomBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AtmosphericHeightFog;
using CODEROR.Scripts.Battle.Multiplayer;
using Frame.Render;
using GameFramework;
using MEC;
using MyInk;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Game;
using Pathfinding;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Level;
using TPS.RunTime.Quest;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityEngine;
using UnityGameFramework.Runtime;

using Path = System.IO.Path;

#nullable disable
namespace TPS.RunTime.Map;

public abstract class RoomBase
{
  public bool isStartRoom;
  public bool isEndRoom;
  private SpawnerSht entitySpawnerSht;
  private SpawnerSht trapSpawnerSht;
  private SpawnerSht interactionSpawnerSht;
  protected GateObject[] passGates;
  protected List<GameObject> _meshList;
  protected Transform gateGroup;
  private Transform spawnGroup;
  protected Transform passGroup;
  private List<Transform> gateGroupList;
  private int _credit;
  private readonly List<SpawnerBase> _spawners;
  private readonly List<SpawnerBase> _interactionSpawners;
  public RoomState passRoomState;
  private readonly Dictionary<int, EntityUnit> entityUnitDic;
  public NavGraph floorNavGraph;
  public NavGraph skyNavGraph;
  public List<MeshFilter> floorMeshList;
  public List<MeshFilter> skyMeshList;
  private CoroutineHandle entitySpanwerHandle;
  protected const string RoomRoot = "Root";
  public readonly NPCEventData NPCData;
  private SpawnerBase chestlingSpawner;
  private Entity _rootPick;
  private bool roomInitialEnd;
  private PrefabLightmapData[] _roomPrefabs;
  private PerformanceLevel[] _performanceLevel;
  private HeightFogGlobal _default;
  private CommonEntityData _loadFog;
  private readonly Dictionary<OnlyObjectType, GameObject> onlyObjectDic;

  public BaseObject roomObj { get; set; }

  public RoomSht roomSht { get; }

  public AreaCtrl areaCtrl { get; private set; }

  public Dictionary<DoorType, List<(GameObject, TransferDoorType)>> transferDoors { get; }

  public RoomState curRoomState { get; private set; }

  protected bool autoSpawner
  {
    get
    {
      RoomSht roomSht = this.roomSht;
      return roomSht == null || roomSht.DefaultAddSpawner != 1;
    }
  }

  public IEnemySpawner emySpawner { private set; get; }

  protected abstract void TriggerDoor(GateObject gateObject);

  public abstract List<int> GetRoomAllEnemyID();

  public abstract Dictionary<int, int> GetRoomEmyIDNum();

  public abstract int GetEnemySpawnCredit(SpawnerSht spawnerSht);

  public bool entitySpawnerEnd { get; private set; }

  public GameObject screenEfx { get; private set; }

  public SpawnerPerformerGroup performerGroup { get; private set; }

  public void Init(BaseObject roomRes) => this.roomObj = roomRes;

  public RoomBase(RoomSht sht, bool startRoom)
  {
    this.roomSht = sht;
    this.isStartRoom = startRoom;
    this.isEndRoom = false;
    this._spawners = new List<SpawnerBase>();
    this._interactionSpawners = new List<SpawnerBase>();
    this.transferDoors = new Dictionary<DoorType, List<(GameObject, TransferDoorType)>>();
    this.onlyObjectDic = new Dictionary<OnlyObjectType, GameObject>();
    this.entityUnitDic = new Dictionary<int, EntityUnit>();
    this.entitySpawnerEnd = false;
    this.NPCData = new NPCEventData();
    this.SetEntitySpawnerData();
    this.isEndRoom = Singleton<MapManager>.instance.IsEndRoom();
    this.floorMeshList = new List<MeshFilter>();
    this.skyMeshList = new List<MeshFilter>();
    this._meshList = new List<GameObject>();
  }

  protected void SetEntitySpawnerData()
  {
    if (this.roomSht.EntitySpawner > 0)
      this.entitySpawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(this.roomSht.EntitySpawner);
    if (this.roomSht.TrapSpawner > 0)
      this.trapSpawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(this.roomSht.TrapSpawner);
    if (this.roomSht.InteractionSpawner.IntArrayIsEmpty())
      return;
    this.interactionSpawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(this.roomSht.InteractionSpawner[0]);
  }

  protected GateObject[] GetGateObject()
  {
    if (!(bool) (UnityEngine.Object) this.passGroup)
      return (GateObject[]) null;
    GateObject[] gateObject1 = new GateObject[this.passGroup.childCount];
    for (int index = 0; index < this.passGroup.childCount; ++index)
    {
      GateObject gateObject2 = this.passGroup.GetChild(index).gameObject.SafeAddComponent<GateObject>();
      gateObject2.SetGateType(GateType.InvalidGate);
      gateObject2.Init(new Action<GateObject>(this.TriggerDoor));
      gateObject1[index] = gateObject2;
    }
    return gateObject1;
  }

  public async UniTask PreSetEnterRomeData(CharacterUnit beUnit)
  {
    RoomBase roomBase = this;
    if (beUnit == null)
      return;
    await roomBase.LoadRoomObjects();
    roomBase.SetRootObj();
    roomBase.ResetLightMap();
    GlobalEvent.AddEvent((Enum) GameSettingTag.Graphic, new EventHandle(roomBase.OnGraphicChange));
    roomBase.ApplyPerformanceLevel(QualityManager.SceneLevel);
    // ISSUE: explicit non-virtual call
    RoomSht roomSht = (roomBase.roomSht);
    if ((roomSht != null ? (roomSht.MainCameraFar > 0 ? 1 : 0) : 0) == 0 || !(bool) (UnityEngine.Object) Camera.main)
      return;
    // ISSUE: explicit non-virtual call
    Camera.main.farClipPlane = (float) (roomBase.roomSht).MainCameraFar;
  }

  private void OnGraphicChange(object[] args)
  {
    if (!(args[0] is SettingGraphicType.SceneLevel) || !(args[1] is GraphicsQualityType level))
      return;
    this.ApplyPerformanceLevel(level);
  }

  private async UniTask LoadRoomObjects()
  {
    await this.LoadRootPick();
    await this.LoadMeshAsync();
  }

  protected virtual void SetRootObj()
  {
    this.areaCtrl = this.roomObj.transform.GetComponentInChildren<AreaCtrl>();
    int num = (bool) (UnityEngine.Object) this.areaCtrl ? 1 : 0;
    this.gateGroupList = new List<Transform>();
    Transform transform = this.roomObj.transform.Find("Root/LevelPerformer");
    if ((bool) (UnityEngine.Object) transform)
    {
      this.performerGroup = transform.GetComponent<SpawnerPerformerGroup>();
      this.performerGroup.Init(this);
    }
    this.gateGroup = this.roomObj.transform.Find("Root/GateGroup");
    if ((UnityEngine.Object) this.gateGroup == (UnityEngine.Object) null)
    {
      LogManager.SpawnerLogError($"@策划 没有在房间{this.roomSht.ID} 中发现配置的GateGroup");
    }
    else
    {
      this.gateGroup.gameObject.CustomActive(true);
      for (int index = 0; index < this.gateGroup.childCount; ++index)
      {
        Transform child = this.gateGroup.GetChild(index);
        if (child.childCount <= 0)
        {
          LogManager.SpawnerLogError($"@策划 在房间{this.roomSht.ID} 中第{index}个GateGroup 没有配置门");
        }
        else
        {
          this.gateGroupList.Add(child);
          child.gameObject.CustomActive(false);
        }
      }
      if (this.gateGroupList.Count <= 1)
      {
        LogManager.SpawnerLogError($"@策划 没有在房间{this.roomSht.ID} 中GateGroup数量小于等于1是非法的,最少为2");
      }
      else
      {
        this.NPCData.Init(this.areaCtrl);
        this.spawnGroup = this.gateGroupList[0];
        this.passGroup = this.gateGroupList[1];
        this.passGroup.name = "PassDoorGroup";
        this.spawnGroup.name = "SpawnDoorGroup";
        this.passGroup.gameObject.CustomActive(true);
      }
    }
  }

  public void StartRoomLogic(CharacterUnit beUnit)
  {
    this.RoomSpawner();
    if ((bool) (UnityEngine.Object) this.spawnGroup)
    {
      Quaternion qua;
      Vector3 pos;
      this.GetSpawnerLocation(out qua, out pos, beUnit);
      this.SetCharacterPosAddEvent(pos, qua);
    }
    if (!Singleton<MapManager>.instance.bgmPlaying)
      return;
    int id = this.curRoomState == RoomState.Fighting ? this.roomSht.BattleSounds : this.roomSht.PeaceSounds;
    int index = this.curRoomState == RoomState.Fighting ? Singleton<MapManager>.GetInstance().m_BattleSoundsIndex : Singleton<MapManager>.GetInstance().m_PeaceSoundsIndex;
    Singleton<MapManager>.GetInstance().PlayerMusic(id, index);
  }

  private void GetSpawnerLocation(out Quaternion qua, out Vector3 pos, CharacterUnit chara)
  {
    qua = Quaternion.identity;
    pos = chara.beObject.transform.position;
    if (!(bool) (UnityEngine.Object) this.spawnGroup)
      return;
    Transform child = this.spawnGroup.GetChild(UnityEngine.Random.Range(0, this.spawnGroup.childCount));
    if ((UnityEngine.Object) child == (UnityEngine.Object) null)
      return;
    pos = child.TransformPoint(new Vector3(0.0f, 0.0f, 1.5f));
    UltimateCharacterLocomotion characterLocomotion = chara.beObject.CharacterLocomotion;
    if (!(bool) (UnityEngine.Object) characterLocomotion)
      return;
    qua = Quaternion.LookRotation(child.forward, -characterLocomotion.GravityDirection);
  }

  public virtual void CharacterExitRoom()
  {
    this.roomObj.Visible = false;
    this.NPCData?.CharacterBackOrExitRoom(false);
    this.ReleaseCurScreenEfx();
    this.PauseOrResumeSpawner(true);
    this.RmvGraph();
    GlobalEvent.RemoveEvent((Enum) GameSettingTag.Graphic, new EventHandle(this.OnGraphicChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int>("QuestSpawnInteraction", new Action<int, int, int, int>(this.ReceiveSpawnInteractionEvent));
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RoomBase, bool>("BackOrExitRoom", this, false);
  }

  private void PauseOrResumeSpawner(bool isPause)
  {
    this._spawners?.ForEach((Action<SpawnerBase>) (x =>
    {
      if (x == null)
        return;
      if (isPause)
      {
        if ((x.spawnerState & SpawnerState.AllSpawning) == (SpawnerState) 0)
          return;
        x.PauseSpawner();
      }
      else
      {
        if (x.spawnerState != SpawnerState.Pause)
          return;
        x.ResumeSpawner();
      }
    }));
  }

  protected virtual void SetCharacterPosAddEvent(Vector3 targetPos, Quaternion qua)
  {
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
    {
      if (characterUnit != null && !characterUnit.Invalid())
      {
        UltimateCharacterLocomotion characterLocomotion = characterUnit.beObject.CharacterLocomotion;
        if (!((UnityEngine.Object) characterLocomotion == (UnityEngine.Object) null))
          this.RefreshCharacterPosAndRot(characterLocomotion, targetPos, qua);
      }
    }
    this.roomObj.Visible = true;
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("QuestSwitchMesh", new Action<int, int>(this.ReceiveChangeMeshEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int>("QuestSpawnInteraction", new Action<int, int, int, int>(this.ReceiveSpawnInteractionEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestActivateInteractionGroup", new Action<int, int>(this.ReceiveOnActivateInteractionGroupEvent));
    Singleton<RoomManagerDemo>.instance.TeamInformationInit();
  }

  private async UniTask LoadRootPick()
  {
    if (this.roomSht.RootPick <= 0)
      return;
    this._rootPick = await EntityExtension.ShowCommonEntityAsync(this.roomSht.RootPick);
    Transform transform = this._rootPick.transform;
    transform.name = "Root";
    transform.SetParent(this.roomObj.transform);
    transform.localPosition = Vector3.zero;
    transform.localScale = Vector3.one;
  }

  public HeightFogGlobal DefaultFogGlobal
  {
    get
    {
      if ((UnityEngine.Object) this._default == (UnityEngine.Object) null)
        this._default = this.roomObj.GetComponentInChildren<HeightFogGlobal>();
      return this._default;
    }
  }

  public void RefreshFog(int resID)
  {
    if (resID == 0)
      return;
    if ((UnityEngine.Object) this._default == (UnityEngine.Object) null)
      this._default = this.roomObj.GetComponentInChildren<HeightFogGlobal>();
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
    {
      LogManager.LogError($"@策划 [RES_LOADERROR] ---> ID: {resID}");
    }
    else
    {
      if (this._loadFog != null)
        EntityExtension.HideCommonEntity(this._loadFog.Id);
      this._loadFog = EntityExtension.ShowCommonEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (fog =>
      {
        if (!((UnityEngine.Object) this._default != (UnityEngine.Object) null))
          return;
        ((Behaviour) this._default).enabled = false;
      }));
    }
  }

  public void ResetFog()
  {
    if (this._loadFog != null)
      EntityExtension.HideCommonEntity(this._loadFog.Id);
    if (!((UnityEngine.Object) this._default != (UnityEngine.Object) null))
      return;
    ((Behaviour) this._default).enabled = true;
  }

  public void CloseRoomFog()
  {
    if ((UnityEngine.Object) this.roomObj == (UnityEngine.Object) null)
      return;
    if (this._default == null)
      this._default = this.roomObj.GetComponentInChildren<HeightFogGlobal>();
    if ((bool) (UnityEngine.Object) this._default)
      ((Behaviour) this._default).enabled = false;
    if (this._loadFog == null || !((UnityEngine.Object) this._loadFog.BeObject != (UnityEngine.Object) null))
      return;
    this._loadFog.BeObject.CustomActive(false);
  }

  public void OpenRoomFog()
  {
    if ((bool) (UnityEngine.Object) this._default)
      ((Behaviour) this._default).enabled = true;
    if (this._loadFog == null || !((UnityEngine.Object) this._loadFog.BeObject != (UnityEngine.Object) null))
      return;
    this._loadFog.BeObject.CustomActive(true);
  }

  public void ResetLightMap()
  {
    if (GameEntry.Lua.BeAutoGuid() && Singleton<LevelManager>.instance.isInMainCity)
      return;
    this._roomPrefabs = this.roomObj.GetComponentsInChildren<PrefabLightmapData>(true);
    if (this._roomPrefabs == null)
      return;
    foreach (PrefabLightmapData roomPrefab in this._roomPrefabs)
      roomPrefab.ReActive();
  }

  public void ChangeSkyboxProperty(string propertyName, float value, float lerpTime)
  {
    if (LinqExtensions.IsNullOrEmpty<PrefabLightmapData>((IList<PrefabLightmapData>) this._roomPrefabs))
      return;
    LinqExtensions.ForEach<PrefabLightmapData>((IEnumerable<PrefabLightmapData>) this._roomPrefabs, (Action<PrefabLightmapData>) (x => x.ChangeSkyboxMatProperty(propertyName, value, lerpTime)));
  }

  private void ApplyPerformanceLevel(GraphicsQualityType level)
  {
    if ((UnityEngine.Object) this.roomObj == (UnityEngine.Object) null)
      return;
    if (this._performanceLevel == null)
      this._performanceLevel = this.roomObj.GetComponentsInChildren<PerformanceLevel>(true);
    if (this._performanceLevel == null)
      return;
    foreach (PerformanceLevel performanceLevel in this._performanceLevel)
      performanceLevel.SetActiveByLevel(level);
  }

  public bool TryGetRimColor(out Color rimColor)
  {
    PrefabLightmapData[] roomPrefabs = this._roomPrefabs;
    if ((roomPrefabs != null ? (roomPrefabs.Length != 0 ? 1 : 0) : 0) != 0)
    {
      for (int index = 0; index < this._roomPrefabs.Length; ++index)
      {
        if (this._roomPrefabs[index].CanBeActiveMapData())
        {
          rimColor = this._roomPrefabs[0].RimMcColor;
          return true;
        }
      }
    }
    rimColor = Color.black;
    return false;
  }

  private async UniTask LoadMeshAsync()
  {
    string resPath = "";
    int roomRes = Singleton<LevelManager>.instance.GetRoomRes(this.roomSht);
    System.Type graphType;
    if (!ResourceSheetMananger.GetPath(roomRes, ref resPath))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 LoadMesh Error.请确认@resID:{0}", roomRes));
      resPath = (string) null;
      graphType = (System.Type) null;
    }
    else if (string.IsNullOrEmpty(resPath))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 LoadMesh Error.请确认@resID:{0}", roomRes));
      resPath = (string) null;
      graphType = (System.Type) null;
    }
    else
    {
      graphType = this.GetGraphType();
      if (graphType == typeof (NavMeshGraph))
      {
        await this.LoadNavMesh(resPath, false);
        this.floorNavGraph = AstarPath.active.data.AddGraph(graphType);
        this.floorNavGraph.name = "FloorGraph";
        ((NavMeshGraph) this.floorNavGraph).sourceMesh = this.floorMeshList[0].sharedMesh;
        if (this.roomSht.AirNavmesh == 1)
        {
          await this.LoadNavMesh(resPath, true);
          this.skyNavGraph = AstarPath.active.data.AddGraph(graphType);
          this.skyNavGraph.name = "SkyNavGraph";
          ((NavMeshGraph) this.skyNavGraph).sourceMesh = this.skyMeshList[0].sharedMesh;
        }
      }
      else if (graphType == typeof (RecastGraph))
      {
        this.floorNavGraph = AstarPath.active.data.AddGraph(graphType);
        ((RecastGraph) this.floorNavGraph).SnapForceBoundsToScene();
      }
      AstarPath.active.Scan((NavGraph[]) null);
      AstarPath.active.logPathResults = (PathLog) 0;
      AstarPath.active.maxNearestNodeDistance = 20f;
      int num = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
      resPath = (string) null;
      graphType = (System.Type) null;
    }
  }

  private async UniTask LoadNavMesh(string resPath, bool isAir)
  {
    string withoutExtension = Path.GetFileNameWithoutExtension(resPath);
    string subName = withoutExtension.Substring(0, withoutExtension.Length - 2);
    int amount = isAir ? this.roomSht.MultipleAirNavmeshCount : this.roomSht.MultipleNavmeshAmount;
    List<MeshFilter> meshList = isAir ? this.skyMeshList : this.floorMeshList;
    string suffixName = isAir ? "NavmeshAir" : "Navmesh";
    ++amount;
    for (int i = 0; i < amount; ++i)
    {
      string meshName = i != 0 ? GameFramework.Utility.Text.Format<string, string, int>("Assets/ABResources/LevelDesign/Map/Navmesh/{0}_{1}_{2}.obj", subName, suffixName, i) : GameFramework.Utility.Text.Format<string, string>("Assets/ABResources/LevelDesign/Map/Navmesh/{0}_{1}.obj", subName, suffixName);
      GameObject gameObject = await ResourceManager.LoadAssetsAsync<GameObject>(meshName);
      if ((bool) (UnityEngine.Object) gameObject)
      {
        this._meshList.Add(gameObject);
        MeshFilter componentInChildren = gameObject.GetComponentInChildren<MeshFilter>();
        if ((bool) (UnityEngine.Object) componentInChildren)
          meshList.Add(componentInChildren);
      }
      else
        LogManager.LogError($"@策划 没有找到name={meshName} 的房间Navmesh");
      meshName = (string) null;
    }
    subName = (string) null;
    meshList = (List<MeshFilter>) null;
    suffixName = (string) null;
  }

  private System.Type GetGraphType() => typeof (NavMeshGraph);

  private void RefreshCharacterPosAndRot(
    UltimateCharacterLocomotion charLoc,
    Vector3 targetPos,
    Quaternion qua)
  {
    if (this.PosUseAStar() && (UnityEngine.Object) AstarPath.active != (UnityEngine.Object) null)
    {
      int layerMask = 1 << LayerManager.Default | 1 << LayerManager.MovingPlatform | 1 << LayerManager.Wall;
      NNInfo nearest = AstarPath.active.GetNearest(targetPos);
      GraphNode node = nearest.node;
      if ((node != null ? (node.Walkable ? 1 : 0) : 0) != 0)
        targetPos = nearest.position;
      RaycastHit hitInfo;
      if (Physics.Raycast(targetPos + Vector3.up * 2f, Vector3.down, out hitInfo, 5f, layerMask))
        targetPos = hitInfo.point;
    }
    charLoc.SetPositionAndRotation(targetPos, qua, false, false);
    SpeedChange ability = charLoc.GetAbility<SpeedChange>();
    charLoc.TryStartAbility((Ability) ability);
    charLoc.UpdateAbilityAnimatorParameters(true);
    charLoc.gameObject.CustomActive(true);
  }

  protected virtual bool PosUseAStar() => true;

  protected virtual void RoomSpawner()
  {
    this.TrashSpawner();
    this.TrapSpawner();
    this.InteractiveSpawner(this.interactionSpawnerSht, LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.roomSht.InteractionPool) ? 0 : this.roomSht.InteractionPool[0]);
    this.ChestlingInteractiveSpawner();
    this.entitySpawnerEnd = this._spawners.Count <= 0;
    if (this.entitySpawnerEnd)
      this.RoomEntitySpawnerEnd();
    else
      this.entitySpanwerHandle = Timing.CallDelayed(10f, (Action) (() => this.RoomEntitySpawnerEnd()));
  }

  private void RoomEntitySpawnerEnd()
  {
    this.entitySpawnerEnd = true;
    Timing.KillCoroutines(this.entitySpanwerHandle);
    QuestEvent.EntityPointFinish();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RoomBase>(nameof (RoomEntitySpawnerEnd), this);
  }

  public void EnemySpawner(
    SpawnerSht spawnerSht,
    EnemySetSht sht,
    int credit,
    int index = -1,
    int fixedLv = -1)
  {
    EmySpawnerData spawnerData = new EmySpawnerData(spawnerSht, (AreaCtrlInter) this.areaCtrl, this, credit, sht, Singleton<LevelManager>.instance.levelSht.LevelType, index, fixedLv);
    spawnerData.spawnerEndFun = new Action<SpawnerBase>(this.SpawnerEndCBFun);
    Singleton<RORSpawnManager>.instance.EntitySpawner((SpawnerDataBase) spawnerData, new Action<SpawnerBase>(this.EmySpawnerCallBack));
    if (!((UnityEngine.Object) this.areaCtrl == (UnityEngine.Object) null))
      return;
    LogManager.LogError($"AreaCtrl Is Null n_RoomID={this.roomSht.ID}");
  }

  private void EmySpawnerCallBack(SpawnerBase spawner)
  {
    if (spawner == null)
      return;
    this.emySpawner = (IEnemySpawner) spawner;
    this._spawners.Add(spawner);
  }

  public void EnemyGroupAssetSpawner(int index, int fixedLv)
  {
    Singleton<MapManager>.instance.GetRoomEmyGroupAsset(this.roomSht.ID, index, (Action<EnemyGroupAsset, int>) ((asset, resID) =>
    {
      if (!((UnityEngine.Object) asset != (UnityEngine.Object) null))
        return;
      Singleton<RORSpawnManager>.instance.EntitySpawner((SpawnerDataBase) new EnemyGroupAssetSpawnerData((SpawnerSht) null, (AreaCtrlInter) this.areaCtrl, this, resID, Singleton<LevelManager>.instance.levelSht.LevelType, fixedLv, index)
      {
        enemyGroupAsset = asset,
        spawnerEndFun = new Action<SpawnerBase>(this.SpawnerEndCBFun)
      }, new Action<SpawnerBase>(this.EmySpawnerCallBack));
    }));
  }

  protected void TrashSpawner()
  {
    if (this.entitySpawnerSht == null)
      return;
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    RoomSht roomSht = this.roomSht;
    if ((roomSht != null ? (roomSht.EntityPool > 0 ? 1 : 0) : 0) == 0)
      return;
    EntitySpawnerData spawnerData = new EntitySpawnerData(this.entitySpawnerSht, (AreaCtrlInter) this.areaCtrl, this, this.roomSht.EntityPool, levelSht.LevelType);
    spawnerData.spawnerEndFun = new Action<SpawnerBase>(this.SpawnerEndCBFun);
    Singleton<RORSpawnManager>.instance.EntitySpawner((SpawnerDataBase) spawnerData, (Action<SpawnerBase>) (spawner =>
    {
      if (spawner == null)
        return;
      this._spawners.Add(spawner);
    }));
  }

  private void TrapSpawner()
  {
    int index;
    if (this.trapSpawnerSht == null || !Singleton<MapManager>.instance.GetTrapIndex(out index))
      return;
    int poolID = this.roomSht.TrapPool[index];
    if (poolID <= 0)
      return;
    EntitySpawnerData spawnerData = new EntitySpawnerData(this.trapSpawnerSht, (AreaCtrlInter) this.areaCtrl, this, poolID, Singleton<LevelManager>.instance.levelSht.LevelType);
    spawnerData.spawnerEndFun = new Action<SpawnerBase>(this.SpawnerEndCBFun);
    Singleton<RORSpawnManager>.instance.EntitySpawner((SpawnerDataBase) spawnerData, (Action<SpawnerBase>) (spawner =>
    {
      if (spawner == null)
        return;
      this._spawners.Add(spawner);
    }));
  }

  private void InteractiveSpawner(SpawnerSht spawnerSht, int interPool)
  {
    if (spawnerSht == null)
      return;
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    if (interPool <= 0)
      return;
    InteractionSpawnerData spawnerData = new InteractionSpawnerData(spawnerSht, (AreaCtrlInter) this.areaCtrl, this, interPool, levelSht.LevelType);
    spawnerData.spawnerEndFun = new Action<SpawnerBase>(this.SpawnerEndCBFun);
    Singleton<RORSpawnManager>.instance.EntitySpawner((SpawnerDataBase) spawnerData, (Action<SpawnerBase>) (spawner =>
    {
      if (spawner == null)
        return;
      this._spawners.Add(spawner);
      this._interactionSpawners.Add(spawner);
    }));
  }

  private void ChestlingInteractiveSpawner()
  {
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    if (levelSht.Chestling != 1)
      return;
    LevelChestlingData levelChestlingData = Singleton<LevelManager>.instance.levelChestlingData;
    int maxChestling = levelChestlingData != null ? levelChestlingData.GetMaxChestling() : 0;
    if (maxChestling <= 0 || FightDataManager.chestlingHadSpawnerNum >= maxChestling)
      return;
    int chestlingSpawner = levelSht.ChestlingSpawner;
    int chestlingSpawnPool = levelSht.ChestlingSpawnPool;
    SpawnerSht sht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(chestlingSpawner);
    if (sht == null || chestlingSpawnPool <= 0)
    {
      LogManager.SpawnerLogError($"Chesting 关卡配置有问题 LevelID={levelSht.ID}, poolID={chestlingSpawnPool} ,spawnerID={chestlingSpawner}");
    }
    else
    {
      InteractionSpawnerData spawnerData = new InteractionSpawnerData(sht, (AreaCtrlInter) this.areaCtrl, this, chestlingSpawnPool, levelSht.LevelType);
      Singleton<RORSpawnManager>.instance.EntitySpawner((SpawnerDataBase) spawnerData, (Action<SpawnerBase>) (spawner =>
      {
        this.chestlingSpawner = spawner;
        if (this.chestlingSpawner == null)
          return;
        this._spawners.Add(this.chestlingSpawner);
      }));
      spawnerData.spawnerCBFun = new Action<BeObject>(this.ChestlingSpawnerCBFun);
    }
  }

  private void ChestlingSpawnerCBFun(BeObject beObject)
  {
    if (this.chestlingSpawner == null || !(beObject is InteractiveObject))
      return;
    LevelChestlingData levelChestlingData = Singleton<LevelManager>.instance.levelChestlingData;
    int maxChestling = levelChestlingData != null ? levelChestlingData.GetMaxChestling() : 0;
    ++FightDataManager.chestlingHadSpawnerNum;
    if (FightDataManager.chestlingHadSpawnerNum < maxChestling)
      return;
    Singleton<RORSpawnManager>.instance.EndSpawner(this.chestlingSpawner);
  }

  private void SpawnerEndCBFun(SpawnerBase spawner)
  {
    if (this.entitySpawnerEnd)
      return;
    SpawnerBase spawnerBase1 = this._spawners.Find((Predicate<SpawnerBase>) (x =>
    {
      int? id = x.m_spawnerData.spawnerSht?.ID;
      SpawnerSht trapSpawnerSht = this.trapSpawnerSht;
      int num = trapSpawnerSht != null ? trapSpawnerSht.ID : -1;
      return (id ?? default) == num & id.HasValue;
    }));
    SpawnerBase spawnerBase2 = this._spawners.Find((Predicate<SpawnerBase>) (x =>
    {
      int? id = x.m_spawnerData.spawnerSht?.ID;
      SpawnerSht entitySpawnerSht = this.entitySpawnerSht;
      int num = entitySpawnerSht != null ? entitySpawnerSht.ID : -1;
      return (id ?? default) == num & id.HasValue;
    }));
    SpawnerBase spawnerBase3 = this._spawners.Find((Predicate<SpawnerBase>) (x =>
    {
      int? id = x.m_spawnerData.spawnerSht?.ID;
      SpawnerSht interactionSpawnerSht = this.interactionSpawnerSht;
      int num = interactionSpawnerSht != null ? interactionSpawnerSht.ID : -1;
      return (id ?? default) == num & id.HasValue;
    }));
    if ((spawnerBase1 != null && spawnerBase1.spawnerState != SpawnerState.End || spawnerBase2 != null && spawnerBase2.spawnerState != SpawnerState.End ? 0 : (spawnerBase3 == null ? 1 : (spawnerBase3.spawnerState == SpawnerState.End ? 1 : 0))) == 0)
      return;
    this.RoomEntitySpawnerEnd();
  }

  public virtual void CleanUpRoom()
  {
    this.RmvGraph();
    this.chestlingSpawner?.Dispose();
    this.chestlingSpawner = (SpawnerBase) null;
    if (!LinqExtensions.IsNullOrEmpty<SpawnerBase>((IList<SpawnerBase>) this._spawners))
    {
      foreach (SpawnerBase spawner in this._spawners)
        spawner?.Dispose();
    }
    this._spawners?.Clear();
    this._interactionSpawners?.Clear();
    if (this.entityUnitDic != null)
    {
      foreach (KeyValuePair<int, EntityUnit> keyValuePair in this.entityUnitDic)
      {
        if (keyValuePair.Value != null)
        {
          if (keyValuePair.Value?.EntitySht?.EntityFlag != null)
          {
            EntityUnit entityUnit = keyValuePair.Value;
            if ((entityUnit != null ? (entityUnit.HasEntityTag(EntityTag.Eternal) ? 1 : 0) : 0) != 0)
              continue;
          }
          keyValuePair.Value.needDestroy = true;
        }
      }
      this.entityUnitDic.Clear();
    }
    PrefabLightmapData[] roomPrefabs = this._roomPrefabs;
    if ((roomPrefabs != null ? (roomPrefabs.Length != 0 ? 1 : 0) : 0) != 0)
    {
      for (int index = 0; index < this._roomPrefabs.Length; ++index)
        this._roomPrefabs[index].UnInit();
      this._roomPrefabs = (PrefabLightmapData[]) null;
    }
    this.transferDoors?.Clear();
    this.onlyObjectDic?.Clear();
    this.NPCData?.Dispose();
    if (this._meshList != null)
    {
      foreach (object mesh in this._meshList)
        GameEntry.Resource.UnloadAsset(mesh);
      this._meshList?.Clear();
      this._meshList = (List<GameObject>) null;
    }
    this.floorMeshList?.Clear();
    this.floorMeshList = (List<MeshFilter>) null;
    this.skyMeshList?.Clear();
    this.skyMeshList = (List<MeshFilter>) null;
    if ((bool) (UnityEngine.Object) this.performerGroup)
    {
      this.performerGroup.Dispose();
      this.performerGroup = (SpawnerPerformerGroup) null;
    }
    if ((UnityEngine.Object) this._rootPick != (UnityEngine.Object) null)
    {
      EntityExtension.HideCommonEntity(this._rootPick.Id);
      this._rootPick = (Entity) null;
    }
    if ((UnityEngine.Object) this.roomObj != (UnityEngine.Object) null)
    {
      EntityExtension.HideCommonEntity(this.roomObj);
      this.roomObj = (BaseObject) null;
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestSwitchMesh", new Action<int, int>(this.ReceiveChangeMeshEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int>("QuestSpawnInteraction", new Action<int, int, int, int>(this.ReceiveSpawnInteractionEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestActivateInteractionGroup", new Action<int, int>(this.ReceiveOnActivateInteractionGroupEvent));
  }

  private void RmvGraph()
  {
    AStarExtension.Reset();
    if (!((UnityEngine.Object) AstarPath.active != (UnityEngine.Object) null) || AstarPath.active.data == null)
      return;
    if (this.floorNavGraph != null)
    {
      AstarPath.active.data.RemoveGraph(this.floorNavGraph);
      this.floorNavGraph = (NavGraph) null;
    }
    if (this.skyNavGraph == null)
      return;
    AstarPath.active.data.RemoveGraph(this.skyNavGraph);
    this.skyNavGraph = (NavGraph) null;
  }

  private void AddGraph()
  {
    if (!((UnityEngine.Object) AstarPath.active != (UnityEngine.Object) null) || AstarPath.active.data == null)
      return;
    System.Type graphType = this.GetGraphType();
    if (graphType == typeof (NavMeshGraph))
    {
      if (!LinqExtensions.IsNullOrEmpty<MeshFilter>((IList<MeshFilter>) this.floorMeshList) && (UnityEngine.Object) this.floorMeshList[0] != (UnityEngine.Object) null)
      {
        this.floorNavGraph = AstarPath.active.data.AddGraph(graphType);
        this.floorNavGraph.name = "FloorGraph";
        ((NavMeshGraph) this.floorNavGraph).sourceMesh = this.floorMeshList[0].sharedMesh;
      }
      if (this.roomSht.AirNavmesh == 1 && !LinqExtensions.IsNullOrEmpty<MeshFilter>((IList<MeshFilter>) this.skyMeshList))
      {
        this.skyNavGraph = AstarPath.active.data.AddGraph(graphType);
        this.skyNavGraph.name = "SkyNavGraph";
        ((NavMeshGraph) this.skyNavGraph).sourceMesh = this.skyMeshList[0].sharedMesh;
      }
    }
    AstarPath.active.Scan((NavGraph[]) null);
  }

  public EntityUnit SpanwerEntityByPos(EntitySht entitySht, Vector3 pos, Action<BeObject> callBack)
  {
    return Singleton<EntityManager>.GetInstance().CreateEntityAsync(entitySht.ID, pos, Quaternion.identity, callBack: (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
    {
      Action<BeObject> action = callBack;
      if (action == null)
        return;
      action(beObject);
    }));
  }

  public void RegisterEntity(EntityUnit entityUnit)
  {
    if (entityUnit == null || this.entityUnitDic.ContainsKey(entityUnit.UID))
      return;
    entityUnit.RoomBase = this;
    this.entityUnitDic[entityUnit.UID] = entityUnit;
  }

  public bool SpawnersIsClear()
  {
    if (this.roomSht.RoomType != RoomType.Battle)
      return false;
    List<SpawnerBase> all = this._spawners.FindAll((Predicate<SpawnerBase>) (spa => spa != null && spa.m_spawnerData.spawnerType == TPS.Spawner.SpawnerType.EnemySpawner));
    if (all.Count <= 0)
      return false;
    for (int index = 0; index < all.Count; ++index)
    {
      if (!all[index].IsClearAllEntityByState())
        return false;
    }
    return true;
  }

  public bool SpawnersIsWavePause()
  {
    if (this.roomSht.RoomType != RoomType.Battle)
      return false;
    List<SpawnerBase> all = this._spawners.FindAll((Predicate<SpawnerBase>) (spa => spa != null && spa.m_spawnerData.spawnerType == TPS.Spawner.SpawnerType.EnemySpawner && !spa.IgnoreClearState));
    if (all.Count <= 0)
      return false;
    for (int index = 0; index < all.Count; ++index)
    {
      if (all[index] is IEnemySpawner enemySpawner)
      {
        if (!enemySpawner.EmyClearWithWaveWait())
          return false;
      }
      else
        LogManager.LogError("Not is RoREmySpawenr");
    }
    return true;
  }

  public bool SpawnersEmyIsClear()
  {
    if (this.roomSht.RoomType != RoomType.Battle)
      return false;
    List<SpawnerBase> all = this._spawners.FindAll((Predicate<SpawnerBase>) (spa => spa != null && spa.m_spawnerData.spawnerType == TPS.Spawner.SpawnerType.EnemySpawner));
    if (all.Count <= 0)
      return false;
    for (int index = 0; index < all.Count; ++index)
    {
      if (!all[index].CurrentEntityClear())
        return false;
    }
    return true;
  }

  public int GetEmyDestroyCount()
  {
    if (this.roomSht.RoomType != RoomType.Battle)
      return 0;
    List<SpawnerBase> all = this._spawners.FindAll((Predicate<SpawnerBase>) (spa => spa != null && spa.m_spawnerData.spawnerType == TPS.Spawner.SpawnerType.EnemySpawner));
    if (all.Count <= 0)
      return 0;
    int emyDestroyCount = 0;
    for (int index = 0; index < all.Count; ++index)
      emyDestroyCount += all[index].HadDestroyObjCount;
    return emyDestroyCount;
  }

  public virtual void SetRoomState(RoomState state)
  {
    this.curRoomState = state;
    if (state != RoomState.FightEnd && (FightDataManager.HappenedState & GameState.CutPlayEnd) != GameState.Null)
    {
      if (GameEntry.Procedure.CurrentProcedure is ProcedureBattle)
      {
        int id = this.curRoomState == RoomState.Fighting ? this.roomSht.BattleSounds : this.roomSht.PeaceSounds;
        int index = this.curRoomState == RoomState.Fighting ? Singleton<MapManager>.GetInstance().m_BattleSoundsIndex : Singleton<MapManager>.GetInstance().m_PeaceSoundsIndex;
        Singleton<MapManager>.GetInstance().PlayerMusic(id, index);
      }
      if (this.curRoomState != RoomState.Fighting)
        Singleton<RORSpawnManager>.GetInstance().ResetEnemySpawnListenerStatus();
      else if (!MonoSingleton<DialogueManager>.GetInstance().GetIsPlaying())
        Singleton<RORSpawnManager>.GetInstance().PlayEnemySpawnListenerStatus();
    }
    else if (state == RoomState.FightEnd && (FightDataManager.HappenedState & GameState.CutPlayEnd) != GameState.Null)
      Singleton<MapManager>.GetInstance().PlayerMusic(this.roomSht.PeaceSounds, Singleton<MapManager>.GetInstance().m_PeaceSoundsIndex);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RoomBase>("UIRoomStateEvent", this);
  }

  protected void DispatchFightEndEvent()
  {
    if (this.roomSht.RoomType != RoomType.Battle)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RoomBase>("RoomEnemyClear", this);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this, "RoomEnemyClear");
    QuestEvent.SpawnerClear();
  }

  protected void ShowOrHideGates(bool isShow)
  {
    if (LinqExtensions.IsNullOrEmpty<GateObject>((IList<GateObject>) this.passGates))
      return;
    foreach (GateObject passGate in this.passGates)
    {
      if (!isShow || passGate.isValid)
        passGate.ShowOrHideGate(isShow);
    }
  }

  public List<Transform> GetPassDoors()
  {
    if ((UnityEngine.Object) this.passGroup == (UnityEngine.Object) null)
      return (List<Transform>) null;
    List<Transform> passDoors = new List<Transform>();
    for (int index = 0; index < this.passGroup.childCount; ++index)
    {
      if (this.passGates[index].isValid)
        passDoors.Add(this.passGroup.GetChild(index));
    }
    return passDoors;
  }

  public void RegisterTransferDoor(
    DoorType doorType,
    GameObject doorObj,
    TransferDoorType transferDoorType)
  {
    if ((UnityEngine.Object) doorObj == (UnityEngine.Object) null)
      return;
    if (doorType <= DoorType.Null || doorType >= DoorType.MaxCount)
    {
      LogManager.LogError($"DoorType Is InValid Type={doorType}");
    }
    else
    {
      List<(GameObject, TransferDoorType)> valueTupleList;
      if (this.transferDoors.TryGetValue(doorType, out valueTupleList))
      {
        if (valueTupleList.Exists((Predicate<(GameObject, TransferDoorType)>) (x => x.Item1.Equals((object) doorObj))))
          return;
        valueTupleList.Add((doorObj, transferDoorType));
      }
      else
        this.transferDoors[doorType] = new List<(GameObject, TransferDoorType)>()
        {
          (doorObj, transferDoorType)
        };
    }
  }

  public GameObject GetTransferDoor(DoorType doorType, GameObject filterDoorObj)
  {
    List<(GameObject, TransferDoorType)> tupleList;
    return !this.transferDoors.TryGetValue(doorType, out tupleList) ? (GameObject) null : tupleList.Find((Predicate<(GameObject, TransferDoorType)>) (x => !x.Item1.Equals((object) filterDoorObj) && (x.Item2 & TransferDoorType.EndType) != 0)).Item1;
  }

  public void StopEmySpawner(bool clearAllEmy)
  {
    if (LinqExtensions.IsNullOrEmpty<SpawnerBase>((IList<SpawnerBase>) this._spawners))
      return;
    List<SpawnerBase> all = this._spawners.FindAll((Predicate<SpawnerBase>) (spa => spa != null && spa.m_spawnerData.spawnerType == TPS.Spawner.SpawnerType.EnemySpawner));
    if (all.Count <= 0)
      return;
    for (int index = 0; index < all.Count; ++index)
      Singleton<RORSpawnManager>.instance.EndSpawner(all[index]);
    if (!clearAllEmy)
      return;
    Singleton<EnemyManager>.instance.ClearEnemies();
  }

  public void SetRoomScreenEfx(int resID)
  {
    Camera camera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (UnityEngine.Object) camera)
      camera = Camera.main;
    if (!(bool) (UnityEngine.Object) camera)
    {
      LogManager.LogError("Dont Find Camera.main");
    }
    else
    {
      if ((bool) (UnityEngine.Object) this.screenEfx)
      {
        EffectObject component = this.screenEfx.GetComponent<EffectObject>();
        if ((bool) (UnityEngine.Object) component && component.ExcelID == resID)
          return;
      }
      Singleton<EffectManager>.instance.CreateEffectByIDAsync(new EffectCompose()
      {
        ExcelID = resID,
        Position = Vector3.zero,
        Scale = Vector3.one,
        Independent = true,
        ForceFollow = false,
        Parent = camera.gameObject,
        ForceFollowObject = (GameObject) null,
        PosOffset = Vector3.zero,
        DurationTime = -1f,
        FollowRotation = false,
        OriginalCreator = (BeUnit) null,
        SMR = (SkinnedMeshRenderer) null
      }, (LoadSuccessesNextFrameCallBack) (effectObj =>
      {
        if (!(bool) (UnityEngine.Object) effectObj)
        {
          LogManager.LogError($"加载特效失败 res={resID}");
        }
        else
        {
          this.ReleaseCurScreenEfx();
          this.screenEfx = effectObj.gameObject;
          effectObj.transform.SetParent(camera.transform);
          effectObj.transform.localPosition = Vector3.zero;
        }
      }));
    }
  }

  public void SetRoomScreenEfx(GameObject efxObj)
  {
    if ((UnityEngine.Object) efxObj == (UnityEngine.Object) null)
      return;
    this.ReleaseCurScreenEfx();
    this.screenEfx = efxObj;
    Camera camera = Singleton<CameraManager>.instance.MainCamera;
    if (!(bool) (UnityEngine.Object) camera)
      camera = Camera.main;
    if (!(bool) (UnityEngine.Object) camera)
    {
      LogManager.LogError("Dont Find Camera.main");
    }
    else
    {
      efxObj.transform.SetParent(camera.transform);
      efxObj.transform.localPosition = Vector3.zero;
    }
  }

  private void ReleaseCurScreenEfx()
  {
    if ((bool) (UnityEngine.Object) this.screenEfx)
    {
      EffectObject component = this.screenEfx.GetComponent<EffectObject>();
      component.gameObject.CustomActive(false);
      if (!(bool) (UnityEngine.Object) component || component.ExcelID <= 0)
        UnityEngine.Object.Destroy((UnityEngine.Object) this.screenEfx.gameObject);
      else
        component.OnObjectRecycle();
    }
    this.screenEfx = (GameObject) null;
  }

  public void RegisterOnlyObject(OnlyObjectType objType, GameObject onlyObj)
  {
    if ((UnityEngine.Object) onlyObj == (UnityEngine.Object) null)
      return;
    if (objType <= OnlyObjectType.Null || objType >= OnlyObjectType.MaxCount)
    {
      LogManager.LogError($"OnlyObjectType Is InValid Type={objType}");
    }
    else
    {
      GameObject gameObject;
      if (this.onlyObjectDic.TryGetValue(objType, out gameObject) && (UnityEngine.Object) gameObject != (UnityEngine.Object) null)
        LogManager.LogError($"@策划 OnlyObjectDic 里已经注册了{objType},不是场景里唯一物体,检查物体");
      else
        this.onlyObjectDic[objType] = onlyObj;
    }
  }

  public GameObject GetOnlyObject(OnlyObjectType objType)
  {
    GameObject gameObject;
    return !this.onlyObjectDic.TryGetValue(objType, out gameObject) ? (GameObject) null : gameObject;
  }

  private void ReceiveSpawnInteractionEvent(int val1, int val2, int val3, int val4)
  {
    if (val1 > 0 && val3 > 0)
    {
      SpawnerSht spawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(val1);
      if (spawnerSht == null)
      {
        LogManager.LogError($"@策划 没有 id={val1}的SpawnerSht");
        return;
      }
      this.InteractiveSpawner(spawnerSht, val3);
    }
    if (val2 <= 0 || val4 <= 0)
      return;
    SpawnerSht spawnerSht1 = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(val2);
    if (spawnerSht1 == null)
      LogManager.LogError($"@策划 没有 id={val2}的SpawnerSht");
    else
      this.InteractiveSpawner(spawnerSht1, val4);
  }

  private void ReceiveOnActivateInteractionGroupEvent(int val1, int val2)
  {
    if (this.roomSht.InteractionSpawner == null || this.roomSht.InteractionPool == null || val1 >= this.roomSht.InteractionSpawner.Length || val1 >= this.roomSht.InteractionPool.Length)
      return;
    if (val2 == 0)
      this._interactionSpawners.ForEach((Action<SpawnerBase>) (x => Singleton<RORSpawnManager>.instance.EndSpawner(x)));
    if (Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(this.roomSht.InteractionSpawner[val1]) == null)
      LogManager.LogError($"@策划 没有 id={this.roomSht.InteractionSpawner[val1]}的SpawnerSht");
    else
      this.InteractiveSpawner(this.interactionSpawnerSht, LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.roomSht.InteractionPool) ? 0 : this.roomSht.InteractionPool[0]);
  }

  private void ReceiveChangeMeshEvent(int val1, int val2)
  {
    bool flag = val1 == 1;
    List<MeshFilter> meshFilterList = flag ? this.skyMeshList : this.floorMeshList;
    if (val2 < 0 || val2 > meshFilterList.Count - 1)
    {
      LogManager.LogError($"@策划 房间={this.roomSht?.ID},不能切换索引为{val2}的Mesh。 allMesh={meshFilterList?.Count}");
    }
    else
    {
      MeshFilter meshFilter = meshFilterList[val2];
      NavGraph navGraph = flag ? this.skyNavGraph : this.floorNavGraph;
      Mesh sourceMesh = ((NavMeshGraph) navGraph).sourceMesh;
      if (meshFilter.sharedMesh.Equals((object) sourceMesh))
        return;
      ((NavMeshGraph) navGraph).sourceMesh = meshFilter.sharedMesh;
      navGraph.Scan();
    }
  }

  public void GetEnemyLv(EnmType emyType, ref int lv)
  {
    int[] enemyLevel = this.roomSht.EnemyLevel;
    if (enemyLevel.IntArrayIsEmpty())
      return;
    int index = Util.ClamArrayIndex((int) (emyType - 1), enemyLevel.Length);
    lv = enemyLevel[index];
  }

  public async UniTask PerformerGroupLoad()
  {
    if (!(bool) (UnityEngine.Object) this.performerGroup)
      return;
    await this.performerGroup.LoadEntity((Action) null);
  }

  public bool IsCrossRoomUnit(BeUnit beUnit)
  {
    return (UnityEngine.Object) this.performerGroup != (UnityEngine.Object) null && this.performerGroup.UnitIsCrossRoom(beUnit);
  }
}
