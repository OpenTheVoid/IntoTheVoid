// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ScrollRectExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public static class ScrollRectExtensions
{
  public static void ScrollToTop(this ScrollRect scrollRect)
  {
    scrollRect.normalizedPosition = new Vector2(0.0f, 1f);
  }

  public static void ScrollToBottom(this ScrollRect scrollRect)
  {
    scrollRect.normalizedPosition = new Vector2(0.0f, 0.0f);
  }
}
