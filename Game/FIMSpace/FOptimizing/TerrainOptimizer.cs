// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.TerrainOptimizer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace FIMSpace.FOptimizing;

[AddComponentMenu("FImpossible Creations/Optimizers 2/Terrain Optimizer", 2)]
public class TerrainOptimizer : 
  ScriptableOptimizer,
  IDropHandler,
  IEventSystemHandler,
  IFHierarchyIcon
{
  [Tooltip("Target terrain component to be optimized")]
  public Terrain Terrain;
  public TerrainCollider TerrainCollider;
  [Tooltip("If you have island type terrain you can feel free to untoggle this, but if you're using continous terrain it should be toggled on")]
  public bool SafeBorders = true;
  [Range(0.0f, 3f)]
  [Tooltip("Amount of used raycast for checking distance to terrain if character is high above terrain (very small performance change)")]
  public int CheckQuality = 2;
  public int spheresInvisible;

  public new string EditorIconPath
  {
    get => PlayerPrefs.GetInt("OptH", 1) == 0 ? "" : "FIMSpace/Optimizers 2/OptTerrIconSmall";
  }

  public new void OnDrop(PointerEventData data)
  {
  }

  protected override void Reset()
  {
    if (this.ToOptimize == null)
      this.ToOptimize = new List<ScriptableLODsController>();
    this.AddTerrainToOptimize();
    this.DrawAutoDistanceToggle = false;
    base.Reset();
    this.DrawDeactivateToggle = false;
    if ((bool) (Object) this.Terrain)
      this.DetectionRadius = this.Terrain.terrainData.size.x / 10f;
    else
      this.DetectionRadius = 80f;
    if ((bool) (Object) this.Terrain)
      this.MaxDistance = this.Terrain.terrainData.size.x * 1.5f;
    else
      this.MaxDistance = 1000f;
  }

  protected override void RefreshInitialSettingsForOptimized()
  {
    base.RefreshInitialSettingsForOptimized();
    this.AddToContainer = false;
  }

  protected override void InitCullingGroups(
    float[] distances,
    float detectionSphereRadius = 2.5f,
    Camera targetCamera = null)
  {
    this.InitBaseCullingVariables(targetCamera);
    this.DistanceLevels = new float[distances.Length + 2];
    this.DistanceLevels[0] = Mathf.Epsilon;
    for (int index = 1; index < distances.Length + 1; ++index)
      this.DistanceLevels[index] = distances[index - 1];
    this.DistanceLevels[this.DistanceLevels.Length - 1] = distances[distances.Length - 1] * 2f;
    this.distancePoint = this.transform.position;
    this.CullingGroup = new CullingGroup()
    {
      targetCamera = targetCamera
    };
    this.visibilitySpheres = this.GetBoundingSpheres();
    this.mainVisibilitySphere = this.visibilitySpheres[0];
    this.sphereState = new int[this.visibilitySpheres.Length];
    for (int index = 0; index < this.sphereState.Length; ++index)
      this.sphereState[index] = 0;
    this.spheresWithLOD = new int[this.LODLevels + 2];
    this.spheresWithLOD[1] = this.visibilitySpheres.Length;
    this.CullingGroup.SetBoundingSpheres(this.visibilitySpheres);
    this.CullingGroup.SetBoundingSphereCount(this.visibilitySpheres.Length);
    this.CullingGroup.onStateChanged = new CullingGroup.StateChanged(((Optimizer_Base) this).CullingGroupStateChanged);
    this.CullingGroup.SetBoundingDistances(this.DistanceLevels);
    this.CullingGroup.SetDistanceReferencePoint(targetCamera.transform);
    this.spheresVisible = 0;
    this.spheresInvisible = this.visibilitySpheres.Length;
    this.distancePoint = this.GetTerrainCenter();
  }

  public override void CullingGroupStateChanged(CullingGroupEvent cullingEvent)
  {
    int index1 = cullingEvent.currentDistance;
    if (index1 == 0)
      index1 = 1;
    if (index1 >= this.spheresWithLOD.Length)
      index1 = this.spheresWithLOD.Length - 1;
    this.sphereState[cullingEvent.index] = index1;
    int index2 = cullingEvent.previousDistance;
    if (index2 == 0)
      index2 = 1;
    if (index2 >= this.spheresWithLOD.Length)
      index2 = this.spheresWithLOD.Length - 1;
    --this.spheresWithLOD[index2];
    ++this.spheresWithLOD[index1];
    if (cullingEvent.hasBecomeInvisible)
    {
      ++this.spheresInvisible;
      --this.spheresVisible;
    }
    if (cullingEvent.hasBecomeVisible)
    {
      --this.spheresInvisible;
      ++this.spheresVisible;
    }
    int num = 0;
    for (int index3 = this.spheresWithLOD.Length - 1; index3 >= 0; --index3)
    {
      if (this.spheresWithLOD[index3] > 0)
        num = index3;
    }
    if (num == 0)
      num = 1;
    this.nearestDistanceLevel = num;
    if (this.nearestDistanceLevel > this.DistanceLevels.Length - 2)
    {
      this.OutOfDistance = true;
      if (this.nearestDistanceLevel > this.DistanceLevels.Length - 1)
        this.FarAway = true;
      else
        this.FarAway = false;
    }
    else
    {
      this.OutOfDistance = false;
      this.FarAway = false;
    }
    if (this.spheresVisible == 0)
      this.OutOfCameraView = true;
    else
      this.OutOfCameraView = false;
    bool flag = false;
    if (this.preNearestDistanceLevel != this.nearestDistanceLevel)
      flag = true;
    else if (this.WasOutOfCameraView != this.OutOfCameraView)
      flag = true;
    else if (this.WasHidden != this.IsHidden)
      flag = true;
    if (!flag)
      return;
    this.RefreshVisibilityState(this.nearestDistanceLevel - 1);
    this.preNearestDistanceLevel = this.nearestDistanceLevel;
  }

  protected BoundingSphere[] GetBoundingSpheres()
  {
    if ((Object) this.Terrain == (Object) null)
      return (BoundingSphere[]) null;
    List<BoundingSphere> boundingSphereList = new List<BoundingSphere>();
    float x = this.Terrain.terrainData.size.x;
    int num1 = Mathf.RoundToInt(x / (this.DetectionRadius * 2f));
    int num2 = Mathf.RoundToInt(this.Terrain.terrainData.size.z / (this.DetectionRadius * 2f));
    float num3 = (float) (1.0 - (double) ((float) num1 * (this.DetectionRadius * 2f) / x) + 1.0) * (this.DetectionRadius * 2f);
    float num4 = (float) (num1 * num2 + num2 + 1);
    float num5 = 0.0f;
    for (int index1 = 0; index1 <= num1; ++index1)
    {
      for (int index2 = 0; index2 <= num2; ++index2)
      {
        Vector3 pos1 = this.Terrain.GetPosition() + (Vector3.right * (float) index1 * num3 + Vector3.right * this.DetectionRadius) + (Vector3.forward * (float) index2 * num3 + Vector3.forward * this.DetectionRadius);
        pos1.y = this.Terrain.SampleHeight(pos1);
        Gizmos.color = Color.HSVToRGB(num5 / num4, 0.9f, 0.8f) with
        {
          a = this.GizmosAlpha
        };
        if (index2 != num2 && index1 != num1)
          boundingSphereList.Add(new BoundingSphere(pos1, this.DetectionRadius));
        Vector3 pos2 = pos1 - Vector3.right * this.DetectionRadius * 1f - Vector3.forward * this.DetectionRadius * 1f;
        pos2.y = this.Terrain.SampleHeight(pos2);
        if (this.SafeBorders)
          boundingSphereList.Add(new BoundingSphere(pos2, this.DetectionRadius));
        else if (index2 != num2 && index1 != num1 && index1 != 0 && index2 != 0)
          boundingSphereList.Add(new BoundingSphere(pos2, this.DetectionRadius));
        ++num5;
      }
    }
    return boundingSphereList.ToArray();
  }

  public override Vector3 GetReferencePosition() => this.distancePoint;

  private bool IsTargetOutside() => false;

  private Vector3 GetNearestPointOnTerrain(Vector3 from) => Vector3.zero;

  private void RefreshTerrainComponents()
  {
    if (!(bool) (Object) this.Terrain)
      this.Terrain = this.GetComponentInChildren<Terrain>();
    if (!(bool) (Object) this.Terrain)
      return;
    this.TerrainCollider = ((Component) this.Terrain).GetComponent<TerrainCollider>();
  }

  private void AddTerrainToOptimize()
  {
    this.RefreshTerrainComponents();
    if (this.ToOptimize.Count == 0)
    {
      this.TryAddLODControllerFor(this.LoadLODReference("Optimizers/Base/FLOD_Terrain Reference"), (Component) this.gameObject.transform, (List<Optimizer_Base>) null);
    }
    else
    {
      if (this.ToOptimize[0] != null)
        return;
      ScriptableLODsController lodController = this.LoadLODReference("Optimizers/Base/FLOD_Terrain Reference").GenerateLODController((Component) this.transform, (ScriptableOptimizer) this);
      if (lodController == null)
        return;
      this.ToOptimize[0] = lodController;
    }
  }

  private bool HaveTerrain()
  {
    if (!(bool) (Object) this.Terrain)
    {
      this.RefreshTerrainComponents();
      if (!(bool) (Object) this.Terrain)
      {
        Debug.LogError((object) ("[OPTIMIZERS] No terrain attached to Optimizer component on object " + this.name));
        return false;
      }
      if (!(bool) (Object) this.TerrainCollider)
      {
        Debug.LogError((object) $"[OPTIMIZERS] Terrain don't have Terrain Collider! ({this.name})");
        return false;
      }
    }
    return (bool) (Object) this.Terrain;
  }

  public float LimitRadius(float value)
  {
    if (this.HaveTerrain() && (Object) this.Terrain.terrainData != (Object) null && (double) value < (double) this.Terrain.terrainData.size.x / 40.0)
      value = this.Terrain.terrainData.size.x / 40f;
    return value;
  }

  private Vector3 GetTerrainCenter()
  {
    return (Object) this.Terrain == (Object) null ? Vector3.zero : this.Terrain.GetPosition() + Vector3.right * (this.Terrain.terrainData.size.x / 2f) + Vector3.forward * (this.Terrain.terrainData.size.z / 2f);
  }

  private float GetMinRadius()
  {
    return (Object) this.Terrain == (Object) null ? 0.0f : Vector3.Distance(this.Terrain.GetPosition(), this.GetTerrainCenter()) + (this.SafeBorders ? this.DetectionRadius : 0.0f);
  }

  public override void OnValidate()
  {
    if (this.ToOptimize == null)
      this.ToOptimize = new List<ScriptableLODsController>();
    this.AddTerrainToOptimize();
    this.DrawAutoDistanceToggle = false;
    this.CullIfNotSee = true;
    this.Hideable = true;
    this.HiddenCullAt = -1;
    this.LimitLODLevels = 5;
    this.DeactivateObject = false;
    this.DrawDeactivateToggle = false;
    base.OnValidate();
    this.DetectionRadius = this.LimitRadius(this.DetectionRadius);
  }

  protected override void OnValidateCheckForStatic()
  {
    this.OptimizingMethod = EOptimizingMethod.Static;
  }

  private void DrawTerrainSphere(float radius, float inRadius = 0.0f)
  {
    if ((Object) this.Terrain == (Object) null)
      return;
    int num1 = Mathf.RoundToInt(this.Terrain.terrainData.size.x / (this.DetectionRadius * 2f));
    int num2 = Mathf.RoundToInt(this.Terrain.terrainData.size.z / (this.DetectionRadius * 2f));
    Vector3 vector3_1 = new Vector3(-1f, 0.0f, 1f);
    Vector3 normalized1 = vector3_1.normalized;
    vector3_1 = new Vector3(1f, 0.0f, 1f);
    Vector3 normalized2 = vector3_1.normalized;
    float num3 = 0.0f;
    if (this.SafeBorders)
    {
      num3 += this.DetectionRadius;
      int num4 = num1 + 1;
      int num5 = num2 + 1;
      num1 = num4 / 2;
      num2 = num5 / 2;
    }
    List<Vector3> v = new List<Vector3>();
    v.Add(this.Terrain.GetPosition() + Vector3.left * num3 + Vector3.left * radius);
    v.Add(this.Terrain.GetPosition() + Vector3.left * num3 + Vector3.left * radius + Vector3.forward * this.Terrain.terrainData.size.z);
    v.Add(this.Terrain.GetPosition() + Vector3.forward * this.Terrain.terrainData.size.z + normalized1 * num3 + normalized1 * radius);
    v.Add(this.Terrain.GetPosition() + Vector3.forward * num3 + Vector3.forward * radius + Vector3.forward * this.Terrain.terrainData.size.z);
    v.Add(this.Terrain.GetPosition() + Vector3.forward * num3 + Vector3.forward * radius + Vector3.forward * this.Terrain.terrainData.size.z + Vector3.right * this.Terrain.terrainData.size.x);
    v.Add(this.Terrain.GetPosition() + Vector3.forward * this.Terrain.terrainData.size.z + normalized2 * num3 + normalized2 * radius + Vector3.right * this.Terrain.terrainData.size.x);
    v.Add(this.Terrain.GetPosition() + Vector3.right * num3 + Vector3.right * radius + Vector3.right * this.Terrain.terrainData.size.x + Vector3.forward * this.Terrain.terrainData.size.z);
    v.Add(this.Terrain.GetPosition() + Vector3.right * num3 + Vector3.right * radius + Vector3.right * this.Terrain.terrainData.size.x);
    v.Add(this.Terrain.GetPosition() - normalized1 * num3 - normalized1 * radius + Vector3.right * this.Terrain.terrainData.size.x);
    v.Add(this.Terrain.GetPosition() + Vector3.back * num3 + Vector3.back * radius + Vector3.right * this.Terrain.terrainData.size.x);
    v.Add(this.Terrain.GetPosition() + Vector3.back * num3 + Vector3.back * radius);
    v.Add(this.Terrain.GetPosition() - normalized2 * num3 - normalized2 * radius);
    this.DrawVertices(v, Vector3.zero);
    if ((double) inRadius == 0.0)
      return;
    float num6 = this.Terrain.terrainData.size.z / (float) num2;
    Vector3 vector3_2 = this.Terrain.GetPosition() + Vector3.left * num3;
    for (int index = 0; index <= num2; ++index)
      Gizmos.DrawRay(vector3_2 + Vector3.forward * num6 * (float) index + Vector3.left * radius, Vector3.left * inRadius);
    Vector3 vector3_3 = this.Terrain.GetPosition() + Vector3.right * (this.Terrain.terrainData.size.x + num3);
    for (int index = 0; index <= num2; ++index)
      Gizmos.DrawRay(vector3_3 + Vector3.forward * num6 * (float) index + Vector3.right * radius, Vector3.right * inRadius);
    float num7 = this.Terrain.terrainData.size.x / (float) num1;
    Vector3 vector3_4 = this.Terrain.GetPosition() + Vector3.forward * (this.Terrain.terrainData.size.z + num3);
    for (int index = 0; index <= num1; ++index)
      Gizmos.DrawRay(vector3_4 + Vector3.right * num7 * (float) index + Vector3.forward * radius, Vector3.forward * inRadius);
    Vector3 vector3_5 = this.Terrain.GetPosition() + Vector3.back * num3;
    for (int index = 0; index <= num1; ++index)
      Gizmos.DrawRay(vector3_5 + Vector3.right * num7 * (float) index + Vector3.back * radius, Vector3.back * inRadius);
    Gizmos.DrawRay(this.Terrain.GetPosition() - normalized2 * num3 - normalized2 * radius, normalized2 * -inRadius);
    Gizmos.DrawRay(this.Terrain.GetPosition() + Vector3.forward * this.Terrain.terrainData.size.z + normalized1 * num3 + normalized1 * radius, normalized1 * inRadius);
    Gizmos.DrawRay(this.Terrain.GetPosition() + Vector3.forward * this.Terrain.terrainData.size.z + normalized2 * num3 + normalized2 * radius + Vector3.right * this.Terrain.terrainData.size.x, normalized2 * inRadius);
    Gizmos.DrawRay(this.Terrain.GetPosition() - normalized1 * num3 - normalized1 * radius + Vector3.right * this.Terrain.terrainData.size.x, normalized1 * -inRadius);
    Color color = Gizmos.color;
    Gizmos.color = color * new Color(1f, 1f, 1f, 0.25f);
    this.DrawVertices(v, Vector3.up * radius + Vector3.up * num3 + Vector3.up * this.DetectionRadius);
    this.DrawVertices(v, Vector3.down * radius + Vector3.down * num3 + Vector3.down * this.DetectionRadius);
    this.DrawVerticesVert(v, Vector3.down * radius + Vector3.down * num3 + Vector3.down * this.DetectionRadius);
    Gizmos.color = color;
  }

  private void DrawVertices(List<Vector3> v, Vector3 offset, bool vert = false)
  {
    for (int index = 1; index < v.Count; ++index)
    {
      Gizmos.DrawLine(v[index - 1] + offset, v[index] + offset);
      if (vert)
        Gizmos.DrawRay(v[index - 1] + offset + Vector3.down * (this.MaxDistance + this.DetectionRadius), Vector3.up * (this.MaxDistance + this.DetectionRadius) * 2f);
    }
    Gizmos.DrawLine(v[v.Count - 1] + offset, v[0] + offset);
  }

  private void DrawVerticesVert(List<Vector3> v, Vector3 offset)
  {
    for (int index = 1; index < v.Count; ++index)
      Gizmos.DrawRay(v[index - 1] + offset, -offset * 2f);
    Gizmos.DrawRay(v[v.Count - 1] + offset, -offset * 2f);
  }
}
