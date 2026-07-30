// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadBigMeshRenderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
public class MadBigMeshRenderer : MonoBehaviour
{
  private MadPanel panel;
  private MadList<Vector3> vertices = new MadList<Vector3>();
  private MadList<Color32> colors = new MadList<Color32>();
  private MadList<Vector2> uv = new MadList<Vector2>();
  private MadList<MadList<int>> triangleList = new MadList<MadList<int>>();
  private MadObjectPool<MadList<int>> trianglesPool = new MadObjectPool<MadList<int>>(32 /*0x20*/);
  [SerializeField]
  private List<MadDrawCall> drawCalls = new List<MadDrawCall>(32 /*0x20*/);
  private int nextDrawCall;
  private Vector3[] cornersWorker = new Vector3[4];

  private void OnEnable()
  {
    this.panel = this.GetComponent<MadPanel>();
    for (int index = 0; index < this.drawCalls.Count; ++index)
    {
      MadDrawCall drawCall = this.drawCalls[index];
      if ((UnityEngine.Object) drawCall == (UnityEngine.Object) null)
      {
        this.drawCalls.RemoveAt(index);
        --index;
      }
      else
        MadGameObject.SetActive(drawCall.gameObject, true);
    }
  }

  private MadDrawCall NextDrawCall()
  {
    MadDrawCall drawCall;
    if (this.nextDrawCall >= this.drawCalls.Count)
    {
      drawCall = MadDrawCall.Create();
      drawCall.gameObject.layer = this.gameObject.layer;
      MadTransform.SetLocalScale(drawCall.transform, this.transform.lossyScale);
      this.drawCalls.Add(drawCall);
      ++this.nextDrawCall;
    }
    else
    {
      drawCall = this.drawCalls[this.nextDrawCall++];
      MadGameObject.SetActive(drawCall.gameObject, true);
    }
    return drawCall;
  }

  private void DrawCallsFinalize()
  {
    int count = this.drawCalls.Count;
    for (int nextDrawCall = this.nextDrawCall; nextDrawCall < count; ++nextDrawCall)
    {
      int index = this.drawCalls.Count - 1;
      this.drawCalls[index].Destroy();
      this.drawCalls.RemoveAt(index);
    }
    this.nextDrawCall = 0;
  }

  private void OnDisable()
  {
    for (int index = 0; index < this.drawCalls.Count; ++index)
      MadGameObject.SetActive(this.drawCalls[index].gameObject, false);
  }

  private void Start()
  {
  }

  private void Update()
  {
    for (int index = 0; index < this.drawCalls.Count; ++index)
    {
      MadDrawCall drawCall = this.drawCalls[index];
      MadTransform.SetLocalScale(drawCall.transform, this.transform.lossyScale);
      drawCall.transform.SetPositionAndRotation(this.transform.position, this.transform.rotation);
      drawCall.gameObject.layer = this.gameObject.layer;
    }
  }

  private void LateUpdate()
  {
    if ((UnityEngine.Object) this.panel == (UnityEngine.Object) null)
      this.panel = this.GetComponent<MadPanel>();
    List<MadSprite> sprites = this.VisibleSprites((ICollection<MadSprite>) this.panel.sprites);
    switch (this.panel.renderMode)
    {
      case MadPanel.RenderMode.Legacy:
        this.SortByGUIDepth(sprites);
        this.DrawOnSingleDrawCall(this.Batch(sprites));
        break;
      case MadPanel.RenderMode.DepthBased:
        this.SortByZ(sprites);
        this.DrawOnMultipleDrawCalls(this.Batch(sprites));
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    this.vertices.Clear();
    this.colors.Clear();
    this.uv.Clear();
    this.triangleList.Clear();
  }

  private void DrawOnMultipleDrawCalls(List<List<MadSprite>> batchedSprites)
  {
    try
    {
      for (int index1 = 0; index1 < batchedSprites.Count; ++index1)
      {
        List<MadSprite> batchedSprite = batchedSprites[index1];
        MadDrawCall madDrawCall = this.NextDrawCall();
        Mesh mesh = madDrawCall.mesh;
        mesh.Clear();
        mesh.subMeshCount = 1;
        if (!this.trianglesPool.CanTake())
          this.trianglesPool.Add(new MadList<int>());
        MadList<int> triangles = this.trianglesPool.Take();
        for (int index2 = 0; index2 < batchedSprite.Count; ++index2)
        {
          Material material;
          batchedSprite[index2].DrawOn(ref this.vertices, ref this.colors, ref this.uv, ref triangles, out material);
          if (index2 == 0)
            madDrawCall.SetMaterial(material);
        }
        triangles.Trim();
        this.vertices.Trim();
        this.colors.Trim();
        this.uv.Trim();
        mesh.vertices = this.vertices.Array;
        mesh.colors32 = this.colors.Array;
        mesh.uv = this.uv.Array;
        mesh.SetTriangles(triangles.Array, 0);
        mesh.RecalculateNormals();
        triangles.Clear();
        this.trianglesPool.Release(triangles);
        this.vertices.Clear();
        this.colors.Clear();
        this.uv.Clear();
        this.triangleList.Clear();
      }
    }
    finally
    {
      this.DrawCallsFinalize();
    }
  }

  private void DrawOnSingleDrawCall(List<List<MadSprite>> batchedSprites)
  {
    Material[] materials = new Material[batchedSprites.Count];
    MadDrawCall madDrawCall = this.NextDrawCall();
    try
    {
      Mesh mesh = madDrawCall.mesh;
      mesh.Clear();
      mesh.subMeshCount = batchedSprites.Count;
      for (int index1 = 0; index1 < batchedSprites.Count; ++index1)
      {
        List<MadSprite> batchedSprite = batchedSprites[index1];
        if (!this.trianglesPool.CanTake())
          this.trianglesPool.Add(new MadList<int>());
        MadList<int> triangles = this.trianglesPool.Take();
        for (int index2 = 0; index2 < batchedSprite.Count; ++index2)
        {
          Material material;
          batchedSprite[index2].DrawOn(ref this.vertices, ref this.colors, ref this.uv, ref triangles, out material);
          materials[index1] = material;
        }
        triangles.Trim();
        this.triangleList.Add(triangles);
      }
      this.vertices.Trim();
      this.colors.Trim();
      this.uv.Trim();
      this.triangleList.Trim();
      mesh.vertices = this.vertices.Array;
      mesh.colors32 = this.colors.Array;
      mesh.uv = this.uv.Array;
      for (int index = 0; index < this.triangleList.Count; ++index)
      {
        MadList<int> triangle = this.triangleList[index];
        mesh.SetTriangles(triangle.Array, index);
        triangle.Clear();
        this.trianglesPool.Release(triangle);
      }
      mesh.RecalculateNormals();
      madDrawCall.SetMaterials(materials);
    }
    finally
    {
      this.DrawCallsFinalize();
    }
  }

  private void OnDestroy()
  {
    for (int index = 0; index < this.drawCalls.Count; ++index)
      this.drawCalls[index].Destroy();
    this.drawCalls.Clear();
  }

  private List<MadSprite> VisibleSprites(ICollection<MadSprite> sprites)
  {
    List<MadSprite> madSpriteList = new List<MadSprite>();
    foreach (MadSprite sprite in (IEnumerable<MadSprite>) sprites)
    {
      if (this.SpriteVisible(sprite))
        madSpriteList.Add(sprite);
    }
    return madSpriteList;
  }

  private bool SpriteVisible(MadSprite sprite)
  {
    if (!sprite.gameObject.activeInHierarchy || !sprite.visible || Mathf.Approximately(sprite.tint.a, 0.0f) || !sprite.CanDraw())
      return false;
    if (this.panel.hideInvisibleSprites && Application.isPlaying)
    {
      sprite.GetWorldCorners(ref this.cornersWorker);
      if (!this.VisibleOnCameraAny(this.cornersWorker, this.panel.currentCamera))
        return false;
    }
    return true;
  }

  private bool VisibleOnCameraAny(Vector3[] corners, Camera cam)
  {
    Vector3 viewportPoint1 = cam.WorldToViewportPoint(corners[0]);
    Vector3 viewportPoint2 = cam.WorldToViewportPoint(corners[2]);
    float num1 = Mathf.Min(viewportPoint1.x, viewportPoint2.x);
    float num2 = Mathf.Max(viewportPoint1.y, viewportPoint2.y);
    float num3 = Mathf.Max(viewportPoint1.x, viewportPoint2.x);
    float num4 = Mathf.Min(viewportPoint1.y, viewportPoint2.y);
    return (double) num3 >= 0.0 && (double) num1 <= 1.0 && (double) num2 >= 0.0 && (double) num4 <= 1.0;
  }

  private bool VisibleOnCamera(Vector3 corner, Camera cam)
  {
    Vector3 viewportPoint = cam.WorldToViewportPoint(corner);
    return (double) viewportPoint.x >= 0.0 && (double) viewportPoint.x <= 1.0 && (double) viewportPoint.y >= 0.0 && (double) viewportPoint.y <= 1.0;
  }

  private void SortByGUIDepth(List<MadSprite> sprites)
  {
    sprites.Sort((Comparison<MadSprite>) ((x, y) => x.guiDepth.CompareTo(y.guiDepth)));
  }

  private void SortByZ(List<MadSprite> sprites)
  {
    sprites.Sort((Comparison<MadSprite>) ((x, y) => x.transform.position.z.CompareTo(y.transform.position.z)));
  }

  private List<List<MadSprite>> Batch(List<MadSprite> sprites)
  {
    List<List<MadSprite>> madSpriteListList = new List<List<MadSprite>>();
    int count = sprites.Count;
    List<MadSprite> madSpriteList = (List<MadSprite>) null;
    for (int index = 0; index < count; ++index)
    {
      MadSprite sprite = sprites[index];
      if (madSpriteList == null)
        madSpriteList = new List<MadSprite>();
      else if (!this.CanBatch(sprite, madSpriteList[madSpriteList.Count - 1]))
      {
        madSpriteListList.Add(madSpriteList);
        madSpriteList = new List<MadSprite>();
      }
      madSpriteList.Add(sprite);
    }
    if (madSpriteList != null)
      madSpriteListList.Add(madSpriteList);
    return madSpriteListList;
  }

  private bool CanBatch(MadSprite a, MadSprite b)
  {
    return (this.panel.renderMode != MadPanel.RenderMode.DepthBased || a.guiDepth == b.guiDepth) && a.GetMaterial().Equals((object) b.GetMaterial());
  }
}
