// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BuildSystem.PlacementSystem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace CODEROR.Scripts.BuildSystem;

public class PlacementSystem : MonoBehaviour
{
  [SerializeField]
  private float cellSize = 1f;
  [SerializeField]
  private GameObject cellIndicator;
  [SerializeField]
  private GameObject moveGrid;
  [SerializeField]
  private GameObject mouseIndicator;
  [SerializeField]
  private GridInputManager inputManager;
  [SerializeField]
  private Grid grid;
  [SerializeField]
  private MeshRenderer renderPlane;
  [SerializeField]
  private WeaponClickEditManager clickEditManager;
  [SerializeField]
  public PlacementSurfaceMode surfaceMode;
  [SerializeField]
  private Transform curvedSurfaceRoot;
  [SerializeField]
  private float arcRadius = 1f;
  [SerializeField]
  public float arcStartAngleDeg = -45f;
  [SerializeField]
  public float arcEndAngleDeg = 45f;
  private Color nmlClr = new Color(0.66f, 0.66f, 0.66f, 1f);
  private Color hlClr = new Color(0.933f, 0.0f, 0.0f, 1f);
  private Material gridMat;
  private int horizontalCount;
  private int verticalCount;
  private GridCell[,] cellMap;
  private bool[,] canMoveMap;
  private Vector2 validXRange;
  private Vector2 validYRange;
  private Vector3Int lastGridPos = Vector3Int.zero;
  private WallRackShowItem _HoldingGo;
  private WallRackShowItem hitWeaopnItem;
  private WallRackShowItem clickEditWeaopnItem;
  private SpriteRenderer moveGridSprit;
  public bool IsHoldingGo;
  private float clickTime;
  private bool _BeVaild;
  private bool _IsOnClickEdit;
  public Action<Vector3Int> OnDragGoEnd;
  public Action<int, int> OnDragWallItem;
  public Action<int, Vector3> OnClickWallItem;
  public Action<int, int, Vector2> OnRotateWallItem;

  public float GridCellSize => this.cellSize;

  public int HorizontalCount => this.horizontalCount;

  public int VerticalCount => this.verticalCount;

  public bool BeVaild
  {
    get => this._BeVaild;
    set
    {
      this._BeVaild = value;
      this.renderPlane.gameObject.SetActive(value);
      this.ExitClickEdit();
    }
  }

  public bool IsOnClickEdit
  {
    get => this._IsOnClickEdit;
    set => this._IsOnClickEdit = value;
  }

  public WallRackShowItem HoldingGo
  {
    get => this._HoldingGo;
    set
    {
      this._HoldingGo = value;
      if (!(bool) (UnityEngine.Object) this._HoldingGo)
        return;
      Singleton<WeaponWallManager>.instance.EditWeaponItemId = this._HoldingGo.WeaponInfo.seqID;
    }
  }

  private void Awake()
  {
    this.grid.cellSize = Vector3.one * this.cellSize;
    this.gridMat = this.renderPlane.material;
    this.gridMat.SetVector("_Size", (Vector4) (Vector2.one / this.cellSize));
    this.moveGridSprit = this.moveGrid.GetComponent<SpriteRenderer>();
    this.InitMoveObjPos();
    this.CalcuDragCellRound();
    this.InitCellMap();
    Singleton<WeaponWallManager>.instance.InitLockArea(Singleton<WeaponWallManager>.instance.totalAreaCount, Singleton<WeaponWallManager>.instance.unlockAreaCount);
  }

  private void InitMoveObjPos(float angle = 0.0f)
  {
    Vector2 size = this.moveGridSprit.size;
    int num1 = (int) ((double) size.x * 1.0 / ((double) this.cellSize * 1.0));
    int num2 = (int) ((double) size.y * 1.0 / ((double) this.cellSize * 1.0));
    this.moveGrid.transform.localPosition = new Vector3((float) (num1 % 2 == 0 ? (double) this.cellSize : (double) this.cellSize * 0.5), 0.054f, (float) (num2 % 2 == 0 ? (double) this.cellSize : (double) this.cellSize * 0.5));
    this.moveGrid.transform.localEulerAngles = new Vector3(90f, -angle, 0.0f);
  }

  private void CalcuDragCellRound(WeaponData data = null)
  {
    Vector3 localScale = this.renderPlane.transform.localScale;
    if (this.surfaceMode == PlacementSurfaceMode.Arc)
    {
      float num1 = this.arcRadius * (float) (Math.PI / 180.0 * ((double) this.arcEndAngleDeg - (double) this.arcStartAngleDeg));
      int num2 = (int) Mathf.Floor(1f / this.cellSize);
      Vector2 vector = (Vector2) this.gridMat.GetVector("_DefaultScale");
      this.horizontalCount = Mathf.Max(1, (int) ((double) num1 * (double) num2 * (double) vector.x));
      this.verticalCount = (int) ((double) this.renderPlane.transform.localScale.z * (double) num2 * (double) vector.x);
      this.canMoveMap = new bool[this.horizontalCount, this.verticalCount];
      Vector2 vector2 = data != null ? new Vector2((float) data.XCount, (float) data.YCount) : new Vector2(2f, 2f);
      double num3 = 1.0 - (double) vector2.x % 2.0 * 0.5;
      double num4 = 1.0 - (double) vector2.y % 2.0 * 0.5;
      int num5 = 0;
      int num6 = 0;
      foreach (KeyValuePair<int, bool> onLockGrid in Singleton<WeaponWallManager>.instance.onLockGridMap)
      {
        if ((double) onLockGrid.Key < (double) this.horizontalCount * 0.5)
          ++num5;
        else
          ++num6;
      }
      this.validXRange = new Vector2((float) -this.horizontalCount * 0.5f + (float) num5, (float) ((double) this.horizontalCount * 0.5 - 1.0) - (float) num6);
      this.validYRange = new Vector2((float) -this.verticalCount * 0.5f, (float) ((double) this.verticalCount * 0.5 - 1.0));
      int num7 = (int) ((double) vector2.x * 0.5 - num3) + num5;
      int num8 = (int) ((double) vector2.x * 0.5 + num3) + num6;
      int num9 = (int) ((double) vector2.y * 0.5 - num4);
      int num10 = (int) ((double) vector2.y * 0.5 + num4);
      for (int index1 = 0; index1 < this.horizontalCount; ++index1)
      {
        for (int index2 = 0; index2 < this.verticalCount; ++index2)
          this.canMoveMap[index1, index2] = index1 >= num7 && index1 <= this.horizontalCount - num8 && index2 >= num9 && index2 <= this.verticalCount - num10;
      }
    }
    else
    {
      int num11 = (int) Mathf.Floor(1f / this.cellSize);
      Vector2 vector = (Vector2) this.gridMat.GetVector("_DefaultScale");
      this.horizontalCount = (int) ((double) localScale.x * (double) num11 * (double) vector.x);
      this.verticalCount = (int) ((double) localScale.z * (double) num11 * (double) vector.x);
      this.canMoveMap = new bool[this.horizontalCount, this.verticalCount];
      Vector2 vector2 = data != null ? new Vector2((float) data.XCount, (float) data.YCount) : new Vector2(2f, 2f);
      double num12 = 1.0 - (double) vector2.x % 2.0 * 0.5;
      double num13 = 1.0 - (double) vector2.y % 2.0 * 0.5;
      int num14 = 0;
      int num15 = 0;
      foreach (KeyValuePair<int, bool> onLockGrid in Singleton<WeaponWallManager>.instance.onLockGridMap)
      {
        if ((double) onLockGrid.Key < (double) this.horizontalCount * 0.5)
          ++num14;
        else
          ++num15;
      }
      this.validXRange = new Vector2((float) -this.horizontalCount * 0.5f + (float) num14, (float) ((double) this.horizontalCount * 0.5 - 1.0) - (float) num15);
      this.validYRange = new Vector2((float) -this.verticalCount * 0.5f, (float) ((double) this.verticalCount * 0.5 - 1.0));
      int num16 = (int) ((double) vector2.x * 0.5 - num12) + num14;
      int num17 = (int) ((double) vector2.x * 0.5 + num12) + num15;
      int num18 = (int) ((double) vector2.y * 0.5 - num13);
      int num19 = (int) ((double) vector2.y * 0.5 + num13);
      for (int index3 = 0; index3 < this.horizontalCount; ++index3)
      {
        for (int index4 = 0; index4 < this.verticalCount; ++index4)
          this.canMoveMap[index3, index4] = index3 >= num16 && index3 <= this.horizontalCount - num17 && index4 >= num18 && index4 <= this.verticalCount - num19;
      }
    }
  }

  private float ArcAnglePerCellDeg()
  {
    return (this.arcEndAngleDeg - this.arcStartAngleDeg) / (float) Mathf.Max(1, this.horizontalCount);
  }

  private Vector3 ArcCellToWorld(int x, int y)
  {
    float f = (float) (((double) this.arcStartAngleDeg + ((double) x + 0.5) * (double) this.ArcAnglePerCellDeg()) * (Math.PI / 180.0));
    float y1 = ((float) y + 0.5f) * this.cellSize;
    Vector3 position = new Vector3(Mathf.Sin(f) * this.arcRadius, y1, Mathf.Cos(f) * this.arcRadius);
    return !(bool) (UnityEngine.Object) this.curvedSurfaceRoot ? position : this.curvedSurfaceRoot.TransformPoint(position);
  }

  private Vector3 ArcNormalFromAngleRad(float angleRad)
  {
    Vector3 direction = new Vector3(Mathf.Sin(angleRad), 0.0f, Mathf.Cos(angleRad));
    return !(bool) (UnityEngine.Object) this.curvedSurfaceRoot ? direction.normalized : this.curvedSurfaceRoot.TransformDirection(direction).normalized;
  }

  public Vector3 ArcUpWorld
  {
    get => !(bool) (UnityEngine.Object) this.curvedSurfaceRoot ? Vector3.up : this.curvedSurfaceRoot.up;
  }

  public float ArcRadius => this.arcRadius;

  public Transform ArcRoot => this.curvedSurfaceRoot;

  public void ComputeArcCameraPose(
    float angleDeg,
    float viewDistance,
    float viewHeight,
    bool faceWall,
    out Vector3 camPos,
    out Quaternion camRot)
  {
    float f = angleDeg * ((float) Math.PI / 180f);
    Vector3 position = new Vector3(Mathf.Sin(f) * this.arcRadius, 0.0f, Mathf.Cos(f) * this.arcRadius);
    Vector3 vector3_1 = (bool) (UnityEngine.Object) this.curvedSurfaceRoot ? this.curvedSurfaceRoot.TransformPoint(position) : position;
    Vector3 direction = new Vector3(Mathf.Sin(f), 0.0f, Mathf.Cos(f));
    Vector3 vector3_2 = (bool) (UnityEngine.Object) this.curvedSurfaceRoot ? this.curvedSurfaceRoot.TransformDirection(direction).normalized : direction.normalized;
    Vector3 arcUpWorld = this.ArcUpWorld;
    Vector3 forward = faceWall ? -vector3_2 : vector3_2;
    camPos = vector3_1 - vector3_2 * viewDistance + arcUpWorld * viewHeight;
    camRot = Quaternion.LookRotation(forward, arcUpWorld);
  }

  private Vector3Int ArcWorldToCell(Vector3 worldPos)
  {
    Vector3 vector3 = (bool) (UnityEngine.Object) this.curvedSurfaceRoot ? this.curvedSurfaceRoot.InverseTransformPoint(worldPos) : worldPos;
    double num1 = (double) Mathf.Clamp(Mathf.Atan2(vector3.x, vector3.z) * 57.29578f, this.arcStartAngleDeg, this.arcEndAngleDeg);
    float num2 = this.ArcAnglePerCellDeg();
    double arcStartAngleDeg = (double) this.arcStartAngleDeg;
    return new Vector3Int(Mathf.RoundToInt((float) ((num1 - arcStartAngleDeg) / (double) num2 - 0.5)), Mathf.RoundToInt((float) ((double) vector3.y / (double) this.cellSize - 0.5)), 0);
  }

  public void ComputePlacementPose(
    int gridX,
    int gridY,
    out Vector3 worldPos,
    out Quaternion worldRot)
  {
    if (this.surfaceMode == PlacementSurfaceMode.Arc)
    {
      worldPos = this.ArcCellToWorld(gridX, gridY);
      Vector3 forward = this.ArcNormalFromAngleRad((float) (((double) this.arcStartAngleDeg + ((double) gridX + 0.5) * (double) this.ArcAnglePerCellDeg()) * (Math.PI / 180.0)));
      worldRot = Quaternion.LookRotation(forward, Vector3.up);
    }
    else
    {
      Vector3Int vector3Int = new Vector3Int(gridX, gridY, 0);
      worldPos = ((GridLayout) this.grid).CellToWorld(vector3Int);
      worldRot = Quaternion.identity;
    }
  }

  public void ComputePlacementPose(WeaponData data, out Vector3 worldPos, out Quaternion worldRot)
  {
    this.ComputePlacementPose(data.gridPosX, data.gridPosY, out worldPos, out worldRot);
  }

  private void InitCellMap()
  {
    this.cellMap = new GridCell[this.horizontalCount, this.verticalCount];
    for (int _x = 0; _x < this.horizontalCount; ++_x)
    {
      for (int _y = 0; _y < this.verticalCount; ++_y)
        this.cellMap[_x, _y] = new GridCell(_x, _y, this.canMoveMap[_x, _y]);
    }
  }

  private bool CheckCanMove(Vector3Int gridPosition, out bool xForb, out bool yForb)
  {
    if (this.horizontalCount <= 0 || this.verticalCount <= 0 || this.canMoveMap == null)
    {
      xForb = true;
      yForb = true;
      return false;
    }
    int num1 = (int) ((double) this.horizontalCount * 0.5);
    int num2 = (int) ((double) this.verticalCount * 0.5);
    int num3 = gridPosition.x + num1;
    int num4 = gridPosition.y + num2;
    if (num3 < 0 && num4 < 0)
    {
      xForb = true;
      yForb = true;
      return false;
    }
    if (num3 >= this.horizontalCount && num4 >= this.verticalCount)
    {
      xForb = true;
      yForb = true;
      return false;
    }
    xForb = num3 < 0 || num3 >= this.horizontalCount;
    yForb = num4 < 0 || num4 >= this.verticalCount;
    if (xForb)
      num3 = this.lastGridPos.x + num1;
    if (yForb)
      num4 = this.lastGridPos.y + num2;
    return this.canMoveMap[Mathf.Clamp(num3, 0, this.horizontalCount - 1), Mathf.Clamp(num4, 0, this.verticalCount - 1)];
  }

  private Vector2 CheckFixMovePos(Vector2Int pos, int xCount, int yCount)
  {
    int num1 = xCount % 2 == 0 ? pos.x - (xCount / 2 - 1) : pos.x - (xCount - 1) / 2;
    int num2 = xCount % 2 == 0 ? pos.x + xCount / 2 : pos.x + (xCount - 1) / 2;
    int num3 = yCount % 2 == 0 ? pos.y - (yCount / 2 - 1) : pos.y - (yCount - 1) / 2;
    int num4 = yCount % 2 == 0 ? pos.y + yCount / 2 : pos.y + (yCount - 1) / 2;
    Vector2 zero = Vector2.zero;
    if ((double) num1 < (double) this.validXRange.x)
      zero.x = this.validXRange.x - (float) num1;
    else if ((double) num2 > (double) this.validXRange.y)
      zero.x = this.validXRange.y - (float) num2;
    if ((double) num3 < (double) this.validYRange.x)
      zero.y = this.validYRange.x - (float) num3;
    else if ((double) num4 > (double) this.validYRange.y)
      zero.y = this.validYRange.y - (float) num4;
    return zero;
  }

  private bool CheckInputButtonUp()
  {
    if (this.CheckInputButton())
      return false;
    return Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1);
  }

  private bool CheckInputButtonDown() => Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1);

  private bool CheckInputButton() => Input.GetMouseButton(0) || Input.GetMouseButton(1);

  private void Update()
  {
    if (!this.BeVaild)
      return;
    Touch touch;
    if (!this.CheckInputButtonUp())
    {
      if (Input.touchCount == 1)
      {
        touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Ended)
          goto label_26;
      }
      else
        goto label_26;
    }
    if (this.IsHoldingGo)
    {
      if ((double) this.clickTime > 0.0 && (double) this.clickTime <= 0.20000000298023224 && (bool) (UnityEngine.Object) this.hitWeaopnItem)
      {
        this.clickTime = 0.0f;
        if (this.hitWeaopnItem.WeaponInfo != null)
        {
          Singleton<WeaponWallManager>.instance.EditWeaponItemId = this.hitWeaopnItem.WeaponInfo.seqID;
          Action<int, Vector3> onClickWallItem = this.OnClickWallItem;
          if (onClickWallItem != null)
            onClickWallItem(this.hitWeaopnItem.WeaponInfo.seqID, this.hitWeaopnItem.transform.position);
          this.EnterClickEdit(this.hitWeaopnItem);
        }
        this.hitWeaopnItem = (WallRackShowItem) null;
        this.IsOnClickEdit = true;
      }
      else if (!this.IsOnClickEdit && (UnityEngine.Object) this.HoldingGo != (UnityEngine.Object) null && this.HoldingGo.WeaponInfo != null)
      {
        this.clickEditWeaopnItem = (WallRackShowItem) null;
        if (Singleton<WeaponWallManager>.instance.CheckCanPut(new WeaponData()
        {
          gridPosX = this.lastGridPos.x,
          gridPosY = this.lastGridPos.y,
          XCount = this.HoldingGo.WeaponInfo.XCount,
          YCount = this.HoldingGo.WeaponInfo.YCount
        }))
        {
          Singleton<WeaponWallManager>.instance.WrongStateItemId = 0;
          Action<Vector3Int> onDragGoEnd = this.OnDragGoEnd;
          if (onDragGoEnd != null)
            onDragGoEnd(this.lastGridPos);
        }
        else
        {
          if (Singleton<WeaponWallManager>.instance.WrongStateItemId == this.HoldingGo.WeaponInfo.seqID)
          {
            int wrongStateItemId = Singleton<WeaponWallManager>.instance.WrongStateItemId;
            Singleton<WeaponWallManager>.instance.WrongStateItemId = 0;
            Singleton<WeaponWallManager>.instance.RotateWeapon(wrongStateItemId);
          }
          if (this.HoldingGo.WeaponInfo.gridPosX < 10000)
          {
            this.lastGridPos.x = this.HoldingGo.WeaponInfo.gridPosX;
            this.lastGridPos.y = this.HoldingGo.WeaponInfo.gridPosY;
            Action<Vector3Int> onDragGoEnd = this.OnDragGoEnd;
            if (onDragGoEnd != null)
              onDragGoEnd(this.lastGridPos);
          }
          else
          {
            Action<Vector3Int> onDragGoEnd = this.OnDragGoEnd;
            if (onDragGoEnd != null)
              onDragGoEnd(Vector3Int.one * 99999);
          }
        }
        this.HoldingGo.DestroyEntity();
        if ((UnityEngine.Object) this.hitWeaopnItem != (UnityEngine.Object) null)
        {
          this.hitWeaopnItem.ShowEntity();
          this.hitWeaopnItem = (WallRackShowItem) null;
        }
      }
      this.IsHoldingGo = false;
      this.HoldingGo = (WallRackShowItem) null;
      this.cellIndicator.SetActive(false);
      return;
    }
label_26:
    if (!this.CheckInputButtonDown())
    {
      if (Input.touchCount == 1)
      {
        touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began)
          goto label_38;
      }
      else
        goto label_38;
    }
    if ((UnityEngine.Object) this.HoldingGo == (UnityEngine.Object) null && (UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null && EventSystem.current.currentSelectedGameObject.tag != "DragUI")
      return;
    WallRackShowItem weaponMapPosition = this.inputManager.GetChooseWeaponMapPosition(!this.CheckInputButtonDown() ? (Vector3) Input.GetTouch(0).position : Input.mousePosition);
    if ((bool) (UnityEngine.Object) weaponMapPosition)
    {
      this.IsHoldingGo = true;
      this.clickTime += Time.deltaTime;
      this.hitWeaopnItem = weaponMapPosition;
      this.clickEditWeaopnItem = weaponMapPosition;
      if (this.IsOnClickEdit && weaponMapPosition.WeaponInfo != null)
        this.ExitClickEdit(weaponMapPosition.WeaponInfo.seqID);
    }
    else if (this.IsOnClickEdit)
    {
      this.IsOnClickEdit = false;
      this.clickEditWeaopnItem = (WallRackShowItem) null;
      Action<int, Vector3> onClickWallItem = this.OnClickWallItem;
      if (onClickWallItem != null)
        onClickWallItem(-1, Vector3.zero);
      this.ExitClickEdit();
      Singleton<WeaponWallManager>.instance.EditWeaponItemId = 0;
    }
label_38:
    if ((double) this.clickTime > 0.0)
    {
      this.clickTime += Time.deltaTime;
      if ((double) this.clickTime <= 0.20000000298023224 || !((UnityEngine.Object) this.hitWeaopnItem != (UnityEngine.Object) null) || this.hitWeaopnItem.WeaponInfo == null)
        return;
      this.IsHoldingGo = true;
      this.clickTime = 0.0f;
      Singleton<WeaponWallManager>.instance.EditWeaponItemId = this.hitWeaopnItem.WeaponInfo.seqID;
      Action<int, int> onDragWallItem = this.OnDragWallItem;
      if (onDragWallItem != null)
        onDragWallItem(this.hitWeaopnItem.WeaponInfo.seqID, this.hitWeaopnItem.WeaponInfo.resID);
      this.hitWeaopnItem.HideEntity();
    }
    if (!this.CheckInputButton())
    {
      if (Input.touchCount != 1)
        return;
      touch = Input.GetTouch(0);
      if (touch.phase != TouchPhase.Moved)
        return;
    }
    if (!this.IsHoldingGo)
      return;
    Vector3 vector3_1 = !this.CheckInputButton() ? (Vector3) Input.GetTouch(0).position : Input.mousePosition;
    Vector3 vector3_2;
    Vector3Int cell;
    if (this.surfaceMode == PlacementSurfaceMode.Plane)
    {
      vector3_2 = this.inputManager.GetSelectedMapPosition(vector3_1);
      cell = ((GridLayout) this.grid).WorldToCell(vector3_2);
    }
    else
    {
      RaycastHit hit;
      if (!this.inputManager.TryGetPlacementHit(vector3_1, out hit))
        return;
      vector3_2 = hit.point;
      cell = this.ArcWorldToCell(hit.point);
    }
    bool xForb;
    bool yForb;
    if (this.lastGridPos == cell || !this.CheckCanMove(cell, out xForb, out yForb) || !(bool) (UnityEngine.Object) this.HoldingGo || this.HoldingGo.WeaponInfo == null)
      return;
    this.lastGridPos = !xForb ? (!yForb ? cell : new Vector3Int(cell.x, this.lastGridPos.y, cell.z)) : new Vector3Int(this.lastGridPos.x, cell.y, cell.z);
    this.mouseIndicator.transform.position = vector3_2;
    if (this.surfaceMode == PlacementSurfaceMode.Plane)
    {
      this.cellIndicator.transform.position = ((GridLayout) this.grid).CellToWorld(this.lastGridPos);
      Vector3 localPosition = this.cellIndicator.transform.localPosition;
      this.cellIndicator.transform.localPosition = new Vector3(localPosition.x, 0.14f, localPosition.z);
    }
    else
    {
      this.cellIndicator.transform.position = this.ArcCellToWorld(this.lastGridPos.x, this.lastGridPos.y);
      Vector3 forward = this.ArcNormalFromAngleRad((float) (((double) this.arcStartAngleDeg + ((double) this.lastGridPos.x + 0.5) * (double) this.ArcAnglePerCellDeg()) * (Math.PI / 180.0)));
      Transform transform = this.cellIndicator.transform.Find("Square/HoldongRoot");
      if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
        transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }
    if (Singleton<WeaponWallManager>.instance.CheckCanPut(new WeaponData()
    {
      gridPosX = this.lastGridPos.x,
      gridPosY = this.lastGridPos.y,
      XCount = this.HoldingGo.WeaponInfo.XCount,
      YCount = this.HoldingGo.WeaponInfo.YCount
    }, this.HoldingGo.WeaponInfo))
      this.moveGridSprit.color = this.nmlClr;
    else
      this.moveGridSprit.color = this.hlClr;
  }

  public void RotateWeapon(WallRackShowItem weaponItem)
  {
    if (!((UnityEngine.Object) weaponItem != (UnityEngine.Object) null))
      return;
    WeaponData data = new WeaponData();
    data.seqID = weaponItem.WeaponInfo.seqID;
    data.gridPosX = weaponItem.WeaponInfo.gridPosX;
    data.gridPosY = weaponItem.WeaponInfo.gridPosY;
    data.XCount = weaponItem.WeaponInfo.YCount;
    data.YCount = weaponItem.WeaponInfo.XCount;
    int num = weaponItem.WeaponInfo.Direction == 90 ? 0 : 90;
    if (Singleton<WeaponWallManager>.instance.CheckCanPut(data, weaponItem.WeaponInfo))
    {
      Singleton<WeaponWallManager>.instance.WrongStateItemId = 0;
      Vector2 vector2 = this.CheckFixMovePos(new Vector2Int(data.gridPosX, data.gridPosY), data.XCount, data.YCount);
      Action<int, int, Vector2> onRotateWallItem = this.OnRotateWallItem;
      if (onRotateWallItem != null)
        onRotateWallItem(data.seqID, num, vector2);
      this.lastGridPos = new Vector3Int((int) ((double) data.gridPosX + (double) vector2.x), (int) ((double) data.gridPosY + (double) vector2.y), this.lastGridPos.z);
    }
    else
    {
      Singleton<WeaponWallManager>.instance.WrongStateItemId = weaponItem.WeaponInfo.seqID;
      Action<int, int, Vector2> onRotateWallItem = this.OnRotateWallItem;
      if (onRotateWallItem == null)
        return;
      onRotateWallItem(data.seqID, num, Vector2.zero);
    }
  }

  private static double Mod(double a, double b)
  {
    int num = b != 0.0 ? (int) Math.Floor(a / b) : throw new DivideByZeroException("除数不能为零");
    return a - (double) num * b;
  }

  public void InitHoldingGo(WeaponData data)
  {
    int resourceID = data.resID;
    this.cellIndicator.SetActive(true);
    this.moveGridSprit.color = this.nmlClr;
    EntityExtension.Show3DUIEntity(resourceID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      if (!(bool) (UnityEngine.Object) entity)
      {
        LogManager.LogError($"加载武器失败 id={resourceID}");
      }
      else
      {
        if (Singleton<WeaponWallManager>.instance.OnshowWeaponDict.ContainsKey(data.seqID))
        {
          WallRackShowItem wallRackShowItem = Singleton<WeaponWallManager>.instance.OnshowWeaponDict[data.seqID];
          data.gridPosX = wallRackShowItem.WeaponInfo.gridPosX;
          data.gridPosY = wallRackShowItem.WeaponInfo.gridPosY;
          data.XCount = wallRackShowItem.WeaponInfo.XCount;
          data.YCount = wallRackShowItem.WeaponInfo.YCount;
          data.Direction = wallRackShowItem.WeaponInfo.Direction;
        }
        this.moveGridSprit.size = data.Direction != 0 ? new Vector2((float) ((double) data.YCount * (double) this.cellSize + 9.9999997473787516E-05), (float) ((double) data.XCount * (double) this.cellSize + 9.9999997473787516E-05)) : new Vector2((float) ((double) data.XCount * (double) this.cellSize + 9.9999997473787516E-05), (float) ((double) data.YCount * (double) this.cellSize + 9.9999997473787516E-05));
        this.InitMoveObjPos((float) data.Direction);
        this.CalcuDragCellRound(data);
        Transform transform1 = entity.GetComponentInChildren<SkinnedMeshRenderer>().transform;
        entity.transform.SetParent(this.cellIndicator.transform.Find("Square/HoldongRoot"), false);
        entity.transform.localPosition = Vector3.zero + new Vector3(data.OrigonAxis[0], data.OrigonAxis[1], data.OrigonAxis[2]);
        entity.transform.localScale = Vector3.one * data.Scale;
        if (this.surfaceMode == PlacementSurfaceMode.Plane)
        {
          entity.transform.localEulerAngles = new Vector3(data.OriginDirection[1], -90f - data.OriginDirection[0], data.OriginDirection[2]);
        }
        else
        {
          Vector3 forward = this.ArcNormalFromAngleRad((float) (((double) this.arcStartAngleDeg + ((double) data.gridPosX + 0.5) * (double) this.ArcAnglePerCellDeg()) * (Math.PI / 180.0)));
          Transform transform2 = this.cellIndicator.transform.Find("Square/HoldongRoot");
          if ((UnityEngine.Object) transform2 != (UnityEngine.Object) null)
            transform2.rotation = Quaternion.LookRotation(forward, Vector3.up);
          entity.transform.localEulerAngles = new Vector3(data.OriginDirection[1], -90f - data.OriginDirection[0], data.OriginDirection[2]);
        }
        WallRackShowItem component;
        if (entity.gameObject.TryGetComponent<WallRackShowItem>(out component))
        {
          component.WeaponInfo = data;
          component.EntityObj = entity;
        }
        else
        {
          component = entity.gameObject.AddComponent<WallRackShowItem>();
          component.WeaponInfo = data;
          component.EntityObj = entity;
        }
        this.HoldingGo = component;
        Singleton<WeaponWallManager>.instance.RemoveFromUsedGridMap(data);
      }
    }));
  }

  public Vector3 GetGridPos2World(int x, int y)
  {
    if (this.surfaceMode == PlacementSurfaceMode.Arc)
      return this.ArcCellToWorld(x, y);
    Vector3Int vector3Int = new Vector3Int(x, y, 0);
    int num1 = x + (int) ((double) this.horizontalCount * 0.5);
    int num2 = y + (int) ((double) this.verticalCount * 0.5);
    return num1 < 0 || num2 < 0 || num1 >= this.horizontalCount || num2 >= this.verticalCount ? Vector3.zero : ((GridLayout) this.grid).CellToWorld(vector3Int);
  }

  private void EnterClickEdit(WallRackShowItem clickItem)
  {
    if ((UnityEngine.Object) this.clickEditManager == (UnityEngine.Object) null || (UnityEngine.Object) clickItem == (UnityEngine.Object) null)
      return;
    this.clickEditManager.ClickItem = clickItem;
    this.clickEditManager.ShowCanvas((Vector2) this.inputManager.Camera.WorldToScreenPoint(clickItem.GridBG.transform.position), clickItem.WeaponInfo);
    Singleton<WeaponWallManager>.instance.EditWeaponItemId = clickItem.WeaponInfo.seqID;
  }

  public void ExitClickEdit(int checkSelecteId = -1)
  {
    this.IsOnClickEdit = false;
    if ((UnityEngine.Object) this.clickEditManager == (UnityEngine.Object) null)
      return;
    this.clickEditManager.ClickItem = (WallRackShowItem) null;
    this.clickEditManager.HideCanvas();
    if (Singleton<WeaponWallManager>.instance.WrongStateItemId == 0 || Singleton<WeaponWallManager>.instance.WrongStateItemId == checkSelecteId)
      return;
    Singleton<WeaponWallManager>.instance.EditWeaponItemId = Singleton<WeaponWallManager>.instance.WrongStateItemId;
    Singleton<WeaponWallManager>.instance.RotateWeapon(Singleton<WeaponWallManager>.instance.WrongStateItemId);
    Singleton<WeaponWallManager>.instance.WrongStateItemId = 0;
  }
}
