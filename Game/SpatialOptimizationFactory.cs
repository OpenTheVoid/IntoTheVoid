// Decompiled with JetBrains decompiler
// Type: SpatialOptimizationFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SpatialOptimizationFactory
{
  private const float GridSize = 80f;
  private readonly Dictionary<Vector3, Vector2> _uiCoordinateCache = new Dictionary<Vector3, Vector2>();
  private readonly Dictionary<Vector3, Vector3> _frameCoordinateCache = new Dictionary<Vector3, Vector3>();
  private readonly Dictionary<Vector2, List<Vector3>> _spatialGrid = new Dictionary<Vector2, List<Vector3>>();
  private static readonly Vector3[][] LayeredOffsets = new Vector3[4][]
  {
    new Vector3[8]
    {
      new Vector3(70f, 50f, 0.0f),
      new Vector3(-70f, 50f, 0.0f),
      new Vector3(50f, 80f, 0.0f),
      new Vector3(-50f, 80f, 0.0f),
      new Vector3(65f, 45f, 0.0f),
      new Vector3(-55f, 75f, 0.0f),
      new Vector3(60f, 60f, 0.0f),
      new Vector3(-60f, 65f, 0.0f)
    },
    new Vector3[8]
    {
      new Vector3(110f, 80f, 0.0f),
      new Vector3(-110f, 80f, 0.0f),
      new Vector3(80f, 130f, 0.0f),
      new Vector3(-80f, 130f, 0.0f),
      new Vector3(105f, 90f, 0.0f),
      new Vector3(-90f, 120f, 0.0f),
      new Vector3(115f, 75f, 0.0f),
      new Vector3(-85f, 115f, 0.0f)
    },
    new Vector3[8]
    {
      new Vector3(160f, 100f, 0.0f),
      new Vector3(-160f, 100f, 0.0f),
      new Vector3(120f, 180f, 0.0f),
      new Vector3(-120f, 180f, 0.0f),
      new Vector3(150f, 130f, 0.0f),
      new Vector3(-130f, 170f, 0.0f),
      new Vector3(170f, 90f, 0.0f),
      new Vector3(-140f, 160f, 0.0f)
    },
    new Vector3[8]
    {
      new Vector3(220f, 120f, 0.0f),
      new Vector3(-220f, 120f, 0.0f),
      new Vector3(180f, 230f, 0.0f),
      new Vector3(-180f, 230f, 0.0f),
      new Vector3(210f, 150f, 0.0f),
      new Vector3(-190f, 220f, 0.0f),
      new Vector3(240f, 110f, 0.0f),
      new Vector3(-200f, 240f, 0.0f)
    }
  };
  private static readonly Vector2[] RandomFactors = new Vector2[5]
  {
    new Vector2(0.8f, 1.2f),
    new Vector2(0.9f, 1.1f),
    new Vector2(1f, 1f),
    new Vector2(1.1f, 0.9f),
    new Vector2(1.2f, 0.8f)
  };
  private readonly HashSet<int> _reusableOffsetSet = new HashSet<int>();
  private Vector3 _lastCameraPosition;
  private Quaternion _lastCameraRotation;
  private Camera _lastMainCamera;

  public Vector3 GetCachedScreenPos(Vector3 worldPos, Camera camera)
  {
    return camera.WorldToScreenPoint(worldPos);
  }

  private Vector2 GetGridKey(Vector3 screenPos)
  {
    return new Vector2(Mathf.Floor(screenPos.x / 80f), Mathf.Floor(screenPos.y / 80f));
  }

  public void AddToSpatialGrid(Vector3 screenPos)
  {
    Vector2 gridKey = this.GetGridKey(screenPos);
    if (!this._spatialGrid.ContainsKey(gridKey))
      this._spatialGrid[gridKey] = IPool<Vector3>.Get();
    this._spatialGrid[gridKey].Add(screenPos);
  }

  public bool CheckOverlapOptimized(Vector3 screenPos, float overlapThreshold = 30f)
  {
    Vector2 gridKey = this.GetGridKey(screenPos);
    float num = overlapThreshold * overlapThreshold;
    for (int x = -1; x <= 1; ++x)
    {
      for (int y = -1; y <= 1; ++y)
      {
        List<Vector3> vector3List;
        if (this._spatialGrid.TryGetValue(gridKey + new Vector2((float) x, (float) y), out vector3List))
        {
          foreach (Vector3 vector3 in vector3List)
          {
            if ((double) (screenPos - vector3).sqrMagnitude < (double) num)
              return true;
          }
        }
      }
    }
    return false;
  }

  public Vector3 FindNonOverlappingPosition(
    Vector3 baseScreenPos,
    float overlapThreshold = 30f,
    int maxAttempts = 20)
  {
    Vector3 screenPos1 = baseScreenPos;
    if (!this.CheckOverlapOptimized(screenPos1, overlapThreshold))
      return screenPos1;
    this._reusableOffsetSet.Clear();
    for (int index1 = 0; index1 < SpatialOptimizationFactory.LayeredOffsets.Length; ++index1)
    {
      Vector3[] layeredOffset = SpatialOptimizationFactory.LayeredOffsets[index1];
      int num1 = maxAttempts / SpatialOptimizationFactory.LayeredOffsets.Length;
      for (int index2 = 0; index2 < num1; ++index2)
      {
        int index3;
        do
        {
          index3 = UnityEngine.Random.Range(0, layeredOffset.Length);
        }
        while (this._reusableOffsetSet.Contains(index3) && this._reusableOffsetSet.Count < layeredOffset.Length);
        this._reusableOffsetSet.Add(index3);
        Vector3 vector3_1 = layeredOffset[index3];
        Vector2 randomFactor = SpatialOptimizationFactory.RandomFactors[UnityEngine.Random.Range(0, SpatialOptimizationFactory.RandomFactors.Length)];
        float f = UnityEngine.Random.Range(-60f, 60f) * ((float) Math.PI / 180f);
        float num2 = UnityEngine.Random.Range(-20f, 20f);
        float num3 = UnityEngine.Random.Range(-20f, 20f);
        Vector3 vector3_2 = new Vector3((float) ((double) vector3_1.x * (double) Mathf.Cos(f) - (double) vector3_1.y * (double) Mathf.Sin(f)) + num2, (float) ((double) vector3_1.x * (double) Mathf.Sin(f) + (double) vector3_1.y * (double) Mathf.Cos(f)) + num3, 0.0f);
        vector3_2.x *= randomFactor.x;
        vector3_2.y *= randomFactor.y;
        Vector3 screenPos2 = baseScreenPos + vector3_2;
        if (!this.CheckOverlapOptimized(screenPos2, overlapThreshold))
          return screenPos2;
      }
      this._reusableOffsetSet.Clear();
    }
    for (int index = 0; index < 10; ++index)
    {
      float num = UnityEngine.Random.Range(50f, 150f);
      float f = UnityEngine.Random.Range(0.0f, 6.28318548f);
      Vector3 screenPos3 = baseScreenPos + new Vector3(num * Mathf.Cos(f), num * Mathf.Sin(f), 0.0f);
      if (!this.CheckOverlapOptimized(screenPos3, overlapThreshold))
        return screenPos3;
    }
    return baseScreenPos;
  }

  public Vector2 GetOptimizedUIPosition(
    Vector3 worldPos,
    float offset,
    Camera mainCamera,
    Camera uiCamera,
    RectTransform parentRect)
  {
    if ((UnityEngine.Object) this._lastMainCamera != (UnityEngine.Object) mainCamera || this._lastCameraPosition != mainCamera.transform.position || this._lastCameraRotation != mainCamera.transform.rotation)
    {
      this._uiCoordinateCache.Clear();
      this._lastMainCamera = mainCamera;
      this._lastCameraPosition = mainCamera.transform.position;
      this._lastCameraRotation = mainCamera.transform.rotation;
    }
    Vector2 vector2;
    if (this._uiCoordinateCache.TryGetValue(worldPos, out vector2))
    {
      Vector2 localPoint;
      RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, vector2 + Vector2.up * offset, uiCamera, out localPoint);
      return localPoint;
    }
    Vector2 screenPoint = (Vector2) mainCamera.WorldToScreenPoint(worldPos);
    this._uiCoordinateCache[worldPos] = screenPoint;
    Vector2 localPoint1;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint + Vector2.up * offset, uiCamera, out localPoint1);
    return localPoint1;
  }

  public void ClearFrameCache() => this._frameCoordinateCache.Clear();

  public void ClearSpatialGrid()
  {
    foreach (KeyValuePair<Vector2, List<Vector3>> keyValuePair in this._spatialGrid)
      IPool<Vector3>.Release(keyValuePair.Value);
    this._spatialGrid.Clear();
  }

  public void ClearAllCaches()
  {
    this.ClearFrameCache();
    this.ClearSpatialGrid();
  }

  public (int coordinateCache, int spatialGridKeys, int totalPositions) GetCacheStats()
  {
    int num = 0;
    foreach (List<Vector3> vector3List in this._spatialGrid.Values)
      num += vector3List.Count;
    return (this._frameCoordinateCache.Count, this._spatialGrid.Count, num);
  }
}
