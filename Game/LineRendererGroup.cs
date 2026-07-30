// Decompiled with JetBrains decompiler
// Type: LineRendererGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DigitalRuby.LightningBolt;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class LineRendererGroup : MonoBehaviour
{
  [SerializeField]
  private LineRenderer[] LineRenderers;
  [SerializeField]
  private LightningBoltScript[] boltArrays;
  [SerializeField]
  private BezierLineRendererGroup bezierLineRendererGroup;
  private static int OffsetProperty = Shader.PropertyToID("_Offset");
  private List<Material> matList;

  public void SetPositions(Vector3[] pos)
  {
    if (this.LineRenderers == null)
    {
      LogManager.LogError("@美术 LineRendererGroup内容为空");
    }
    else
    {
      foreach (LineRenderer lineRenderer in this.LineRenderers)
      {
        if ((bool) (UnityEngine.Object) lineRenderer)
        {
          lineRenderer.positionCount = pos.Length;
          lineRenderer.SetPositions(pos);
        }
      }
    }
  }

  public void SetPosCount(int count)
  {
    if (this.LineRenderers == null)
    {
      LogManager.LogError("@美术 LineRendererGroup内容为空");
    }
    else
    {
      foreach (LineRenderer lineRenderer in this.LineRenderers)
      {
        if ((bool) (UnityEngine.Object) lineRenderer)
          lineRenderer.positionCount = count;
      }
    }
  }

  public void SetPos(int index, Vector3 pos)
  {
    foreach (LineRenderer lineRenderer in this.LineRenderers)
    {
      if ((bool) (UnityEngine.Object) lineRenderer)
        lineRenderer.SetPosition(index, pos);
    }
  }

  public void SetUVRandomOffset()
  {
    if (LinqExtensions.IsNullOrEmpty<LineRenderer>((IList<LineRenderer>) this.LineRenderers))
      return;
    if (this.matList == null)
    {
      this.matList = new List<Material>();
      foreach (LineRenderer lineRenderer in this.LineRenderers)
      {
        if ((bool) (UnityEngine.Object) lineRenderer)
          this.matList.AddRange((IEnumerable<Material>) lineRenderer.materials);
      }
    }
    float num = UnityEngine.Random.Range(-1f, 1f);
    foreach (Material mat in this.matList)
    {
      if (mat.HasProperty(LineRendererGroup.OffsetProperty))
        mat.SetFloat(LineRendererGroup.OffsetProperty, num);
    }
  }

  public void SetBezier(GameObject start, GameObject end)
  {
    if (!(bool) (UnityEngine.Object) start || !(bool) (UnityEngine.Object) end || !(bool) (UnityEngine.Object) this.bezierLineRendererGroup)
      return;
    this.bezierLineRendererGroup.SetTarget(start.transform, end.transform);
  }

  public void SetLightningBolt(
    GameObject start,
    GameObject end,
    int generations,
    float chaosFactor,
    float duration,
    Vector3 startOffset)
  {
    if (!(bool) (UnityEngine.Object) start || !(bool) (UnityEngine.Object) end)
      return;
    LightningBoltScript[] boltArrays = this.boltArrays;
    if (boltArrays == null)
      return;
    LinqExtensions.ForEach<LightningBoltScript>((IEnumerable<LightningBoltScript>) boltArrays, (Action<LightningBoltScript>) (bolt =>
    {
      if (!(bool) (UnityEngine.Object) bolt || (!((UnityEngine.Object) bolt.StartObject == (UnityEngine.Object) start) || !((UnityEngine.Object) bolt.EndObject == (UnityEngine.Object) end) ? (!((UnityEngine.Object) bolt.StartObject == (UnityEngine.Object) end) ? 0 : ((UnityEngine.Object) bolt.EndObject == (UnityEngine.Object) start ? 1 : 0)) : 1) != 0)
        return;
      bolt.StartObject = start;
      bolt.StartPosition = startOffset;
      bolt.EndObject = end;
      bolt.Generations = Mathf.Clamp(generations, 0, 8);
      bolt.ChaosFactor = Mathf.Clamp(chaosFactor, 0.0f, 1f);
      bolt.Duration = Mathf.Clamp(duration, 0.0f, 1f);
      bolt.ManualMode = false;
      bolt.enabled = true;
      bolt.Trigger();
    }));
  }

  public void Dispose()
  {
    this.SetPosCount(0);
    this.matList = (List<Material>) null;
    LightningBoltScript[] boltArrays = this.boltArrays;
    if (boltArrays != null)
      LinqExtensions.ForEach<LightningBoltScript>((IEnumerable<LightningBoltScript>) boltArrays, (Action<LightningBoltScript>) (bolt =>
      {
        if (!(bool) (UnityEngine.Object) bolt)
          return;
        bolt.initial = false;
        bolt.StartObject = (GameObject) null;
        bolt.EndObject = (GameObject) null;
        bolt.ManualMode = true;
        bolt.enabled = false;
      }));
    if (!(bool) (UnityEngine.Object) this.bezierLineRendererGroup)
      return;
    this.bezierLineRendererGroup.Dispose();
  }
}
