// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.SuperellipsePoints
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
public class SuperellipsePoints : MonoBehaviour
{
  public float xLimits = 1f;
  public float yLimits = 1f;
  [Range(1f, 96f)]
  public float superness = 4f;
  private float lastXLim;
  private float lastYLim;
  private float lastSuper;
  [Space]
  [Range(1f, 32f)]
  public int levelOfDetail = 4;
  private int lastLoD;
  [Space]
  public Material material;
  private List<Vector2> pointList = new List<Vector2>();

  private void Start()
  {
    this.RecalculateSuperellipse();
    this.GetComponent<MeshRenderer>().material = this.material;
    this.lastXLim = this.xLimits;
    this.lastYLim = this.yLimits;
    this.lastSuper = this.superness;
    this.lastLoD = this.levelOfDetail;
  }

  private void Update()
  {
    if ((double) this.lastXLim != (double) this.xLimits || (double) this.lastYLim != (double) this.yLimits || (double) this.lastSuper != (double) this.superness || this.lastLoD != this.levelOfDetail)
      this.RecalculateSuperellipse();
    this.lastXLim = this.xLimits;
    this.lastYLim = this.yLimits;
    this.lastSuper = this.superness;
    this.lastLoD = this.levelOfDetail;
  }

  private void RecalculateSuperellipse()
  {
    this.pointList.Clear();
    float num = (float) (this.levelOfDetail * 4);
    for (float x = 0.0f; (double) x < (double) this.xLimits; x += 1f / num)
    {
      float y = this.Superellipse(this.xLimits, this.yLimits, x, this.superness);
      this.pointList.Add(new Vector2(x, y));
    }
    this.pointList.Add(new Vector2(this.xLimits, 0.0f));
    this.pointList.Add(Vector2.zero);
    this.GetComponent<MeshCreator>().CreateMesh(this.pointList);
  }

  private float Superellipse(float a, float b, float x, float n)
  {
    return Mathf.Pow(1f - Mathf.Pow(x / a, n), 1f / n) * b;
  }
}
