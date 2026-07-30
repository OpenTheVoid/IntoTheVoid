// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIGridRenderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UIGridRenderer")]
public class UIGridRenderer : UILineRenderer
{
  [SerializeField]
  private int m_GridColumns = 10;
  [SerializeField]
  private int m_GridRows = 10;

  public int GridColumns
  {
    get => this.m_GridColumns;
    set
    {
      if (this.m_GridColumns == value)
        return;
      this.m_GridColumns = value;
      this.SetAllDirty();
    }
  }

  public int GridRows
  {
    get => this.m_GridRows;
    set
    {
      if (this.m_GridRows == value)
        return;
      this.m_GridRows = value;
      this.SetAllDirty();
    }
  }

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    this.relativeSize = true;
    int num1 = this.GridRows * 3 + 1;
    if (this.GridRows % 2 == 0)
      ++num1;
    this.m_points = new Vector2[num1 + (this.GridColumns * 3 + 1)];
    int index1 = 0;
    for (int index2 = 0; index2 < this.GridRows; ++index2)
    {
      float num2 = 1f;
      float num3 = 0.0f;
      if (index2 % 2 == 0)
      {
        num2 = 0.0f;
        num3 = 1f;
      }
      float num4 = (float) index2 / (float) this.GridRows;
      this.m_points[index1].x = num2;
      this.m_points[index1].y = num4;
      int index3 = index1 + 1;
      this.m_points[index3].x = num3;
      this.m_points[index3].y = num4;
      int index4 = index3 + 1;
      this.m_points[index4].x = num3;
      this.m_points[index4].y = (float) (index2 + 1) / (float) this.GridRows;
      index1 = index4 + 1;
    }
    if (this.GridRows % 2 == 0)
    {
      this.m_points[index1].x = 1f;
      this.m_points[index1].y = 1f;
      ++index1;
    }
    this.m_points[index1].x = 0.0f;
    this.m_points[index1].y = 1f;
    int index5 = index1 + 1;
    for (int index6 = 0; index6 < this.GridColumns; ++index6)
    {
      float num5 = 1f;
      float num6 = 0.0f;
      if (index6 % 2 == 0)
      {
        num5 = 0.0f;
        num6 = 1f;
      }
      float num7 = (float) index6 / (float) this.GridColumns;
      this.m_points[index5].x = num7;
      this.m_points[index5].y = num5;
      int index7 = index5 + 1;
      this.m_points[index7].x = num7;
      this.m_points[index7].y = num6;
      int index8 = index7 + 1;
      this.m_points[index8].x = (float) (index6 + 1) / (float) this.GridColumns;
      this.m_points[index8].y = num6;
      index5 = index8 + 1;
    }
    if (this.GridColumns % 2 == 0)
    {
      this.m_points[index5].x = 1f;
      this.m_points[index5].y = 1f;
    }
    else
    {
      this.m_points[index5].x = 1f;
      this.m_points[index5].y = 0.0f;
    }
    base.OnPopulateMesh(vh);
  }
}
