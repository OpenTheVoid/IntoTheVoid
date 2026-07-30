// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.RectTransformExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public static class RectTransformExtension
{
  public static Vector2 switchToRectTransform(this RectTransform from, RectTransform to)
  {
    Vector2 vector2_1 = default;
    ref Vector2 local1 = ref vector2_1;
    Rect rect1 = from.rect;
    double num1 = (double) rect1.width * (double) from.pivot.x;
    rect1 = from.rect;
    double xMin1 = (double) rect1.xMin;
    double x1 = num1 + xMin1;
    rect1 = from.rect;
    double num2 = (double) rect1.height * (double) from.pivot.y;
    rect1 = from.rect;
    double yMin1 = (double) rect1.yMin;
    double y1 = num2 + yMin1;
    local1 = new Vector2((float) x1, (float) y1);
    Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint((Camera) null, from.position) + vector2_1;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(to, screenPoint, (Camera) null, out localPoint);
    Vector2 vector2_2 = default;
    ref Vector2 local2 = ref vector2_2;
    Rect rect2 = to.rect;
    double num3 = (double) rect2.width * (double) to.pivot.x;
    rect2 = to.rect;
    double xMin2 = (double) rect2.xMin;
    double x2 = num3 + xMin2;
    rect2 = to.rect;
    double num4 = (double) rect2.height * (double) to.pivot.y;
    rect2 = to.rect;
    double yMin2 = (double) rect2.yMin;
    double y2 = num4 + yMin2;
    local2 = new Vector2((float) x2, (float) y2);
    return to.anchoredPosition + localPoint - vector2_2;
  }
}
