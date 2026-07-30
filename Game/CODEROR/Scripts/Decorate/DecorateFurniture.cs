// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.DecorateFurniture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace.FOptimizing;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.Utility;
using UnityEngine;



#nullable disable
namespace CODEROR.Scripts.Decorate;

[RequireComponent(typeof (BoxCollider), typeof (Rigidbody))]
public class DecorateFurniture : MonoBehaviour
{
  private GameObject _gameGridDetection;
  private GameObject _gridRect;
  private MeshRenderer _gridRenderer;
  private const float GridSize = 0.25f;
  private const float ColliderThickness = 0.01f;
  private List<Vector3> _gridPointGroups;
  private float _gridRadius = 0.125f;
  private List<BoxCollider> _boxColliders;
  public long followId;
  [HideInInspector]
  public string ShelfBoxName;
  [Header("家具类型")]
  public DecorateType furnitureType;
  [Header("底部中心点")]
  public Vector3 bornPos = Vector3.zero;
  [Header("横轴宽度")]
  public float gridWidth = 0.5f;
  [Header("纵轴高度")]
  public float gridHeight = 0.5f;
  [Header("特殊摆放类型")]
  public DecorateSpecialType specialType;
  [Header("容器容纳类型")]
  public DecorateContainerType containerType;
  public int containerShape;
  public Vector3 containerCenter = new Vector3(0.0f, 0.0f, 0.0f);
  public Vector2 containerSize = new Vector2(5f, 5f);
  public float containerRadius = 2f;
  public List<DecorateFurniture.DecorateShelfInfo> shelfInfos = new List<DecorateFurniture.DecorateShelfInfo>();
  public List<DecorateFurniture.DecorateTimeEffect> timeEffects = new List<DecorateFurniture.DecorateTimeEffect>();
  [HideInInspector]
  public long DeviceUId;
  [HideInInspector]
  public bool IsBlueprint;
  private int _furnitureID;
  private int _id;
  private InteractiveUnit _beUnit;
  private bool _isDeviceStop;
  [HideInInspector]
  public string stopAudio;
  private Vector3 _lastPos;
  private Quaternion _lastRot;
  private BoxCollider _boxCollider;
  private List<string> _furnitureNames;
  [HideInInspector]
  public int CurRoomID;
  private float _distance = 3f;
  private bool _isFollowTime;
  private Vector3[] changePoints;
  private SpriteRenderer ShowGreenGrid;
  private SpriteRenderer ShowRedGrid;
  private readonly int _rotValue = 90;
  private Vector3 _rot;
  protected LayerMask _layerFlag = (LayerMask) (1 << LayerManager.InteractiveObject | 1 << LayerManager.Character | 1 << LayerManager.Neutral | 1 << LayerManager.MiniMap_Door | 1 << LayerManager.AirWall);
  private Renderer[] _meshRenderers;
  private MaterialPropertyBlock[] _materialBlocks;
  private bool _isRed;
  private bool _isColorInit;
  private DecorateMatController _decorateMatController;
  private List<Material[]> _firstMaterials;
  private float _firstAngle;
  private bool _hasTimeEffect;
  private int _frame;
  private int _curEffIndex;
  private Dictionary<int, (Renderer r, int index)> _effDict;

  public void SetFirstRot() => this.Util_SetFirstRot();

  public void SetFirstRotation() => this.Util_SetFirstRotation();

  public void SetLodActive(bool active) => this.Util_SetLodActive(active);

  public void SetActiveGhostMat(bool active) => this.Util_SetActiveGhostMat(active);

  public void ClearInfo() => this.Util_ClearInfo();

  public void MeshColorIsRed(bool isRed, bool isSelect = false)
  {
    this.Util_MeshColorIsRed(isRed, isSelect);
  }

  public bool IsAlreadyDecorated() => this.Core_IsAlreadyDecorated();

  private void Start() => this.Core_Start();

  private void OnEnable() => this.Core_OnEnable();

  private void OnDisable() => this.Core_OnDisable();

  private void OnDestroy() => this.Core_OnDestroy();

  private void Update() => this.Core_Update();

  public void GetAlreadyDecorated() => this.Core_GetAlreadyDecorated();

  public FurnitureItem GetFurnitureInfo() => this.Core_GetFurnitureInfo();

  public bool HasBarrier() => this.Core_HasBarrier();

  public void InitFurniture() => this.Core_InitFurniture();

  public bool IsDecorate() => this.Core_IsDecorate();

  public void SetActiveGreen(bool active, string containerName = "")
  {
    this.Core_SetActiveGreen(active, containerName);
  }

  public void SetActiveInfo(bool active) => this.Core_SetActiveInfo(active);

  public void UpdateGridPosition(Vector3 pos) => this.Core_UpdateGridPosition(pos);

  public void UpdatePosition(Transform detectCamera) => this.Core_UpdatePosition(detectCamera);

  public void StartFurniture() => this.Core_StartFurniture();

  public void ResetDecoratePos() => this.Core_ResetDecoratePos();

  public void SetRotation(float rot) => this.Grid_SetRotation(rot);

  private void OnTriggerEnter(Collider other) => this.Grid_OnTriggerEnter(other);

  private void OnTriggerExit(Collider other) => this.Grid_OnTriggerExit(other);

  public Vector3 BoxSize() => this.Grid_BoxSize();

  public Vector3 GetForward() => this.Grid_GetForward();

  public bool HasGrid() => this.Grid_HasGrid();

  private void OnDrawGizmos() => this.Grid_OnDrawGizmos();

  public void SetPlacementMode(bool isFreePlacement)
  {
    this.Container_SetPlacementMode(isFreePlacement);
  }

  public void RefreshConType(DecorateFurniture furniture, bool isActive)
  {
    this.Container_RefreshConType(furniture, isActive);
  }

  public Vector3 GetDeskTopPos(Vector3 pos, Vector3[] points = null)
  {
    return this.Container_GetDeskTopPos(pos, points);
  }

  public Vector3 GetShelfPos(Vector3 pos, BoxCollider boxCol)
  {
    return this.Container_GetShelfPos(pos, boxCol);
  }

  public Vector3 GetContainerCenter() => this.Container_GetContainerCenter();

  public void RefreshFollow(DecorateFurniture furniture, int type)
  {
    this.Container_RefreshFollow(furniture, type);
  }

  public void SetFollowId() => this.Container_SetFollowId();

  public void InitContainer()
  {
    GridDecorateManager instance = GridDecorateManager.Instance;
    if (!(bool) (UnityEngine.Object) instance)
      return;
    switch (this.containerType)
    {
      case DecorateContainerType.DeskTop:
        this._gridRect = UnityEngine.Object.Instantiate<GameObject>(instance.DecorateGrid, this.transform);
        this._gridRect.transform.localPosition = this.containerCenter;
        this._gridRenderer = this._gridRect.transform.GetChild(0).GetComponent<MeshRenderer>();
        this._gridRenderer.transform.localScale = (Vector3) new Vector2(this.gridWidth, this.gridHeight);
        if ((UnityEngine.Object) this._gridRenderer.sharedMaterial != (UnityEngine.Object) null)
        {
          MaterialPropertyBlock properties = new MaterialPropertyBlock();
          properties.SetFloat("_TillingA", (float) Mathf.CeilToInt(this.gridWidth / 0.25f));
          properties.SetFloat("_TillingB", (float) Mathf.CeilToInt(this.gridHeight / 0.25f));
          this._gridRenderer.SetPropertyBlock(properties);
        }
        this.CreateGrid();
        break;
      case DecorateContainerType.Shelf:
        if (this.shelfInfos == null)
          break;
        int count = this.shelfInfos.Count;
        this._boxColliders = new List<BoxCollider>(count);
        for (int index = 0; index < count; ++index)
        {
          DecorateFurniture.DecorateShelfInfo shelfInfo = this.shelfInfos[index];
          GameObject gameObject = new GameObject();
          gameObject.transform.parent = this.transform;
          gameObject.layer = LayerMask.NameToLayer("Default");
          gameObject.name = "ShelfBox" + index.ToString();
          gameObject.transform.localPosition = shelfInfo.center;
          BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
          boxCollider.size = shelfInfo.size;
          this._boxColliders.Add(boxCollider);
        }
        break;
    }
  }

  private void CreateGrid()
  {
    if ((double) this.gridWidth <= 0.0 || (double) this.gridHeight <= 0.0)
    {
      Debug.LogError((object) "Grid dimensions must be positive");
    }
    else
    {
      float num1 = this.gridHeight * 0.5f;
      float num2 = this.gridWidth * 0.5f;
      int num3 = Mathf.RoundToInt(this.gridHeight / 0.25f);
      int num4 = Mathf.RoundToInt(this.gridWidth / 0.25f);
      this._gridPointGroups = new List<Vector3>(num4 * num3);
      for (int index1 = 0; index1 <= num4; ++index1)
      {
        for (int index2 = 0; index2 <= num3; ++index2)
          this._gridPointGroups.Add(this.GetLocalOffset((float) index2 - num1 / 0.25f, (float) index1 - num2 / 0.25f));
      }
    }
  }

  private void Container_RefreshConType(DecorateFurniture furniture, bool isActive)
  {
    if (this.containerType == DecorateContainerType.None)
      return;
    switch (furniture.specialType)
    {
      case DecorateSpecialType.DeskTopOnly:
      case DecorateSpecialType.GroundAndDeskTop:
        if (this.containerType != DecorateContainerType.DeskTop || !((UnityEngine.Object) this._gridRect != (UnityEngine.Object) null))
          break;
        this._gridRect.gameObject.CustomActive(isActive);
        break;
      case DecorateSpecialType.Shelf:
      case DecorateSpecialType.Achieve:
        if (this.containerType != DecorateContainerType.Shelf || this._boxColliders == null)
          break;
        int index = 0;
        for (int count = this._boxColliders.Count; index < count; ++index)
          this._boxColliders[index].gameObject.CustomActive(isActive);
        break;
    }
  }

  private Vector3 Container_GetDeskTopPos(Vector3 pos, Vector3[] points)
  {
    if ((bool) (UnityEngine.Object) this._gridRect)
    {
      pos.y = this._gridRect.transform.position.y;
      if (points != null && points.Length != 0)
        pos = this.GetAbsorbPoint(pos, points);
    }
    return pos;
  }

  private Vector3 Container_GetShelfPos(Vector3 pos, BoxCollider boxCol)
  {
    if ((UnityEngine.Object) boxCol != (UnityEngine.Object) null)
    {
      pos = boxCol.transform.position;
      pos.y -= boxCol.size.y * 0.5f;
    }
    return pos;
  }

  private Vector3 Container_GetContainerCenter()
  {
    return !((UnityEngine.Object) this._gridRect != (UnityEngine.Object) null) ? Vector3.zero : this._gridRect.transform.position;
  }

  private void Container_SetPlacementMode(bool isFreePlacement)
  {
    if (!(bool) (UnityEngine.Object) this._gridRenderer)
      return;
    Material material = this._gridRenderer.material;
    material.SetFloat("_Width", isFreePlacement ? 0.0f : 0.05f);
    material.SetInt("_GRIDTYPE", isFreePlacement ? 0 : 1);
  }

  private Vector3 GetLocalOffset(float x, float z) => new Vector3(x * 0.25f, 0.0f, z * 0.25f);

  private List<Vector3> WorldGridPoints
  {
    get
    {
      if (this._gridPointGroups == null)
        return (List<Vector3>) null;
      List<Vector3> worldGridPoints = new List<Vector3>(this._gridPointGroups.Count);
      for (int index = 0; index < this._gridPointGroups.Count; ++index)
      {
        Vector3 gridPointGroup = this._gridPointGroups[index];
        worldGridPoints.Add(this._gridRect.transform.TransformPoint(gridPointGroup));
      }
      return worldGridPoints;
    }
  }

  private Vector3 GetAbsorbPoint(Vector3 localHitPoint, Vector3[] points)
  {
    float num1 = 999f;
    Vector3 zero = Vector3.zero;
    float num2 = 0.26f;
    List<Vector3> worldGridPoints = this.WorldGridPoints;
    int index = 0;
    for (int count = worldGridPoints.Count; index < count; ++index)
    {
      float num3 = Vector3.Distance(localHitPoint, worldGridPoints[index]);
      if ((double) num3 < (double) num1)
      {
        num1 = num3;
        zero = worldGridPoints[index];
        if ((double) num1 <= (double) num2)
          break;
      }
    }
    if ((double) num1 > 0.25999999046325684)
      return localHitPoint;
    Vector3 center = this.ChangePointCenter(points[1], points[2], zero);
    return this.ChangePointCenter(points[1], points[0], center);
  }

  private Vector3 ChangePointCenter(Vector3 point1, Vector3 point2, Vector3 center)
  {
    point1.y = point2.y = center.y;
    if ((Mathf.RoundToInt((float) ((double) Vector3.Distance(point1, point2) * 100.0 / 25.0)) & 1) != 0)
    {
      Vector3 vector3 = (double) Vector3.Distance(point1, center) <= (double) Vector3.Distance(point2, center) ? (point2 - point1).normalized : (point1 - point2).normalized;
      center += vector3 * this._gridRadius;
    }
    return center;
  }

  private void Container_RefreshFollow(DecorateFurniture followDecorate, int type)
  {
    if (this.followId == 0L || (UnityEngine.Object) followDecorate == (UnityEngine.Object) null || this.followId != followDecorate.FurnitureInfo.SeqID)
      return;
    switch (type)
    {
      case 0:
        this.transform.parent = followDecorate.transform;
        break;
      case 1:
        this.transform.parent = followDecorate.transform.parent;
        this.GetFurnitureInfo();
        this.InitFurniture();
        Singleton<DecorateManager>.instance.SendPlacementOfFurnitureReq(this.FurnitureInfo, false);
        break;
      case 2:
        this.transform.parent = followDecorate.transform.parent;
        Singleton<DecorateManager>.instance.SendPutAwayTheFurnitureReq(this.FurnitureInfo.SeqID, false);
        break;
    }
  }

  private void Container_SetFollowId()
  {
    if (this.specialType == DecorateSpecialType.None || (UnityEngine.Object) this.ShowGreenGrid == (UnityEngine.Object) null)
      return;
    this.followId = 0L;
    int mask = LayerMask.GetMask(new string[1]
    {
      "MiniMap_Door"
    });
    switch (this.specialType)
    {
      case DecorateSpecialType.DeskTopOnly:
      case DecorateSpecialType.GroundAndDeskTop:
        RaycastHit hitInfo;
        DecorateFurniture component1;
        if (!Physics.Raycast(this.transform.position, Vector3.down, out hitInfo, 10f, mask) || !hitInfo.transform.TryGetComponent<DecorateFurniture>(out component1) || component1.containerType == DecorateContainerType.None)
          break;
        this.followId = component1.FurnitureInfo.SeqID;
        break;
      case DecorateSpecialType.Shelf:
      case DecorateSpecialType.Achieve:
        if (!(bool) (UnityEngine.Object) this._boxCollider)
          break;
        Collider[] colliderArray = Physics.OverlapBox(this._boxCollider.bounds.center, this._boxCollider.bounds.extents, Quaternion.identity, LayerMask.GetMask(new string[1]
        {
          "MiniMap_Door"
        }) | LayerMask.GetMask(new string[1]{ "Default" }));
        this.followId = 0L;
        this.ShelfBoxName = "";
        foreach (Collider collider in colliderArray)
        {
          if (!((UnityEngine.Object) collider.gameObject == (UnityEngine.Object) this.gameObject))
          {
            DecorateFurniture component2;
            if (this.followId == 0L && collider.gameObject.layer == LayerMask.NameToLayer("MiniMap_Door") && collider.TryGetComponent<DecorateFurniture>(out component2) && component2.containerType != DecorateContainerType.None)
              this.followId = component2.FurnitureInfo.SeqID;
            if (this.ShelfBoxName == "" && collider.gameObject.layer == LayerMask.NameToLayer("Default") && collider.name.Contains("ShelfBox"))
              this.ShelfBoxName = collider.name;
            if (this.followId != 0L && this.ShelfBoxName != "")
              break;
          }
        }
        break;
    }
  }

  public FurnitureItem FurnitureInfo { get; set; }

  private void Core_Start()
  {
    Rigidbody component = this.GetComponent<Rigidbody>();
    component.isKinematic = true;
    component.useGravity = false;
    this._boxCollider = this.GetComponent<BoxCollider>();
    Singleton<DecorateManager>.instance.SetFurnitureRoomID(this);
    if (!Application.isPlaying || (UnityEngine.Object) this.ShowGreenGrid != (UnityEngine.Object) null)
      return;
    this.InitBoxSize();
    this.InitMaterial();
    this.InitGridVisual();
    this.InitContainer();
  }

  private void Core_OnEnable() => this.Core_Reset();

  private void Core_OnDisable()
  {
    if (!string.IsNullOrEmpty(this.stopAudio))
      Singleton<AudioManager>.GetInstance().PlayVoice(this.stopAudio, this.gameObject);
    this.ClearInfo();
  }

  private void Core_OnDestroy()
  {
    if (string.IsNullOrEmpty(this.stopAudio))
      return;
    Singleton<AudioManager>.GetInstance().PlayVoice(this.stopAudio, this.gameObject);
  }

  private void Core_Update() => this.RefreshEffects();

  private void Core_Reset()
  {
    this.SetPosAndSize();
    this._rot = new Vector3(0.0f, 90f, 0.0f);
    this._furnitureNames?.Clear();
    if (!(bool) (UnityEngine.Object) Singleton<DecorateManager>.instance.SelectedRoom)
      return;
    this.SetLodActive(false);
  }

  private void Core_StartFurniture()
  {
    if ((bool) (UnityEngine.Object) this.ShowGreenGrid)
      this.ShowGreenGrid.enabled = false;
    if ((bool) (UnityEngine.Object) this.ShowRedGrid)
      this.ShowRedGrid.enabled = false;
    if ((bool) (UnityEngine.Object) this._boxCollider)
      this._boxCollider.isTrigger = false;
    this.ClearInfo();
    this._furnitureNames?.Clear();
    if (this._beUnit == null || !(bool) (UnityEngine.Object) this._beUnit.beObject || this._beUnit.beObject.GetLinkEntity() == null)
      return;
    EntityUnit linkEntity = this._beUnit.beObject.GetLinkEntity();
    if (!(bool) (UnityEngine.Object) linkEntity.beObject)
      return;
    linkEntity.beObject.gameObject.transform.position = this.transform.position;
    linkEntity.beObject.gameObject.transform.rotation = this.transform.rotation;
  }

  private void Core_ResetDecoratePos()
  {
    this.transform.position = this._lastPos;
    this.transform.rotation = this._lastRot;
    this.Core_StartFurniture();
  }

  private bool Core_IsAlreadyDecorated()
  {
    return this.FurnitureInfo != null && this.FurnitureInfo.SeqID != 0L;
  }

  public int FurnitureID
  {
    get => this._furnitureID;
    set => this._furnitureID = value;
  }

  public int ID
  {
    get => this._id;
    set => this._id = value;
  }

  public InteractiveUnit InteractiveUnit
  {
    get => this._beUnit;
    set => this._beUnit = value;
  }

  public bool IsDeviceStop
  {
    get => this._isDeviceStop;
    set => this._isDeviceStop = value;
  }

  private void Core_GetAlreadyDecorated()
  {
    if ((bool) (UnityEngine.Object) this._boxCollider)
      this._boxCollider.isTrigger = true;
    this._lastPos = this.transform.position;
    this._lastRot = this.transform.rotation;
    this.Core_SetActiveGreen(true);
  }

  private FurnitureItem Core_GetFurnitureInfo()
  {
    if (this.FurnitureInfo == null)
      this.FurnitureInfo = new FurnitureItem()
      {
        FurnitureID = this.FurnitureID,
        UID = Singleton<DecorateManager>.instance.MySelfUID
      };
    this.FurnitureInfo.Pos = DecorateFurniture.ToV3(this.transform.position);
    this.FurnitureInfo.Rot = DecorateFurniture.ToV3(this.transform.rotation.eulerAngles);
    this.FurnitureInfo.Param = LuaCSharpBridgeUtil.GetIsSceneGuild() ? (this.IsBlueprint ? -1L : 0L) : this.DeviceUId;
    return this.FurnitureInfo;
  }

  private static Vec3 ToV3(Vector3 v)
  {
    return new Vec3() { X = v.x, Y = v.y, Z = v.z };
  }

  private bool Core_HasBarrier()
  {
    List<string> furnitureNames = this._furnitureNames;
    // ISSUE: explicit non-virtual call
    return furnitureNames is { Count: > 0 };
  }

  private void Core_InitFurniture()
  {
    this.Core_Start();
    this.SetActiveGhostMat(this.IsBlueprint);
    if (this.FurnitureInfo == null)
      return;
    Vec3 pos = this.FurnitureInfo.Pos;
    Vec3 rot = this.FurnitureInfo.Rot;
    this.transform.position = new Vector3(pos.X, pos.Y, pos.Z);
    this.transform.rotation = Quaternion.Euler(rot.X, rot.Y, rot.Z);
    switch (this.furnitureType)
    {
      case DecorateType.Down:
      case DecorateType.Top:
        this._rot = new Vector3(this.FurnitureInfo.Rot.X, this.FurnitureInfo.Rot.Y + (float) this._rotValue, this.FurnitureInfo.Rot.Z);
        break;
      case DecorateType.Wall:
        this._rot = new Vector3(this.FurnitureInfo.Rot.X, (float) this._rotValue, this.FurnitureInfo.Rot.Z);
        break;
    }
    this.Core_StartFurniture();
    if (this.DeviceUId == 0L || this.InteractiveUnit == null)
      return;
    GameEventManager.AddGameEvent<GameEventInteractProductionReward>((BaseUnit) this.InteractiveUnit);
    Singleton<DecorateManager>.instance.RefreshEntity(this.DeviceUId, this.InteractiveUnit);
  }

  private bool Core_IsDecorate()
  {
    SpriteRenderer showGreenGrid = this.ShowGreenGrid;
    return showGreenGrid != null && showGreenGrid.enabled;
  }

  private void Core_SetActiveGreen(bool isActive, string containerName = "")
  {
    if (isActive && this._furnitureNames != null && this._furnitureNames.Any<string>((Func<string, bool>) (n => n != containerName)))
      isActive = false;
    if ((bool) (UnityEngine.Object) this.ShowGreenGrid)
      this.ShowGreenGrid.enabled = isActive;
    if ((bool) (UnityEngine.Object) this.ShowRedGrid)
      this.ShowRedGrid.enabled = !isActive;
    this.MeshColorIsRed(!isActive);
  }

  private void Core_UpdateGridPosition(Vector3 targetPosition)
  {
    this.transform.position = targetPosition;
    this.Core_SetActiveInfo(true);
  }

  private void Core_SetActiveInfo(bool isActive)
  {
    if (isActive)
      this.transform.position += this.transform.position - this.ShowGreenGrid.transform.position;
    else
      this.Core_SetActiveGreen(false);
  }

  private void Core_UpdatePosition(Transform detectCamera)
  {
    this.transform.position = detectCamera.position + detectCamera.forward * this._distance;
  }

  private void InitGridVisual()
  {
    GridDecorateManager instance = GridDecorateManager.Instance;
    if (!(bool) (UnityEngine.Object) instance)
      return;
    Quaternion quaternion = Quaternion.Euler(this.furnitureType == DecorateType.Wall ? 0.0f : (float) this._rotValue, (float) this._rotValue, 0.0f);
    this.ShowGreenGrid = UnityEngine.Object.Instantiate<SpriteRenderer>(instance.ShowGreenGrid, this.transform);
    this.ShowGreenGrid.size = new Vector2(this.gridWidth, this.gridHeight);
    this.ShowGreenGrid.transform.localPosition = this.bornPos;
    this.ShowGreenGrid.transform.localRotation = quaternion;
    this.ShowGreenGrid.gameObject.CustomActive(true);
    this.ShowRedGrid = UnityEngine.Object.Instantiate<SpriteRenderer>(instance.ShowRedGrid, this.transform);
    this.ShowRedGrid.size = new Vector2(this.gridWidth, this.gridHeight);
    this.ShowRedGrid.transform.localPosition = this.bornPos;
    this.ShowRedGrid.transform.localRotation = quaternion;
    this.ShowRedGrid.gameObject.CustomActive(true);
  }

  public void UpdateGridRotation(int rectRationY = 0)
  {
    if (this.furnitureType != DecorateType.Wall)
      return;
    this._rot.y = (float) rectRationY;
    this.transform.rotation = Quaternion.Euler(this._rot.x, this._rot.y - (float) this._rotValue, this._rot.z);
  }

  public Vector3[] GetGridPoints()
  {
    if (this.changePoints == null)
      this.changePoints = new Vector3[4];
    Vector3[] vertices = DecorateFurniture.GetVertices(this._boxCollider);
    switch (this.furnitureType)
    {
      case DecorateType.Down:
        this.changePoints[0] = vertices[0];
        this.changePoints[1] = vertices[4];
        this.changePoints[2] = vertices[5];
        this.changePoints[3] = vertices[1];
        break;
      case DecorateType.Top:
        this.changePoints[0] = vertices[2];
        this.changePoints[1] = vertices[6];
        this.changePoints[2] = vertices[7];
        this.changePoints[3] = vertices[3];
        break;
      case DecorateType.Wall:
        this.changePoints[0] = vertices[0];
        this.changePoints[1] = vertices[2];
        this.changePoints[2] = vertices[6];
        this.changePoints[3] = vertices[4];
        break;
    }
    return this.changePoints;
  }

  private void Grid_SetRotation(float rot)
  {
    switch (this.furnitureType)
    {
      case DecorateType.Down:
      case DecorateType.Top:
        this.transform.rotation *= Quaternion.Euler(0.0f, rot, 0.0f);
        this._rot.y += rot;
        break;
      case DecorateType.Wall:
        this.transform.rotation *= Quaternion.Euler(rot, 0.0f, 0.0f);
        this._rot.x += rot;
        break;
    }
  }

  private Vector3 Grid_BoxSize() => this._boxCollider.size;

  private Vector3 Grid_GetForward()
  {
    return !(bool) (UnityEngine.Object) this.ShowGreenGrid ? this.transform.forward : this.ShowGreenGrid.transform.forward;
  }

  private static Vector3[] GetVertices(BoxCollider box)
  {
    Vector3[] vertices = new Vector3[8];
    Matrix4x4 localToWorldMatrix = box.transform.localToWorldMatrix;
    Vector3 vector3 = box.size * 0.5f;
    for (int index = 0; index < 8; ++index)
      vertices[index] = localToWorldMatrix.MultiplyPoint3x4(box.center + new Vector3((index & 1) == 0 ? -vector3.x : vector3.x, (index & 2) == 0 ? -vector3.y : vector3.y, (index & 4) == 0 ? -vector3.z : vector3.z));
    return vertices;
  }

  private void Grid_OnDrawGizmos()
  {
    if (!(bool) (UnityEngine.Object) this._boxCollider)
      this._boxCollider = this.GetComponent<BoxCollider>();
    this.SetPosAndSize();
    Gizmos.color = Color.magenta;
    Vector3[] gridPoints = this.GetGridPoints();
    Gizmos.DrawLine(gridPoints[0], gridPoints[1]);
    Gizmos.DrawLine(gridPoints[1], gridPoints[2]);
    Gizmos.DrawLine(gridPoints[2], gridPoints[3]);
    Gizmos.DrawLine(gridPoints[3], gridPoints[0]);
    if (this.containerType == DecorateContainerType.DeskTop)
    {
      this.DrawDeskTop();
    }
    else
    {
      if (this.containerType != DecorateContainerType.Shelf)
        return;
      this.DrawShelf();
    }
  }

  private void DrawDeskTop()
  {
    Gizmos.color = Color.cyan;
    Vector3 vector3 = (UnityEngine.Object) this._gridRect != (UnityEngine.Object) null ? this._gridRect.transform.position : this.containerCenter;
    if (this.containerShape == 0)
    {
      float x = this.containerSize.x * 0.5f;
      float z = this.containerSize.y * 0.5f;
      Vector3[] vector3Array = new Vector3[4]
      {
        new Vector3(-x, 0.0f, z),
        new Vector3(x, 0.0f, z),
        new Vector3(x, 0.0f, -z),
        new Vector3(-x, 0.0f, -z)
      };
      Quaternion quaternion = Quaternion.Euler(0.0f, this.transform.eulerAngles.y, 0.0f);
      for (int index = 0; index < 4; ++index)
        Gizmos.DrawLine(vector3 + quaternion * vector3Array[index], vector3 + quaternion * vector3Array[index + 1 & 3]);
    }
    else
    {
      if (this.containerShape != 1)
        return;
      int num1 = 32 /*0x20*/;
      Vector3[] vector3Array = new Vector3[num1 + 1];
      float num2 = 6.28318548f / (float) num1;
      for (int index = 0; index <= num1; ++index)
      {
        float f = (float) index * num2;
        vector3Array[index] = vector3 + new Vector3(Mathf.Cos(f) * this.containerRadius, 0.0f, Mathf.Sin(f) * this.containerRadius);
      }
      for (int index = 0; index < num1; ++index)
        Gizmos.DrawLine(vector3Array[index], vector3Array[index + 1]);
    }
  }

  private void DrawShelf()
  {
  }

  public void SetPosAndSize()
  {
    if (!(bool) (UnityEngine.Object) this._boxCollider)
      this._boxCollider = this.GetComponent<BoxCollider>();
    Vector3 vector3 = this._boxCollider.size * 0.5f;
    this.bornPos = this._boxCollider.center;
    switch (this.furnitureType)
    {
      case DecorateType.Down:
        this.gridWidth = this._boxCollider.size.z;
        this.gridHeight = this._boxCollider.size.x;
        this.bornPos.y -= vector3.y;
        break;
      case DecorateType.Top:
        this.gridWidth = this._boxCollider.size.z;
        this.gridHeight = this._boxCollider.size.x;
        this.bornPos.y += vector3.y;
        break;
      case DecorateType.Wall:
        this.gridWidth = this._boxCollider.size.z;
        this.gridHeight = this._boxCollider.size.y;
        this.bornPos.x -= vector3.x;
        break;
    }
  }

  private void Grid_OnTriggerEnter(Collider other)
  {
    if (!this._boxCollider.isTrigger || other.isTrigger || (this._layerFlag.value & 1 << other.gameObject.layer) == 0 || (UnityEngine.Object) other.transform.parent == (UnityEngine.Object) this.transform)
      return;
    if (this._furnitureNames == null)
      this._furnitureNames = new List<string>(2);
    if (this._furnitureNames.Contains(other.gameObject.name))
      return;
    this._furnitureNames.Add(other.gameObject.name);
  }

  private void Grid_OnTriggerExit(Collider other)
  {
    if (!this._boxCollider.isTrigger || this._furnitureNames == null)
      return;
    this._furnitureNames.Remove(other.gameObject.name);
  }

  private bool Grid_HasGrid() => (UnityEngine.Object) this.ShowGreenGrid != (UnityEngine.Object) null;

  private void InitBoxSize()
  {
    Vector3 size = this._boxCollider.size;
    this._boxCollider.size = this.furnitureType != DecorateType.Wall ? new Vector3(this.SnapToMultiple(size.x), size.y, this.SnapToMultiple(size.z)) : new Vector3(size.x, this.SnapToMultiple(size.y), this.SnapToMultiple(size.z));
    this.SetPosAndSize();
    if (this.gameObject.layer != LayerManager.MiniMap_Door)
      this.gameObject.layer = LayerManager.MiniMap_Door;
    if (!(bool) (UnityEngine.Object) this._boxCollider || this.IsAlreadyDecorated())
      return;
    this._boxCollider.isTrigger = true;
  }

  private void InitMaterial()
  {
    this._meshRenderers = this.GetComponentsInChildren<Renderer>();
    if (this._meshRenderers == null)
      return;
    Dictionary<string, int> dictionary = (Dictionary<string, int>) null;
    List<DecorateFurniture.DecorateTimeEffect> timeEffects = this.timeEffects;
    // ISSUE: explicit non-virtual call
    if ((timeEffects != null ? ((timeEffects.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      this._hasTimeEffect = true;
      this._frame = 30;
      List<Material> mats = this.timeEffects[0].mats;
      // ISSUE: explicit non-virtual call
      if (mats is { Count: > 0 })
      {
        int count = mats.Count;
        dictionary = new Dictionary<string, int>(count);
        for (int index = 0; index < count; ++index)
        {
          if ((UnityEngine.Object) mats[index] == (UnityEngine.Object) null)
          {
            dictionary = (Dictionary<string, int>) null;
            break;
          }
          dictionary.Add(mats[index].name, index);
        }
        this._effDict = new Dictionary<int, (Renderer, int)>(count);
      }
      LinqExtensions.ForEach<DecorateFurniture.DecorateTimeEffect>((IEnumerable<DecorateFurniture.DecorateTimeEffect>) this.timeEffects, (Action<DecorateFurniture.DecorateTimeEffect, int>) ((eff, idx) =>
      {
        List<GameObject> specials = eff.specials;
        if (specials == null)
          return;
        LinqExtensions.ForEach<GameObject>(specials.Where<GameObject>((Func<GameObject, bool>) (s => (UnityEngine.Object) s != (UnityEngine.Object) null)), (Action<GameObject>) (s => s.CustomActive(idx == 0)));
      }));
    }
    int length = this._meshRenderers.Length;
    this._materialBlocks = new MaterialPropertyBlock[length];
    this._firstMaterials = new List<Material[]>(length);
    for (int index = 0; index < length; ++index)
    {
      if (!(this._meshRenderers[index] is ParticleSystemRenderer))
      {
        this._meshRenderers[index].gameObject.layer = LayerManager.MiniMap_Door;
        MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
        this._materialBlocks[index] = materialPropertyBlock;
        this._firstMaterials.Add(this._meshRenderers[index].sharedMaterials);
        // ISSUE: explicit non-virtual call
        if (dictionary is { Count: > 0 })
        {
          Material[] sharedMaterials = this._meshRenderers[index].sharedMaterials;
          int num = 0;
          for (int count = dictionary.Count; num < count; ++num)
          {
            int key;
            if (dictionary.TryGetValue(sharedMaterials[index].name, out key))
              this._effDict.Add(key, (this._meshRenderers[index], num));
          }
        }
      }
    }
    this._decorateMatController = new DecorateMatController();
  }

  private void RefreshEffects()
  {
    if (!this._hasTimeEffect)
      return;
    if (this._frame >= 30)
    {
      this._frame = 0;
      long serverTime = DateUtility.GetServerTime();
      DecorateFurniture.DecorateTimeEffect timeEffect1 = this.timeEffects[this._curEffIndex];
      if (this.IsInEffect(serverTime, timeEffect1))
        return;
      int index1 = 0;
      for (int count1 = this.timeEffects.Count; index1 < count1; ++index1)
      {
        if (this._curEffIndex != index1)
        {
          DecorateFurniture.DecorateTimeEffect timeEffect2 = this.timeEffects[index1];
          if (this.IsInEffect(serverTime, timeEffect2))
          {
            List<GameObject> specials1 = timeEffect1.specials;
            // ISSUE: explicit non-virtual call
            if ((specials1 != null ? ((specials1.Count) > 0 ? 1 : 0) : 0) != 0)
            {
              int index2 = 0;
              for (int count2 = timeEffect1.specials.Count; index2 < count2; ++index2)
                timeEffect1.specials[index2].CustomActive(false);
            }
            List<GameObject> specials2 = timeEffect2.specials;
            // ISSUE: explicit non-virtual call
            if ((specials2 != null ? ((specials2.Count) > 0 ? 1 : 0) : 0) != 0)
            {
              int index3 = 0;
              for (int count3 = timeEffect2.specials.Count; index3 < count3; ++index3)
                timeEffect2.specials[index3].CustomActive(true);
            }
            Dictionary<int, (Renderer, int)> effDict = this._effDict;
            // ISSUE: explicit non-virtual call
            if ((effDict != null ? ((effDict.Count) > 0 ? 1 : 0) : 0) != 0)
            {
              List<Material> mats = timeEffect2.mats;
              // ISSUE: explicit non-virtual call
              if ((mats != null ? ((mats.Count) > 0 ? 1 : 0) : 0) != 0)
              {
                int num = 0;
                for (int count4 = timeEffect2.mats.Count; num < count4; ++num)
                {
                  (Renderer r, int index) tuple;
                  if (this._effDict.TryGetValue(num, out tuple))
                  {
                    Material[] materials = tuple.r.materials;
                    materials[tuple.index] = timeEffect2.mats[num];
                    tuple.r.materials = materials;
                  }
                }
              }
            }
            this._curEffIndex = index1;
            break;
          }
        }
      }
    }
    else
      ++this._frame;
  }

  private bool IsInEffect(long curTime, DecorateFurniture.DecorateTimeEffect effInfo)
  {
    TimeSpan timeOfDay = DateTimeOffset.FromUnixTimeSeconds(curTime).LocalDateTime.TimeOfDay;
    TimeSpan timeSpan1 = new TimeSpan(effInfo.startHour, effInfo.startMinute, 0);
    TimeSpan timeSpan2 = new TimeSpan(effInfo.endHour, effInfo.endMinute, 0);
    return !(timeSpan1 <= timeSpan2) ? timeOfDay >= timeSpan1 || timeOfDay <= timeSpan2 : timeOfDay >= timeSpan1 && timeOfDay <= timeSpan2;
  }

  private void Util_ClearInfo()
  {
    this._isRed = false;
    if (this._meshRenderers == null)
      return;
    for (int index = 0; index < this._meshRenderers.Length; ++index)
    {
      Renderer meshRenderer = this._meshRenderers[index];
      if (!(meshRenderer is ParticleSystemRenderer))
      {
        MaterialPropertyBlock materialBlock = this._materialBlocks[index];
        materialBlock.SetColor("_BaseColor", Color.white);
        meshRenderer.SetPropertyBlock(materialBlock);
        foreach (Material material in meshRenderer.materials)
          material.SetShaderPassEnabled("SceneOutline", false);
      }
    }
    if ((bool) (UnityEngine.Object) this.ShowGreenGrid)
      this.ShowGreenGrid.enabled = false;
    if ((bool) (UnityEngine.Object) this.ShowRedGrid)
      this.ShowRedGrid.enabled = false;
    if (!(bool) (UnityEngine.Object) this._gridRect)
      return;
    this._gridRect.gameObject.CustomActive(false);
  }

  private float SnapToMultiple(float value, float interval = 0.25f)
  {
    return Mathf.Ceil(value / interval) * interval;
  }

  private void Util_MeshColorIsRed(bool isRed, bool isSelect = false)
  {
    if (this._meshRenderers == null || this._isColorInit && this._isRed == isRed)
      return;
    this._isRed = isRed;
    this._isColorInit = true;
    float num = isSelect ? 0.3f : 0.5f;
    bool flag = (UnityEngine.Object) Singleton<DecorateManager>.instance.SelectFurniture != (UnityEngine.Object) this && (UnityEngine.Object) Singleton<DecorateManager>.instance.CameraSelFurniture != (UnityEngine.Object) this;
    for (int index = 0; index < this._meshRenderers.Length; ++index)
    {
      Renderer meshRenderer = this._meshRenderers[index];
      if (!(meshRenderer is ParticleSystemRenderer))
      {
        MaterialPropertyBlock materialBlock = this._materialBlocks[index];
        Color color = isRed ? new Color(1f, Mathf.Lerp(1f, 0.0f, num * 0.5f), Mathf.Lerp(1f, 0.0f, num * 0.7f)) : Color.white;
        materialBlock.SetColor("_BaseColor", color);
        meshRenderer.SetPropertyBlock(materialBlock);
        foreach (Material material in meshRenderer.materials)
          material.SetShaderPassEnabled("SceneOutline", !flag);
      }
    }
  }

  private void Util_SetActiveGhostMat(bool active)
  {
    if (!LuaCSharpBridgeUtil.GetIsSceneGuild())
      return;
    Material decorateGhost = GridDecorateManager.Instance.DecorateGhost;
    foreach (Renderer renderer in ((IEnumerable<Renderer>) this._meshRenderers).Where<Renderer>((Func<Renderer, bool>) (r => !(r is ParticleSystemRenderer))))
    {
      if (active)
        this._decorateMatController.AddEffect(renderer, decorateGhost);
      else
        this._decorateMatController.RemoveEffect(renderer, decorateGhost);
    }
    if (this.InteractiveUnit == null)
      return;
    int num = active ? 0 : 1;
    if (this.InteractiveUnit.beObject.LinkEntityIndex == num)
      return;
    this.InteractiveUnit.beObject.LinkEntityIndex = num;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.InteractiveUnit, "OnInteractionChangeEntity", num);
  }

  private void Util_SetLodActive(bool active)
  {
    LODGroup component1 = this.GetComponent<LODGroup>();
    if ((bool) (UnityEngine.Object) component1)
      component1.enabled = active;
    Optimizer2 component2 = this.GetComponent<Optimizer2>();
    if ((bool) (UnityEngine.Object) component2)
    {
      component2.enabled = active;
      if (!active && this._meshRenderers != null)
      {
        foreach (Renderer meshRenderer in this._meshRenderers)
        {
          if (!meshRenderer.name.Contains("Cube"))
            meshRenderer.enabled = true;
        }
      }
    }
    if (!active || !this.ShowGreenGrid.enabled && !this.ShowRedGrid.enabled)
      return;
    this.Core_StartFurniture();
  }

  private void Util_SetFirstRot()
  {
    this._firstAngle = this.furnitureType == DecorateType.Wall ? this._rot.x : this._rot.y;
  }

  private void Util_SetFirstRotation()
  {
    if (this.furnitureType == DecorateType.Wall)
      this._rot.x = this._firstAngle;
    else
      this._rot.y = this._firstAngle;
    this.transform.rotation = Quaternion.Euler(this._rot.x, this._rot.y - (float) this._rotValue, this._rot.z);
  }

  private void Util_CreateOutline(Renderer targetRenderer, Material mat)
  {
    this._decorateMatController.AddEffect(targetRenderer, mat);
  }

  private void Util_ChangeOutline(Color color)
  {
    this._decorateMatController.SetOutLineColor(color);
  }

  private void Util_DisableOutline(Renderer targetRenderer, Material mat)
  {
    this._decorateMatController.RemoveEffect(targetRenderer, mat);
  }

  [Serializable]
  public struct DecorateShelfInfo
  {
    public Vector3 center;
    public Vector3 size;
    public bool front;
    public bool back;
    public bool left;
    public bool right;
    public bool top;
  }

  [Serializable]
  public struct DecorateTimeEffect
  {
    [Range(0.0f, 23f)]
    public int startHour;
    [Range(0.0f, 59f)]
    public int startMinute;
    [Range(0.0f, 23f)]
    public int endHour;
    [Range(0.0f, 59f)]
    public int endMinute;
    public List<GameObject> specials;
    public List<Material> mats;
  }
}
