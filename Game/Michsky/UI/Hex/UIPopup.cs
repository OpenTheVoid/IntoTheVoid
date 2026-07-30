// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIPopup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (CanvasGroup))]
[RequireComponent(typeof (RectTransform))]
[AddComponentMenu("Hex UI/Animation/UI Popup")]
public class UIPopup : MonoBehaviour
{
  [Header("Settings")]
  [SerializeField]
  private bool playOnEnable = true;
  [SerializeField]
  private bool closeOnDisable;
  [Tooltip("Skip out animation.")]
  [SerializeField]
  private bool instantOut;
  [Tooltip("Enables content size fitter mode.")]
  [SerializeField]
  private bool fitterMode;
  [SerializeField]
  private UIPopup.StartBehaviour startBehaviour;
  [SerializeField]
  private UIPopup.UpdateMode updateMode = UIPopup.UpdateMode.UnscaledTime;
  [Header("Animation")]
  [SerializeField]
  private UIPopup.AnimationMode animationMode;
  [SerializeField]
  private AnimationCurve animationCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [Range(0.5f, 10f)]
  public float curveSpeed = 4f;
  [Header("Events")]
  public UnityEvent onEnable = new UnityEvent();
  public UnityEvent onVisible = new UnityEvent();
  public UnityEvent onDisable = new UnityEvent();
  private RectTransform rect;
  private CanvasGroup cg;
  private bool isInitialized;
  private bool isFitterInitialized;
  [HideInInspector]
  public Vector2 rectHelper;
  [HideInInspector]
  public bool isOn;

  private void Start()
  {
    if (this.startBehaviour != UIPopup.StartBehaviour.Disabled)
      return;
    this.gameObject.SetActive(false);
  }

  private void OnEnable()
  {
    if (!this.isInitialized)
      this.Initialize();
    if (!this.playOnEnable)
      return;
    this.isOn = false;
    this.PlayIn();
  }

  private void OnDisable()
  {
    if (!this.closeOnDisable)
      return;
    this.gameObject.SetActive(false);
    this.isOn = false;
  }

  private void Initialize()
  {
    if ((Object) this.rect == (Object) null)
      this.rect = this.GetComponent<RectTransform>();
    if ((Object) this.cg == (Object) null)
      this.cg = this.GetComponent<CanvasGroup>();
    if (this.startBehaviour == UIPopup.StartBehaviour.Disabled || this.startBehaviour == UIPopup.StartBehaviour.Static)
      this.rectHelper = this.rect.sizeDelta;
    else if (this.startBehaviour == UIPopup.StartBehaviour.Default && this.gameObject.activeInHierarchy && !this.fitterMode)
      this.isOn = true;
    this.isInitialized = true;
  }

  public void ResetFitterData() => this.isFitterInitialized = false;

  public void Animate()
  {
    if (this.isOn)
      this.PlayOut();
    else
      this.PlayIn();
  }

  public void PlayIn()
  {
    if (this.isOn)
      return;
    this.isOn = true;
    this.onEnable.Invoke();
    this.gameObject.SetActive(true);
    if (this.fitterMode && !this.isFitterInitialized)
    {
      this.cg.alpha = 0.0f;
      this.StartCoroutine("InitFitter");
    }
    else if (this.animationMode == UIPopup.AnimationMode.Scale && (Object) this.cg != (Object) null)
    {
      if (this.gameObject.activeInHierarchy)
      {
        this.StartCoroutine("ScaleIn");
      }
      else
      {
        this.cg.alpha = 1f;
        this.rect.localScale = new Vector3(1f, 1f, 1f);
      }
    }
    else if (this.animationMode == UIPopup.AnimationMode.Horizontal && (Object) this.cg != (Object) null)
    {
      if (this.gameObject.activeInHierarchy)
        this.StartCoroutine("HorizontalIn");
      else
        this.cg.alpha = 1f;
    }
    else
    {
      if (this.animationMode != UIPopup.AnimationMode.Vertical || !((Object) this.cg != (Object) null))
        return;
      if (this.gameObject.activeInHierarchy)
        this.StartCoroutine("VerticalIn");
      else
        this.cg.alpha = 1f;
    }
  }

  public void PlayOut()
  {
    if (!this.isOn)
      return;
    this.isOn = false;
    this.onDisable.Invoke();
    if (this.instantOut)
    {
      this.gameObject.SetActive(false);
      this.isOn = false;
    }
    else if (this.animationMode == UIPopup.AnimationMode.Scale && (Object) this.cg != (Object) null)
    {
      if (this.gameObject.activeInHierarchy)
      {
        this.StartCoroutine("ScaleOut");
      }
      else
      {
        this.cg.alpha = 0.0f;
        this.rect.localScale = new Vector3(0.0f, 0.0f, 0.0f);
        this.gameObject.SetActive(false);
      }
    }
    else if (this.animationMode == UIPopup.AnimationMode.Horizontal && (Object) this.cg != (Object) null)
    {
      if (this.gameObject.activeInHierarchy)
      {
        this.StartCoroutine("HorizontalOut");
      }
      else
      {
        this.cg.alpha = 0.0f;
        this.gameObject.SetActive(false);
      }
    }
    else
    {
      if (this.animationMode != UIPopup.AnimationMode.Vertical || !((Object) this.cg != (Object) null))
        return;
      if (this.gameObject.activeInHierarchy)
      {
        this.StartCoroutine("VerticalOut");
      }
      else
      {
        this.cg.alpha = 0.0f;
        this.gameObject.SetActive(false);
      }
    }
  }

  private IEnumerator InitFitter()
  {
    UIPopup uiPopup = this;
    if (uiPopup.updateMode == UIPopup.UpdateMode.UnscaledTime)
      yield return (object) new WaitForSecondsRealtime(0.04f);
    else
      yield return (object) new WaitForSeconds(0.04f);
    uiPopup.GetComponent<ContentSizeFitter>().enabled = false;
    uiPopup.rectHelper = uiPopup.rect.sizeDelta;
    uiPopup.isFitterInitialized = true;
    uiPopup.PlayIn();
  }

  private IEnumerator ScaleIn()
  {
    UIPopup uiPopup = this;
    uiPopup.StopCoroutine("ScaleOut");
    float elapsedTime = 0.0f;
    float startingPoint = 0.0f;
    uiPopup.rect.localScale = new Vector3(0.0f, 0.0f, 0.0f);
    uiPopup.cg.alpha = 0.0f;
    while ((double) uiPopup.rect.localScale.x < 0.99)
    {
      if (uiPopup.updateMode == UIPopup.UpdateMode.UnscaledTime)
        elapsedTime += Time.unscaledDeltaTime;
      else
        elapsedTime += Time.deltaTime;
      float num = Mathf.Lerp(startingPoint, 1f, uiPopup.animationCurve.Evaluate(elapsedTime * uiPopup.curveSpeed));
      uiPopup.rect.localScale = new Vector3(num, num, num);
      uiPopup.cg.alpha = num;
      yield return (object) null;
    }
    uiPopup.cg.alpha = 1f;
    uiPopup.rect.localScale = new Vector3(1f, 1f, 1f);
    uiPopup.onVisible.Invoke();
  }

  private IEnumerator ScaleOut()
  {
    UIPopup uiPopup = this;
    uiPopup.StopCoroutine("ScaleIn");
    float elapsedTime = 0.0f;
    float startingPoint = 1f;
    uiPopup.rect.localScale = new Vector3(1f, 1f, 1f);
    uiPopup.cg.alpha = 1f;
    while ((double) uiPopup.rect.localScale.x > 0.01)
    {
      if (uiPopup.updateMode == UIPopup.UpdateMode.UnscaledTime)
        elapsedTime += Time.unscaledDeltaTime;
      else
        elapsedTime += Time.deltaTime;
      float num = Mathf.Lerp(startingPoint, 0.0f, uiPopup.animationCurve.Evaluate(elapsedTime * uiPopup.curveSpeed));
      uiPopup.rect.localScale = new Vector3(num, num, num);
      uiPopup.cg.alpha = num;
      yield return (object) null;
    }
    uiPopup.cg.alpha = 0.0f;
    uiPopup.rect.localScale = new Vector3(0.0f, 0.0f, 0.0f);
    uiPopup.gameObject.SetActive(false);
  }

  private IEnumerator HorizontalIn()
  {
    UIPopup uiPopup = this;
    uiPopup.StopCoroutine("HorizontalOut");
    float elapsedTime = 0.0f;
    Vector2 startPos = new Vector2(0.0f, uiPopup.rect.sizeDelta.y);
    Vector2 endPos = uiPopup.rectHelper;
    if (!uiPopup.fitterMode && uiPopup.startBehaviour == UIPopup.StartBehaviour.Default)
      endPos = uiPopup.rect.sizeDelta;
    else if (uiPopup.fitterMode && uiPopup.startBehaviour == UIPopup.StartBehaviour.Default)
      endPos = uiPopup.rectHelper;
    uiPopup.rect.sizeDelta = startPos;
    while ((double) uiPopup.rect.sizeDelta.x <= (double) endPos.x - 0.10000000149011612)
    {
      if (uiPopup.updateMode == UIPopup.UpdateMode.UnscaledTime)
      {
        elapsedTime += Time.unscaledDeltaTime;
        uiPopup.cg.alpha += Time.unscaledDeltaTime * (uiPopup.curveSpeed * 2f);
      }
      else
      {
        elapsedTime += Time.deltaTime;
        uiPopup.cg.alpha += Time.deltaTime * (uiPopup.curveSpeed * 2f);
      }
      uiPopup.rect.sizeDelta = Vector2.Lerp(startPos, endPos, uiPopup.animationCurve.Evaluate(elapsedTime * uiPopup.curveSpeed));
      yield return (object) null;
    }
    uiPopup.cg.alpha = 1f;
    uiPopup.rect.sizeDelta = endPos;
    uiPopup.onVisible.Invoke();
  }

  private IEnumerator HorizontalOut()
  {
    UIPopup uiPopup = this;
    uiPopup.StopCoroutine("HorizontalIn");
    float elapsedTime = 0.0f;
    Vector2 startPos = uiPopup.rect.sizeDelta;
    Vector2 endPos = new Vector2(0.0f, uiPopup.rect.sizeDelta.y);
    while ((double) uiPopup.rect.sizeDelta.x >= 0.10000000149011612)
    {
      if (uiPopup.updateMode == UIPopup.UpdateMode.UnscaledTime)
      {
        elapsedTime += Time.unscaledDeltaTime;
        uiPopup.cg.alpha -= Time.unscaledDeltaTime * (uiPopup.curveSpeed * 2f);
      }
      else
      {
        elapsedTime += Time.deltaTime;
        uiPopup.cg.alpha -= Time.deltaTime * (uiPopup.curveSpeed * 2f);
      }
      uiPopup.rect.sizeDelta = Vector2.Lerp(startPos, endPos, uiPopup.animationCurve.Evaluate(elapsedTime * uiPopup.curveSpeed));
      yield return (object) null;
    }
    uiPopup.cg.alpha = 0.0f;
    uiPopup.rect.sizeDelta = endPos;
    uiPopup.rect.gameObject.SetActive(false);
  }

  private IEnumerator VerticalIn()
  {
    UIPopup uiPopup = this;
    uiPopup.StopCoroutine("VerticalOut");
    float elapsedTime = 0.0f;
    Vector2 startPos = new Vector2(uiPopup.rect.sizeDelta.x, 0.0f);
    Vector2 endPos = uiPopup.rectHelper;
    if (!uiPopup.fitterMode && uiPopup.startBehaviour == UIPopup.StartBehaviour.Default)
      endPos = uiPopup.rect.sizeDelta;
    else if (uiPopup.fitterMode && uiPopup.startBehaviour == UIPopup.StartBehaviour.Default)
      endPos = uiPopup.rectHelper;
    uiPopup.rect.sizeDelta = startPos;
    while ((double) uiPopup.rect.sizeDelta.y <= (double) endPos.y - 0.10000000149011612)
    {
      if (uiPopup.updateMode == UIPopup.UpdateMode.UnscaledTime)
      {
        elapsedTime += Time.unscaledDeltaTime;
        uiPopup.cg.alpha += Time.unscaledDeltaTime * (uiPopup.curveSpeed * 2f);
      }
      else
      {
        elapsedTime += Time.deltaTime;
        uiPopup.cg.alpha += Time.deltaTime * (uiPopup.curveSpeed * 2f);
      }
      uiPopup.rect.sizeDelta = Vector2.Lerp(startPos, endPos, uiPopup.animationCurve.Evaluate(elapsedTime * uiPopup.curveSpeed));
      yield return (object) null;
    }
    uiPopup.cg.alpha = 1f;
    uiPopup.rect.sizeDelta = endPos;
    uiPopup.onVisible.Invoke();
  }

  private IEnumerator VerticalOut()
  {
    UIPopup uiPopup = this;
    uiPopup.StopCoroutine("VerticalIn");
    float elapsedTime = 0.0f;
    Vector2 startPos = uiPopup.rect.sizeDelta;
    Vector2 endPos = new Vector2(uiPopup.rect.sizeDelta.x, 0.0f);
    while ((double) uiPopup.rect.sizeDelta.y >= 0.10000000149011612)
    {
      if (uiPopup.updateMode == UIPopup.UpdateMode.UnscaledTime)
      {
        elapsedTime += Time.unscaledDeltaTime;
        uiPopup.cg.alpha -= Time.unscaledDeltaTime * (uiPopup.curveSpeed * 2f);
      }
      else
      {
        elapsedTime += Time.deltaTime;
        uiPopup.cg.alpha -= Time.deltaTime * (uiPopup.curveSpeed * 2f);
      }
      uiPopup.rect.sizeDelta = Vector2.Lerp(startPos, endPos, uiPopup.animationCurve.Evaluate(elapsedTime * uiPopup.curveSpeed));
      yield return (object) null;
    }
    uiPopup.cg.alpha = 0.0f;
    uiPopup.rect.sizeDelta = endPos;
    uiPopup.rect.gameObject.SetActive(false);
  }

  public enum AnimationMode
  {
    Scale,
    Horizontal,
    Vertical,
  }

  public enum StartBehaviour
  {
    Default,
    Disabled,
    Static,
  }

  public enum UpdateMode
  {
    DeltaTime,
    UnscaledTime,
  }
}
