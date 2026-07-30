// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.RadialLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Radial Layout")]
public class RadialLayout : LayoutGroup
{
  public float fDistance;
  [Range(0.0f, 360f)]
  public float MinAngle;
  [Range(0.0f, 360f)]
  public float MaxAngle;
  [Range(0.0f, 360f)]
  public float StartAngle;
  public bool OnlyLayoutVisible;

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
    int num1 = 0;
    if (this.OnlyLayoutVisible)
    {
      for (int index = 0; index < this.transform.childCount; ++index)
      {
        RectTransform child = (RectTransform) this.transform.GetChild(index);
        if ((UnityEngine.Object) child != (UnityEngine.Object) null && child.gameObject.activeSelf)
          ++num1;
      }
    }
    else
      num1 = this.transform.childCount;
    float num2 = (this.MaxAngle - this.MinAngle) / (float) num1;
    float startAngle = this.StartAngle;
    for (int index = 0; index < this.transform.childCount; ++index)
    {
      RectTransform child = (RectTransform) this.transform.GetChild(index);
      if ((UnityEngine.Object) child != (UnityEngine.Object) null && (!this.OnlyLayoutVisible || child.gameObject.activeSelf))
      {
        this.m_Tracker.Add((UnityEngine.Object) this, child, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.Pivot);
        Vector3 vector3 = new Vector3(Mathf.Cos(startAngle * ((float) Math.PI / 180f)), Mathf.Sin(startAngle * ((float) Math.PI / 180f)), 0.0f);
        child.localPosition = vector3 * this.fDistance;
        RectTransform rectTransform1 = child;
        RectTransform rectTransform2 = child;
        RectTransform rectTransform3 = child;
        Vector2 vector2_1 = new Vector2(0.5f, 0.5f);
        Vector2 vector2_2 = vector2_1;
        rectTransform3.pivot = vector2_2;
        Vector2 vector2_3;
        Vector2 vector2_4 = vector2_3 = vector2_1;
        rectTransform2.anchorMax = vector2_3;
        Vector2 vector2_5 = vector2_4;
        rectTransform1.anchorMin = vector2_5;
        startAngle += num2;
      }
    }
  }
}
