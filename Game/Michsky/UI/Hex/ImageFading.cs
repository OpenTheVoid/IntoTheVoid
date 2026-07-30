// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ImageFading
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Image))]
[AddComponentMenu("Hex UI/Animation/Image Fading")]
public class ImageFading : MonoBehaviour
{
  [Header("Settings")]
  [SerializeField]
  private bool doPingPong;
  [SerializeField]
  [Range(0.5f, 12f)]
  private float fadeSpeed = 2f;
  [SerializeField]
  private AnimationCurve fadeCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [SerializeField]
  private ImageFading.EnableBehaviour enableBehaviour;
  [Header("Events")]
  public UnityEvent onFadeIn;
  public UnityEvent onFadeInEnd;
  public UnityEvent onFadeOut;
  public UnityEvent onFadeOutEnd;
  private Image targetImg;

  private void OnEnable()
  {
    if (this.enableBehaviour == ImageFading.EnableBehaviour.FadeIn)
    {
      this.FadeIn();
    }
    else
    {
      if (this.enableBehaviour != ImageFading.EnableBehaviour.FadeOut)
        return;
      this.FadeOut();
    }
  }

  public void FadeIn()
  {
    if (!this.gameObject.activeSelf)
      this.gameObject.SetActive(true);
    if ((Object) this.targetImg == (Object) null)
      this.targetImg = this.GetComponent<Image>();
    this.targetImg.color = new Color(this.targetImg.color.r, this.targetImg.color.g, this.targetImg.color.b, 0.0f);
    this.onFadeIn.Invoke();
    this.StopCoroutine("DoFadeIn");
    this.StopCoroutine("DoFadeOut");
    this.StartCoroutine("DoFadeIn");
  }

  public void FadeOut()
  {
    if (!this.gameObject.activeSelf)
      this.gameObject.SetActive(true);
    if ((Object) this.targetImg == (Object) null)
      this.targetImg = this.GetComponent<Image>();
    this.targetImg.color = new Color(this.targetImg.color.r, this.targetImg.color.g, this.targetImg.color.b, 1f);
    this.onFadeOut.Invoke();
    this.StopCoroutine("DoFadeIn");
    this.StopCoroutine("DoFadeOut");
    this.StartCoroutine("DoFadeOut");
  }

  private IEnumerator DoFadeIn()
  {
    ImageFading imageFading = this;
    Color startingPoint = new Color(imageFading.targetImg.color.r, imageFading.targetImg.color.g, imageFading.targetImg.color.b, 0.0f);
    float elapsedTime = 0.0f;
    while ((double) imageFading.targetImg.color.a < 0.99000000953674316)
    {
      elapsedTime += Time.unscaledDeltaTime;
      imageFading.targetImg.color = Color.Lerp(startingPoint, new Color(startingPoint.r, startingPoint.g, startingPoint.b, 1f), imageFading.fadeCurve.Evaluate(elapsedTime * imageFading.fadeSpeed));
      yield return (object) null;
    }
    imageFading.targetImg.color = new Color(imageFading.targetImg.color.r, imageFading.targetImg.color.g, imageFading.targetImg.color.b, 1f);
    imageFading.onFadeInEnd.Invoke();
    if (imageFading.doPingPong)
      imageFading.StartCoroutine("DoFadeOut");
  }

  private IEnumerator DoFadeOut()
  {
    ImageFading imageFading = this;
    Color startingPoint = imageFading.targetImg.color;
    float elapsedTime = 0.0f;
    while ((double) imageFading.targetImg.color.a > 0.0099999997764825821)
    {
      elapsedTime += Time.unscaledDeltaTime;
      imageFading.targetImg.color = Color.Lerp(startingPoint, new Color(startingPoint.r, startingPoint.g, startingPoint.b, 0.0f), imageFading.fadeCurve.Evaluate(elapsedTime * imageFading.fadeSpeed));
      yield return (object) null;
    }
    imageFading.targetImg.color = new Color(imageFading.targetImg.color.r, imageFading.targetImg.color.g, imageFading.targetImg.color.b, 0.0f);
    imageFading.onFadeOutEnd.Invoke();
    imageFading.gameObject.SetActive(false);
  }

  public enum EnableBehaviour
  {
    None,
    FadeIn,
    FadeOut,
  }
}
