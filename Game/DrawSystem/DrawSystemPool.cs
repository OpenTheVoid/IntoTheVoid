// Decompiled with JetBrains decompiler
// Type: DrawSystem.DrawSystemPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace DrawSystem;

public class DrawSystemPool : BattleSingletonBase<DrawSystemPool>
{
  private GameObject combinedRoot;
  public Dictionary<DrawType, Material> materialDic;
  public Dictionary<DrawType, string[]> colorNameDic;
  private Dictionary<MeshType, Queue<DrawSystemMesh>> poolDic;

  public GameObject DrawSystemPoolRoot
  {
    get
    {
      this.TryInitializeRoot();
      return this.combinedRoot;
    }
  }

  public override void OnEnter()
  {
    this.materialDic = new Dictionary<DrawType, Material>();
    ResourceManager.LoadAsset<Material>("Assets/ABResources/UI/DrawSystem/Materials/SolidMaterial.mat", (CallBack<Material>) (mat => this.materialDic[DrawType.Solid] = mat));
    ResourceManager.LoadAsset<Material>("Assets/ABResources/UI/DrawSystem/Materials/OutlineMaterial.mat", (CallBack<Material>) (mat => this.materialDic[DrawType.Wire] = mat));
    ResourceManager.LoadAsset<Material>("Assets/ABResources/UI/DrawSystem/Materials/OutlineMaterial.mat", (CallBack<Material>) (mat => this.materialDic[DrawType.Outline] = mat));
    this.colorNameDic = new Dictionary<DrawType, string[]>()
    {
      {
        DrawType.Solid,
        new string[1]{ "_Color" }
      },
      {
        DrawType.Wire,
        new string[2]
        {
          "_WireframeFrontColor",
          "_WireframeBackColor"
        }
      },
      {
        DrawType.Outline,
        new string[1]{ "_BaseColor" }
      }
    };
    this.poolDic = new Dictionary<MeshType, Queue<DrawSystemMesh>>();
  }

  protected override void OnExit()
  {
    this.materialDic = (Dictionary<DrawType, Material>) null;
    if (this.poolDic != null)
    {
      foreach (KeyValuePair<MeshType, Queue<DrawSystemMesh>> keyValuePair in this.poolDic)
      {
        MeshType meshType;
        Queue<DrawSystemMesh> drawSystemMeshQueue;
        keyValuePair.Deconstruct(out meshType, out drawSystemMeshQueue);
        foreach (DrawSystemMesh drawSystemMesh in drawSystemMeshQueue)
          UnityEngine.Object.Destroy((UnityEngine.Object) drawSystemMesh.obj);
      }
      this.poolDic.Clear();
      this.poolDic = (Dictionary<MeshType, Queue<DrawSystemMesh>>) null;
    }
    UnityEngine.Object.Destroy((UnityEngine.Object) this.combinedRoot);
  }

  private void TryInitializeRoot()
  {
    if ((UnityEngine.Object) this.combinedRoot != (UnityEngine.Object) null)
      return;
    this.combinedRoot = new GameObject("DrawSystemPoolRoot");
  }

  public DrawSystemMesh GenerateTriangleFromPool(
    Vector3 point1,
    Vector3 point2,
    Vector3 point3,
    Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Triangle))
      this.poolDic.Add(MeshType.Triangle, new Queue<DrawSystemMesh>());
    Mesh mesh = new Mesh();
    Vector3[] vector3Array = new Vector3[3]
    {
      point1,
      point2,
      point3
    };
    int[] numArray = new int[3]{ 0, 1, 2 };
    mesh.vertices = vector3Array;
    mesh.triangles = numArray;
    mesh.RecalculateNormals();
    mesh.RecalculateBounds();
    Vector3 vector3 = (point1 + point2 + point3) / 3f;
    if (this.poolDic[MeshType.Triangle].Count != 0)
    {
      DrawSystemMesh triangleFromPool = this.poolDic[MeshType.Triangle].Dequeue();
      triangleFromPool.obj.SetActive(true);
      triangleFromPool.drawType = DrawType.Solid;
      triangleFromPool.color = color;
      triangleFromPool.obj.transform.SetParent((Transform) null);
      triangleFromPool.obj.GetComponent<MeshFilter>().mesh = mesh;
      MeshCollider component = triangleFromPool.obj.GetComponent<MeshCollider>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      {
        component.sharedMesh = mesh;
        component.enabled = false;
      }
      triangleFromPool.obj.transform.position = vector3;
      return triangleFromPool;
    }
    GameObject gameObject = new GameObject();
    gameObject.AddComponent<MeshRenderer>();
    gameObject.AddComponent<MeshFilter>().mesh = mesh;
    MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
    meshCollider.sharedMesh = mesh;
    meshCollider.enabled = false;
    gameObject.transform.position = vector3;
    DrawSystemMesh triangleFromPool1 = new DrawSystemMesh(gameObject);
    triangleFromPool1.drawType = DrawType.Solid;
    triangleFromPool1.color = color;
    return triangleFromPool1;
  }

  public DrawSystemMesh GeneratePointFromPool(Vector3 position, Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Point))
      this.poolDic.Add(MeshType.Point, new Queue<DrawSystemMesh>());
    if (this.poolDic[MeshType.Point].Count != 0)
    {
      DrawSystemMesh pointFromPool = this.poolDic[MeshType.Point].Dequeue();
      pointFromPool.obj.GetComponent<SphereCollider>().enabled = false;
      pointFromPool.obj.SetActive(true);
      pointFromPool.color = color;
      pointFromPool.obj.transform.SetParent((Transform) null);
      pointFromPool.obj.transform.position = position;
      return pointFromPool;
    }
    GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Sphere);
    primitive.GetComponent<MeshFilter>().mesh = this.CreateSphereMesh(0.03f);
    SphereCollider component = primitive.GetComponent<SphereCollider>();
    component.radius = 0.03f;
    component.enabled = false;
    primitive.transform.SetPositionAndRotation(position, Quaternion.identity);
    primitive.transform.localScale = Vector3.one;
    DrawSystemMesh pointFromPool1 = new DrawSystemMesh(primitive);
    pointFromPool1.drawType = DrawType.Solid;
    pointFromPool1.color = color;
    return pointFromPool1;
  }

  public DrawSystemMesh GenerateLineFromPool(Vector3 start, Vector3 end, Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Line))
      this.poolDic.Add(MeshType.Line, new Queue<DrawSystemMesh>());
    Vector3 position = (start + end) / 2f;
    Vector3 forward = end - start;
    Quaternion rotation = Quaternion.LookRotation(forward);
    Vector3 vector3 = new Vector3(0.01f, 0.01f, forward.magnitude);
    if (this.poolDic[MeshType.Line].Count != 0)
    {
      DrawSystemMesh lineFromPool = this.poolDic[MeshType.Line].Dequeue();
      lineFromPool.obj.GetComponent<Collider>().enabled = false;
      lineFromPool.obj.SetActive(true);
      lineFromPool.obj.transform.SetParent((Transform) null);
      lineFromPool.obj.transform.SetPositionAndRotation(position, rotation);
      lineFromPool.obj.transform.localScale = vector3;
      lineFromPool.color = color;
      return lineFromPool;
    }
    GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
    primitive.GetComponent<Collider>().enabled = false;
    primitive.transform.SetPositionAndRotation(position, rotation);
    primitive.transform.localScale = vector3;
    DrawSystemMesh lineFromPool1 = new DrawSystemMesh(primitive);
    lineFromPool1.drawType = DrawType.Solid;
    lineFromPool1.color = color;
    return lineFromPool1;
  }

  public DrawSystemMesh GenerateCubeFromPool(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    DrawType drawType,
    Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Cube))
      this.poolDic.Add(MeshType.Cube, new Queue<DrawSystemMesh>());
    if (this.poolDic[MeshType.Cube].Count != 0)
    {
      DrawSystemMesh cubeFromPool = this.poolDic[MeshType.Cube].Dequeue();
      cubeFromPool.obj.GetComponent<Collider>().enabled = false;
      cubeFromPool.obj.SetActive(true);
      cubeFromPool.obj.transform.SetParent((Transform) null);
      cubeFromPool.obj.transform.SetPositionAndRotation(position, rotation);
      cubeFromPool.obj.transform.localScale = scale;
      cubeFromPool.drawType = drawType;
      cubeFromPool.color = color;
      return cubeFromPool;
    }
    GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
    primitive.GetComponent<Collider>().enabled = false;
    primitive.transform.SetPositionAndRotation(position, rotation);
    primitive.transform.localScale = scale;
    DrawSystemMesh cubeFromPool1 = new DrawSystemMesh(primitive);
    cubeFromPool1.drawType = drawType;
    cubeFromPool1.color = color;
    return cubeFromPool1;
  }

  public DrawSystemMesh GenerateSphereFromPool(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    DrawType drawType,
    Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Sphere))
      this.poolDic.Add(MeshType.Sphere, new Queue<DrawSystemMesh>());
    if (this.poolDic[MeshType.Sphere].Count != 0)
    {
      DrawSystemMesh sphereFromPool = this.poolDic[MeshType.Sphere].Dequeue();
      sphereFromPool.obj.SetActive(true);
      sphereFromPool.drawType = drawType;
      sphereFromPool.color = color;
      sphereFromPool.obj.transform.SetParent((Transform) null);
      SphereCollider component = sphereFromPool.obj.GetComponent<SphereCollider>();
      component.enabled = false;
      if ((double) Math.Abs(component.radius - radius) > 1.0 / 1000.0)
      {
        sphereFromPool.obj.GetComponent<MeshFilter>().mesh = this.CreateSphereMesh(radius);
        component.radius = radius;
      }
      sphereFromPool.obj.transform.SetPositionAndRotation(position, rotation);
      sphereFromPool.obj.transform.localScale = scale;
      return sphereFromPool;
    }
    GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Sphere);
    primitive.GetComponent<MeshFilter>().mesh = this.CreateSphereMesh(radius);
    SphereCollider component1 = primitive.GetComponent<SphereCollider>();
    component1.radius = radius;
    component1.enabled = false;
    primitive.transform.SetPositionAndRotation(position, rotation);
    primitive.transform.localScale = scale;
    DrawSystemMesh sphereFromPool1 = new DrawSystemMesh(primitive);
    sphereFromPool1.drawType = drawType;
    sphereFromPool1.color = color;
    return sphereFromPool1;
  }

  public DrawSystemMesh GenerateCapsuleFromPool(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Capsule))
      this.poolDic.Add(MeshType.Capsule, new Queue<DrawSystemMesh>());
    if (this.poolDic[MeshType.Capsule].Count != 0)
    {
      DrawSystemMesh capsuleFromPool = this.poolDic[MeshType.Capsule].Dequeue();
      capsuleFromPool.obj.SetActive(true);
      capsuleFromPool.drawType = drawType;
      capsuleFromPool.color = color;
      capsuleFromPool.obj.transform.SetParent((Transform) null);
      CapsuleCollider component = capsuleFromPool.obj.GetComponent<CapsuleCollider>();
      component.enabled = false;
      if ((double) Math.Abs(component.radius - radius) > 1.0 / 1000.0 || (double) Math.Abs(component.height - height) > 1.0 / 1000.0)
      {
        capsuleFromPool.obj.GetComponent<MeshFilter>().mesh = this.CreateCapsuleMesh(radius, height);
        component.radius = radius;
        component.height = height * 2f;
      }
      capsuleFromPool.obj.transform.SetPositionAndRotation(position, rotation);
      capsuleFromPool.obj.transform.localScale = scale;
      return capsuleFromPool;
    }
    GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Capsule);
    primitive.GetComponent<MeshFilter>().mesh = this.CreateCapsuleMesh(radius, height);
    CapsuleCollider component1 = primitive.GetComponent<CapsuleCollider>();
    component1.radius = radius;
    component1.height = height * 2f;
    component1.enabled = false;
    primitive.transform.SetPositionAndRotation(position, rotation);
    primitive.transform.localScale = scale;
    DrawSystemMesh capsuleFromPool1 = new DrawSystemMesh(primitive);
    capsuleFromPool1.drawType = drawType;
    capsuleFromPool1.color = color;
    return capsuleFromPool1;
  }

  public DrawSystemMesh GenerateCylinderFromPool(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Cylinder))
      this.poolDic.Add(MeshType.Cylinder, new Queue<DrawSystemMesh>());
    if (this.poolDic[MeshType.Cylinder].Count != 0)
    {
      DrawSystemMesh cylinderFromPool = this.poolDic[MeshType.Cylinder].Dequeue();
      cylinderFromPool.obj.SetActive(true);
      cylinderFromPool.drawType = drawType;
      cylinderFromPool.color = color;
      cylinderFromPool.obj.transform.SetParent((Transform) null);
      CapsuleCollider component = cylinderFromPool.obj.GetComponent<CapsuleCollider>();
      component.enabled = false;
      if ((double) Math.Abs(component.radius - radius) > 1.0 / 1000.0 || (double) Math.Abs(component.height - height) > 1.0 / 1000.0)
      {
        cylinderFromPool.obj.GetComponent<MeshFilter>().mesh = DrawSystemPool.CreateCylinderMesh(radius, height);
        component.radius = radius;
        component.height = height;
      }
      cylinderFromPool.obj.transform.SetPositionAndRotation(position, rotation);
      cylinderFromPool.obj.transform.localScale = scale;
      return cylinderFromPool;
    }
    GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
    primitive.GetComponent<MeshFilter>().mesh = DrawSystemPool.CreateCylinderMesh(radius, height);
    CapsuleCollider component1 = primitive.GetComponent<CapsuleCollider>();
    component1.radius = radius;
    component1.height = height;
    component1.enabled = false;
    primitive.transform.SetPositionAndRotation(position, rotation);
    primitive.transform.localScale = scale;
    DrawSystemMesh cylinderFromPool1 = new DrawSystemMesh(primitive);
    cylinderFromPool1.drawType = drawType;
    cylinderFromPool1.color = color;
    return cylinderFromPool1;
  }

  public DrawSystemMesh GenerateSemicircleFromPool(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float angle,
    float radius,
    float height,
    DrawType drawType,
    Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Semicircle))
      this.poolDic.Add(MeshType.Semicircle, new Queue<DrawSystemMesh>());
    Mesh semicircleMesh = DrawSystemPool.CreateSemicircleMesh(angle, radius, height);
    if (this.poolDic[MeshType.Semicircle].Count != 0)
    {
      DrawSystemMesh semicircleFromPool = this.poolDic[MeshType.Semicircle].Dequeue();
      semicircleFromPool.obj.SetActive(true);
      semicircleFromPool.drawType = drawType;
      semicircleFromPool.color = color;
      semicircleFromPool.obj.transform.SetParent((Transform) null);
      semicircleFromPool.obj.GetComponent<MeshFilter>().mesh = semicircleMesh;
      MeshCollider component = semicircleFromPool.obj.GetComponent<MeshCollider>();
      component.sharedMesh = semicircleMesh;
      component.enabled = false;
      semicircleFromPool.obj.transform.SetPositionAndRotation(position, rotation);
      semicircleFromPool.obj.transform.localScale = scale;
      return semicircleFromPool;
    }
    GameObject gameObject = new GameObject();
    gameObject.AddComponent<MeshRenderer>();
    gameObject.AddComponent<MeshFilter>().mesh = semicircleMesh;
    MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
    meshCollider.convex = true;
    meshCollider.sharedMesh = semicircleMesh;
    meshCollider.enabled = false;
    gameObject.transform.SetPositionAndRotation(position, rotation);
    gameObject.transform.localScale = scale;
    DrawSystemMesh semicircleFromPool1 = new DrawSystemMesh(gameObject);
    semicircleFromPool1.drawType = drawType;
    semicircleFromPool1.color = color;
    return semicircleFromPool1;
  }

  public DrawSystemMesh GenerateConeFromPool(
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float angle,
    float radius,
    DrawType drawType,
    Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Cone))
      this.poolDic.Add(MeshType.Cone, new Queue<DrawSystemMesh>());
    Mesh coneMesh = DrawSystemPool.CreateConeMesh(angle, radius);
    if (this.poolDic[MeshType.Cone].Count != 0)
    {
      DrawSystemMesh coneFromPool = this.poolDic[MeshType.Cone].Dequeue();
      coneFromPool.obj.GetComponent<MeshCollider>().enabled = false;
      coneFromPool.obj.SetActive(true);
      coneFromPool.drawType = drawType;
      coneFromPool.color = color;
      coneFromPool.obj.transform.SetParent((Transform) null);
      coneFromPool.obj.GetComponent<MeshFilter>().mesh = coneMesh;
      coneFromPool.obj.GetComponent<MeshCollider>().sharedMesh = coneMesh;
      coneFromPool.obj.transform.SetPositionAndRotation(position, rotation);
      coneFromPool.obj.transform.localScale = scale;
      return coneFromPool;
    }
    GameObject gameObject = new GameObject();
    gameObject.AddComponent<MeshRenderer>();
    gameObject.AddComponent<MeshFilter>().mesh = coneMesh;
    MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
    meshCollider.convex = true;
    meshCollider.sharedMesh = coneMesh;
    meshCollider.enabled = false;
    gameObject.transform.SetPositionAndRotation(position, rotation);
    gameObject.transform.localScale = scale;
    DrawSystemMesh coneFromPool1 = new DrawSystemMesh(gameObject);
    coneFromPool1.drawType = drawType;
    coneFromPool1.color = color;
    return coneFromPool1;
  }

  public DrawSystemMesh GenerateMeshFromPool(
    Mesh mesh,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    DrawType drawType,
    Color color)
  {
    if (!this.poolDic.ContainsKey(MeshType.Mesh))
      this.poolDic.Add(MeshType.Mesh, new Queue<DrawSystemMesh>());
    if (this.poolDic[MeshType.Mesh].Count != 0)
    {
      DrawSystemMesh meshFromPool = this.poolDic[MeshType.Mesh].Dequeue();
      meshFromPool.obj.SetActive(true);
      meshFromPool.drawType = drawType;
      meshFromPool.color = color;
      meshFromPool.obj.transform.SetParent((Transform) null);
      MeshCollider component = meshFromPool.obj.GetComponent<MeshCollider>();
      component.sharedMesh = mesh;
      component.enabled = false;
      meshFromPool.obj.GetComponent<MeshFilter>().mesh = mesh;
      meshFromPool.obj.transform.SetPositionAndRotation(position, rotation);
      meshFromPool.obj.transform.localScale = scale;
      return meshFromPool;
    }
    GameObject gameObject = new GameObject();
    gameObject.AddComponent<MeshRenderer>();
    gameObject.AddComponent<MeshFilter>().mesh = mesh;
    MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
    meshCollider.convex = true;
    meshCollider.sharedMesh = mesh;
    meshCollider.enabled = false;
    gameObject.transform.SetPositionAndRotation(position, rotation);
    gameObject.transform.localScale = scale;
    DrawSystemMesh meshFromPool1 = new DrawSystemMesh(gameObject);
    meshFromPool1.drawType = drawType;
    meshFromPool1.color = color;
    return meshFromPool1;
  }

  public void HideDrawMesh(MeshType meshType, DrawSystemMesh drawSystemMesh)
  {
    if (drawSystemMesh == null || (UnityEngine.Object) drawSystemMesh.obj == (UnityEngine.Object) null)
      return;
    drawSystemMesh.obj.transform.SetParent(this.DrawSystemPoolRoot.transform);
    drawSystemMesh.obj.transform.position = new Vector3(0.0f, 9999f, 0.0f);
    drawSystemMesh.obj.SetActive(false);
    this.poolDic[meshType].Enqueue(drawSystemMesh);
  }

  private Mesh CreateSphereMesh(float radius)
  {
    int num1 = 10;
    int num2 = 10;
    int num3 = num1 < 4 ? 4 : num1;
    int num4 = num2 < 4 ? 4 : num2;
    float y1 = radius;
    int num5 = 0;
    Vector3[] inVertices = new Vector3[num3 * (num4 - 1) + 2];
    float num6 = 6.28318548f / (float) num3;
    float num7 = 6.28318548f / (float) num4;
    Vector3[] vector3Array = inVertices;
    int index1 = num5;
    int index2 = index1 + 1;
    Vector3 vector3_1 = new Vector3(0.0f, y1, 0.0f);
    vector3Array[index1] = vector3_1;
    for (int index3 = 0; index3 < num4 - 1; ++index3)
    {
      double f = (double) (index3 + 1) * (double) num7 / 2.0;
      float num8 = Mathf.Abs(Mathf.Sin((float) f));
      float y2 = Mathf.Cos((float) f);
      for (int index4 = 0; index4 < num3; ++index4)
      {
        Vector3 vector3_2 = new Vector3(num8 * Mathf.Sin((float) index4 * num6), y2, num8 * Mathf.Cos((float) index4 * num6));
        inVertices[index2++] = vector3_2 * y1;
      }
    }
    inVertices[index2] = new Vector3(0.0f, -y1, 0.0f);
    int[] indices = new int[(num3 * 2 + num3 * (num4 - 2) * 2) * 3];
    int num9 = 0;
    int num10 = 0;
    for (int index5 = 0; index5 < num3 * 3; ++index5)
    {
      if (index5 % 3 == 0)
        indices[num10++] = 0;
      else if (index5 % 3 == 1)
        indices[num10++] = 1 + num9;
      else if (index5 % 3 == 2)
      {
        int num11 = 2 + num9++;
        int num12 = num11 > num3 ? indices[1] : num11;
        indices[num10++] = num12;
      }
    }
    int num13 = indices[1];
    int num14 = num3 * (num4 - 2) * 2 * 3;
    int num15 = 0;
    int num16 = 0;
    int num17 = num3 * 2 * 3;
    int num18 = 0;
    for (int index6 = 0; index6 < num14; ++index6)
    {
      if (index6 % num17 == 0)
      {
        num15 = num13;
        num16 = num13 + num3;
        ++num18;
      }
      if (index6 % 6 == 0 || index6 % 6 == 3)
        indices[num10++] = num13;
      else if (index6 % 6 == 1)
        indices[num10++] = num13 + num3;
      else if (index6 % 6 == 2 || index6 % 6 == 4)
        indices[num10++] = index6 <= 0 || index6 % (num17 * num18 - 2) != 0 && index6 % (num17 * num18 - 4) != 0 ? num13 + num3 + 1 : num16;
      else if (index6 % 6 == 5)
      {
        indices[num10++] = index6 <= 0 || index6 % (num17 * num18 - 1) != 0 ? num13 + 1 : num15;
        ++num13;
      }
      else
        LogManager.LogError("Invalid : " + index6.ToString());
    }
    int num19 = inVertices.Length - 1 - num3;
    int num20 = num19;
    for (int index7 = num3 * 3 - 1; index7 >= 0; --index7)
    {
      if (index7 % 3 == 0)
      {
        indices[num10++] = inVertices.Length - 1;
        ++num19;
      }
      else if (index7 % 3 == 1)
        indices[num10++] = num19;
      else if (index7 % 3 == 2)
      {
        int num21 = 1 + num19;
        if (num21 >= inVertices.Length - 1)
          num21 = num20;
        indices[num10++] = num21;
      }
    }
    Mesh sphereMesh = new Mesh();
    sphereMesh.Clear();
    sphereMesh.SetVertices(inVertices);
    sphereMesh.SetIndices(indices, MeshTopology.Triangles, 0);
    sphereMesh.RecalculateNormals();
    sphereMesh.RecalculateBounds();
    sphereMesh.RecalculateTangents();
    return sphereMesh;
  }

  private Mesh CreateCapsuleMesh(float radius, float height)
  {
    int num1 = 20;
    int num2 = 20;
    int num3 = num1 < 4 ? 4 : num1;
    int num4 = num2 < 4 ? 4 : num2;
    radius = (double) radius <= 0.0 ? 1f / 1000f : radius;
    if (num4 % 2 != 0)
      ++num4;
    int num5 = 0;
    Vector3[] inVertices = new Vector3[num3 * num4 + 2];
    float num6 = 6.28318548f / (float) num3;
    float num7 = 6.28318548f / (float) num4;
    float num8 = height * 0.5f;
    Vector3[] vector3Array = inVertices;
    int index1 = num5;
    int index2 = index1 + 1;
    Vector3 vector3_1 = new Vector3(0.0f, radius + num8, 0.0f);
    vector3Array[index1] = vector3_1;
    for (int index3 = 0; index3 < num4 / 2; ++index3)
    {
      double f = (double) (index3 + 1) * (double) num7 / 2.0;
      float num9 = Mathf.Abs(Mathf.Sin((float) f) * radius);
      float num10 = Mathf.Cos((float) f) * radius;
      for (int index4 = 0; index4 < num3; ++index4)
      {
        Vector3 vector3_2 = new Vector3(num9 * Mathf.Sin((float) index4 * num6), num10 + num8, num9 * Mathf.Cos((float) index4 * num6));
        inVertices[index2++] = vector3_2;
      }
    }
    int num11 = num4 / 2;
    for (int index5 = 0; index5 < num4 / 2; ++index5)
    {
      double f = (double) (index5 + num11) * (double) num7 / 2.0;
      float num12 = Mathf.Abs(Mathf.Sin((float) f) * radius);
      float num13 = Mathf.Cos((float) f) * radius;
      for (int index6 = 0; index6 < num3; ++index6)
      {
        Vector3 vector3_3 = new Vector3(num12 * Mathf.Sin((float) index6 * num6), num13 - num8, num12 * Mathf.Cos((float) index6 * num6));
        inVertices[index2++] = vector3_3;
      }
    }
    inVertices[index2] = new Vector3(0.0f, -radius - num8, 0.0f);
    int num14 = num3 * 2;
    int num15 = num3 * (num4 - 2 + 1) * 2;
    int num16 = num15;
    int[] indices = new int[(num14 + num16) * 3];
    int num17 = 0;
    int num18 = 0;
    for (int index7 = 0; index7 < num3 * 3; ++index7)
    {
      if (index7 % 3 == 0)
        indices[num18++] = 0;
      else if (index7 % 3 == 1)
        indices[num18++] = 1 + num17;
      else if (index7 % 3 == 2)
      {
        int num19 = 2 + num17++;
        int num20 = num19 > num3 ? indices[1] : num19;
        indices[num18++] = num20;
      }
    }
    int num21 = indices[1];
    int num22 = num15 * 3;
    int num23 = 0;
    int num24 = 0;
    int num25 = num3 * 2 * 3;
    int num26 = 0;
    for (int index8 = 0; index8 < num22; ++index8)
    {
      if (index8 % num25 == 0)
      {
        num23 = num21;
        num24 = num21 + num3;
        ++num26;
      }
      if (index8 % 6 == 0 || index8 % 6 == 3)
        indices[num18++] = num21;
      else if (index8 % 6 == 1)
        indices[num18++] = num21 + num3;
      else if (index8 % 6 == 2 || index8 % 6 == 4)
        indices[num18++] = index8 <= 0 || index8 % (num25 * num26 - 2) != 0 && index8 % (num25 * num26 - 4) != 0 ? num21 + num3 + 1 : num24;
      else if (index8 % 6 == 5)
      {
        indices[num18++] = index8 <= 0 || index8 % (num25 * num26 - 1) != 0 ? num21 + 1 : num23;
        ++num21;
      }
      else
        LogManager.LogError("Invalid : " + index8.ToString());
    }
    int num27 = inVertices.Length - 1 - num3;
    int num28 = num27;
    int num29 = inVertices.Length - 1;
    for (int index9 = num3 * 3 - 1; index9 >= 0; --index9)
    {
      if (index9 % 3 == 0)
      {
        indices[num18++] = num29;
        ++num27;
      }
      else if (index9 % 3 == 1)
        indices[num18++] = num27;
      else if (index9 % 3 == 2)
      {
        int num30 = 1 + num27;
        if (num30 >= inVertices.Length - 1)
          num30 = num28;
        indices[num18++] = num30;
      }
    }
    Mesh capsuleMesh = new Mesh();
    capsuleMesh.Clear();
    capsuleMesh.SetVertices(inVertices);
    capsuleMesh.SetIndices(indices, MeshTopology.Triangles, 0);
    capsuleMesh.RecalculateNormals();
    capsuleMesh.RecalculateBounds();
    capsuleMesh.RecalculateTangents();
    return capsuleMesh;
  }

  private static Mesh CreateCylinderMesh(float radius, float height)
  {
    Mesh cylinderMesh = new Mesh();
    cylinderMesh.Clear();
    Vector3 forward = Vector3.forward;
    Vector3 up = Vector3.up;
    Vector3[] vector3Array = new Vector3[42];
    vector3Array[0] = new Vector3(0.0f, (float) (-(double) height / 2.0), 0.0f);
    for (int index = 0; index < 20; ++index)
    {
      Vector3 vector3 = Quaternion.AngleAxis(18f * (float) index, up) * forward;
      vector3Array[index + 1] = vector3Array[0] + vector3 * radius;
    }
    for (int index = 0; index < 21; ++index)
      vector3Array[index + 21] = vector3Array[index] + new Vector3(0.0f, height, 0.0f);
    int[] second1 = new int[60];
    for (int index = 0; index < 19; ++index)
    {
      second1[index * 3] = index + 2;
      second1[index * 3 + 1] = index + 1;
      second1[index * 3 + 2] = 0;
    }
    second1[57] = 1;
    second1[58] = 20;
    second1[59] = 0;
    int[] first = new int[60];
    for (int index = 0; index < 19; ++index)
    {
      first[index * 3] = 21;
      first[index * 3 + 1] = 21 + index + 1;
      first[index * 3 + 2] = 21 + index + 2;
    }
    first[57] = 21;
    first[58] = 41;
    first[59] = 22;
    int[] second2 = new int[120];
    for (int index = 0; index < 19; ++index)
    {
      second2[index * 6] = index + 1;
      second2[index * 6 + 1] = index + 2;
      second2[index * 6 + 2] = index + 1 + 21;
      second2[index * 6 + 3] = index + 2;
      second2[index * 6 + 4] = index + 2 + 21;
      second2[index * 6 + 5] = index + 1 + 21;
    }
    second2[114] = 20;
    second2[115] = 1;
    second2[116] = 41;
    second2[117] = 1;
    second2[118] = 22;
    second2[119] = 41;
    int[] array = ((IEnumerable<int>) first).Concat<int>((IEnumerable<int>) second1).Concat<int>((IEnumerable<int>) second2).ToArray<int>();
    cylinderMesh.vertices = vector3Array;
    cylinderMesh.triangles = array;
    cylinderMesh.RecalculateNormals();
    cylinderMesh.RecalculateBounds();
    cylinderMesh.RecalculateTangents();
    return cylinderMesh;
  }

  private static Mesh CreateSemicircleMesh(float angle, float radius, float height)
  {
    Mesh semicircleMesh = new Mesh();
    semicircleMesh.Clear();
    Vector3 forward = Vector3.forward;
    Vector3 up = Vector3.up;
    Vector3 vector3_1 = Quaternion.AngleAxis((float) (-(double) angle / 2.0), up) * forward;
    Vector3 vector3_2 = Quaternion.AngleAxis(angle / 2f, up) * forward;
    int num = (int) ((double) angle / 10.0) + 3;
    Vector3[] vector3Array = new Vector3[num * 2];
    vector3Array[0] = new Vector3(0.0f, (float) (-(double) height / 2.0), 0.0f);
    vector3Array[1] = vector3Array[0] + vector3_1 * radius;
    for (int index = 0; (double) index < (double) angle / 10.0; ++index)
    {
      Vector3 vector3_3 = Quaternion.AngleAxis((float) (10 * index), up) * vector3_1;
      vector3Array[index + 2] = vector3Array[0] + vector3_3 * radius;
    }
    vector3Array[num - 1] = vector3Array[0] + vector3_2 * radius;
    for (int index = 0; index < num; ++index)
      vector3Array[index + num] = vector3Array[index] + new Vector3(0.0f, height, 0.0f);
    int[] second1 = new int[(num - 2) * 3];
    for (int index = 0; index < num - 2; ++index)
    {
      second1[index * 3] = index + 2;
      second1[index * 3 + 1] = index + 1;
      second1[index * 3 + 2] = 0;
    }
    int[] first = new int[(num - 2) * 3];
    for (int index = 0; index < num - 2; ++index)
    {
      first[index * 3] = num;
      first[index * 3 + 1] = index + 1 + num;
      first[index * 3 + 2] = index + 2 + num;
    }
    int[] second2 = new int[6]{ 0, 1, num, num, 1, num + 1 };
    int[] second3 = new int[6]
    {
      0,
      num,
      num - 1,
      num,
      num * 2 - 1,
      num - 1
    };
    int[] second4 = new int[(num - 2) * 6];
    for (int index = 0; (double) index < (double) angle / 10.0; ++index)
    {
      second4[index * 6] = index + 1;
      second4[index * 6 + 1] = index + 2;
      second4[index * 6 + 2] = index + 1 + num;
      second4[index * 6 + 3] = index + 2;
      second4[index * 6 + 4] = index + 2 + num;
      second4[index * 6 + 5] = index + 1 + num;
    }
    int[] array = ((IEnumerable<int>) first).Concat<int>((IEnumerable<int>) second1).Concat<int>((IEnumerable<int>) second2).Concat<int>((IEnumerable<int>) second3).Concat<int>((IEnumerable<int>) second4).ToArray<int>();
    semicircleMesh.vertices = vector3Array;
    semicircleMesh.triangles = array;
    semicircleMesh.RecalculateNormals();
    semicircleMesh.RecalculateBounds();
    semicircleMesh.RecalculateTangents();
    return semicircleMesh;
  }

  private static Mesh CreateConeMesh(float angle, float side)
  {
    Mesh coneMesh = new Mesh();
    coneMesh.Clear();
    float num1 = side * Mathf.Sin((float) ((double) angle / 2.0 * (Math.PI / 180.0)));
    float num2 = side * Mathf.Cos((float) ((double) angle / 2.0 * (Math.PI / 180.0)));
    Vector3[] vector3Array = new Vector3[38];
    vector3Array[0] = Vector3.zero;
    vector3Array[1] = vector3Array[0] + Vector3.forward * num2;
    for (int index = 0; index < 36; ++index)
    {
      Vector3 vector3 = Quaternion.AngleAxis((float) (10 * index), Vector3.forward) * Vector3.up;
      vector3Array[index + 2] = vector3Array[1] + vector3 * num1;
    }
    int[] first = new int[108];
    for (int index = 0; index < 35; ++index)
    {
      first[index * 3] = 0;
      first[index * 3 + 1] = index + 2;
      first[index * 3 + 2] = index + 3;
    }
    first[105] = 0;
    first[106] = 2;
    first[107] = 37;
    int[] second = new int[108];
    for (int index = 0; index < 35; ++index)
    {
      second[index * 3] = 1;
      second[index * 3 + 1] = index + 3;
      second[index * 3 + 2] = index + 2;
    }
    second[105] = 1;
    second[106] = 37;
    second[107] = 2;
    int[] array = ((IEnumerable<int>) first).Concat<int>((IEnumerable<int>) second).ToArray<int>();
    coneMesh.vertices = vector3Array;
    coneMesh.triangles = array;
    coneMesh.RecalculateNormals();
    coneMesh.RecalculateBounds();
    coneMesh.RecalculateTangents();
    return coneMesh;
  }
}
