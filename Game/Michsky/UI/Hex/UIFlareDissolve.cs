// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIFlareDissolve
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Image))]
[RequireComponent(typeof (RectTransform))]
public class UIFlareDissolve : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private RectTransform widthReference;
  private Image baseImage;
  private RectTransform baseRect;
  [Header("Settings")]
  [SerializeField]
  private bool multiplyWidth = true;
  [SerializeField]
  [Range(0.0f, 1f)]
  private float startScale = 0.25f;
  [SerializeField]
  [Range(0.0f, 1f)]
  private float endScale = 1f;
  [SerializeField]
  [Range(1f, 10f)]
  private float curveSpeed = 4f;
  [SerializeField]
  [Range(0.5f, 6f)]
  private float fadingSpeed = 2f;
  [SerializeField]
  private AnimationCurve animationCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [SerializeField]
  private AnimationCurve fadingCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  private bool isInitialized;
  private float defaultWidth = 300f;
  private float widthMultiplier = 80f;

  private void Awake()
  {
    this.baseRect = this.GetComponent<RectTransform>();
    this.baseRect.sizeDelta = new Vector2(0.0f, this.baseRect.sizeDelta.y);
    this.baseRect.localScale = new Vector3(0.0f, 1f, 1f);
    this.baseImage = this.GetComponent<Image>();
    this.baseImage.color = new Color(this.baseImage.color.r, this.baseImage.color.g, this.baseImage.color.b, 0.0f);
    this.isInitialized = true;
  }

  private void OnEnable()
  {
    if (!this.isInitialized)
      return;
    this.StartCoroutine("FirstPhase");
  }

  private IEnumerator FirstPhase()
  {
    float elapsedTime = 0.0f;
    float startWidth = 0.0f;
    float parentWidth = this.defaultWidth;
    if (!this.multiplyWidth)
      this.widthMultiplier = 0.0f;
    if ((Object) this.widthReference != (Object) null)
      parentWidth = this.widthReference.sizeDelta.x + this.widthMultiplier;
    this.baseRect.sizeDelta = new Vector2(0.0f, this.baseRect.sizeDelta.y);
    this.baseRect.localScale = new Vector3(this.startScale, 1f, 1f);
    this.baseImage.color = new Color(this.baseImage.color.r, this.baseImage.color.g, this.baseImage.color.b, 1f);
    while ((double) this.baseRect.sizeDelta.x < (double) parentWidth - 0.5)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.baseRect.sizeDelta = new Vector2(Mathf.Lerp(startWidth, parentWidth, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed)), this.baseRect.sizeDelta.y);
      this.baseRect.localScale = new Vector3(Mathf.Lerp(this.startScale, this.endScale, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed)), this.baseRect.localScale.y, this.baseRect.localScale.z);
      yield return (object) null;
    }
    this.baseRect.sizeDelta = new Vector2(parentWidth, this.baseRect.sizeDelta.y);
    this.baseRect.localScale = new Vector3(1f, 1f, 1f);
    elapsedTime = 0.0f;
    startWidth = this.baseRect.sizeDelta.x;
    float endWidth = this.baseRect.sizeDelta.x + this.widthMultiplier;
    float alphaValue = this.baseImage.color.a;
    while ((double) this.baseImage.color.a > 0.0)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.baseRect.sizeDelta = new Vector2(Mathf.Lerp(startWidth, endWidth, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed)), this.baseRect.sizeDelta.y);
      this.baseImage.color = new Color(this.baseImage.color.r, this.baseImage.color.g, this.baseImage.color.b, Mathf.Lerp(alphaValue, 0.0f, this.fadingCurve.Evaluate(elapsedTime * this.fadingSpeed)));
      yield return (object) null;
    }
    this.baseImage.color = new Color(this.baseImage.color.r, this.baseImage.color.g, this.baseImage.color.b, 0.0f);
  }
}
