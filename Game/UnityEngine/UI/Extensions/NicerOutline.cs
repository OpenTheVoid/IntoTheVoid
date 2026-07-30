// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.NicerOutline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Nicer Outline")]
public class NicerOutline : BaseMeshEffect
{
  [SerializeField]
  private Color m_EffectColor = new Color(0.0f, 0.0f, 0.0f, 0.5f);
  [SerializeField]
  private Vector2 m_EffectDistance = new Vector2(1f, -1f);
  [SerializeField]
  private bool m_UseGraphicAlpha = true;
  private List<UIVertex> m_Verts = new List<UIVertex>();

  public Color effectColor
  {
    get => this.m_EffectColor;
    set
    {
      this.m_EffectColor = value;
      if (!((Object) this.graphic != (Object) null))
        return;
      this.graphic.SetVerticesDirty();
    }
  }

  public Vector2 effectDistance
  {
    get => this.m_EffectDistance;
    set
    {
      if ((double) value.x > 600.0)
        value.x = 600f;
      if ((double) value.x < -600.0)
        value.x = -600f;
      if ((double) value.y > 600.0)
        value.y = 600f;
      if ((double) value.y < -600.0)
        value.y = -600f;
      if (this.m_EffectDistance == value)
        return;
      this.m_EffectDistance = value;
      if (!((Object) this.graphic != (Object) null))
        return;
      this.graphic.SetVerticesDirty();
    }
  }

  public bool useGraphicAlpha
  {
    get => this.m_UseGraphicAlpha;
    set
    {
      this.m_UseGraphicAlpha = value;
      if (!((Object) this.graphic != (Object) null))
        return;
      this.graphic.SetVerticesDirty();
    }
  }

  protected void ApplyShadowZeroAlloc(
    List<UIVertex> verts,
    Color32 color,
    int start,
    int end,
    float x,
    float y)
  {
    int num = verts.Count * 2;
    if (verts.Capacity < num)
      verts.Capacity = num;
    for (int index = start; index < end; ++index)
    {
      UIVertex vert = verts[index];
      verts.Add(vert);
      Vector3 position = vert.position;
      position.x += x;
      position.y += y;
      vert.position = position;
      Color32 color32 = color;
      if (this.m_UseGraphicAlpha)
        color32.a = (byte) ((int) color32.a * (int) verts[index].color.a / (int) byte.MaxValue);
      vert.color = color32;
      verts[index] = vert;
    }
  }

  protected void ApplyShadow(
    List<UIVertex> verts,
    Color32 color,
    int start,
    int end,
    float x,
    float y)
  {
    int num = verts.Count * 2;
    if (verts.Capacity < num)
      verts.Capacity = num;
    this.ApplyShadowZeroAlloc(verts, color, start, end, x, y);
  }

  public override void ModifyMesh(VertexHelper vh)
  {
    if (!this.IsActive())
      return;
    this.m_Verts.Clear();
    vh.GetUIVertexStream(this.m_Verts);
    Text component = this.GetComponent<Text>();
    float num = 1f;
    if ((bool) (Object) component && component.resizeTextForBestFit)
      num = (float) component.cachedTextGenerator.fontSizeUsedForBestFit / (float) (component.resizeTextMaxSize - 1);
    float x = this.effectDistance.x * num;
    float y = this.effectDistance.y * num;
    int start1 = 0;
    int count1 = this.m_Verts.Count;
    this.ApplyShadow(this.m_Verts, (Color32) this.effectColor, start1, this.m_Verts.Count, x, y);
    int start2 = count1;
    int count2 = this.m_Verts.Count;
    this.ApplyShadow(this.m_Verts, (Color32) this.effectColor, start2, this.m_Verts.Count, x, -y);
    int start3 = count2;
    int count3 = this.m_Verts.Count;
    this.ApplyShadow(this.m_Verts, (Color32) this.effectColor, start3, this.m_Verts.Count, -x, y);
    int start4 = count3;
    int count4 = this.m_Verts.Count;
    this.ApplyShadow(this.m_Verts, (Color32) this.effectColor, start4, this.m_Verts.Count, -x, -y);
    int start5 = count4;
    int count5 = this.m_Verts.Count;
    this.ApplyShadow(this.m_Verts, (Color32) this.effectColor, start5, this.m_Verts.Count, x, 0.0f);
    int start6 = count5;
    int count6 = this.m_Verts.Count;
    this.ApplyShadow(this.m_Verts, (Color32) this.effectColor, start6, this.m_Verts.Count, -x, 0.0f);
    int start7 = count6;
    int count7 = this.m_Verts.Count;
    this.ApplyShadow(this.m_Verts, (Color32) this.effectColor, start7, this.m_Verts.Count, 0.0f, y);
    int start8 = count7;
    int count8 = this.m_Verts.Count;
    this.ApplyShadow(this.m_Verts, (Color32) this.effectColor, start8, this.m_Verts.Count, 0.0f, -y);
    vh.Clear();
    vh.AddUIVertexTriangleStream(this.m_Verts);
  }
}
