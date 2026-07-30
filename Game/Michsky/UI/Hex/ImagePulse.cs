// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ImagePulse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[AddComponentMenu("Hex UI/Animation/Image Pulse")]
public class ImagePulse : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private Image targetImage;
  [Header("Color")]
  [Range(0.0f, 1f)]
  public float minAlpha = 0.25f;
  [Range(0.0f, 1f)]
  public float maxAlpha = 1f;
  [Header("Animation")]
  [Range(0.5f, 10f)]
  public float pulseSpeed = 1f;
  [SerializeField]
  private AnimationCurve pulseCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });

  private void OnEnable() => this.StartPulse();

  public void StartPulse()
  {
    if (!this.gameObject.activeSelf)
      this.gameObject.SetActive(true);
    if ((Object) this.targetImage == (Object) null)
      this.targetImage = this.GetComponent<Image>();
    this.targetImage.color = new Color(this.targetImage.color.r, this.targetImage.color.g, this.targetImage.color.b, this.minAlpha);
    this.StopCoroutine("PulseInAnimation");
    this.StopCoroutine("PulseOutAnimation");
    this.StartCoroutine("PulseInAnimation");
  }

  private IEnumerator PulseInAnimation()
  {
    ImagePulse imagePulse = this;
    float elapsedTime = 0.0f;
    imagePulse.targetImage.color = new Color(imagePulse.targetImage.color.r, imagePulse.targetImage.color.g, imagePulse.targetImage.color.b, imagePulse.minAlpha);
    while ((double) imagePulse.targetImage.color.a < (double) imagePulse.maxAlpha)
    {
      elapsedTime += Time.unscaledDeltaTime;
      imagePulse.targetImage.color = new Color(imagePulse.targetImage.color.r, imagePulse.targetImage.color.g, imagePulse.targetImage.color.b, Mathf.Lerp(imagePulse.minAlpha, imagePulse.maxAlpha, imagePulse.pulseCurve.Evaluate(elapsedTime * imagePulse.pulseSpeed)));
      yield return (object) null;
    }
    imagePulse.targetImage.color = new Color(imagePulse.targetImage.color.r, imagePulse.targetImage.color.g, imagePulse.targetImage.color.b, imagePulse.maxAlpha);
    imagePulse.StartCoroutine("PulseOutAnimation");
  }

  private IEnumerator PulseOutAnimation()
  {
    ImagePulse imagePulse = this;
    float elapsedTime = 0.0f;
    imagePulse.targetImage.color = new Color(imagePulse.targetImage.color.r, imagePulse.targetImage.color.g, imagePulse.targetImage.color.b, imagePulse.maxAlpha);
    while ((double) imagePulse.targetImage.color.a > (double) imagePulse.minAlpha)
    {
      elapsedTime += Time.unscaledDeltaTime;
      imagePulse.targetImage.color = new Color(imagePulse.targetImage.color.r, imagePulse.targetImage.color.g, imagePulse.targetImage.color.b, Mathf.Lerp(imagePulse.maxAlpha, imagePulse.minAlpha, imagePulse.pulseCurve.Evaluate(elapsedTime * imagePulse.pulseSpeed)));
      yield return (object) null;
    }
    imagePulse.targetImage.color = new Color(imagePulse.targetImage.color.r, imagePulse.targetImage.color.g, imagePulse.targetImage.color.b, imagePulse.minAlpha);
    imagePulse.StartCoroutine("PulseInAnimation");
  }
}
