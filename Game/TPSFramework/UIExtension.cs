// Decompiled with JetBrains decompiler
// Type: TPSFramework.UIExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPSFramework;

public static class UIExtension
{
  public static IEnumerator FadeToAlpha(this CanvasGroup canvasGroup, float alpha, float duration)
  {
    float time = 0.0f;
    float originalAlpha = canvasGroup.alpha;
    while ((double) time < (double) duration)
    {
      time += Time.deltaTime;
      canvasGroup.alpha = Mathf.Lerp(originalAlpha, alpha, time / duration);
      yield return (object) new WaitForEndOfFrame();
    }
    canvasGroup.alpha = alpha;
  }

  public static void CloseUIForm(this UIComponent uiComponent, UGuiForm uiForm)
  {
    uiComponent.CloseUIForm(uiForm.UIForm);
  }
}
