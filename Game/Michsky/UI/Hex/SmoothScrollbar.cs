// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SmoothScrollbar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[RequireComponent(typeof (Scrollbar))]
public class SmoothScrollbar : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
{
  [Header("Settings")]
  [SerializeField]
  [Range(0.3f, 5f)]
  private float curveSpeed = 1.5f;
  [SerializeField]
  private AnimationCurve animationCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [Header("Auto-Fading")]
  [SerializeField]
  private bool enableAutoFading = true;
  [SerializeField]
  [Range(0.1f, 2f)]
  private float waitDuration = 1f;
  [SerializeField]
  [Range(0.0f, 0.9f)]
  private float targetOpacity;
  [SerializeField]
  [Range(1f, 8f)]
  private float fadeSpeed = 4f;
  [SerializeField]
  private CanvasGroup canvasGroup;
  private Scrollbar scrollbar;

  private void Awake()
  {
    if ((Object) this.scrollbar == (Object) null)
      this.scrollbar = this.GetComponent<Scrollbar>();
    if (!this.enableAutoFading || !((Object) this.canvasGroup != (Object) null))
      return;
    this.canvasGroup.alpha = this.targetOpacity;
    this.scrollbar.onValueChanged.AddListener((UnityAction<float>) (_param1 => this.TriggerScrollbar()));
  }

  private void OnEnable()
  {
    if (!this.enableAutoFading || !((Object) this.canvasGroup != (Object) null))
      return;
    this.canvasGroup.alpha = this.targetOpacity;
  }

  public void GoToTop()
  {
    this.StopCoroutine("GoBottom");
    this.StopCoroutine("GoTop");
    this.StartCoroutine("GoTop");
  }

  public void GoToBottom()
  {
    this.StopCoroutine("GoBottom");
    this.StopCoroutine("GoTop");
    this.StartCoroutine("GoBottom");
  }

  public void TriggerScrollbar()
  {
    if (!this.gameObject.activeInHierarchy)
      return;
    this.StopCoroutine("WaitForDuration");
    this.StopCoroutine("ShowScrollbar");
    this.StartCoroutine("ShowScrollbar");
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!this.enableAutoFading || !((Object) this.canvasGroup != (Object) null))
      return;
    this.TriggerScrollbar();
  }

  private IEnumerator GoTop()
  {
    float startingPoint = this.scrollbar.value;
    float elapsedTime = 0.0f;
    while ((double) this.scrollbar.value < 0.99900001287460327)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.scrollbar.value = Mathf.Lerp(startingPoint, 1f, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed));
      yield return (object) null;
    }
    this.scrollbar.value = 1f;
  }

  private IEnumerator GoBottom()
  {
    float startingPoint = this.scrollbar.value;
    float elapsedTime = 0.0f;
    while ((double) this.scrollbar.value > 1.0 / 1000.0)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.scrollbar.value = Mathf.Lerp(startingPoint, this.targetOpacity, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed));
      yield return (object) null;
    }
    this.scrollbar.value = 0.0f;
  }

  private IEnumerator ShowScrollbar()
  {
    SmoothScrollbar smoothScrollbar = this;
    smoothScrollbar.StopCoroutine("HideScrollbar");
    while ((double) smoothScrollbar.canvasGroup.alpha < 0.99000000953674316)
    {
      smoothScrollbar.canvasGroup.alpha += Time.unscaledDeltaTime * smoothScrollbar.fadeSpeed;
      yield return (object) null;
    }
    smoothScrollbar.canvasGroup.alpha = 1f;
    smoothScrollbar.StartCoroutine("WaitForDuration");
  }

  private IEnumerator HideScrollbar()
  {
    SmoothScrollbar smoothScrollbar = this;
    smoothScrollbar.StopCoroutine("ShowScrollbar");
    while ((double) smoothScrollbar.canvasGroup.alpha > (double) smoothScrollbar.targetOpacity + 0.0099999997764825821)
    {
      smoothScrollbar.canvasGroup.alpha -= Time.unscaledDeltaTime * smoothScrollbar.fadeSpeed;
      yield return (object) null;
    }
    smoothScrollbar.canvasGroup.alpha = smoothScrollbar.targetOpacity;
  }

  private IEnumerator WaitForDuration()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    SmoothScrollbar smoothScrollbar = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      smoothScrollbar.StartCoroutine("HideScrollbar");
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSecondsRealtime(smoothScrollbar.waitDuration);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
