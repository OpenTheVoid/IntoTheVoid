// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.DiamondGraph
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/Diamond Graph")]
public class DiamondGraph : UIPrimitiveBase
{
  [SerializeField]
  private float m_a = 1f;
  [SerializeField]
  private float m_b = 1f;
  [SerializeField]
  private float m_c = 1f;
  [SerializeField]
  private float m_d = 1f;

  public float A
  {
    get => this.m_a;
    set => this.m_a = value;
  }

  public float B
  {
    get => this.m_b;
    set => this.m_b = value;
  }

  public float C
  {
    get => this.m_c;
    set => this.m_c = value;
  }

  public float D
  {
    get => this.m_d;
    set => this.m_d = value;
  }

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    vh.Clear();
    float num = this.rectTransform.rect.width / 2f;
    this.m_a = Math.Min(1f, Math.Max(0.0f, this.m_a));
    this.m_b = Math.Min(1f, Math.Max(0.0f, this.m_b));
    this.m_c = Math.Min(1f, Math.Max(0.0f, this.m_c));
    this.m_d = Math.Min(1f, Math.Max(0.0f, this.m_d));
    Color32 color = (Color32) this.color;
    vh.AddVert(new Vector3(-num * this.m_a, 0.0f), color, (Vector4) new Vector2(0.0f, 0.0f));
    vh.AddVert(new Vector3(0.0f, num * this.m_b), color, (Vector4) new Vector2(0.0f, 1f));
    vh.AddVert(new Vector3(num * this.m_c, 0.0f), color, (Vector4) new Vector2(1f, 1f));
    vh.AddVert(new Vector3(0.0f, -num * this.m_d), color, (Vector4) new Vector2(1f, 0.0f));
    vh.AddTriangle(0, 1, 2);
    vh.AddTriangle(2, 3, 0);
  }
}
