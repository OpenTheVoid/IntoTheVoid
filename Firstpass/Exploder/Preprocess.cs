// Decompiled with JetBrains decompiler
// Type: Exploder.Preprocess
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Exploder;

internal class Preprocess : ExploderTask
{
  public Preprocess(Core Core)
    : base(Core)
  {
    Core.targetFragments = new Dictionary<int, int>(4);
  }

  public override TaskType Type => TaskType.Preprocess;

  public override void Init()
  {
    base.Init();
    this.core.targetFragments.Clear();
  }

  public override bool Run(float frameBudget)
  {
    List<MeshObject> meshList = this.GetMeshList();
    if (meshList.Count == 0)
    {
      this.Watch.Stop();
      this.core.meshSet.Clear();
      return true;
    }
    this.core.meshSet.Clear();
    foreach (MeshObject meshObject in meshList)
    {
      if (this.core.targetFragments[meshObject.id] > 0)
        this.core.meshSet.Add(meshObject);
    }
    this.core.splitMeshIslands = this.core.parameters.SplitMeshIslands;
    this.Watch.Stop();
    return true;
  }

  private List<MeshObject> GetMeshList()
  {
    List<GameObject> gameObjectList;
    if (this.core.parameters.Targets != null)
      gameObjectList = new List<GameObject>((IEnumerable<GameObject>) this.core.parameters.Targets);
    else if (this.core.parameters.DontUseTag)
    {
      Object[] objectsOfType = Object.FindObjectsOfType(typeof (Explodable));
      gameObjectList = new List<GameObject>(objectsOfType.Length);
      foreach (Explodable explodable in objectsOfType)
      {
        if ((bool) (Object) explodable)
          gameObjectList.Add(explodable.gameObject);
      }
    }
    else
      gameObjectList = new List<GameObject>((IEnumerable<GameObject>) GameObject.FindGameObjectsWithTag(ExploderObject.Tag));
    if (this.core.parameters.ExplodeSelf)
      gameObjectList.Add(this.core.parameters.ExploderGameObject);
    List<MeshObject> meshList = new List<MeshObject>(gameObjectList.Count);
    int num1 = 0;
    Vector3 zero = Vector3.zero;
    int num2 = 0;
    foreach (GameObject o in gameObjectList)
    {
      if ((bool) (Object) o && (this.core.parameters.ExplodeSelf || !((Object) o == (Object) this.core.parameters.ExploderGameObject)) && (!((Object) o != (Object) this.core.parameters.ExploderGameObject) || !this.core.parameters.ExplodeSelf || !this.core.parameters.DisableRadiusScan) && (this.core.parameters.Targets != null || this.IsInRadius(o)))
      {
        List<Preprocess.MeshData> meshData = this.GetMeshData(o);
        int count = meshData.Count;
        for (int index = 0; index < count; ++index)
        {
          Vector3 centroid = meshData[index].centroid;
          if (this.core.parameters.Targets != null)
          {
            this.core.parameters.Position = centroid;
            zero += centroid;
            ++num2;
          }
          float magnitude = (centroid - this.core.parameters.Position).magnitude;
          meshList.Add(new MeshObject()
          {
            id = num1++,
            mesh = new ExploderMesh(meshData[index].sharedMesh),
            material = meshData[index].sharedMaterial,
            transform = new ExploderTransform(meshData[index].gameObject.transform),
            parent = meshData[index].gameObject.transform.parent,
            position = meshData[index].gameObject.transform.position,
            rotation = meshData[index].gameObject.transform.rotation,
            localScale = meshData[index].gameObject.transform.localScale,
            bakeObject = meshData[index].gameObject,
            distanceRatio = this.GetDistanceRatio(magnitude, this.core.parameters.Radius),
            original = meshData[index].parentObject,
            skinnedOriginal = meshData[index].skinnedBakeOriginal,
            option = o.GetComponent<ExploderOption>()
          });
        }
      }
    }
    if (num2 > 0)
      this.core.parameters.Position = zero / (float) num2;
    if (meshList.Count == 0)
      return meshList;
    if (this.core.parameters.UniformFragmentDistribution || this.core.parameters.Targets != null)
    {
      int num3 = this.core.parameters.TargetFragments / meshList.Count;
      int targetFragments = this.core.parameters.TargetFragments;
      foreach (MeshObject meshObject in meshList)
      {
        this.core.targetFragments[meshObject.id] = num3;
        targetFragments -= num3;
      }
      while (targetFragments > 0)
      {
        --targetFragments;
        ++this.core.targetFragments[meshList[Random.Range(0, meshList.Count - 1)].id];
      }
    }
    else
    {
      float num4 = 0.0f;
      int num5 = 0;
      foreach (MeshObject meshObject in meshList)
        num4 += meshObject.distanceRatio;
      foreach (MeshObject meshObject in meshList)
      {
        this.core.targetFragments[meshObject.id] = (int) ((double) meshObject.distanceRatio / (double) num4 * (double) this.core.parameters.TargetFragments);
        num5 += this.core.targetFragments[meshObject.id];
      }
      if (num5 < this.core.parameters.TargetFragments)
      {
        int num6 = this.core.parameters.TargetFragments - num5;
        while (num6 > 0)
        {
          foreach (MeshObject meshObject in meshList)
          {
            ++this.core.targetFragments[meshObject.id];
            --num6;
            if (num6 == 0)
              break;
          }
        }
      }
    }
    return meshList;
  }

  private List<Preprocess.MeshData> GetMeshData(GameObject obj)
  {
    MeshRenderer[] componentsInChildren1 = obj.GetComponentsInChildren<MeshRenderer>();
    MeshFilter[] componentsInChildren2 = obj.GetComponentsInChildren<MeshFilter>();
    if (componentsInChildren1.Length != componentsInChildren2.Length)
      return new List<Preprocess.MeshData>();
    List<Preprocess.MeshData> meshData1 = new List<Preprocess.MeshData>(componentsInChildren1.Length);
    Preprocess.MeshData meshData2;
    for (int index = 0; index < componentsInChildren1.Length; ++index)
    {
      if (!((Object) componentsInChildren2[index].sharedMesh == (Object) null))
      {
        if (!(bool) (Object) componentsInChildren2[index].sharedMesh || !componentsInChildren2[index].sharedMesh.isReadable)
        {
          Debug.LogWarning((object) ("Mesh is not readable: " + componentsInChildren2[index].name));
        }
        else
        {
          List<Preprocess.MeshData> meshDataList = meshData1;
          meshData2 = new Preprocess.MeshData();
          meshData2.sharedMesh = componentsInChildren2[index].sharedMesh;
          meshData2.sharedMaterial = componentsInChildren1[index].sharedMaterial;
          meshData2.gameObject = componentsInChildren1[index].gameObject;
          meshData2.centroid = componentsInChildren1[index].bounds.center;
          meshData2.parentObject = obj;
          Preprocess.MeshData meshData3 = meshData2;
          meshDataList.Add(meshData3);
        }
      }
    }
    SkinnedMeshRenderer[] componentsInChildren3 = obj.GetComponentsInChildren<SkinnedMeshRenderer>();
    for (int index = 0; index < componentsInChildren3.Length; ++index)
    {
      Mesh mesh = new Mesh();
      componentsInChildren3[index].BakeMesh(mesh);
      GameObject bakeObject = this.core.bakeSkinManager.CreateBakeObject(obj.name);
      bakeObject.AddComponent<MeshFilter>().sharedMesh = mesh;
      MeshRenderer meshRenderer = bakeObject.AddComponent<MeshRenderer>();
      meshRenderer.sharedMaterial = componentsInChildren3[index].material;
      bakeObject.transform.position = componentsInChildren3[index].gameObject.transform.position;
      bakeObject.transform.rotation = componentsInChildren3[index].gameObject.transform.rotation;
      ExploderUtils.SetVisible(bakeObject, false);
      List<Preprocess.MeshData> meshDataList = meshData1;
      meshData2 = new Preprocess.MeshData();
      meshData2.sharedMesh = mesh;
      meshData2.sharedMaterial = meshRenderer.sharedMaterial;
      meshData2.gameObject = bakeObject;
      meshData2.centroid = meshRenderer.bounds.center;
      meshData2.parentObject = bakeObject;
      meshData2.skinnedBakeOriginal = obj;
      Preprocess.MeshData meshData4 = meshData2;
      meshDataList.Add(meshData4);
    }
    return meshData1;
  }

  private float GetDistanceRatio(float distance, float radius)
  {
    return 1f - Mathf.Clamp01(distance / radius);
  }

  private bool IsInRadius(GameObject o)
  {
    Vector3 centroid = ExploderUtils.GetCentroid(o);
    if (!this.core.parameters.UseCubeRadius)
      return (double) this.core.parameters.Radius * (double) this.core.parameters.Radius > (double) (centroid - this.core.parameters.Position).sqrMagnitude;
    Vector3 vector3_1 = this.core.parameters.ExploderGameObject.transform.InverseTransformPoint(centroid);
    Vector3 vector3_2 = this.core.parameters.ExploderGameObject.transform.InverseTransformPoint(this.core.parameters.Position);
    return (double) Mathf.Abs(vector3_1.x - vector3_2.x) < (double) this.core.parameters.CubeRadius.x && (double) Mathf.Abs(vector3_1.y - vector3_2.y) < (double) this.core.parameters.CubeRadius.y && (double) Mathf.Abs(vector3_1.z - vector3_2.z) < (double) this.core.parameters.CubeRadius.z;
  }

  private struct MeshData
  {
    public Mesh sharedMesh;
    public Material sharedMaterial;
    public GameObject gameObject;
    public GameObject parentObject;
    public GameObject skinnedBakeOriginal;
    public Vector3 centroid;
  }
}
