// Decompiled with JetBrains decompiler
// Type: SuperScrollView.LoopListViewExtension
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Opsive.Shared.Game;
using UnityEngine;

#nullable disable
namespace SuperScrollView;

public static class LoopListViewExtension
{
  public static void HideLoopItemShow(this GameObject comp)
  {
    if (!((Object) comp != (Object) null))
      return;
    comp.transform.localScale = Vector3.zero;
  }

  public static void ShowLoopItemShow(this GameObject comp)
  {
    if (!((Object) comp != (Object) null))
      return;
    comp.transform.localScale = Vector3.one;
  }

  public static void CustomActive(this GameObject gameObject, bool bActive)
  {
    if ((Object) gameObject == (Object) null || gameObject.activeSelf == bActive)
      return;
    int num = bActive ? 1 : 0;
    gameObject.SetActive(bActive);
  }

  public static void UICustomActiveWithCache(this GameObject gameObject, bool bActive)
  {
    if ((Object) gameObject == (Object) null)
      return;
    CanvasGroup canvasGroup = GameObjectExtensions.GetCachedComponent<CanvasGroup>(gameObject);
    if ((Object) canvasGroup == (Object) null)
      canvasGroup = gameObject.AddComponent<CanvasGroup>();
    if ((Object) canvasGroup == (Object) null)
    {
      canvasGroup = gameObject.GetComponent<CanvasGroup>();
      Debug.LogError((object) $"@程序 预制体 {gameObject.name} 需要提前添加CanvasGroup");
    }
    canvasGroup.alpha = bActive ? 1f : 0.0f;
    canvasGroup.interactable = bActive;
    canvasGroup.blocksRaycasts = bActive;
  }
}
