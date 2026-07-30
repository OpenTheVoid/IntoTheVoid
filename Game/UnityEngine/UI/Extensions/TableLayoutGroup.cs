// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.TableLayoutGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Table Layout Group")]
public class TableLayoutGroup : LayoutGroup
{
  [SerializeField]
  protected TableLayoutGroup.Corner startCorner;
  [SerializeField]
  protected float[] columnWidths = new float[1]{ 96f };
  [SerializeField]
  protected float minimumRowHeight = 32f;
  [SerializeField]
  protected bool flexibleRowHeight = true;
  [SerializeField]
  protected float columnSpacing;
  [SerializeField]
  protected float rowSpacing;
  private float[] preferredRowHeights;

  public TableLayoutGroup.Corner StartCorner
  {
    get => this.startCorner;
    set => this.SetProperty<TableLayoutGroup.Corner>(ref this.startCorner, value);
  }

  public float[] ColumnWidths
  {
    get => this.columnWidths;
    set => this.SetProperty<float[]>(ref this.columnWidths, value);
  }

  public float MinimumRowHeight
  {
    get => this.minimumRowHeight;
    set => this.SetProperty<float>(ref this.minimumRowHeight, value);
  }

  public bool FlexibleRowHeight
  {
    get => this.flexibleRowHeight;
    set => this.SetProperty<bool>(ref this.flexibleRowHeight, value);
  }

  public float ColumnSpacing
  {
    get => this.columnSpacing;
    set => this.SetProperty<float>(ref this.columnSpacing, value);
  }

  public float RowSpacing
  {
    get => this.rowSpacing;
    set => this.SetProperty<float>(ref this.rowSpacing, value);
  }

  public override void CalculateLayoutInputHorizontal()
  {
    base.CalculateLayoutInputHorizontal();
    float num1 = (float) this.padding.horizontal;
    int num2 = Mathf.Min(this.rectChildren.Count, this.columnWidths.Length);
    for (int index = 0; index < num2; ++index)
      num1 = num1 + this.columnWidths[index] + this.columnSpacing;
    float num3 = num1 - this.columnSpacing;
    this.SetLayoutInputForAxis(num3, num3, 0.0f, 0);
  }

  public override void CalculateLayoutInputVertical()
  {
    int length1 = this.columnWidths.Length;
    int length2 = Mathf.CeilToInt((float) this.rectChildren.Count / (float) length1);
    this.preferredRowHeights = new float[length2];
    float vertical = (float) this.padding.vertical;
    float b1 = (float) this.padding.vertical;
    if (length2 > 1)
    {
      float num = (float) (length2 - 1) * this.rowSpacing;
      vertical += num;
      b1 += num;
    }
    if (this.flexibleRowHeight)
    {
      for (int index1 = 0; index1 < length2; ++index1)
      {
        float b2 = this.minimumRowHeight;
        float b3 = this.minimumRowHeight;
        for (int index2 = 0; index2 < length1; ++index2)
        {
          int index3 = index1 * length1 + index2;
          if (index3 != this.rectChildren.Count)
          {
            b3 = Mathf.Max(LayoutUtility.GetPreferredHeight(this.rectChildren[index3]), b3);
            b2 = Mathf.Max(LayoutUtility.GetMinHeight(this.rectChildren[index3]), b2);
          }
          else
            break;
        }
        vertical += b2;
        b1 += b3;
        this.preferredRowHeights[index1] = b3;
      }
    }
    else
    {
      for (int index = 0; index < length2; ++index)
        this.preferredRowHeights[index] = this.minimumRowHeight;
      vertical += (float) length2 * this.minimumRowHeight;
      b1 = vertical;
    }
    float totalPreferred = Mathf.Max(vertical, b1);
    this.SetLayoutInputForAxis(vertical, totalPreferred, 1f, 1);
  }

  public override void SetLayoutHorizontal()
  {
    if (this.columnWidths.Length == 0)
      this.columnWidths = new float[1];
    int length = this.columnWidths.Length;
    int num1 = (int) this.startCorner % 2;
    float num2 = 0.0f;
    int num3 = Mathf.Min(this.rectChildren.Count, this.columnWidths.Length);
    for (int index = 0; index < num3; ++index)
      num2 = num2 + this.columnWidths[index] + this.columnSpacing;
    float requiredSpaceWithoutPadding = num2 - this.columnSpacing;
    float startOffset = this.GetStartOffset(0, requiredSpaceWithoutPadding);
    if (num1 == 1)
      startOffset += requiredSpaceWithoutPadding;
    float pos = startOffset;
    for (int index1 = 0; index1 < this.rectChildren.Count; ++index1)
    {
      int index2 = index1 % length;
      if (index2 == 0)
        pos = startOffset;
      if (num1 == 1)
        pos -= this.columnWidths[index2];
      this.SetChildAlongAxis(this.rectChildren[index1], 0, pos, this.columnWidths[index2]);
      if (num1 == 1)
        pos -= this.columnSpacing;
      else
        pos += this.columnWidths[index2] + this.columnSpacing;
    }
  }

  public override void SetLayoutVertical()
  {
    int length1 = this.columnWidths.Length;
    int length2 = this.preferredRowHeights.Length;
    int num = (int) this.startCorner / 2;
    float requiredSpaceWithoutPadding = 0.0f;
    for (int index = 0; index < length2; ++index)
      requiredSpaceWithoutPadding += this.preferredRowHeights[index];
    if (length2 > 1)
      requiredSpaceWithoutPadding += (float) (length2 - 1) * this.rowSpacing;
    float startOffset = this.GetStartOffset(1, requiredSpaceWithoutPadding);
    if (num == 1)
      startOffset += requiredSpaceWithoutPadding;
    float pos = startOffset;
    for (int index1 = 0; index1 < length2; ++index1)
    {
      if (num == 1)
        pos -= this.preferredRowHeights[index1];
      for (int index2 = 0; index2 < length1; ++index2)
      {
        int index3 = index1 * length1 + index2;
        if (index3 != this.rectChildren.Count)
          this.SetChildAlongAxis(this.rectChildren[index3], 1, pos, this.preferredRowHeights[index1]);
        else
          break;
      }
      if (num == 1)
        pos -= this.rowSpacing;
      else
        pos += this.preferredRowHeights[index1] + this.rowSpacing;
    }
    this.preferredRowHeights = (float[]) null;
  }

  public enum Corner
  {
    UpperLeft,
    UpperRight,
    LowerLeft,
    LowerRight,
  }
}
