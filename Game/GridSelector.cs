// Decompiled with JetBrains decompiler
// Type: GridSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using Pathfinding.RVO;
using RootMotion.FinalIK;
using System;
using System.Collections.Generic;
using System.Reflection;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
[RequireComponent(typeof (MeshFilter), typeof (MeshRenderer))]
public class GridSelector : MonoBehaviour
{
  private Ray ray;
  private RaycastHit hit;
  private bool hitSomething;
  private readonly int checkLayerMask = 1 << LayerManager.Default;
  private Vector3 gridSelectorPos;
  private Vector3 currentPos;
  private Vector3 previewObjOffset;
  private Vector3 placementCheckPosition;
  private Vector3[] gridCheckPositions;
  private List<GameObject> GORemoveList;
  private int rotate;
  private bool rotating;
  private GameObject rotateParent;
  private Vector3 originalOffset;
  private float selectedCellSize;
  private GridSquare gridsquare;
  private GridSquare currentGrid;
  private CommonEntityData selectedGameObjectToPlaceEntity;
  private GameObject selectedGameObjectToPlace;
  private GameObject previewObj;
  private Building.ObjectSize objectSize;
  private int prefabId;
  private string instanceId;
  private int startingLayer;
  private bool moveOnPoints;
  private int buildTime;
  private bool snap;
  private bool firstSetPos = true;
  private MeshRenderer meshRenderer;
  private Material selectorMat;
  private Renderer[] children;
  private Material[] previewObjOwnMats;
  private Dictionary<Renderer, MaterialPropertyBlock> previewRenders = new Dictionary<Renderer, MaterialPropertyBlock>();
  private ObjectPlacer objectPlacer;
  private ObjectSelector objectSelector;
  private ObjectRemover objectRemover;
  private GridObjectOptions gridObjectOptions;
  private bool dragMove;
  private bool dragBuild;
  private bool dragAndDrop;
  private bool dragging;
  public Action<Vector3, Quaternion, TPS.RunTime.CreateBeObjectSuccessCallback> StartBuildFunc;
  public Action ExitBuildFunc;
  [SerializeField]
  private bool smoothMove;
  [SerializeField]
  private float moveSpeed = 0.2f;
  [SerializeField]
  private bool rotation;
  [SerializeField]
  private bool smoothRotate;
  [SerializeField]
  private float rotateSpeed = 600f;
  [SerializeField]
  private float previewObjHoverDistance;
  [SerializeField]
  private bool hideSelectorOnPreview;
  [SerializeField]
  private bool previewObjFloorTiles;
  [SerializeField]
  private GameObject previewObjFloorTilePrefab;
  [SerializeField]
  private bool placeTilesWithObject;
  [SerializeField]
  private bool usePreviewMatsForFloorTiles;
  [SerializeField]
  private bool disableAnimationForPreviewObj = true;
  [SerializeField]
  private float hoverDistance = 0.01f;
  [SerializeField]
  private bool invalidPlacementFeedback;
  [SerializeField]
  private bool showInvalidPreviewObj;
  [SerializeField]
  private Material invalidPlacementMat;
  [SerializeField]
  private Material objPreviewMat;
  [SerializeField]
  private bool changeMatColorNotMat;

  public BuildStateType buildState { get; private set; }

  public GameObject SelectedGameObjectToPlace => this.selectedGameObjectToPlace;

  public Vector3 PreviewObjOffset => this.previewObjOffset;

  public GridSquare CurrentGrid => this.currentGrid;

  public bool DragMove
  {
    get => this.dragMove;
    set => this.dragMove = value;
  }

  public bool Dragging
  {
    get => this.dragging;
    set => this.dragging = value;
  }

  public float HoverDistance => this.hoverDistance;

  public float SelectedCellSize => this.selectedCellSize;

  public GameObject PreviewObj => this.previewObj;

  public bool Rotation => this.rotation;

  public bool PlaceTilesWithObject => this.placeTilesWithObject;

  public bool PreviewObjFloorTiles => this.previewObjFloorTiles;

  public GameObject PreviewObjFloorTilePrefab => this.previewObjFloorTilePrefab;

  public void SetGridSquare(GridSquare gridSquare)
  {
    this.gridsquare = gridSquare;
    this.selectedCellSize = this.gridsquare.CellSize;
    Vector3 localScale = this.transform.localScale;
    localScale.x *= this.selectedCellSize;
    localScale.z *= this.selectedCellSize;
    this.transform.localScale = localScale;
    this.currentPos = this.gridSelectorPos;
    if (!(bool) (UnityEngine.Object) this.objectSelector || !(bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
      return;
    this.objectSelector.SelectorCanvas.transform.position = this.gridSelectorPos + new Vector3(0.0f, this.hoverDistance, 0.0f);
  }

  private void Awake()
  {
    this.selectorMat = this.GetComponent<Renderer>().sharedMaterial;
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    this.meshRenderer.enabled = false;
    this.meshRenderer.receiveShadows = false;
    this.meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
  }

  private void OnEnable()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("WindowStackChange", new Action<int>(this.CheckOpenWindow));
  }

  private void OnDisable()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("WindowStackChange", new Action<int>(this.CheckOpenWindow));
  }

  private void CheckOpenWindow(int windID)
  {
    if (windID == LuaWindowConfig.GameBattleWindow || windID == LuaWindowConfig.WheelBuildWindow || windID == LuaWindowConfig.MediaPlayWindow)
      return;
    this.ReturnAlreadyPlacedObjectOrDeselect();
  }

  private void Start()
  {
    this.objectPlacer = GridBuilder2Manager.Instance.ObjectPlacer;
    this.objectSelector = GridBuilder2Manager.Instance.ObjectSelector;
    this.objectRemover = GridBuilder2Manager.Instance.ObjectRemover;
    this.gridObjectOptions = GridBuilder2Manager.Instance.GridObjectOptions;
    this.gridCheckPositions = !(bool) (UnityEngine.Object) UnityEngine.Object.FindObjectOfType<Building>() ? new Vector3[81] : new Vector3[UnityEngine.Object.FindObjectOfType<Building>().objSize.GetNum()];
    this.enabled = false;
  }

  private void LateUpdate()
  {
    if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out this.hit, 10f, this.checkLayerMask, QueryTriggerInteraction.Collide))
    {
      this.currentGrid = this.hit.collider.GetComponent<GridSquare>();
      if ((bool) (UnityEngine.Object) this.currentGrid)
      {
        this.SetGridSquare(this.currentGrid);
        this.hitSomething = true;
        this.GetCellPositions();
        if ((bool) (UnityEngine.Object) this.objectPlacer)
        {
          if ((UnityEngine.Object) this.previewObj != (UnityEngine.Object) null)
            this.previewObj.transform.position = !this.smoothMove || !(this.currentPos != Vector3.zero) || this.firstSetPos ? (!this.moveOnPoints ? this.placementCheckPosition + new Vector3(0.0f, this.previewObjHoverDistance, 0.0f) : this.placementCheckPosition - new Vector3(this.selectedCellSize * 0.5f, 0.0f, this.selectedCellSize * 0.5f) + new Vector3(0.0f, this.previewObjHoverDistance, 0.0f)) : (!this.moveOnPoints ? Vector3.MoveTowards(this.previewObj.transform.position, this.placementCheckPosition + new Vector3(0.0f, this.previewObjHoverDistance, 0.0f), this.moveSpeed * Time.deltaTime) : Vector3.MoveTowards(this.previewObj.transform.position, this.placementCheckPosition - new Vector3(this.selectedCellSize * 0.5f, 0.0f, this.selectedCellSize * 0.5f) + new Vector3(0.0f, this.previewObjHoverDistance, 0.0f), this.moveSpeed * Time.deltaTime));
          if (Singleton<WheelManager>.instance.GetIsPCPlatform())
          {
            if (Input.GetMouseButtonDown(0) && !GameGlobalManager.HasPauseFlag() && this.GetCurrentIsWheelBuildUI())
            {
              if ((bool) (UnityEngine.Object) CF2Input.activeRig)
                CF2Input.activeRig.ResetState();
              this.DragAndDropBuild();
              this.SingleAndMultipleClickBuild();
            }
            this.DragBuild();
          }
          if (this.rotation && (bool) (UnityEngine.Object) this.previewObj)
          {
            if (Input.GetKeyDown(KeyCode.R))
              this.RotatePreview();
            if (this.rotating)
            {
              this.previewObj.transform.rotation = Quaternion.RotateTowards(this.previewObj.transform.rotation, Quaternion.Euler(0.0f, (float) this.rotate, 0.0f), this.rotateSpeed * Time.deltaTime);
              if ((double) this.previewObj.transform.eulerAngles.y == (double) this.rotate)
                this.rotating = false;
            }
          }
        }
        if (this.transform.position != this.gridSelectorPos || this.firstSetPos)
        {
          if (this.smoothMove && !this.firstSetPos)
          {
            if (!this.snap)
            {
              this.transform.position = this.gridSelectorPos;
              if ((bool) (UnityEngine.Object) this.objectSelector)
              {
                if ((bool) (UnityEngine.Object) this.previewObj)
                {
                  if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
                    this.objectSelector.SelectorCanvas.transform.position = this.placementCheckPosition + this.previewObjOffset + new Vector3(0.0f, this.objectSelector.SelectorCanvasHeight, 0.0f);
                }
                else if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
                  this.objectSelector.SelectorCanvas.transform.position = this.placementCheckPosition + new Vector3(0.0f, this.objectSelector.SelectorCanvasHeight, 0.0f);
              }
              this.ShowHideSelectorAndPreview();
              this.snap = true;
            }
            else
              this.transform.position = Vector3.MoveTowards(this.transform.position, this.gridSelectorPos, this.moveSpeed * Time.deltaTime);
          }
          else
            this.transform.position = this.gridSelectorPos;
        }
        if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas && ((double) this.transform.position.x != (double) this.objectSelector.SelectorCanvas.transform.position.x || (double) this.transform.position.z != (double) this.objectSelector.SelectorCanvas.transform.position.z) && (!Input.GetMouseButtonDown(1) || !Input.GetKeyDown(KeyCode.Escape)) && !GameGlobalManager.HasPauseFlag())
          this.MoveSelectorCanvas();
        if (this.gridSelectorPos != this.currentPos || this.firstSetPos)
          this.ShowHideSelectorAndPreview();
        this.firstSetPos = false;
      }
      else
      {
        this.HideGridSelectorAndPreview();
        this.snap = false;
      }
      if ((bool) (UnityEngine.Object) this.hit.collider.GetComponent<GridObject>() || (bool) (UnityEngine.Object) this.hit.collider.GetComponent<GridSquare>())
      {
        if ((bool) (UnityEngine.Object) this.previewObj && (bool) (UnityEngine.Object) this.hit.collider.GetComponent<GridObject>())
        {
          if (this.showInvalidPreviewObj)
            this.previewObj.SetActive(true);
          if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
            this.objectSelector.SelectorCanvas.gameObject.SetActive(false);
        }
      }
      else if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
        this.objectSelector.SelectorCanvas.gameObject.SetActive(false);
    }
    else
    {
      this.hitSomething = false;
      this.currentGrid = (GridSquare) null;
      this.snap = false;
      this.HideGridSelectorAndPreview();
      if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
        this.objectSelector.HideCanvas();
    }
    if (!Input.GetMouseButtonDown(1) && !Input.GetKeyDown(KeyCode.Escape) || !this.GetCurrentIsWheelBuildUI() || GameGlobalManager.HasPauseFlag())
      return;
    this.ReturnAlreadyPlacedObjectOrDeselect();
  }

  private bool GetCurrentIsWheelBuildUI()
  {
    string winName;
    if (LuaWindowConfig.GetWindowNameByID(LuaWindowConfig.WheelBuildWindow, out winName))
    {
      Transform visibleWindowExceptWin = GameEntry.Lua.GetStackVisibleWindowExceptWin();
      if ((bool) (UnityEngine.Object) visibleWindowExceptWin && visibleWindowExceptWin.name == winName)
        return true;
    }
    return false;
  }

  private void DragAndDropBuild()
  {
    if (!(bool) (UnityEngine.Object) this.currentGrid || this.dragMove || !this.objectPlacer.DragAndDrop || !this.dragging || !(bool) (UnityEngine.Object) this.previewObj || (bool) (UnityEngine.Object) this.previewObj.GetComponent<GridObject>() || !((UnityEngine.Object) this.selectedGameObjectToPlace != (UnityEngine.Object) null))
      return;
    this.PlaceObjectIfEmpty(this.currentGrid);
    this.DeselectPreview();
  }

  public void SingleAndMultipleClickBuild()
  {
    if (!(bool) (UnityEngine.Object) this.currentGrid)
      return;
    if (!this.dragMove && (UnityEngine.Object) this.selectedGameObjectToPlace != (UnityEngine.Object) null && this.hitSomething)
      this.PlaceObjectIfEmpty(this.currentGrid);
    if (!(bool) (UnityEngine.Object) this.objectPlacer || !this.objectPlacer.PlaceOne)
      return;
    this.DeselectPreview();
  }

  private void DragBuild()
  {
    if (!(bool) (UnityEngine.Object) this.currentGrid || !this.objectPlacer.DragBuild || this.dragMove || !Input.GetMouseButton(0) || !((UnityEngine.Object) this.selectedGameObjectToPlace != (UnityEngine.Object) null) || !this.hitSomething)
      return;
    this.PlaceObjectIfEmpty(this.currentGrid);
  }

  public void RotatePreview()
  {
    this.previewObjOffset = Vector3.zero;
    if (this.rotate == 270)
      this.rotate = 0;
    else
      this.rotate += 90;
    if (this.smoothRotate)
      this.rotating = true;
    else
      this.previewObj.transform.rotation = Quaternion.Euler(0.0f, (float) this.rotate, 0.0f);
    this.ChangeCheckedPositions();
    this.UpdatePreviewObjOffset();
    this.ShowHideSelectorAndPreview();
    if (!(bool) (UnityEngine.Object) this.objectSelector || !(bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
      return;
    this.objectSelector.GetObjectWidthHeight(this.GetObjectSize(this.objectSize));
    this.objectSelector.AdjustCanvasImage();
  }

  public void ReturnAlreadyPlacedObjectOrDeselect()
  {
    this.SetMeshRendererState(BuildStateType.CancelBuild);
    this.meshRenderer.enabled = false;
    if ((bool) (UnityEngine.Object) this.previewObj && (bool) (UnityEngine.Object) this.previewObj.GetComponent<GridObject>())
    {
      if ((bool) (UnityEngine.Object) this.gridObjectOptions && this.gridObjectOptions.Moving)
        this.ReturnObjectToOriginalPlace();
    }
    else
      this.DeselectPreview();
    if ((bool) (UnityEngine.Object) this.objectSelector)
      this.objectSelector.ShowCanvas();
    Action exitBuildFunc = this.ExitBuildFunc;
    if (exitBuildFunc == null)
      return;
    exitBuildFunc();
  }

  private void MoveSelectorCanvas()
  {
    if (this.smoothMove)
    {
      if (this.moveOnPoints)
        this.objectSelector.SelectorCanvas.transform.position = Vector3.MoveTowards(this.objectSelector.SelectorCanvas.transform.position, this.placementCheckPosition + this.previewObjOffset + new Vector3(0.0f, this.objectSelector.SelectorCanvasHeight, 0.0f), this.moveSpeed * Time.deltaTime);
      else if ((bool) (UnityEngine.Object) this.previewObj)
        this.objectSelector.SelectorCanvas.transform.position = Vector3.MoveTowards(this.objectSelector.SelectorCanvas.transform.position, this.placementCheckPosition + this.previewObjOffset + new Vector3(0.0f, this.objectSelector.SelectorCanvasHeight, 0.0f), this.moveSpeed * Time.deltaTime);
      else
        this.objectSelector.SelectorCanvas.transform.position = Vector3.MoveTowards(this.objectSelector.SelectorCanvas.transform.position, this.placementCheckPosition + new Vector3(0.0f, this.objectSelector.SelectorCanvasHeight, 0.0f), this.moveSpeed * Time.deltaTime);
    }
    else
    {
      if (!(this.gridSelectorPos != this.currentPos))
        return;
      if (this.moveOnPoints)
        this.objectSelector.SelectorCanvas.transform.position = this.placementCheckPosition + this.previewObjOffset + new Vector3(0.0f, this.objectSelector.SelectorCanvasHeight, 0.0f);
      else if ((bool) (UnityEngine.Object) this.previewObj)
        this.objectSelector.SelectorCanvas.transform.position = this.placementCheckPosition + this.previewObjOffset + new Vector3(0.0f, this.objectSelector.SelectorCanvasHeight, 0.0f);
      else
        this.objectSelector.SelectorCanvas.transform.position = this.placementCheckPosition + new Vector3(0.0f, this.objectSelector.SelectorCanvasHeight, 0.0f);
    }
  }

  private void HideGridSelectorAndPreview()
  {
    if ((bool) (UnityEngine.Object) this.previewObj)
      this.previewObj.SetActive(false);
    this.meshRenderer.enabled = false;
    this.SetMeshRendererState(BuildStateType.disBuild);
    if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas && (UnityEngine.Object) this.hit.collider != (UnityEngine.Object) null && !(bool) (UnityEngine.Object) this.hit.collider.GetComponent<GridObject>())
    {
      if ((bool) (UnityEngine.Object) this.gridObjectOptions && (bool) (UnityEngine.Object) this.gridObjectOptions.MenuCanvas)
      {
        if (!this.gridObjectOptions.MenuCanvas.activeSelf)
          this.objectSelector.HideCanvas();
      }
      else
        this.objectSelector.HideCanvas();
    }
    this.currentPos = Vector3.zero;
  }

  private void UpdatePreviewObjOffset()
  {
    float num = this.selectedCellSize / 2f;
    if (!(bool) (UnityEngine.Object) this.previewObj || this.objectSize == null)
      return;
    if (this.objectSize.pos_m1_p1 || this.objectSize.pos_0_p1 || this.objectSize.pos_p1_p1)
      this.previewObjOffset += new Vector3(0.0f, 0.0f, num);
    if (this.objectSize.pos_p1_p1 || this.objectSize.pos_p1_0 || this.objectSize.pos_p1_m1)
      this.previewObjOffset += new Vector3(num, 0.0f, 0.0f);
    if (this.objectSize.pos_p1_m1 || this.objectSize.pos_0_m1 || this.objectSize.pos_p1_m1)
      this.previewObjOffset += new Vector3(0.0f, 0.0f, -num);
    if (this.objectSize.pos_m1_m1 || this.objectSize.pos_m1_0 || this.objectSize.pos_m1_p1)
      this.previewObjOffset += new Vector3(-num, 0.0f, 0.0f);
    if (this.objectSize.pos_m2_p2 || this.objectSize.pos_m1_p2 || this.objectSize.pos_0_p2 || this.objectSize.pos_p1_p2 || this.objectSize.pos_p2_p2)
      this.previewObjOffset += new Vector3(0.0f, 0.0f, num);
    if (this.objectSize.pos_p2_p2 || this.objectSize.pos_p2_p1 || this.objectSize.pos_p2_0 || this.objectSize.pos_p2_m1 || this.objectSize.pos_p2_m2)
      this.previewObjOffset += new Vector3(num, 0.0f, 0.0f);
    if (this.objectSize.pos_m2_m2 || this.objectSize.pos_m1_m2 || this.objectSize.pos_0_m2 || this.objectSize.pos_p1_m2 || this.objectSize.pos_p2_m2)
      this.previewObjOffset += new Vector3(0.0f, 0.0f, -num);
    if (this.objectSize.pos_m2_p2 || this.objectSize.pos_m2_p1 || this.objectSize.pos_m2_0 || this.objectSize.pos_m2_m1 || this.objectSize.pos_m2_m2)
      this.previewObjOffset += new Vector3(-num, 0.0f, 0.0f);
    if (this.objectSize.pos_m3_p3 || this.objectSize.pos_m2_p3 || this.objectSize.pos_m1_p3 || this.objectSize.pos_0_p3 || this.objectSize.pos_p1_p3 || this.objectSize.pos_p2_p3 || this.objectSize.pos_p3_p3)
      this.previewObjOffset += new Vector3(0.0f, 0.0f, num);
    if (this.objectSize.pos_p3_p3 || this.objectSize.pos_p3_p2 || this.objectSize.pos_p3_p1 || this.objectSize.pos_p3_0 || this.objectSize.pos_p3_m1 || this.objectSize.pos_p3_m2 || this.objectSize.pos_p3_m3)
      this.previewObjOffset += new Vector3(num, 0.0f, 0.0f);
    if (this.objectSize.pos_m3_m3 || this.objectSize.pos_m2_m3 || this.objectSize.pos_m1_m3 || this.objectSize.pos_0_m3 || this.objectSize.pos_p1_m3 || this.objectSize.pos_p2_m3 || this.objectSize.pos_p3_m3)
      this.previewObjOffset += new Vector3(0.0f, 0.0f, -num);
    if (this.objectSize.pos_m3_p3 || this.objectSize.pos_m3_p2 || this.objectSize.pos_m3_p1 || this.objectSize.pos_m3_0 || this.objectSize.pos_m3_m1 || this.objectSize.pos_m3_m2 || this.objectSize.pos_m3_m3)
      this.previewObjOffset += new Vector3(-num, 0.0f, 0.0f);
    if (this.objectSize.pos_m4_p4 || this.objectSize.pos_m3_p4 || this.objectSize.pos_m2_p4 || this.objectSize.pos_m1_p4 || this.objectSize.pos_0_p4 || this.objectSize.pos_p1_p4 || this.objectSize.pos_p2_p4 || this.objectSize.pos_p3_p4 || this.objectSize.pos_p4_p4)
      this.previewObjOffset += new Vector3(0.0f, 0.0f, num);
    if (this.objectSize.pos_p4_p4 || this.objectSize.pos_p4_p3 || this.objectSize.pos_p4_p2 || this.objectSize.pos_p4_p1 || this.objectSize.pos_p4_0 || this.objectSize.pos_p4_m1 || this.objectSize.pos_p4_m2 || this.objectSize.pos_p4_m3 || this.objectSize.pos_p4_m4)
      this.previewObjOffset += new Vector3(num, 0.0f, 0.0f);
    if (this.objectSize.pos_m4_m4 || this.objectSize.pos_m3_m4 || this.objectSize.pos_m2_m4 || this.objectSize.pos_m1_m4 || this.objectSize.pos_0_m4 || this.objectSize.pos_p1_m4 || this.objectSize.pos_p2_m4 || this.objectSize.pos_p3_m4 || this.objectSize.pos_p4_m4)
      this.previewObjOffset += new Vector3(0.0f, 0.0f, -num);
    if (!this.objectSize.pos_m4_p4 && !this.objectSize.pos_m4_p3 && !this.objectSize.pos_m4_p2 && !this.objectSize.pos_m4_p1 && !this.objectSize.pos_m4_0 && !this.objectSize.pos_m4_m1 && !this.objectSize.pos_m4_m2 && !this.objectSize.pos_m4_m3 && !this.objectSize.pos_m4_m4)
      return;
    this.previewObjOffset += new Vector3(-num, 0.0f, 0.0f);
  }

  private void ChangeCheckedPositions()
  {
    if (this.objectSize == null)
      return;
    bool posM1P1 = this.objectSize.pos_m1_p1;
    bool pos0P1 = this.objectSize.pos_0_p1;
    bool posP1P1 = this.objectSize.pos_p1_p1;
    bool posM10 = this.objectSize.pos_m1_0;
    bool posP10 = this.objectSize.pos_p1_0;
    bool posM1M1 = this.objectSize.pos_m1_m1;
    bool pos0M1 = this.objectSize.pos_0_m1;
    bool posP1M1 = this.objectSize.pos_p1_m1;
    bool posM2P2 = this.objectSize.pos_m2_p2;
    bool posM1P2 = this.objectSize.pos_m1_p2;
    bool pos0P2 = this.objectSize.pos_0_p2;
    bool posP1P2 = this.objectSize.pos_p1_p2;
    bool posP2P2 = this.objectSize.pos_p2_p2;
    bool posP2P1 = this.objectSize.pos_p2_p1;
    bool posP20 = this.objectSize.pos_p2_0;
    bool posP2M1 = this.objectSize.pos_p2_m1;
    bool posP2M2 = this.objectSize.pos_p2_m2;
    bool posP1M2 = this.objectSize.pos_p1_m2;
    bool pos0M2 = this.objectSize.pos_0_m2;
    bool posM1M2 = this.objectSize.pos_m1_m2;
    bool posM2M2 = this.objectSize.pos_m2_m2;
    bool posM2M1 = this.objectSize.pos_m2_m1;
    bool posM20 = this.objectSize.pos_m2_0;
    bool posM2P1 = this.objectSize.pos_m2_p1;
    bool posM3P3 = this.objectSize.pos_m3_p3;
    bool posM2P3 = this.objectSize.pos_m2_p3;
    bool posM1P3 = this.objectSize.pos_m1_p3;
    bool pos0P3 = this.objectSize.pos_0_p3;
    bool posP1P3 = this.objectSize.pos_p1_p3;
    bool posP2P3 = this.objectSize.pos_p2_p3;
    bool posP3P3 = this.objectSize.pos_p3_p3;
    bool posP3P2 = this.objectSize.pos_p3_p2;
    bool posP3P1 = this.objectSize.pos_p3_p1;
    bool posP30 = this.objectSize.pos_p3_0;
    bool posP3M1 = this.objectSize.pos_p3_m1;
    bool posP3M2 = this.objectSize.pos_p3_m2;
    bool posP3M3 = this.objectSize.pos_p3_m3;
    bool posP2M3 = this.objectSize.pos_p2_m3;
    bool posP1M3 = this.objectSize.pos_p1_m3;
    bool pos0M3 = this.objectSize.pos_0_m3;
    bool posM1M3 = this.objectSize.pos_m1_m3;
    bool posM2M3 = this.objectSize.pos_m2_m3;
    bool posM3M3 = this.objectSize.pos_m3_m3;
    bool posM3M2 = this.objectSize.pos_m3_m2;
    bool posM3M1 = this.objectSize.pos_m3_m1;
    bool posM30 = this.objectSize.pos_m3_0;
    bool posM3P1 = this.objectSize.pos_m3_p1;
    bool posM3P2 = this.objectSize.pos_m3_p2;
    bool posM4P4 = this.objectSize.pos_m4_p4;
    bool posM3P4 = this.objectSize.pos_m3_p4;
    bool posM2P4 = this.objectSize.pos_m2_p4;
    bool posM1P4 = this.objectSize.pos_m1_p4;
    bool pos0P4 = this.objectSize.pos_0_p4;
    bool posP1P4 = this.objectSize.pos_p1_p4;
    bool posP2P4 = this.objectSize.pos_p2_p4;
    bool posP3P4 = this.objectSize.pos_p3_p4;
    bool posP4P4 = this.objectSize.pos_p4_p4;
    bool posP4P3 = this.objectSize.pos_p4_p3;
    bool posP4P2 = this.objectSize.pos_p4_p2;
    bool posP4P1 = this.objectSize.pos_p4_p1;
    bool posP40 = this.objectSize.pos_p4_0;
    bool posP4M1 = this.objectSize.pos_p4_m1;
    bool posP4M2 = this.objectSize.pos_p4_m2;
    bool posP4M3 = this.objectSize.pos_p4_m3;
    bool posP4M4 = this.objectSize.pos_p4_m4;
    bool posP3M4 = this.objectSize.pos_p3_m4;
    bool posP2M4 = this.objectSize.pos_p2_m4;
    bool posP1M4 = this.objectSize.pos_p1_m4;
    bool pos0M4 = this.objectSize.pos_0_m4;
    bool posM1M4 = this.objectSize.pos_m1_m4;
    bool posM2M4 = this.objectSize.pos_m2_m4;
    bool posM3M4 = this.objectSize.pos_m3_m4;
    bool posM4M4 = this.objectSize.pos_m4_m4;
    bool posM4M3 = this.objectSize.pos_m4_m3;
    bool posM4M2 = this.objectSize.pos_m4_m2;
    bool posM4M1 = this.objectSize.pos_m4_m1;
    bool posM40 = this.objectSize.pos_m4_0;
    bool posM4P1 = this.objectSize.pos_m4_p1;
    bool posM4P2 = this.objectSize.pos_m4_p2;
    bool posM4P3 = this.objectSize.pos_m4_p3;
    if (!this.moveOnPoints)
    {
      this.objectSize.pos_m1_p1 = posM1M1;
      this.objectSize.pos_p1_p1 = posM1P1;
      this.objectSize.pos_p1_m1 = posP1P1;
      this.objectSize.pos_m1_m1 = posP1M1;
      this.objectSize.pos_0_p1 = posM10;
      this.objectSize.pos_p1_0 = pos0P1;
      this.objectSize.pos_0_m1 = posP10;
      this.objectSize.pos_m1_0 = pos0M1;
      this.objectSize.pos_m2_p2 = posM2M2;
      this.objectSize.pos_m1_p2 = posM2M1;
      this.objectSize.pos_0_p2 = posM20;
      this.objectSize.pos_p1_p2 = posM2P1;
      this.objectSize.pos_p2_p2 = posM2P2;
      this.objectSize.pos_p2_p1 = posM1P2;
      this.objectSize.pos_p2_0 = pos0P2;
      this.objectSize.pos_p2_m1 = posP1P2;
      this.objectSize.pos_p2_m2 = posP2P2;
      this.objectSize.pos_p1_m2 = posP2P1;
      this.objectSize.pos_0_m2 = posP20;
      this.objectSize.pos_m1_m2 = posP2M1;
      this.objectSize.pos_m2_m2 = posP2M2;
      this.objectSize.pos_m2_m1 = posP1M2;
      this.objectSize.pos_m2_0 = pos0M2;
      this.objectSize.pos_m2_p1 = posM1M2;
      this.objectSize.pos_m3_p3 = posM3M3;
      this.objectSize.pos_m2_p3 = posM3M2;
      this.objectSize.pos_m1_p3 = posM3M1;
      this.objectSize.pos_0_p3 = posM30;
      this.objectSize.pos_p1_p3 = posM3P1;
      this.objectSize.pos_p2_p3 = posM3P2;
      this.objectSize.pos_p3_p3 = posM3P3;
      this.objectSize.pos_p3_p2 = posM2P3;
      this.objectSize.pos_p3_p1 = posM1P3;
      this.objectSize.pos_p3_0 = pos0P3;
      this.objectSize.pos_p3_m1 = posP1P3;
      this.objectSize.pos_p3_m2 = posP2P3;
      this.objectSize.pos_p3_m3 = posP3P3;
      this.objectSize.pos_p2_m3 = posP3P2;
      this.objectSize.pos_p1_m3 = posP3P1;
      this.objectSize.pos_0_m3 = posP30;
      this.objectSize.pos_m1_m3 = posP3M1;
      this.objectSize.pos_m2_m3 = posP3M2;
      this.objectSize.pos_m3_m3 = posP3M3;
      this.objectSize.pos_m3_m2 = posP2M3;
      this.objectSize.pos_m3_m1 = posP1M3;
      this.objectSize.pos_m3_0 = pos0M3;
      this.objectSize.pos_m3_p1 = posM1M3;
      this.objectSize.pos_m3_p2 = posM2M3;
      this.objectSize.pos_m4_p4 = posM4M4;
      this.objectSize.pos_m3_p4 = posM4M3;
      this.objectSize.pos_m2_p4 = posM4M2;
      this.objectSize.pos_m1_p4 = posM4M1;
      this.objectSize.pos_0_p4 = posM40;
      this.objectSize.pos_p1_p4 = posM4P1;
      this.objectSize.pos_p2_p4 = posM4P2;
      this.objectSize.pos_p3_p4 = posM4P3;
      this.objectSize.pos_p4_p4 = posM4P4;
      this.objectSize.pos_p4_p3 = posM3P4;
      this.objectSize.pos_p4_p2 = posM2P4;
      this.objectSize.pos_p4_p1 = posM1P4;
      this.objectSize.pos_p4_0 = pos0P4;
      this.objectSize.pos_p4_m1 = posP1P4;
      this.objectSize.pos_p4_m2 = posP2P4;
      this.objectSize.pos_p4_m3 = posP3P4;
      this.objectSize.pos_p4_m4 = posP4P4;
      this.objectSize.pos_p3_m4 = posP4P3;
      this.objectSize.pos_p2_m4 = posP4P2;
      this.objectSize.pos_p1_m4 = posP4P1;
      this.objectSize.pos_0_m4 = posP40;
      this.objectSize.pos_m1_m4 = posP4M1;
      this.objectSize.pos_m2_m4 = posP4M2;
      this.objectSize.pos_m3_m4 = posP4M3;
      this.objectSize.pos_m4_m4 = posP4M4;
      this.objectSize.pos_m4_m3 = posP3M4;
      this.objectSize.pos_m4_m2 = posP2M4;
      this.objectSize.pos_m4_m1 = posP1M4;
      this.objectSize.pos_m4_0 = pos0M4;
      this.objectSize.pos_m4_p1 = posM1M4;
      this.objectSize.pos_m4_p2 = posM2M4;
      this.objectSize.pos_m4_p3 = posM3M4;
    }
    else
    {
      this.objectSize.pos_m1_p1 = posM2M1;
      this.objectSize.pos_p1_p1 = posM2P1;
      this.objectSize.pos_p1_m1 = pos0P1;
      this.objectSize.pos_m1_m1 = pos0M1;
      this.objectSize.pos_0_p1 = posM20;
      this.objectSize.pos_p1_0 = posM1P1;
      this.objectSize.pos_m1_0 = posM1M1;
      this.objectSize.pos_m2_p2 = posP2P2;
      this.objectSize.pos_p2_p1 = posM2P2;
      this.objectSize.pos_p2_0 = posM1P2;
      this.objectSize.pos_p2_m1 = pos0P2;
      this.objectSize.pos_p2_m2 = posP2P2;
      this.objectSize.pos_p1_m2 = posP1P1;
      this.objectSize.pos_0_m2 = posP10;
      this.objectSize.pos_m1_m2 = posP1M1;
      this.objectSize.pos_m2_m2 = posP1M2;
      this.objectSize.pos_m2_m1 = pos0M2;
      this.objectSize.pos_m2_0 = posM1M2;
      this.objectSize.pos_m2_p1 = posM2M2;
      this.objectSize.pos_m3_p3 = posP3P3;
      this.objectSize.pos_m2_p3 = posP3P2;
      this.objectSize.pos_m1_p3 = posP3P1;
      this.objectSize.pos_0_p3 = posP30;
      this.objectSize.pos_p1_p3 = posP3M1;
      this.objectSize.pos_p2_p3 = posP3M2;
      this.objectSize.pos_p3_p3 = posP3M3;
      this.objectSize.pos_p3_p2 = posM3P3;
      this.objectSize.pos_p3_p1 = posM2P3;
      this.objectSize.pos_p3_0 = posM1P3;
      this.objectSize.pos_p3_m1 = pos0P3;
      this.objectSize.pos_p3_m2 = posP1P3;
      this.objectSize.pos_p3_m3 = posP2P3;
      this.objectSize.pos_p2_m3 = posP3P3;
      this.objectSize.pos_p1_m3 = posP3P2;
      this.objectSize.pos_0_m3 = posP3P1;
      this.objectSize.pos_m1_m3 = posP30;
      this.objectSize.pos_m2_m3 = posP3M1;
      this.objectSize.pos_m3_m3 = posP3M2;
      this.objectSize.pos_m3_m2 = posP2M3;
      this.objectSize.pos_m3_m1 = posP1M3;
      this.objectSize.pos_m3_0 = pos0M3;
      this.objectSize.pos_m3_p1 = posM1M3;
      this.objectSize.pos_m3_p2 = posM2M3;
      this.objectSize.pos_m4_p4 = posP4P4;
      this.objectSize.pos_m3_p4 = posP4P3;
      this.objectSize.pos_m2_p4 = posP4P2;
      this.objectSize.pos_m1_p4 = posP4P1;
      this.objectSize.pos_0_p4 = posP40;
      this.objectSize.pos_p1_p4 = posP4M1;
      this.objectSize.pos_p2_p4 = posP4M2;
      this.objectSize.pos_p3_p4 = posP4M3;
      this.objectSize.pos_p4_p4 = posP4M4;
      this.objectSize.pos_p4_p3 = posM4P4;
      this.objectSize.pos_p4_p2 = posM3P4;
      this.objectSize.pos_p4_p1 = posM2P4;
      this.objectSize.pos_p4_0 = posM1P4;
      this.objectSize.pos_p4_m1 = pos0P4;
      this.objectSize.pos_p4_m2 = posP1P4;
      this.objectSize.pos_p4_m3 = posP2P4;
      this.objectSize.pos_p4_m4 = posP3P4;
      this.objectSize.pos_p3_m4 = posP4P4;
      this.objectSize.pos_p2_m4 = posP4P3;
      this.objectSize.pos_p1_m4 = posP4P2;
      this.objectSize.pos_0_m4 = posP4P1;
      this.objectSize.pos_m1_m4 = posP40;
      this.objectSize.pos_m2_m4 = posP4M1;
      this.objectSize.pos_m3_m4 = posP4M2;
      this.objectSize.pos_m4_m4 = posP4M3;
      this.objectSize.pos_m4_m3 = posP3M4;
      this.objectSize.pos_m4_m2 = posP2M4;
      this.objectSize.pos_m4_m1 = posP1M4;
      this.objectSize.pos_m4_0 = pos0M4;
      this.objectSize.pos_m4_p1 = posM1M4;
      this.objectSize.pos_m4_p2 = posM2M4;
      this.objectSize.pos_m4_p3 = posM3M4;
    }
  }

  public void ShowHideSelectorAndPreview()
  {
    if (this.hitSomething && (bool) (UnityEngine.Object) this.hit.collider.GetComponent<GridSquare>())
      this.currentGrid = this.hit.collider.GetComponent<GridSquare>();
    if ((UnityEngine.Object) this.currentGrid == (UnityEngine.Object) null)
    {
      this.SetMeshRendererState(BuildStateType.disBuild);
    }
    else
    {
      if (this.currentGrid.Created)
      {
        if (this.CheckCellsAreEmpty(this.currentGrid))
        {
          this.ChangeObjMat(this.meshRenderer.gameObject, this.selectorMat);
          this.meshRenderer.enabled = true;
          if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
            this.objectSelector.ShowCanvas();
          if ((bool) (UnityEngine.Object) this.previewObj)
          {
            if (this.hideSelectorOnPreview)
              this.meshRenderer.enabled = false;
            if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas && this.objectSelector.HideCanvasOnPreview)
              this.objectSelector.HideCanvas();
            if (!(bool) (UnityEngine.Object) this.objPreviewMat)
              this.ReapplyOriginalMats();
            this.SetMeshRendererState(BuildStateType.CanBuild);
            this.previewObj.SetActive(true);
          }
        }
        else
        {
          if (this.invalidPlacementFeedback)
          {
            this.ChangeObjMat(this.meshRenderer.gameObject, this.invalidPlacementMat);
            this.meshRenderer.enabled = true;
            if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas && !this.objectSelector.HideCanvasOnPreview)
              this.objectSelector.ShowCanvas();
            if ((bool) (UnityEngine.Object) this.previewObj && this.showInvalidPreviewObj)
            {
              if (!(bool) (UnityEngine.Object) this.invalidPlacementMat)
                this.ReapplyOriginalMats();
              this.SetMeshRendererState(BuildStateType.disBuild);
            }
          }
          else
          {
            this.meshRenderer.enabled = false;
            if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
              this.objectSelector.HideCanvas();
          }
          if ((bool) (UnityEngine.Object) this.previewObj)
          {
            if (this.hideSelectorOnPreview)
              this.meshRenderer.enabled = false;
            if (this.invalidPlacementFeedback && this.showInvalidPreviewObj)
            {
              this.previewObj.SetActive(true);
            }
            else
            {
              this.previewObj.SetActive(false);
              if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas && !this.objectSelector.HideCanvasOnPreview)
                this.objectSelector.HideCanvas();
            }
          }
        }
      }
      this.currentPos = this.gridSelectorPos;
    }
  }

  private bool CheckCellsAreEmpty(GridSquare currentGrid)
  {
    this.GetObjectSizeCheckPositions();
    bool flag = false;
    if ((bool) (UnityEngine.Object) this.objectPlacer && this.objectPlacer.Overwrite && !this.dragBuild)
    {
      if ((bool) (UnityEngine.Object) this.selectedGameObjectToPlace)
      {
        List<bool> boolList = new List<bool>();
        int index = 0;
        if (this.objectSize != null)
        {
          foreach (FieldInfo field in this.objectSize.GetType().GetFields())
          {
            if ((bool) field.GetValue((object) this.objectSize))
            {
              boolList.Add((bool) field.GetValue((object) this.objectSize));
              if (currentGrid.CheckIfOnGrid(this.gridCheckPositions[index]))
                return flag;
            }
            ++index;
          }
        }
      }
      if (currentGrid.CheckIfOnGrid(this.placementCheckPosition))
        return flag;
    }
    else
    {
      if ((bool) (UnityEngine.Object) this.selectedGameObjectToPlace)
      {
        List<bool> boolList = new List<bool>();
        int index = 0;
        if (this.objectSize != null)
        {
          foreach (FieldInfo field in this.objectSize.GetType().GetFields())
          {
            if ((bool) field.GetValue((object) this.objectSize))
            {
              boolList.Add((bool) field.GetValue((object) this.objectSize));
              if (!currentGrid.CheckCellStatus(this.gridCheckPositions[index]))
                return flag;
            }
            ++index;
          }
        }
      }
      if (!currentGrid.CheckCellStatus(this.placementCheckPosition))
        return flag;
    }
    return true;
  }

  public void PlaceObjectIfEmpty(GridSquare currentGrid)
  {
    if (this.CheckCellsAreEmpty(currentGrid))
    {
      this.GetObjectSizeCheckPositions();
      if ((bool) (UnityEngine.Object) this.objectPlacer)
      {
        if (this.objectPlacer.Overwrite && !this.dragBuild)
        {
          this.GORemoveList = new List<GameObject>();
          int index1 = 0;
          if (this.objectSize != null)
          {
            foreach (FieldInfo field in this.objectSize.GetType().GetFields())
            {
              if ((bool) field.GetValue((object) this.objectSize) && !currentGrid.CheckIfOnGrid(this.gridCheckPositions[index1]))
              {
                GameObject gridObject = currentGrid.GetGridObject(this.gridCheckPositions[index1]);
                if ((UnityEngine.Object) gridObject != (UnityEngine.Object) null && !this.GORemoveList.Contains(gridObject))
                  this.GORemoveList.Add(currentGrid.GetGridObject(this.gridCheckPositions[index1]));
              }
              ++index1;
            }
          }
          if (!currentGrid.CheckIfOnGrid(this.placementCheckPosition))
          {
            GameObject gridObject = currentGrid.GetGridObject(this.placementCheckPosition);
            if ((UnityEngine.Object) gridObject != (UnityEngine.Object) null && !this.GORemoveList.Contains(gridObject))
              this.GORemoveList.Add(currentGrid.GetGridObject(this.placementCheckPosition));
          }
          for (int index2 = 0; index2 < this.GORemoveList.Count; ++index2)
          {
            if ((bool) (UnityEngine.Object) this.objectRemover)
              this.objectRemover.RemoveObject(this.GORemoveList[index2], this.GORemoveList[index2].GetComponent<GridObject>().data);
          }
          if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
            this.SetupCanvasOnPreview(this.previewObj, this.objectSize);
        }
        List<Vector3> checkPositions = this.objectPlacer.GetSpecificCheckPositions(this.gridCheckPositions, this.objectSize);
        GridObject.Data gridObjectData = this.BuildGridObject(currentGrid, checkPositions);
        if ((bool) (UnityEngine.Object) this.previewObj && this.previewObj.activeSelf)
        {
          if (!(bool) (UnityEngine.Object) this.previewObj.GetComponent<GridObject>())
          {
            gridObjectData.InstanceId = Guid.NewGuid().ToString();
            if (this.buildTime <= 0)
            {
              this.objectPlacer.TpsPlaceObject(this.selectedGameObjectToPlace, gridObjectData, this.startingLayer, new Action<BeObject>(OnCreateSuccess));
              this.objectPlacer.GetSpecificCheckPositions(this.gridCheckPositions, this.objectSize);
            }
            else
            {
              this.objectPlacer.DelayBuildStart(this.selectedGameObjectToPlace, gridObjectData, this.startingLayer, this.buildTime);
              this.objectPlacer.GetSpecificCheckPositions(this.gridCheckPositions, this.objectSize);
            }
          }
          else
          {
            if (this.previewObjFloorTiles && !this.placeTilesWithObject && (UnityEngine.Object) this.previewObj.transform.Find("FloorTileParent") != (UnityEngine.Object) null)
              UnityEngine.Object.Destroy((UnityEngine.Object) this.previewObj.transform.Find("FloorTileParent").gameObject);
            this.objectPlacer.MoveObject(this.selectedGameObjectToPlace, gridObjectData, this.startingLayer);
            GameObject gameObjectToPlace = this.selectedGameObjectToPlace;
            this.enableAnimation();
            this.previewObj = (GameObject) null;
            this.DeselectPreview();
            this.objectPlacer.BlockCells(checkPositions, gameObjectToPlace, currentGrid);
            this.ReturnAlreadyPlacedObjectOrDeselect();
          }
        }
        else if (this.dragMove)
          this.ReturnObjectToOriginalPlace();
        if (!this.objectPlacer.HideCellsUnderPlacedObj)
          return;
        this.objectPlacer.HidePlacedObjCells(currentGrid, checkPositions);

        void OnCreateSuccess(BeObject beObject)
        {
          if (this.previewObjFloorTiles)
          {
            int num = this.placeTilesWithObject ? 1 : 0;
          }
          this.objectPlacer.BlockCells(checkPositions, beObject.gameObject, currentGrid);
          this.ReturnAlreadyPlacedObjectOrDeselect();
        }
      }
      else
        Debug.Log((object) "To place objects you must have ObjectPlacer component");
    }
    else
    {
      if (!this.dragMove)
        return;
      this.ReturnObjectToOriginalPlace();
    }
  }

  private GridObject.Data BuildGridObject(GridSquare currentGrid, List<Vector3> blockedCells)
  {
    return new GridObject.Data()
    {
      ObjName = this.selectedGameObjectToPlace.name,
      PrefabId = this.prefabId,
      InstanceId = this.instanceId,
      Position = this.placementCheckPosition,
      CheckPositions = blockedCells,
      Offset = this.previewObjOffset,
      OriginalOffset = this.originalOffset,
      Rotation = (float) this.rotate,
      GridSquare = currentGrid,
      ObjSize = this.objectSize,
      MoveOnPoints = this.moveOnPoints,
      UpgradeLevel = !(bool) (UnityEngine.Object) this.selectedGameObjectToPlace || !(bool) (UnityEngine.Object) this.selectedGameObjectToPlace.GetComponent<UpgradeData>() ? 0 : this.selectedGameObjectToPlace.GetComponent<UpgradeData>().CurrentUpgradeLevel
    };
  }

  private void ReturnObjectToOriginalPlace()
  {
    Debug.Log((object) "Returning");
    List<Vector3> checkPositions = new List<Vector3>();
    GridObject.Data data = this.previewObj.GetComponent<GridObject>().data;
    checkPositions.Add(data.Position);
    data.GridSquare.ChangeCellStatus(data.Position, this.previewObj);
    foreach (Vector3 checkPosition in data.CheckPositions)
    {
      data.GridSquare.ChangeCellStatus(checkPosition, this.previewObj);
      checkPositions.Add(checkPosition);
    }
    this.objectPlacer.MoveObject(this.selectedGameObjectToPlace, data, this.startingLayer, true);
    this.previewObj.SetActive(true);
    this.rotate = (int) data.Rotation;
    this.selectedGameObjectToPlace.GetComponent<GridObject>().data.ObjSize = this.selectedGameObjectToPlace.GetComponent<Building>().objSize;
    if ((bool) (UnityEngine.Object) this.objectSelector)
    {
      this.objectSelector.DeselectObject();
      if ((bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
        this.objectSelector.ResetCanvas();
    }
    this.enableAnimation();
    this.previewObj = (GameObject) null;
    if (this.selectedGameObjectToPlaceEntity != null)
    {
      EntityExtension.HideEntityWithLoading(this.selectedGameObjectToPlaceEntity.Id);
      this.selectedGameObjectToPlaceEntity = (CommonEntityData) null;
      this.selectedGameObjectToPlace = (GameObject) null;
    }
    if ((bool) (UnityEngine.Object) this.objectPlacer && this.objectPlacer.HideCellsUnderPlacedObj)
      this.objectPlacer.HidePlacedObjCells(data.GridSquare, checkPositions);
    if (this.moveOnPoints)
      this.moveOnPoints = false;
    this.previewObjOffset = Vector3.zero;
  }

  private void CreatePreviewObject()
  {
    if ((UnityEngine.Object) this.selectedGameObjectToPlace == (UnityEngine.Object) null)
      return;
    if ((bool) (UnityEngine.Object) this.selectedGameObjectToPlace.GetComponent<GridObject>())
    {
      this.previewObj = this.SelectedGameObjectToPlace;
      foreach (IOnBuildingMoveStart component in this.previewObj.GetComponents<IOnBuildingMoveStart>())
        component.OnMoveStart(this.previewObj);
      this.placementCheckPosition = this.previewObj.GetComponent<GridObject>().data.Position;
      if (this.previewObjFloorTiles)
      {
        if ((UnityEngine.Object) this.previewObj.transform.Find("FloorTileParent") != (UnityEngine.Object) null)
          UnityEngine.Object.Destroy((UnityEngine.Object) this.previewObj.transform.Find("FloorTileParent").gameObject);
        this.CreatePreviewObjFloorTiles(false);
      }
    }
    else
    {
      this.previewObj = UnityEngine.Object.Instantiate<GameObject>(this.selectedGameObjectToPlace, this.placementCheckPosition, Quaternion.identity);
      if ((bool) (UnityEngine.Object) this.selectedGameObjectToPlace.GetComponent<UpgradeData>())
      {
        UpgradeData component = this.selectedGameObjectToPlace.GetComponent<UpgradeData>();
        if (component.CurrentUpgradeLevel > 1 && (bool) (UnityEngine.Object) component.UpgradePrefabs[component.CurrentUpgradeLevel - 2])
        {
          this.previewObj.GetComponent<MeshFilter>().sharedMesh = component.UpgradePrefabs[component.CurrentUpgradeLevel - 2].GetComponent<MeshFilter>().sharedMesh;
          this.previewObj.GetComponent<MeshRenderer>().sharedMaterials = component.UpgradePrefabs[component.CurrentUpgradeLevel - 2].GetComponent<MeshRenderer>().sharedMaterials;
        }
      }
      this.objectSize = this.previewObj.GetComponent<Building>().objSize;
      if (this.previewObjFloorTiles)
        this.CreatePreviewObjFloorTiles(true);
      this.previewObj.name = "PreviewObject";
      this.previewObjOffset = Vector3.zero;
      if (!this.rotation)
        this.previewObj.transform.rotation = Quaternion.Euler(0.0f, this.selectedGameObjectToPlace.transform.rotation.eulerAngles.y, 0.0f);
      this.UpdatePreviewObjOffset();
      this.originalOffset = this.previewObjOffset;
    }
    this.previewObj.transform.position = this.placementCheckPosition;
    this.InitMeshRenderer();
    if (!(bool) (UnityEngine.Object) this.objPreviewMat || !(bool) (UnityEngine.Object) this.invalidPlacementMat)
      this.StoreOriginalMats();
    if (this.disableAnimationForPreviewObj)
      this.disableAnimation();
    this.ChangePreviewObjLayer(this.previewObj, 2);
    foreach (IOnSetPreview component in this.previewObj.GetComponents<IOnSetPreview>())
      component.OnPreview(this.previewObj);
    this.ShowHideSelectorAndPreview();
  }

  private void CreatePreviewObjFloorTiles(bool newObject)
  {
    this.GetObjectSizeCheckPositions();
    if (!(bool) (UnityEngine.Object) this.previewObj)
      return;
    GameObject gameObject = new GameObject("FloorTileParent");
    gameObject.transform.position = this.previewObj.transform.position;
    gameObject.transform.parent = this.previewObj.transform;
    List<Vector3> objectSize = this.GetObjectSize(this.objectSize);
    if (this.moveOnPoints & newObject)
    {
      foreach (Vector3 vector3 in objectSize)
        UnityEngine.Object.Instantiate<GameObject>(this.previewObjFloorTilePrefab, vector3 + new Vector3(this.selectedCellSize * 0.5f, this.hoverDistance, this.selectedCellSize * 0.5f), Quaternion.identity, gameObject.transform).name = "previewFloorTile";
    }
    else
    {
      foreach (Vector3 vector3 in objectSize)
        UnityEngine.Object.Instantiate<GameObject>(this.previewObjFloorTilePrefab, vector3 + new Vector3(0.0f, this.hoverDistance, 0.0f), Quaternion.identity, gameObject.transform).name = "previewFloorTile";
    }
  }

  private void StoreOriginalMats()
  {
    this.children = this.previewObj.GetComponentsInChildren<Renderer>();
    if (!(bool) (UnityEngine.Object) this.previewObj.GetComponent<GridObject>())
    {
      this.previewObjOwnMats = new Material[this.children.Length];
      for (int index = 0; index < this.children.Length; ++index)
        this.previewObjOwnMats[index] = this.children[index].sharedMaterial;
    }
    else
      this.previewObjOwnMats = this.previewObj.GetComponent<GridObject>().OwnMats;
  }

  private void ReapplyOriginalMats()
  {
    for (int index = 0; index < this.children.Length; ++index)
      this.children[index].sharedMaterial = this.previewObjOwnMats[index];
  }

  public void InitMeshRenderer()
  {
    this.previewRenders.Clear();
    foreach (SkinnedMeshRenderer componentsInChild in this.previewObj.transform.GetComponentsInChildren<SkinnedMeshRenderer>())
    {
      MaterialPropertyBlock properties = new MaterialPropertyBlock();
      this.previewRenders.Add((Renderer) componentsInChild, properties);
      componentsInChild.GetPropertyBlock(properties);
    }
  }

  private void SetMeshRendererState(BuildStateType type)
  {
    if (this.buildState == type)
      return;
    this.buildState = type;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BuildStateType>("TowerBuildStateChange", this.buildState);
    if ((UnityEngine.Object) this.previewObj == (UnityEngine.Object) null)
      return;
    foreach (KeyValuePair<Renderer, MaterialPropertyBlock> previewRender in this.previewRenders)
    {
      switch (type)
      {
        case BuildStateType.CanBuild:
          previewRender.Value.SetFloat("_Build", 1f);
          previewRender.Value.SetFloat("_Red", 0.0f);
          break;
        case BuildStateType.disBuild:
          previewRender.Value.SetFloat("_Build", 1f);
          previewRender.Value.SetFloat("_Red", 1f);
          break;
        case BuildStateType.CancelBuild:
          previewRender.Value.SetFloat("_Build", 0.0f);
          previewRender.Value.SetFloat("_Red", 0.0f);
          break;
      }
      previewRender.Key.SetPropertyBlock(previewRender.Value);
    }
  }

  public void ResetBuildMaterials(GameObject obj)
  {
    foreach (SkinnedMeshRenderer componentsInChild in obj.transform.GetComponentsInChildren<SkinnedMeshRenderer>())
    {
      MaterialPropertyBlock properties = new MaterialPropertyBlock();
      componentsInChild.GetPropertyBlock(properties);
      properties.SetFloat("_Build", 0.0f);
      properties.SetFloat("_Red", 0.0f);
      componentsInChild.SetPropertyBlock(properties);
    }
  }

  private void disableAnimation()
  {
    if (!(bool) (UnityEngine.Object) this.previewObj)
      return;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<Animator>())
      this.previewObj.GetComponent<Animator>().enabled = false;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponentInChildren<ParticleSystem>())
      ((Component) this.previewObj.GetComponentInChildren<ParticleSystem>()).gameObject.SetActive(false);
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<AnimStateController>())
      this.previewObj.GetComponent<AnimStateController>().enabled = false;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<AimIK>())
      this.previewObj.GetComponent<AimIK>().enabled = false;
    if (!(bool) (UnityEngine.Object) this.previewObj.GetComponent<RVOController>())
      return;
    ((Behaviour) this.previewObj.GetComponent<RVOController>()).enabled = false;
  }

  private void enableAnimation()
  {
    if (!(bool) (UnityEngine.Object) this.previewObj)
      return;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<Animator>())
      this.previewObj.GetComponent<Animator>().enabled = true;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponentInChildren<ParticleSystem>(true))
      ((Component) this.previewObj.GetComponentInChildren<ParticleSystem>(true)).gameObject.SetActive(true);
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<AnimStateController>())
      this.previewObj.GetComponent<AnimStateController>().enabled = true;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<AimIK>())
      this.previewObj.GetComponent<AimIK>().enabled = true;
    if (!(bool) (UnityEngine.Object) this.previewObj.GetComponent<RVOController>())
      return;
    ((Behaviour) this.previewObj.GetComponent<RVOController>()).enabled = true;
  }

  public void ChangeObjMat(GameObject obj, Material newMat)
  {
    if (!this.changeMatColorNotMat && (bool) (UnityEngine.Object) newMat)
    {
      Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>();
      if (this.usePreviewMatsForFloorTiles)
      {
        foreach (Renderer renderer in componentsInChildren)
        {
          if (!(bool) (UnityEngine.Object) renderer.gameObject.GetComponent<ParticleSystem>())
          {
            Material[] materialArray = new Material[renderer.materials.Length];
            for (int index = 0; index < renderer.materials.Length; ++index)
              materialArray[index] = newMat;
            renderer.materials = materialArray;
          }
        }
      }
      else
      {
        foreach (Renderer renderer in componentsInChildren)
        {
          if (!(bool) (UnityEngine.Object) renderer.gameObject.GetComponent<ParticleSystem>() && renderer.gameObject.name != "previewFloorTile")
          {
            Material[] materialArray = new Material[renderer.materials.Length];
            for (int index = 0; index < renderer.materials.Length; ++index)
              materialArray[index] = newMat;
            renderer.materials = materialArray;
          }
        }
      }
    }
    else
    {
      if (!(bool) (UnityEngine.Object) newMat)
        return;
      foreach (Renderer componentsInChild in obj.GetComponentsInChildren<Renderer>())
      {
        Material[] materials = componentsInChild.materials;
        for (int index = 0; index < componentsInChild.materials.Length; ++index)
          materials[index].SetColor("_Color", newMat.GetColor("_Color"));
        componentsInChild.materials = materials;
      }
    }
  }

  public void ChangePreviewObjLayer(GameObject obj, int newLayer)
  {
    obj.layer = newLayer;
    foreach (Component componentsInChild in obj.GetComponentsInChildren<Transform>())
      componentsInChild.gameObject.layer = newLayer;
  }

  private void GetCellPositions()
  {
    float x;
    float z;
    if (this.moveOnPoints)
    {
      x = this.RoundTo(this.hit.point.x - this.hit.transform.position.x, this.selectedCellSize);
      z = this.RoundTo(this.hit.point.z - this.hit.transform.position.z, this.selectedCellSize);
      this.placementCheckPosition = new Vector3(x + this.selectedCellSize * 0.5f, 0.0f, z + this.selectedCellSize * 0.5f) + this.hit.transform.position;
    }
    else
    {
      x = this.RoundTo(this.hit.point.x - this.hit.transform.position.x, this.selectedCellSize) - this.selectedCellSize * 0.5f;
      z = this.RoundTo(this.hit.point.z - this.hit.transform.position.z, this.selectedCellSize) - this.selectedCellSize * 0.5f;
      this.placementCheckPosition = new Vector3(x, 0.0f, z) + this.hit.transform.position;
    }
    this.gridSelectorPos = new Vector3(x, this.hoverDistance, z) + this.hit.transform.position;
    this.gridSelectorPos = this.TrimToThreeDP(this.gridSelectorPos);
    this.placementCheckPosition = this.TrimToThreeDP(this.placementCheckPosition);
  }

  private void GetObjectSizeCheckPositions()
  {
    if (!(bool) (UnityEngine.Object) this.selectedGameObjectToPlace)
      return;
    int i = 0;
    calcPos((float) (-(double) this.selectedCellSize * 4.0), this.selectedCellSize * 4f);
    calcPos((float) (-(double) this.selectedCellSize * 3.0), this.selectedCellSize * 4f);
    calcPos((float) (-(double) this.selectedCellSize * 2.0), this.selectedCellSize * 4f);
    calcPos(-this.selectedCellSize, this.selectedCellSize * 4f);
    calcPos(0.0f, this.selectedCellSize * 4f);
    calcPos(this.selectedCellSize, this.selectedCellSize * 4f);
    calcPos(this.selectedCellSize * 2f, this.selectedCellSize * 4f);
    calcPos(this.selectedCellSize * 3f, this.selectedCellSize * 4f);
    calcPos(this.selectedCellSize * 4f, this.selectedCellSize * 4f);
    calcPos((float) (-(double) this.selectedCellSize * 4.0), this.selectedCellSize * 3f);
    calcPos((float) (-(double) this.selectedCellSize * 3.0), this.selectedCellSize * 3f);
    calcPos((float) (-(double) this.selectedCellSize * 2.0), this.selectedCellSize * 3f);
    calcPos(-this.selectedCellSize, this.selectedCellSize * 3f);
    calcPos(0.0f, this.selectedCellSize * 3f);
    calcPos(this.selectedCellSize, this.selectedCellSize * 3f);
    calcPos(this.selectedCellSize * 2f, this.selectedCellSize * 3f);
    calcPos(this.selectedCellSize * 3f, this.selectedCellSize * 3f);
    calcPos(this.selectedCellSize * 4f, this.selectedCellSize * 3f);
    calcPos((float) (-(double) this.selectedCellSize * 4.0), this.selectedCellSize * 2f);
    calcPos((float) (-(double) this.selectedCellSize * 3.0), this.selectedCellSize * 2f);
    calcPos((float) (-(double) this.selectedCellSize * 2.0), this.selectedCellSize * 2f);
    calcPos(-this.selectedCellSize, this.selectedCellSize * 2f);
    calcPos(0.0f, this.selectedCellSize * 2f);
    calcPos(this.selectedCellSize, this.selectedCellSize * 2f);
    calcPos(this.selectedCellSize * 2f, this.selectedCellSize * 2f);
    calcPos(this.selectedCellSize * 3f, this.selectedCellSize * 2f);
    calcPos(this.selectedCellSize * 4f, this.selectedCellSize * 2f);
    calcPos((float) (-(double) this.selectedCellSize * 4.0), this.selectedCellSize);
    calcPos((float) (-(double) this.selectedCellSize * 3.0), this.selectedCellSize);
    calcPos((float) (-(double) this.selectedCellSize * 2.0), this.selectedCellSize);
    calcPos(-this.selectedCellSize, this.selectedCellSize);
    calcPos(0.0f, this.selectedCellSize);
    calcPos(this.selectedCellSize, this.selectedCellSize);
    calcPos(this.selectedCellSize * 2f, this.selectedCellSize);
    calcPos(this.selectedCellSize * 3f, this.selectedCellSize);
    calcPos(this.selectedCellSize * 4f, this.selectedCellSize);
    calcPos((float) (-(double) this.selectedCellSize * 4.0), 0.0f);
    calcPos((float) (-(double) this.selectedCellSize * 3.0), 0.0f);
    calcPos((float) (-(double) this.selectedCellSize * 2.0), 0.0f);
    calcPos(-this.selectedCellSize, 0.0f);
    this.gridCheckPositions[i] = this.placementCheckPosition;
    i++;
    calcPos(this.selectedCellSize, 0.0f);
    calcPos(this.selectedCellSize * 2f, 0.0f);
    calcPos(this.selectedCellSize * 3f, 0.0f);
    calcPos(this.selectedCellSize * 4f, 0.0f);
    calcPos((float) (-(double) this.selectedCellSize * 4.0), -this.selectedCellSize);
    calcPos((float) (-(double) this.selectedCellSize * 3.0), -this.selectedCellSize);
    calcPos((float) (-(double) this.selectedCellSize * 2.0), -this.selectedCellSize);
    calcPos(-this.selectedCellSize, -this.selectedCellSize);
    calcPos(0.0f, -this.selectedCellSize);
    calcPos(this.selectedCellSize, -this.selectedCellSize);
    calcPos(this.selectedCellSize * 2f, -this.selectedCellSize);
    calcPos(this.selectedCellSize * 3f, -this.selectedCellSize);
    calcPos(this.selectedCellSize * 4f, -this.selectedCellSize);
    calcPos((float) (-(double) this.selectedCellSize * 4.0), (float) (-(double) this.selectedCellSize * 2.0));
    calcPos((float) (-(double) this.selectedCellSize * 3.0), (float) (-(double) this.selectedCellSize * 2.0));
    calcPos((float) (-(double) this.selectedCellSize * 2.0), (float) (-(double) this.selectedCellSize * 2.0));
    calcPos(-this.selectedCellSize, (float) (-(double) this.selectedCellSize * 2.0));
    calcPos(0.0f, (float) (-(double) this.selectedCellSize * 2.0));
    calcPos(this.selectedCellSize, (float) (-(double) this.selectedCellSize * 2.0));
    calcPos(this.selectedCellSize * 2f, (float) (-(double) this.selectedCellSize * 2.0));
    calcPos(this.selectedCellSize * 3f, (float) (-(double) this.selectedCellSize * 2.0));
    calcPos(this.selectedCellSize * 4f, (float) (-(double) this.selectedCellSize * 2.0));
    calcPos((float) (-(double) this.selectedCellSize * 4.0), (float) (-(double) this.selectedCellSize * 3.0));
    calcPos((float) (-(double) this.selectedCellSize * 3.0), (float) (-(double) this.selectedCellSize * 3.0));
    calcPos((float) (-(double) this.selectedCellSize * 2.0), (float) (-(double) this.selectedCellSize * 3.0));
    calcPos(-this.selectedCellSize, (float) (-(double) this.selectedCellSize * 3.0));
    calcPos(0.0f, (float) (-(double) this.selectedCellSize * 3.0));
    calcPos(this.selectedCellSize, (float) (-(double) this.selectedCellSize * 3.0));
    calcPos(this.selectedCellSize * 2f, (float) (-(double) this.selectedCellSize * 3.0));
    calcPos(this.selectedCellSize * 3f, (float) (-(double) this.selectedCellSize * 3.0));
    calcPos(this.selectedCellSize * 4f, (float) (-(double) this.selectedCellSize * 3.0));
    calcPos((float) (-(double) this.selectedCellSize * 4.0), (float) (-(double) this.selectedCellSize * 4.0));
    calcPos((float) (-(double) this.selectedCellSize * 3.0), (float) (-(double) this.selectedCellSize * 4.0));
    calcPos((float) (-(double) this.selectedCellSize * 2.0), (float) (-(double) this.selectedCellSize * 4.0));
    calcPos(-this.selectedCellSize, (float) (-(double) this.selectedCellSize * 4.0));
    calcPos(0.0f, (float) (-(double) this.selectedCellSize * 4.0));
    calcPos(this.selectedCellSize, (float) (-(double) this.selectedCellSize * 4.0));
    calcPos(this.selectedCellSize * 2f, (float) (-(double) this.selectedCellSize * 4.0));
    calcPos(this.selectedCellSize * 3f, (float) (-(double) this.selectedCellSize * 4.0));
    calcPos(this.selectedCellSize * 4f, (float) (-(double) this.selectedCellSize * 4.0));

    Vector3 calcPos(float x, float z)
    {
      Vector3 num = this.placementCheckPosition + new Vector3(x, 0.0f, z);
      this.gridCheckPositions[i] = this.TrimToThreeDP(num);
      Vector3 gridCheckPosition = this.gridCheckPositions[i];
      i++;
      return gridCheckPosition;
    }
  }

  private Vector3 TrimToThreeDP(Vector3 num)
  {
    num.x = float.Parse(num.x.ToString("F3"));
    num.y = float.Parse(num.y.ToString("F3"));
    num.z = float.Parse(num.z.ToString("F3"));
    return num;
  }

  private float RoundTo(float value, float multipleOf)
  {
    float num = !this.moveOnPoints ? Mathf.Ceil(value / multipleOf) * multipleOf : Mathf.Round(value / multipleOf) * multipleOf;
    if ((double) num > (double) this.gridsquare.GridHeight || (double) num > (double) this.gridsquare.GridWidth)
      value -= 0.01f;
    if ((double) value == 0.0)
      value += 0.01f;
    return !this.moveOnPoints ? Mathf.Ceil(value / multipleOf) * multipleOf : Mathf.Round(value / multipleOf) * multipleOf;
  }

  public void SetGameObjectToPlace(int resID)
  {
    this.selectedGameObjectToPlaceEntity = EntityExtension.ShowCommonEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      Building building;
      if (!(bool) (UnityEngine.Object) entity.gameObject.GetComponent<Building>())
      {
        building = entity.gameObject.AddComponent<Building>();
        building.objSize = Building.ObjectSize.Default();
      }
      else
        building = entity.gameObject.SafeAddComponent<Building>();
      entity.transform.GetChild(0).gameObject.SetObjScale(0.7f, 0.7f, 0.7f);
      if (!(bool) (UnityEngine.Object) building)
        return;
      building.SaveStartChecks();
      building.ResetStartChecks();
      this.DragMove = false;
      this.SetGameObjectToPlace(building);
    }));
  }

  public void SetGameObjectToPlace(Building building)
  {
    this.firstSetPos = true;
    if ((bool) (UnityEngine.Object) this.objectSelector && this.objectSelector.HideCanvasOnPreview)
      this.objectSelector.HideCanvas();
    this.selectedGameObjectToPlace = building.gameObject;
    this.startingLayer = this.selectedGameObjectToPlace.layer;
    this.prefabId = building.PrefabId;
    if ((bool) (UnityEngine.Object) building.gameObject.GetComponent<GridObject>())
    {
      GridObject.Data data = building.gameObject.GetComponent<GridObject>().data;
      this.instanceId = data.InstanceId;
      building.objSize = this.CreateObjectSizeInstance(data);
      this.objectSize = data.ObjSize;
    }
    else
      this.instanceId = (string) null;
    this.moveOnPoints = building.MoveOnPoints;
    this.buildTime = building.BuildTime;
    this.CreatePreviewObject();
    if (!(bool) (UnityEngine.Object) building.gameObject.GetComponent<GridObject>())
    {
      this.rotate = 0;
    }
    else
    {
      this.UpdatePreviewObjOffset();
      this.rotate = (int) building.gameObject.GetComponent<GridObject>().data.Rotation;
      this.originalOffset = building.gameObject.GetComponent<GridObject>().data.OriginalOffset;
    }
    if (!(bool) (UnityEngine.Object) this.objectSelector || !(bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
      return;
    if ((bool) (UnityEngine.Object) building.gameObject.GetComponent<GridObject>())
      this.SetupCanvasOnPreview(building.gameObject, building.gameObject.GetComponent<GridObject>().data.ObjSize);
    else
      this.SetupCanvasOnPreview(building.gameObject, building.objSize);
  }

  public Building.ObjectSize CreateObjectSizeInstance(GridObject.Data gridObjectData)
  {
    Building.ObjectSize objectSizeInstance = new Building.ObjectSize();
    FieldInfo[] fields = objectSizeInstance.GetType().GetFields();
    int index = 0;
    if (gridObjectData.ObjSize != null)
    {
      foreach (FieldInfo field in gridObjectData.ObjSize.GetType().GetFields())
      {
        fields[index].SetValue((object) objectSizeInstance, field.GetValue((object) gridObjectData.ObjSize));
        ++index;
      }
    }
    return objectSizeInstance;
  }

  private List<Vector3> GetObjectSize(Building.ObjectSize objSize)
  {
    List<Vector3> objectSize = new List<Vector3>();
    int index = 0;
    if (objSize != null)
    {
      foreach (FieldInfo field in objSize.GetType().GetFields())
      {
        if ((bool) field.GetValue((object) objSize))
          objectSize.Add(this.gridCheckPositions[index]);
        ++index;
      }
    }
    return objectSize;
  }

  public void DeselectPreview()
  {
    if (this.selectedGameObjectToPlaceEntity != null)
    {
      EntityExtension.HideEntityWithLoading(this.selectedGameObjectToPlaceEntity.Id);
      this.selectedGameObjectToPlaceEntity = (CommonEntityData) null;
      this.selectedGameObjectToPlace = (GameObject) null;
    }
    if ((bool) (UnityEngine.Object) this.previewObj)
    {
      if (!(bool) (UnityEngine.Object) this.previewObj.GetComponent<GridObject>())
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) this.previewObj);
        this.previewObj = (GameObject) null;
      }
      this.ShowHideSelectorAndPreview();
      if ((bool) (UnityEngine.Object) this.objectSelector && (bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
      {
        this.objectSelector.SelectorCanvas.transform.position = this.placementCheckPosition + new Vector3(0.0f, this.objectSelector.SelectorCanvasHeight, 0.0f);
        this.snap = false;
      }
    }
    this.rotate = 0;
    this.moveOnPoints = false;
    this.previewObjOffset = Vector3.zero;
    if (!(bool) (UnityEngine.Object) this.objectSelector || !(bool) (UnityEngine.Object) this.objectSelector.SelectorCanvas)
      return;
    this.objectSelector.ResetCanvas();
  }

  private void SetupCanvasOnPreview(GameObject obj, Building.ObjectSize objSize)
  {
    this.objectSelector.HoveredObject = obj;
    this.objectSelector.PreviewObj = true;
    this.objectSelector.GetObjectWidthHeight(this.GetObjectSize(objSize));
    this.objectSelector.AdjustCanvasImage();
  }

  private void DefaultPlacementPos()
  {
    this.placementCheckPosition = new Vector3((float) (0.0 + (double) this.selectedCellSize * 0.5), 0.0f, (float) (0.0 + (double) this.selectedCellSize * 0.5));
    this.placementCheckPosition = this.TrimToThreeDP(this.placementCheckPosition);
    this.GetObjectSizeCheckPositions();
  }
}
