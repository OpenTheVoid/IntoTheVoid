// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.DecorateRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Decorate;

public class DecorateRoom : MonoBehaviour
{
  [Header("DecorateRoom表ID")]
  public int decorateRoomID;
  [SerializeField]
  [Header("约束类型 0-矩形 1-圆形")]
  public int Type;
  [Header("矩形尺寸")]
  public Vector3 boxSize = new Vector3(10f, 10f, 10f);
  [Header("圆形半径")]
  public float circleRadius = 5f;
  [Header("圆柱高度")]
  public float circleHeight = 5f;
  private readonly List<GridRectangle> _gridRectangle = new List<GridRectangle>();
  private DecorateRoomSht _decorateRoomSht;
  private Camera _camera;
  private int _defaultLayer;
  private readonly int checkLayerMask = ~(1 << LayerManager.CameraIgnore | 1 << LayerManager.Character | 1 << LayerManager.DropLayer | 1 << LayerManager.SelfBullet | 1 << LayerManager.IgnoreRaycast);

  private void Start()
  {
    int index = 0;
    for (int childCount = this.transform.GetChildCount(); index < childCount; ++index)
      this._gridRectangle.Add(this.transform.GetChild(index).GetComponent<GridRectangle>());
    this.SetAllGridActive(false);
    this._defaultLayer = LayerMask.GetMask(new string[1]
    {
      "Default"
    });
  }

  private void OnDestroy()
  {
  }

  private void Update()
  {
  }

  public void FurnitureChange(DecorateFurniture selectFurniture, RaycastHit hit = default (RaycastHit))
  {
    if ((Object) this._camera == (Object) null)
      this._camera = Singleton<DecorateManager>.instance.DecorateCamera;
    if ((Object) hit.collider != (Object) null)
    {
      GridRectangle selectGrid = this.GetSelectGrid(hit.transform);
      if ((Object) selectGrid != (Object) null && selectGrid.DecorateType == selectFurniture.furnitureType)
      {
        int rotationY = selectGrid.GetRotationY((bool) (Object) selectFurniture, hit);
        selectFurniture.UpdateGridRotation(rotationY);
        Vector3 vector3 = hit.point;
        if (!Singleton<DecorateManager>.instance.isFreePlacement)
          vector3 = selectGrid.GetAbsorbPoint(vector3, selectFurniture.BoxSize(), selectFurniture.GetGridPoints());
        else if (selectGrid.DecorateType != DecorateType.Wall)
          vector3.y = selectGrid.transform.position.y;
        selectFurniture.UpdateGridPosition(vector3);
        Vector3[] gridPoints = selectFurniture.GetGridPoints();
        selectFurniture.SetActiveGreen(this.IsFullyContained(selectFurniture, ((IEnumerable<Vector3>) gridPoints).ToList<Vector3>(), selectGrid));
        selectFurniture.gameObject.CustomActive(true);
        return;
      }
    }
    if ((Object) hit.collider == (Object) null)
    {
      if (Physics.Raycast(this._camera.transform.position, this._camera.transform.forward, out hit, 30f, this.checkLayerMask, QueryTriggerInteraction.Ignore))
      {
        selectFurniture.UpdateGridPosition(hit.point);
        selectFurniture.SetActiveInfo(false);
        selectFurniture.gameObject.CustomActive(true);
      }
      else
        selectFurniture.gameObject.CustomActive(false);
    }
    else
    {
      selectFurniture.UpdateGridPosition(hit.point);
      selectFurniture.SetActiveInfo(false);
      selectFurniture.gameObject.CustomActive(true);
    }
  }

  public void SetAllGridActive(bool isActive)
  {
    int index = 0;
    for (int count = this._gridRectangle.Count; index < count; ++index)
    {
      if ((Object) this._gridRectangle[index] != (Object) null)
        this._gridRectangle[index].CustomActive(isActive);
    }
  }

  public void SetTypeGridActive(DecorateType decorateType, DecorateSpecialType specialType)
  {
    bool flag = specialType == DecorateSpecialType.None || specialType == DecorateSpecialType.GroundAndDeskTop;
    int index = 0;
    for (int count = this._gridRectangle.Count; index < count; ++index)
    {
      if ((Object) this._gridRectangle[index] != (Object) null)
        this._gridRectangle[index].CustomActive(decorateType == this._gridRectangle[index].DecorateType & flag);
    }
  }

  public void SetPlacementMode(bool isFreePlacement)
  {
    int index = 0;
    for (int count = this._gridRectangle.Count; index < count; ++index)
    {
      if ((Object) this._gridRectangle[index] != (Object) null)
        this._gridRectangle[index].SetPlacementMode(isFreePlacement);
    }
  }

  private GridRectangle GetSelectGrid(Transform colliderTrans)
  {
    return colliderTrans?.GetComponent<GridRectangle>();
  }

  private bool IsPointInColliderWithSphere(
    DecorateFurniture selectFurniture,
    Vector3 point,
    DecorateType decorateType,
    float radius = 1.3f)
  {
    Vector3 direction;
    switch (decorateType)
    {
      case DecorateType.Top:
        direction = Vector3.up;
        break;
      case DecorateType.Wall:
        direction = -selectFurniture.GetForward();
        break;
      default:
        direction = Vector3.down;
        break;
    }
    point -= direction * 0.5f;
    RaycastHit hitInfo;
    if (Physics.Raycast(point, direction, out hitInfo, radius, this._defaultLayer))
    {
      GridRectangle component = hitInfo.collider.transform.GetComponent<GridRectangle>();
      if ((Object) component != (Object) null && component.DecorateType == decorateType)
        return true;
    }
    return false;
  }

  private bool IsFullyContained(
    DecorateFurniture selectFurniture,
    List<Vector3> rectB,
    GridRectangle gridRectangle)
  {
    DecorateType decorateType = gridRectangle.DecorateType;
    for (int index = rectB.Count - 1; index >= 0; --index)
    {
      Vector3 point = rectB[index];
      if (!this.IsPointInColliderWithSphere(selectFurniture, point, decorateType))
        return false;
    }
    return true;
  }

  public bool InsideTheBox(Vector3 point)
  {
    if (this.Type == 0)
    {
      Vector3 vector3 = this.boxSize * 0.5f;
      return (double) Mathf.Abs(point.x - this.transform.position.x) <= (double) vector3.x && (double) Mathf.Abs(point.y - this.transform.position.y) <= (double) vector3.y && (double) Mathf.Abs(point.z - this.transform.position.z) <= (double) vector3.z;
    }
    Vector3 vector3_1 = point - this.transform.position;
    return (double) vector3_1.x * (double) vector3_1.x + (double) vector3_1.z * (double) vector3_1.z <= (double) this.circleRadius * (double) this.circleRadius && (double) Mathf.Abs(vector3_1.y) <= (double) this.circleHeight * 0.5;
  }

  private void OnDrawGizmosSelected()
  {
    Gizmos.color = Color.yellow;
    if (this.Type == 0)
      Gizmos.DrawWireCube(this.transform.position, this.boxSize);
    else
      DecorateRoom.DrawWireCylinder(this.transform.position, this.transform.rotation, this.circleRadius, this.circleHeight, 32 /*0x20*/);
  }

  private static void DrawWireCylinder(
    Vector3 center,
    Quaternion rot,
    float radius,
    float height,
    int segments)
  {
    Vector3 vector3_1 = rot * Vector3.up;
    Vector3 vector3_2 = rot * Vector3.right;
    Vector3 vector3_3 = rot * Vector3.forward;
    float num = height * 0.5f;
    Vector3 vector3_4 = center + vector3_1 * num;
    Vector3 vector3_5 = center - vector3_1 * num;
    Vector3[] vector3Array1 = new Vector3[segments + 1];
    Vector3[] vector3Array2 = new Vector3[segments + 1];
    for (int index = 0; index <= segments; ++index)
    {
      float f = 6.28318548f * (float) index / (float) segments;
      Vector3 vector3_6 = Mathf.Cos(f) * vector3_2 + Mathf.Sin(f) * vector3_3;
      vector3Array1[index] = vector3_4 + vector3_6 * radius;
      vector3Array2[index] = vector3_5 + vector3_6 * radius;
    }
    for (int index = 0; index < segments; ++index)
    {
      Gizmos.DrawLine(vector3Array1[index], vector3Array1[index + 1]);
      Gizmos.DrawLine(vector3Array2[index], vector3Array2[index + 1]);
      if ((index & 3) == 0)
        Gizmos.DrawLine(vector3Array1[index], vector3Array2[index]);
    }
  }
}
