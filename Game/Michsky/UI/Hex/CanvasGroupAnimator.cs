// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.CanvasGroupAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[AddComponentMenu("Hex UI/Animation/Canvas Group Animator")]
public class CanvasGroupAnimator : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private CanvasGroup canvasGroup;
  [Header("Settings")]
  [Tooltip("Enable or disable the object after the animation.")]
  [SerializeField]
  private bool setActive = true;
  [Range(0.5f, 20f)]
  public float fadeSpeed = 4f;
  [SerializeField]
  private CanvasGroupAnimator.StartBehaviour startBehaviour;

  private void Start()
  {
    if ((Object) this.canvasGroup == (Object) null)
      this.canvasGroup = this.GetComponent<CanvasGroup>();
    if (this.startBehaviour == CanvasGroupAnimator.StartBehaviour.FadeIn)
    {
      this.FadeIn();
    }
    else
    {
      if (this.startBehaviour != CanvasGroupAnimator.StartBehaviour.FadeOut)
        return;
      this.FadeOut();
    }
  }

  public void FadeIn()
  {
    this.canvasGroup.gameObject.SetActive(true);
    this.StopCoroutine("FadeOutHelper");
    this.StopCoroutine("FadeInHelper");
    this.StartCoroutine("FadeInHelper");
  }

  public void FadeOut()
  {
    this.canvasGroup.gameObject.SetActive(true);
    this.StopCoroutine("FadeInHelper");
    this.StopCoroutine("FadeOutHelper");
    this.StartCoroutine("FadeOutHelper");
  }

  private IEnumerator FadeInHelper()
  {
    this.canvasGroup.alpha = 0.0f;
    this.canvasGroup.interactable = true;
    this.canvasGroup.blocksRaycasts = true;
    while ((double) this.canvasGroup.alpha < 0.99)
    {
      this.canvasGroup.alpha += this.fadeSpeed * Time.unscaledDeltaTime;
      yield return (object) null;
    }
    this.canvasGroup.alpha = 1f;
  }

  private IEnumerator FadeOutHelper()
  {
    this.canvasGroup.alpha = 1f;
    while ((double) this.canvasGroup.alpha > 0.01)
    {
      this.canvasGroup.alpha -= this.fadeSpeed * Time.unscaledDeltaTime;
      yield return (object) null;
    }
    this.canvasGroup.alpha = 0.0f;
    this.canvasGroup.interactable = false;
    this.canvasGroup.blocksRaycasts = false;
    if (this.setActive)
      this.canvasGroup.gameObject.SetActive(false);
  }

  public enum StartBehaviour
  {
    Default,
    FadeIn,
    FadeOut,
  }
}
