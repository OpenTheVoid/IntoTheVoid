// Decompiled with JetBrains decompiler
// Type: PixelCrushers.RectExtensions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

public static class RectExtensions
{
  public static Vector2 TopLeft(this Rect rect) => new Vector2(rect.xMin, rect.yMin);

  public static Rect ScaleSizeBy(this Rect rect, float scale)
  {
    return rect.ScaleSizeBy(scale, rect.center);
  }

  public static Rect ScaleSizeBy(this Rect rect, float scale, Vector2 pivotPoint)
  {
    Rect rect1 = rect;
    rect1.x -= pivotPoint.x;
    rect1.y -= pivotPoint.y;
    rect1.xMin *= scale;
    rect1.xMax *= scale;
    rect1.yMin *= scale;
    rect1.yMax *= scale;
    rect1.x += pivotPoint.x;
    rect1.y += pivotPoint.y;
    return rect1;
  }

  public static Rect ScaleSizeBy(this Rect rect, Vector2 scale)
  {
    return rect.ScaleSizeBy(scale, rect.center);
  }

  public static Rect ScaleSizeBy(this Rect rect, Vector2 scale, Vector2 pivotPoint)
  {
    Rect rect1 = rect;
    rect1.x -= pivotPoint.x;
    rect1.y -= pivotPoint.y;
    rect1.xMin *= scale.x;
    rect1.xMax *= scale.x;
    rect1.yMin *= scale.y;
    rect1.yMax *= scale.y;
    rect1.x += pivotPoint.x;
    rect1.y += pivotPoint.y;
    return rect1;
  }
}
