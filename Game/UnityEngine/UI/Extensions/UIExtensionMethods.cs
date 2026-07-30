// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIExtensionMethods
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public static class UIExtensionMethods
{
  public static Canvas GetParentCanvas(this RectTransform rt)
  {
    if ((Object) rt == (Object) null)
      return (Canvas) null;
    RectTransform rectTransform = rt;
    Canvas parentCanvas = rt.GetComponent<Canvas>();
    int num = 0;
    while ((Object) parentCanvas == (Object) null && num < 50)
    {
      parentCanvas = rt.GetComponentInParent<Canvas>();
      if ((Object) parentCanvas == (Object) null)
      {
        if (!((Object) rectTransform.parent == (Object) null))
        {
          rectTransform = rectTransform.parent.GetComponent<RectTransform>();
          ++num;
        }
        else
          break;
      }
    }
    return parentCanvas;
  }

  public static Vector2 TransformInputBasedOnCanvasType(this Vector2 input, Canvas canvas)
  {
    return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? (Vector2) canvas.GetEventCamera().ScreenToWorldPoint((Vector3) input) : input;
  }

  public static Vector3 TransformInputBasedOnCanvasType(this Vector2 input, RectTransform rt)
  {
    Canvas parentCanvas = rt.GetParentCanvas();
    if (input == Vector2.zero || parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
      return (Vector3) input;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, input, parentCanvas.GetEventCamera(), out localPoint);
    return parentCanvas.transform.TransformPoint((Vector3) localPoint);
  }

  public static Camera GetEventCamera(this Canvas input)
  {
    return !((Object) input.worldCamera == (Object) null) ? input.worldCamera : Camera.main;
  }
}
