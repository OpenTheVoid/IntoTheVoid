// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.GridRectangle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Decorate;

[ExecuteInEditMode]
[RequireComponent(typeof (MeshFilter), typeof (MeshRenderer), typeof (MeshCollider))]
public class GridRectangle : MonoBehaviour
{
  [Header("坐标系配置")]
  [SerializeField]
  private DecorateType decorateType;
  [SerializeField]
  [Range(0.25f, 300f)]
  public float gridWidth = 1f;
  [SerializeField]
  [Range(0.25f, 300f)]
  public float gridHeight = 1f;
  [Header("mesh配置")]
  [SerializeField]
  public Mesh mesh;
  [Header("meshType(0:普通,1:弧面,2:圆形)")]
  [SerializeField]
  public int RotateMeshType;
  [Header("绘制点偏移坐标,仅在左下角被切割的mesh使用")]
  [SerializeField]
  public Vector2 RotatePos = Vector2.zero;
  [SerializeField]
  [Header("部分格子没办法正好0.25的倍数，尺寸略微改动")]
  public Vector2 Pos;
  [Header("默认mesh,这个别改!")]
  [SerializeField]
  public Mesh defaultMesh;
  [Header("Editor测试，绘制点位显示")]
  [SerializeField]
  public bool isDrawGizmos;
  private MeshCollider _meshCollider;
  private const float GridSize = 0.25f;
  private const float ColliderThickness = 0.01f;
  private List<List<Vector3>> _gridPointGroups;
  private Vector2 _gridCellCount;
  private MeshFilter _meshFilter;
  private MeshRenderer _meshRenderer;
  private bool _isSpecialMesh;
  private int _defaultLayer;
  private float _gridRadius;
  private float raySpacing = 0.1f;
  private float rayLength = 100f;
  private int rayCount = 5;

  private void Start()
  {
    if (!Application.isPlaying)
      this.InitializeEditor();
    else
      this.InitializeAppStart();
  }

  private void OnDestroy()
  {
  }

  public void InitializeEditor()
  {
    if (Application.isPlaying)
      return;
    if ((Object) this.mesh == (Object) null)
      this.mesh = this.defaultMesh;
    this._meshFilter = this.GetComponent<MeshFilter>();
    this._meshFilter.sharedMesh = this.mesh;
    if ((Object) this.mesh != (Object) null && this.mesh.name != "Quad")
      this._isSpecialMesh = true;
    if (this._isSpecialMesh)
    {
      this.transform.localScale = Vector3.one;
      if (this.RotateMeshType == 0)
      {
        Vector3 size = this.mesh.bounds.size;
        float multiple = this.SnapToMultiple((double) size.x > (double) size.z ? size.x : size.z);
        this.gridWidth = multiple;
        this.gridHeight = multiple;
      }
    }
    else
      this.transform.localScale = new Vector3(this.gridWidth, this.gridHeight, 1f);
    this.GenerateCollider();
  }

  private void InitializeAppStart()
  {
    if (!Application.isPlaying)
      return;
    this._defaultLayer = LayerMask.GetMask(new string[1]
    {
      "Default"
    });
    this._gridRadius = 0.125f;
    if ((Object) this.mesh == (Object) null)
      this.mesh = this.defaultMesh;
    if (this.mesh.name != "Quad")
      this._isSpecialMesh = true;
    this._meshCollider = this.GetComponent<MeshCollider>();
    this._gridCellCount = new Vector2((float) Mathf.CeilToInt(this.gridWidth / 0.25f), (float) Mathf.CeilToInt(this.gridHeight / 0.25f));
    this.CreateGridCells();
    this._meshRenderer = this.gameObject.GetComponent<MeshRenderer>();
    if (!((Object) this._meshRenderer != (Object) null) || !((Object) this._meshRenderer.sharedMaterial != (Object) null))
      return;
    MaterialPropertyBlock properties = new MaterialPropertyBlock();
    properties.SetFloat("_TillingA", this._gridCellCount.x);
    properties.SetFloat("_TillingB", this._gridCellCount.y);
    this._meshRenderer.SetPropertyBlock(properties);
  }

  private float SnapToMultiple(float value, float interval = 0.25f)
  {
    return Mathf.Round(value / interval) * interval;
  }

  public void GenerateCollider()
  {
    this._meshCollider = this.gameObject.GetComponent<MeshCollider>();
    this._meshCollider.sharedMesh = this.mesh;
    if (this._isSpecialMesh)
    {
      this._meshCollider.isTrigger = false;
      this._meshCollider.convex = false;
    }
    else
    {
      this._meshCollider.convex = true;
      this._meshCollider.isTrigger = true;
    }
  }

  public void CreateGrid()
  {
    if ((double) this.gridWidth <= 0.0 || (double) this.gridHeight <= 0.0)
      Debug.LogError((object) "Grid dimensions must be positive");
    else if (this.RotateMeshType != 0 && (Object) this.mesh != (Object) null)
    {
      this.CreateGridByRay();
    }
    else
    {
      Vector3 center = this._meshCollider.bounds.center;
      float num1 = this.gridWidth * 0.5f;
      float num2 = this.gridHeight * 0.5f;
      float y = this.transform.localEulerAngles.y;
      Quaternion quaternion = Quaternion.Euler(0.0f, this.decorateType == DecorateType.Wall ? y : 0.0f, 0.0f);
      int capacity1 = Mathf.RoundToInt(this._gridCellCount.x);
      int capacity2 = Mathf.RoundToInt(this._gridCellCount.y);
      float num3 = 0.25f + this.Pos.x;
      float num4 = 0.25f + this.Pos.y;
      this._gridPointGroups = new List<List<Vector3>>(capacity2);
      for (int index1 = 0; index1 <= capacity2; ++index1)
      {
        this._gridPointGroups.Add(new List<Vector3>(capacity1));
        for (int index2 = 0; index2 <= capacity1; ++index2)
        {
          Vector3 localOffset = this.GetLocalOffset((float) index2 - num1 / num3 - this.RotatePos.x, (float) index1 - num2 / num4 - this.RotatePos.y);
          Vector3 vector3 = quaternion * localOffset;
          this._gridPointGroups[index1].Add(center + vector3);
        }
      }
    }
  }

  private void CreateGridByRay()
  {
    Bounds bounds = this.mesh.bounds;
    float num1 = this.CalculateActualStartAngle(this.GetMeshCornerPoints(bounds)) - this.RotatePos.x;
    float num2 = Vector3.Distance(this.transform.position, this.transform.TransformPoint(this.mesh.vertices[0]) with
    {
      y = this.transform.position.y
    });
    Mathf.RoundToInt(this._gridCellCount.x);
    int capacity1 = this.RotateMeshType != 2 ? Mathf.CeilToInt((float) (3.1415927410125732 * (double) num2 / 0.25)) : Mathf.CeilToInt((float) (6.2831854820251465 * (double) num2 / 0.25));
    int capacity2 = Mathf.RoundToInt(this.mesh.bounds.size.y / 0.25f);
    float num3 = bounds.min.y - this.RotatePos.y;
    float num4 = (0.25f + this.Pos.x) / num2;
    float num5 = 0.25f + this.Pos.y;
    this._gridPointGroups = new List<List<Vector3>>(capacity2);
    for (int index1 = 0; index1 <= capacity2; ++index1)
    {
      this._gridPointGroups.Add(new List<Vector3>(capacity1));
      for (int index2 = 0; index2 <= capacity1; ++index2)
      {
        float f = num1 - (float) index2 * num4;
        float y = num3 + (float) index1 * num5;
        Vector3 position = new Vector3(Mathf.Cos(f) * num2, y, Mathf.Sin(f) * num2);
        this._gridPointGroups[index1].Add(this.transform.TransformPoint(position));
      }
    }
  }

  private Vector3[] GetMeshCornerPoints(Bounds bounds)
  {
    return new Vector3[4]
    {
      new Vector3(bounds.min.x, bounds.max.y, bounds.max.z),
      new Vector3(bounds.max.x, bounds.max.y, bounds.max.z),
      new Vector3(bounds.min.x, bounds.min.y, bounds.max.z),
      new Vector3(bounds.max.x, bounds.min.y, bounds.max.z)
    };
  }

  private float CalculateActualStartAngle(Vector3[] corners)
  {
    Vector3 vector3 = (corners[0] + corners[2]) * 0.5f;
    return Mathf.Atan2(vector3.z, vector3.x);
  }

  private float CalculateActualEndAngle(Vector3[] corners)
  {
    Vector3 vector3 = (corners[1] + corners[3]) * 0.5f;
    return Mathf.Atan2(vector3.z, vector3.x);
  }

  private Vector3 GetLocalOffset(float x, float z)
  {
    switch (this.decorateType)
    {
      case DecorateType.Down:
      case DecorateType.Top:
        return new Vector3(x * 0.25f, 0.0f, z * 0.25f);
      case DecorateType.Wall:
        return new Vector3(x * 0.25f, z * 0.25f, 0.0f);
      default:
        return Vector3.zero;
    }
  }

  public void CreateGridCells()
  {
    this.CreateGrid();
    if (this._gridPointGroups != null)
      return;
    Debug.LogError((object) "Failed to create grid points");
  }

  private Vector3 RoundVector3(Vector3 vector, int decimals)
  {
    float num = Mathf.Pow(10f, (float) decimals);
    return new Vector3(Mathf.Round(vector.x * num) / num, Mathf.Round(vector.y * num) / num, Mathf.Round(vector.z * num) / num);
  }

  public void SetPlacementMode(bool isFreePlacement)
  {
    if (!(bool) (Object) this._meshRenderer)
      return;
    Material material = this._meshRenderer.material;
    material.SetFloat("_Width", isFreePlacement ? 0.0f : 0.02f);
    material.SetInt("_GRIDTYPE", isFreePlacement ? 0 : 1);
  }

  public Vector3 GetAbsorbPoint(Vector3 localHitPoint, Vector3 boxSize, Vector3[] points)
  {
    float num1 = 999f;
    Vector3 zero = Vector3.zero;
    float num2 = this._gridRadius + 0.01f;
    bool flag = false;
    int index1 = 0;
    for (int count1 = this._gridPointGroups.Count; index1 < count1 && !flag; ++index1)
    {
      List<Vector3> gridPointGroup = this._gridPointGroups[index1];
      Vector3 b = gridPointGroup[0];
      if (this.decorateType == DecorateType.Wall)
      {
        b.x = localHitPoint.x;
        b.z = localHitPoint.z;
      }
      else
      {
        b.x = localHitPoint.x;
        b.y = localHitPoint.y;
      }
      if ((double) Vector3.Distance(localHitPoint, b) <= (double) num2)
      {
        int index2 = 0;
        for (int count2 = gridPointGroup.Count; index2 < count2; ++index2)
        {
          float num3 = Vector3.Distance(localHitPoint, gridPointGroup[index2]);
          if ((double) num3 < (double) num1)
          {
            num1 = num3;
            zero = gridPointGroup[index2];
            if ((double) num1 <= (double) num2)
            {
              flag = true;
              break;
            }
          }
        }
      }
    }
    if ((double) num1 > 0.25999999046325684)
      return localHitPoint;
    Vector3 center = this.ChangePointCenter(points[1], points[2], zero);
    Vector3 absorbPoint = this.ChangePointCenter(points[1], points[0], center);
    if (Mathf.Approximately(points[0].x, points[1].x) && Mathf.Approximately(points[0].x, points[2].x))
      absorbPoint.x = localHitPoint.x;
    else if (Mathf.Approximately(points[0].y, points[1].y) && Mathf.Approximately(points[0].y, points[2].y))
      absorbPoint.y = localHitPoint.y;
    else if (Mathf.Approximately(points[0].z, points[1].z) && Mathf.Approximately(points[0].z, points[2].z))
      absorbPoint.z = localHitPoint.z;
    return absorbPoint;
  }

  private Vector3 ChangePointCenter(Vector3 point1, Vector3 point2, Vector3 center)
  {
    if ((Mathf.RoundToInt((float) ((double) Vector3.Distance(point1, point2) * 100.0 / 25.0)) & 1) != 0)
    {
      Vector3 vector3 = (double) Vector3.Distance(point1, center) <= (double) Vector3.Distance(point2, center) ? (point2 - point1).normalized : (point1 - point2).normalized;
      center += vector3 * this._gridRadius;
    }
    return center;
  }

  private void OnDrawGizmos()
  {
    Gizmos.color = Color.green;
    this.DrawLines();
  }

  private void DrawLines()
  {
    if (this._gridPointGroups == null || !this.isDrawGizmos)
      return;
    int index1 = 0;
    for (int count1 = this._gridPointGroups.Count; index1 < count1; ++index1)
    {
      List<Vector3> gridPointGroup = this._gridPointGroups[index1];
      int index2 = 0;
      for (int count2 = gridPointGroup.Count; index2 < count2; ++index2)
        Gizmos.DrawSphere(gridPointGroup[index2], 0.05f);
    }
  }

  public int GetRotationY(bool isNeedDir = false, RaycastHit hit = default (RaycastHit))
  {
    int rotationY = Mathf.RoundToInt(this.transform.localEulerAngles.y);
    if (isNeedDir && this.decorateType == DecorateType.Wall)
    {
      Camera decorateCamera = Singleton<DecorateManager>.instance.DecorateCamera;
      if (this.RotateMeshType != 0)
        return this.GetFinalWallRotation(decorateCamera, hit);
      if ((double) Vector3.Dot(this.transform.forward, decorateCamera.transform.forward) > 0.10000000149011612)
      {
        rotationY += 180;
        if (rotationY > 360)
          rotationY -= 360;
      }
    }
    return rotationY;
  }

  public int GetFinalWallRotation(Camera decorateCamera, RaycastHit centerHit)
  {
    List<Vector3> points = this.CollectSamplePoints(decorateCamera, centerHit);
    return points.Count < 2 ? Mathf.RoundToInt(this.transform.localEulerAngles.y) : Mathf.RoundToInt(this.Vector3ToAngle(this.CalculateWallDirection(points)));
  }

  private List<Vector3> CollectSamplePoints(Camera camera, RaycastHit centerHit)
  {
    Vector3 pos = new Vector3(0.5f, 0.5f, 0.0f);
    Ray ray = camera.ViewportPointToRay(pos);
    Vector3 right = camera.transform.right;
    List<Vector3> vector3List = new List<Vector3>();
    vector3List.Add(centerHit.point);
    for (int index = 1; index < this.rayCount; ++index)
    {
      float num = ((float) index - (float) (this.rayCount - 1) / 2f) * this.raySpacing;
      RaycastHit hitInfo;
      if (Physics.Raycast(new Ray(ray.origin + right * num, ray.direction), out hitInfo, this.rayLength, this._defaultLayer) && !((Object) hitInfo.transform != (Object) this.transform))
        vector3List.Add(hitInfo.point);
    }
    return vector3List;
  }

  private Vector3 CalculateWallDirection(List<Vector3> points)
  {
    Vector3 zero = Vector3.zero;
    int num = 0;
    for (int index = 1; index < points.Count; ++index)
    {
      Vector3 normalized = (points[index] - points[index - 1]).normalized;
      zero += normalized;
      ++num;
    }
    if (num <= 0)
      return (points[points.Count - 1] - points[0]).normalized;
    return ((zero / (float) num) with { y = 0.0f }).normalized;
  }

  private float Vector3ToAngle(Vector3 direction)
  {
    direction.y = 0.0f;
    direction.Normalize();
    float angle = Quaternion.LookRotation(direction).eulerAngles.y + 90f;
    if ((double) angle >= 360.0)
      angle -= 360f;
    if ((double) angle < 0.0)
      angle += 360f;
    return angle;
  }

  public DecorateType DecorateType => this.decorateType;
}
