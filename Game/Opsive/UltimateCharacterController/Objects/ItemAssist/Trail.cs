// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemAssist.Trail
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.ItemAssist;

public class Trail : MonoBehaviour
{
  [Tooltip("The minimum distance between the position of the last slice and the current position.")]
  [SerializeField]
  protected float m_MinDistance = 0.01f;
  [Tooltip("The vertical length of the trail.")]
  [SerializeField]
  protected float m_Length = 1f;
  [Tooltip("The maximum number of slices within the trail. A larger value will cause the trail to be longer.")]
  [SerializeField]
  protected int m_MaxSliceCount = 50;
  [Tooltip("The smoothing value of the curve. A larger value will have a smoother curve compared to a smaller value.")]
  [SerializeField]
  protected int m_CurveSmoothness = 10;
  [Tooltip("The steepness of the curve. A value closer to 1 will increase the steepness.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_CurveSteepness = 0.5f;
  [Tooltip("The start color of the trail, near the melee weapon object.")]
  [SerializeField]
  protected Color m_StartColor = Color.white;
  [Tooltip("The end color of the trail.")]
  [SerializeField]
  protected Color m_EndColor = Color.white;
  [Tooltip("The amount of time the slice should be visible.")]
  [SerializeField]
  protected float m_VisibilityTime = 1f;
  private GameObject m_GameObject;
  private Transform m_Transform;
  private Mesh m_Mesh;
  private float m_MinDistanceSquared;
  private Trail.TrailSlice[] m_TrailSlices = new Trail.TrailSlice[4];
  private int m_TrailSlicesIndex = -1;
  private int m_TrailSlicesCount;
  private Trail.TrailSlice[] m_SmoothedTrailSlices;
  private int m_SmoothedTrailSlicesIndex = -1;
  private int m_SmoothedTrailSlicesCount;
  private int m_SmoothedTrailSlicesPrevCount;
  private int m_SmoothedTrailSlicesPrevIndex;
  private List<Vector3> m_Vertices;
  private List<Vector2> m_UVs;
  private List<Color> m_Colors;
  private List<int> m_Triangles;
  private bool m_GenerateSlices;

  private void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    MeshFilter component = this.GetComponent<MeshFilter>();
    if ((Object) component == (Object) null)
    {
      Debug.LogError((object) "Error: Unable to find the MeshFilter component. Enssure the Trail object has been created through the Object Manager.");
    }
    else
    {
      this.m_Mesh = component.mesh;
      this.m_MinDistanceSquared = this.m_MinDistance * this.m_MinDistance;
      int length = this.m_MaxSliceCount * this.m_CurveSmoothness;
      this.m_SmoothedTrailSlices = new Trail.TrailSlice[length];
      this.m_Vertices = new List<Vector3>(length * 2);
      this.m_UVs = new List<Vector2>(length * 2);
      this.m_Colors = new List<Color>(length * 2);
      this.m_Triangles = new List<int>((length - 1) * 6);
    }
  }

  private void OnEnable() => this.m_GenerateSlices = true;

  private void FixedUpdate()
  {
    if (!this.m_GenerateSlices)
      return;
    this.SampleTrail();
  }

  private void LateUpdate()
  {
    this.RemoveOldSlices();
    this.BuildMesh();
  }

  private void SampleTrail()
  {
    if (this.m_TrailSlicesCount != 0 && (double) (this.m_TrailSlices[this.m_TrailSlicesIndex].Point - this.m_Transform.position).sqrMagnitude <= (double) this.m_MinDistanceSquared)
      return;
    if (this.m_TrailSlicesCount > 3)
    {
      --this.m_TrailSlicesIndex;
      if (this.m_TrailSlicesIndex < 0)
        this.m_TrailSlicesIndex += this.m_TrailSlicesCount;
      this.m_SmoothedTrailSlicesIndex = this.m_SmoothedTrailSlicesPrevIndex;
      this.m_SmoothedTrailSlicesCount = this.m_SmoothedTrailSlicesPrevCount;
    }
    this.AddTrailSlice(this.m_Transform.position, this.m_Transform.up);
    if (this.m_TrailSlicesCount <= 3)
      return;
    int index = this.m_TrailSlicesIndex - 1;
    if (index < 0)
      index = this.m_TrailSlicesCount - 1;
    Trail.TrailSlice trailSlice1 = this.m_TrailSlices[index];
    Trail.TrailSlice trailSlice2 = this.m_TrailSlices[this.m_TrailSlicesIndex];
    this.m_SmoothedTrailSlicesPrevIndex = this.m_SmoothedTrailSlicesIndex;
    this.m_SmoothedTrailSlicesPrevCount = this.m_SmoothedTrailSlicesCount;
    this.AddTrailSlice(trailSlice2.Point + (trailSlice2.Point - trailSlice1.Point).normalized, (trailSlice2.Up + trailSlice1.Up) / 2f);
  }

  private void AddTrailSlice(Vector3 point, Vector3 up)
  {
    if (this.m_TrailSlicesCount > 0 && this.m_TrailSlices[this.m_TrailSlicesIndex].Point == point)
      return;
    this.m_TrailSlicesIndex = (this.m_TrailSlicesIndex + 1) % this.m_TrailSlices.Length;
    this.m_TrailSlices[this.m_TrailSlicesIndex].Initialize(point, up);
    if (this.m_TrailSlicesIndex + 1 > this.m_TrailSlicesCount)
      ++this.m_TrailSlicesCount;
    this.SmoothTrailSlice();
  }

  private void SmoothTrailSlice()
  {
    if (this.m_TrailSlicesCount < 4)
      return;
    int index = this.m_TrailSlicesIndex - this.m_TrailSlicesCount + 1;
    if (index < 0)
      index = this.m_TrailSlices.Length + index;
    Vector3 point1 = this.m_TrailSlices[index].Point;
    Vector3 point2 = this.m_TrailSlices[(index + 1) % 4].Point;
    Vector3 point3 = this.m_TrailSlices[(index + 2) % 4].Point;
    Vector3 point4 = this.m_TrailSlices[(index + 3) % 4].Point;
    Vector3 up1 = this.m_TrailSlices[index].Up;
    Vector3 up2 = this.m_TrailSlices[(index + 1) % 4].Up;
    Vector3 up3 = this.m_TrailSlices[(index + 2) % 4].Up;
    Vector3 up4 = this.m_TrailSlices[(index + 3) % 4].Up;
    float num1 = this.CentripetralCatmullRomTime(0.0f, point1, point2);
    float num2 = this.CentripetralCatmullRomTime(num1, point2, point3);
    float t3 = this.CentripetralCatmullRomTime(num2, point3, point4);
    float num3 = (num2 - num1) / (float) this.m_CurveSmoothness;
    for (float t = num1; (double) t < (double) num2; t += num3)
    {
      Vector3 point5 = this.CentripetralCatmullRomValue(point1, point2, point3, point4, 0.0f, num1, num2, t3, t);
      Vector3 up5 = this.CentripetralCatmullRomValue(up1, up2, up3, up4, 0.0f, num1, num2, t3, t);
      this.m_SmoothedTrailSlicesIndex = (this.m_SmoothedTrailSlicesIndex + 1) % this.m_SmoothedTrailSlices.Length;
      this.m_SmoothedTrailSlices[this.m_SmoothedTrailSlicesIndex].Initialize(point5, up5);
      if (this.m_SmoothedTrailSlicesIndex + 1 > this.m_SmoothedTrailSlicesCount)
        ++this.m_SmoothedTrailSlicesCount;
    }
  }

  private float CentripetralCatmullRomTime(float t, Vector3 v0, Vector3 v1)
  {
    return Mathf.Pow(Mathf.Pow(Mathf.Pow(v1.x - v0.x, 2f) + Mathf.Pow(v1.y - v0.y, 2f) + Mathf.Pow(v1.z - v0.z, 2f), 0.5f), this.m_CurveSteepness) + t;
  }

  private Vector3 CentripetralCatmullRomValue(
    Vector3 v0,
    Vector3 v1,
    Vector3 v2,
    Vector3 v3,
    float t0,
    float t1,
    float t2,
    float t3,
    float t)
  {
    Vector3 vector3_1 = (float) (((double) t1 - (double) t) / ((double) t1 - (double) t0)) * v0 + (float) (((double) t - (double) t0) / ((double) t1 - (double) t0)) * v1;
    Vector3 vector3_2 = (float) (((double) t2 - (double) t) / ((double) t2 - (double) t1)) * v1 + (float) (((double) t - (double) t1) / ((double) t2 - (double) t1)) * v2;
    Vector3 vector3_3 = (float) (((double) t3 - (double) t) / ((double) t3 - (double) t2)) * v2 + (float) (((double) t - (double) t2) / ((double) t3 - (double) t2)) * v3;
    Vector3 vector3_4 = (float) (((double) t2 - (double) t) / ((double) t2 - (double) t0)) * vector3_1 + (float) (((double) t - (double) t0) / ((double) t2 - (double) t0)) * vector3_2;
    Vector3 vector3_5 = (float) (((double) t3 - (double) t) / ((double) t3 - (double) t1)) * vector3_2 + (float) (((double) t - (double) t1) / ((double) t3 - (double) t1)) * vector3_3;
    return (float) (((double) t2 - (double) t) / ((double) t2 - (double) t1)) * vector3_4 + (float) (((double) t - (double) t1) / ((double) t2 - (double) t1)) * vector3_5;
  }

  private void RemoveOldSlices()
  {
    if (this.m_TrailSlicesCount == 0)
      return;
    int num1 = this.m_TrailSlicesIndex - this.m_TrailSlicesCount + 1;
    if (num1 < 0)
      num1 = this.m_TrailSlices.Length + num1;
    int trailSlicesCount1 = this.m_TrailSlicesCount;
    for (int index = 0; index < trailSlicesCount1 && (double) this.m_TrailSlices[(num1 + index) % this.m_TrailSlices.Length].Time + (double) this.m_VisibilityTime <= (double) Time.time; ++index)
      --this.m_TrailSlicesCount;
    if (this.m_SmoothedTrailSlicesCount == 0)
      return;
    int num2 = this.m_SmoothedTrailSlicesIndex - this.m_SmoothedTrailSlicesCount + 1;
    if (num2 < 0)
      num2 = this.m_SmoothedTrailSlices.Length + num2;
    int trailSlicesCount2 = this.m_SmoothedTrailSlicesCount;
    for (int index = 0; index < trailSlicesCount2 && (double) this.m_SmoothedTrailSlices[(num2 + index) % this.m_SmoothedTrailSlices.Length].Time + (double) this.m_VisibilityTime <= (double) Time.time; ++index)
    {
      --this.m_SmoothedTrailSlicesCount;
      --this.m_SmoothedTrailSlicesPrevCount;
    }
    if (this.m_TrailSlicesCount != 0 || this.m_SmoothedTrailSlicesCount != 0)
      return;
    this.m_GenerateSlices = false;
    if (ObjectPoolBase.InstantiatedWithPool(this.m_GameObject))
      ObjectPoolBase.Destroy(this.m_GameObject);
    else
      this.m_GameObject.SetActive(false);
  }

  private void BuildMesh()
  {
    this.m_Mesh.Clear();
    if (this.m_TrailSlicesCount < 4)
      return;
    int num1 = this.m_SmoothedTrailSlicesIndex - this.m_SmoothedTrailSlicesCount + 1;
    if (num1 < 0)
      num1 = this.m_SmoothedTrailSlices.Length + num1;
    this.m_Vertices.Clear();
    this.m_UVs.Clear();
    this.m_Colors.Clear();
    this.m_Triangles.Clear();
    for (int index = 0; index < this.m_SmoothedTrailSlicesCount; ++index)
    {
      Trail.TrailSlice smoothedTrailSlice = this.m_SmoothedTrailSlices[(num1 + index) % this.m_SmoothedTrailSlices.Length];
      this.m_Vertices.Add(this.m_Transform.InverseTransformPoint(smoothedTrailSlice.Point));
      this.m_Vertices.Add(this.m_Transform.InverseTransformPoint(smoothedTrailSlice.Point + smoothedTrailSlice.Up * this.m_Length));
      float num2 = Mathf.Max((float) index / (float) (this.m_SmoothedTrailSlicesCount - 1), 0.01f);
      this.m_UVs.Add(new Vector2(num2, 0.0f));
      this.m_UVs.Add(new Vector2(num2, 1f));
      this.m_Colors.Add(Color.Lerp(this.m_EndColor, this.m_StartColor, num2));
      this.m_Colors.Add(Color.clear);
      if (index < this.m_SmoothedTrailSlicesCount - 1)
      {
        this.m_Triangles.Add(index * 2);
        this.m_Triangles.Add(index * 2 + 1);
        this.m_Triangles.Add(index * 2 + 2);
        this.m_Triangles.Add(index * 2 + 2);
        this.m_Triangles.Add(index * 2 + 1);
        this.m_Triangles.Add(index * 2 + 3);
      }
    }
    this.m_Mesh.SetVertices(this.m_Vertices);
    this.m_Mesh.SetUVs(0, this.m_UVs);
    this.m_Mesh.SetColors(this.m_Colors);
    this.m_Mesh.SetTriangles(this.m_Triangles, 0);
  }

  public void StopGeneration()
  {
    this.m_Transform.parent = (Transform) null;
    this.m_GenerateSlices = false;
  }

  private struct TrailSlice
  {
    private Vector3 m_Point;
    private Vector3 m_Up;
    private float m_Time;

    public Vector3 Point => this.m_Point;

    public Vector3 Up => this.m_Up;

    public float Time => this.m_Time;

    public void Initialize(Vector3 point, Vector3 up)
    {
      this.m_Point = point;
      this.m_Up = up;
      this.m_Time = UnityEngine.Time.time;
    }
  }
}
