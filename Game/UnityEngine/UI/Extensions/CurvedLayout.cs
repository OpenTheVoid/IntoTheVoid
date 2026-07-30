// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.CurvedLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Curved Layout")]
public class CurvedLayout : LayoutGroup
{
  public Vector3 CurveOffset;
  [Tooltip("axis along which to place the items, Normalized before use")]
  public Vector3 itemAxis;
  [Tooltip("size of each item along the Normalized axis")]
  public float itemSize;
  public float centerpoint = 0.5f;

  protected override void OnEnable()
  {
    base.OnEnable();
    this.CalculateRadial();
  }

  public override void SetLayoutHorizontal()
  {
  }

  public override void SetLayoutVertical()
  {
  }

  public override void CalculateLayoutInputVertical() => this.CalculateRadial();

  public override void CalculateLayoutInputHorizontal() => this.CalculateRadial();

  private void CalculateRadial()
  {
    this.m_Tracker.Clear();
    if (this.transform.childCount == 0)
      return;
    Vector2 vector2_1 = new Vector2((float) ((int) this.childAlignment % 3) * 0.5f, (float) ((int) this.childAlignment / 3) * 0.5f);
    Vector3 vector3_1 = new Vector3(this.GetStartOffset(0, this.GetTotalPreferredSize(0)), this.GetStartOffset(1, this.GetTotalPreferredSize(1)), 0.0f);
    float num1 = 0.0f;
    float num2 = 1f / (float) this.transform.childCount;
    Vector3 vector3_2 = this.itemAxis.normalized * this.itemSize;
    for (int index = 0; index < this.transform.childCount; ++index)
    {
      RectTransform child = (RectTransform) this.transform.GetChild(index);
      if ((Object) child != (Object) null)
      {
        this.m_Tracker.Add((Object) this, child, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.Pivot);
        Vector3 vector3_3 = vector3_1 + vector3_2;
        child.localPosition = vector3_1 = vector3_3 + (num1 - this.centerpoint) * this.CurveOffset;
        child.pivot = vector2_1;
        RectTransform rectTransform1 = child;
        RectTransform rectTransform2 = child;
        Vector2 vector2_2 = new Vector2(0.5f, 0.5f);
        Vector2 vector2_3 = vector2_2;
        rectTransform2.anchorMax = vector2_3;
        Vector2 vector2_4 = vector2_2;
        rectTransform1.anchorMin = vector2_4;
        num1 += num2;
      }
    }
  }
}
