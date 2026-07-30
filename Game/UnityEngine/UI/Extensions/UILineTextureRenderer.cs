// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UILineTextureRenderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UILineTextureRenderer")]
public class UILineTextureRenderer : UIPrimitiveBase
{
  [SerializeField]
  private Rect m_UVRect = new Rect(0.0f, 0.0f, 1f, 1f);
  [SerializeField]
  private Vector2[] m_points;
  public float LineThickness = 2f;
  public bool UseMargins;
  public Vector2 Margin;
  public bool relativeSize;

  public Rect uvRect
  {
    get => this.m_UVRect;
    set
    {
      if (this.m_UVRect == value)
        return;
      this.m_UVRect = value;
      this.SetVerticesDirty();
    }
  }

  public Vector2[] Points
  {
    get => this.m_points;
    set
    {
      if (this.m_points == value)
        return;
      this.m_points = value;
      this.SetAllDirty();
    }
  }

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    if (this.m_points == null || this.m_points.Length < 2)
      this.m_points = new Vector2[2]
      {
        new Vector2(0.0f, 0.0f),
        new Vector2(1f, 1f)
      };
    int num1 = 24;
    float num2 = this.rectTransform.rect.width;
    float num3 = this.rectTransform.rect.height;
    float num4 = -this.rectTransform.pivot.x * this.rectTransform.rect.width;
    float num5 = -this.rectTransform.pivot.y * this.rectTransform.rect.height;
    if (!this.relativeSize)
    {
      num2 = 1f;
      num3 = 1f;
    }
    List<Vector2> vector2List = new List<Vector2>();
    vector2List.Add(this.m_points[0]);
    Vector2 vector2_1 = this.m_points[0] + (this.m_points[1] - this.m_points[0]).normalized * (float) num1;
    vector2List.Add(vector2_1);
    for (int index = 1; index < this.m_points.Length - 1; ++index)
      vector2List.Add(this.m_points[index]);
    Vector2 vector2_2 = this.m_points[this.m_points.Length - 1] - (this.m_points[this.m_points.Length - 1] - this.m_points[this.m_points.Length - 2]).normalized * (float) num1;
    vector2List.Add(vector2_2);
    vector2List.Add(this.m_points[this.m_points.Length - 1]);
    Vector2[] array = vector2List.ToArray();
    if (this.UseMargins)
    {
      num2 -= this.Margin.x;
      num3 -= this.Margin.y;
      num4 += this.Margin.x / 2f;
      num5 += this.Margin.y / 2f;
    }
    vh.Clear();
    Vector2 vector2_3 = Vector2.zero;
    Vector2 vector2_4 = Vector2.zero;
    for (int index = 1; index < array.Length; ++index)
    {
      Vector2 pivot1 = array[index - 1];
      Vector2 pivot2 = array[index];
      pivot1 = new Vector2(pivot1.x * num2 + num4, pivot1.y * num3 + num5);
      pivot2 = new Vector2(pivot2.x * num2 + num4, pivot2.y * num3 + num5);
      float z = (float) ((double) Mathf.Atan2(pivot2.y - pivot1.y, pivot2.x - pivot1.x) * 180.0 / 3.1415927410125732);
      Vector2 point1 = pivot1 + new Vector2(0.0f, (float) (-(double) this.LineThickness / 2.0));
      Vector2 point2 = pivot1 + new Vector2(0.0f, this.LineThickness / 2f);
      Vector2 point3 = pivot2 + new Vector2(0.0f, this.LineThickness / 2f);
      Vector2 point4 = pivot2 + new Vector2(0.0f, (float) (-(double) this.LineThickness / 2.0));
      Vector2 vector2_5 = (Vector2) this.RotatePointAroundPivot((Vector3) point1, (Vector3) pivot1, new Vector3(0.0f, 0.0f, z));
      Vector2 vector2_6 = (Vector2) this.RotatePointAroundPivot((Vector3) point2, (Vector3) pivot1, new Vector3(0.0f, 0.0f, z));
      Vector2 vector2_7 = (Vector2) this.RotatePointAroundPivot((Vector3) point3, (Vector3) pivot2, new Vector3(0.0f, 0.0f, z));
      Vector2 vector2_8 = (Vector2) this.RotatePointAroundPivot((Vector3) point4, (Vector3) pivot2, new Vector3(0.0f, 0.0f, z));
      Vector2 zero = Vector2.zero;
      Vector2 vector2_9 = new Vector2(0.0f, 1f);
      Vector2 vector2_10 = new Vector2(0.5f, 0.0f);
      Vector2 vector2_11 = new Vector2(0.5f, 1f);
      Vector2 vector2_12 = new Vector2(1f, 0.0f);
      Vector2 vector2_13 = new Vector2(1f, 1f);
      Vector2[] uvs = new Vector2[4]
      {
        vector2_10,
        vector2_11,
        vector2_11,
        vector2_10
      };
      if (index > 1)
        vh.AddUIVertexQuad(this.SetVbo(new Vector2[4]
        {
          vector2_3,
          vector2_4,
          vector2_5,
          vector2_6
        }, uvs));
      if (index == 1)
        uvs = new Vector2[4]
        {
          zero,
          vector2_9,
          vector2_11,
          vector2_10
        };
      else if (index == array.Length - 1)
        uvs = new Vector2[4]
        {
          vector2_10,
          vector2_11,
          vector2_13,
          vector2_12
        };
      vh.AddUIVertexQuad(this.SetVbo(new Vector2[4]
      {
        vector2_5,
        vector2_6,
        vector2_7,
        vector2_8
      }, uvs));
      vector2_3 = vector2_7;
      vector2_4 = vector2_8;
    }
  }

  public Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Vector3 angles)
  {
    Vector3 vector3 = point - pivot;
    point = Quaternion.Euler(angles) * vector3 + pivot;
    return point;
  }
}
