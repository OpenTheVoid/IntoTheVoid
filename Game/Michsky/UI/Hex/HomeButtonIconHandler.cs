// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.HomeButtonIconHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[DisallowMultipleComponent]
[RequireComponent(typeof (CanvasGroup))]
public class HomeButtonIconHandler : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private ButtonManager buttonManager;
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private HorizontalLayoutGroup layoutGroup;
  [Header("Settings")]
  [Tooltip("Destroys the gradient component from icon which is used only for editor preview.")]
  [SerializeField]
  private bool disableGradient = true;
  [SerializeField]
  [Range(0.5f, 10f)]
  private float curveSpeed = 1f;
  [SerializeField]
  [Range(1f, 10f)]
  private float fadingSpeed = 8f;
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
  private RectTransform rect;
  private RectTransform buttonRect;
  private float targetValue;

  private void Start()
  {
    if ((Object) this.buttonManager == (Object) null)
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      if ((Object) this.layoutGroup == (Object) null)
        this.layoutGroup = this.buttonManager.mainLayout;
      if ((Object) this.canvasGroup == (Object) null)
        this.canvasGroup = this.gameObject.GetComponent<CanvasGroup>();
      if (this.disableGradient && this.buttonManager.enableIcon && (Object) this.buttonManager.normalImageObj != (Object) null)
      {
        UIGradient component = this.buttonManager.normalImageObj.GetComponent<UIGradient>();
        if ((Object) component != (Object) null)
          Object.Destroy((Object) component);
      }
      this.buttonManager.onHover.AddListener((UnityAction) (() => this.DoIn()));
      this.buttonManager.onLeave.AddListener((UnityAction) (() => this.DoOut()));
      this.buttonManager.onSelect.AddListener((UnityAction) (() => this.DoIn()));
      this.buttonManager.onDeselect.AddListener((UnityAction) (() => this.DoOut()));
      this.buttonRect = this.buttonManager.GetComponent<RectTransform>();
      this.rect = this.gameObject.GetComponent<RectTransform>();
      this.targetValue = this.rect.sizeDelta.x;
      this.rect.sizeDelta = new Vector2(0.0f, this.rect.sizeDelta.y);
      this.canvasGroup.alpha = 0.0f;
      this.layoutGroup.childControlWidth = true;
      this.gameObject.SetActive(false);
    }
  }

  private void DoIn()
  {
    if (!this.buttonManager.enableIcon)
      return;
    this.gameObject.SetActive(true);
    this.layoutGroup.childControlWidth = false;
    this.StopCoroutine("AnimIn");
    this.StopCoroutine("AnimOut");
    this.StartCoroutine("AnimIn");
  }

  private void DoOut()
  {
    if (!this.buttonManager.enableIcon || !this.gameObject.activeInHierarchy)
      return;
    this.StopCoroutine("AnimIn");
    this.StopCoroutine("AnimOut");
    this.StartCoroutine("AnimOut");
  }

  private IEnumerator AnimIn()
  {
    float startingPoint = this.rect.sizeDelta.x;
    float elapsedTime = 0.0f;
    float cgValue = this.canvasGroup.alpha;
    this.layoutGroup.childControlWidth = true;
    yield return (object) new WaitForSecondsRealtime(0.01f);
    this.layoutGroup.childControlWidth = false;
    while ((double) this.rect.sizeDelta.x < (double) this.targetValue - 0.10000000149011612 && (double) this.canvasGroup.alpha < 0.99000000953674316)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.rect.sizeDelta = new Vector2(Mathf.Lerp(startingPoint, this.targetValue, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed)), this.rect.sizeDelta.y);
      this.canvasGroup.alpha = Mathf.Lerp(cgValue, 1f, this.fadingCurve.Evaluate(elapsedTime * this.fadingSpeed));
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.buttonRect);
      yield return (object) null;
    }
    this.canvasGroup.alpha = 1f;
    this.rect.sizeDelta = new Vector2(this.targetValue, this.rect.sizeDelta.y);
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.buttonRect);
  }

  private IEnumerator AnimOut()
  {
    HomeButtonIconHandler buttonIconHandler = this;
    float startingPoint = buttonIconHandler.rect.sizeDelta.x;
    float elapsedTime = 0.0f;
    float cgValue = buttonIconHandler.canvasGroup.alpha;
    while ((double) buttonIconHandler.rect.sizeDelta.x > 0.10000000149011612 && (double) buttonIconHandler.canvasGroup.alpha > 0.0099999997764825821)
    {
      elapsedTime += Time.unscaledDeltaTime;
      buttonIconHandler.rect.sizeDelta = new Vector2(Mathf.Lerp(startingPoint, 0.0f, buttonIconHandler.animationCurve.Evaluate(elapsedTime * buttonIconHandler.curveSpeed)), buttonIconHandler.rect.sizeDelta.y);
      buttonIconHandler.canvasGroup.alpha = Mathf.Lerp(cgValue, 0.0f, buttonIconHandler.fadingCurve.Evaluate(elapsedTime * buttonIconHandler.fadingSpeed));
      LayoutRebuilder.ForceRebuildLayoutImmediate(buttonIconHandler.buttonRect);
      yield return (object) null;
    }
    buttonIconHandler.rect.sizeDelta = new Vector2(0.0f, buttonIconHandler.rect.sizeDelta.y);
    buttonIconHandler.canvasGroup.alpha = 0.0f;
    buttonIconHandler.gameObject.SetActive(false);
  }
}
