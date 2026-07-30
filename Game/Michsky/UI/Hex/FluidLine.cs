// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.FluidLine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

public class FluidLine : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private Image line;
  [SerializeField]
  private ButtonManager targetButton;
  [SerializeField]
  private SpotButtonManager targetSpotButton;
  [SerializeField]
  private HotkeyEvent targetHotkey;
  [Header("Settings")]
  [SerializeField]
  private FluidLine.StartAnimation startAnimation = FluidLine.StartAnimation.Loop;
  [SerializeField]
  private AnimationCurve animationCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  [SerializeField]
  [Range(1f, 10f)]
  private float curveSpeed = 4f;
  [Tooltip("Cancels the 'In' animation when the line fill amount doesn't reach to this threshold.")]
  [SerializeField]
  [Range(0.1f, 1f)]
  private float abortTolerance = 0.4f;
  [Tooltip("Wait for specific amount of time before starting another loop.")]
  [SerializeField]
  [Range(0.0f, 1f)]
  private float loopRest = 0.15f;

  private void OnEnable()
  {
    if ((Object) this.line == (Object) null)
      return;
    this.UpdateLine();
  }

  private void Start()
  {
    if ((Object) this.line == (Object) null)
      return;
    this.CheckForButtons();
  }

  public void UpdateLine()
  {
    this.line.fillAmount = 0.0f;
    if (this.startAnimation == FluidLine.StartAnimation.In)
      this.ProcessIn();
    else if (this.startAnimation == FluidLine.StartAnimation.Out)
    {
      this.ProcessOut();
    }
    else
    {
      if (this.startAnimation != FluidLine.StartAnimation.Loop)
        return;
      this.ProcessLoop();
    }
  }

  public void CheckForButtons()
  {
    if ((Object) this.targetButton != (Object) null)
    {
      this.targetButton.onHover.AddListener(new UnityAction(this.ProcessIn));
      this.targetButton.onLeave.AddListener(new UnityAction(this.ProcessOut));
      this.targetButton.onClick.AddListener(new UnityAction(this.ProcessOut));
    }
    if ((Object) this.targetSpotButton != (Object) null)
    {
      this.targetSpotButton.onHover.AddListener(new UnityAction(this.ProcessIn));
      this.targetSpotButton.onLeave.AddListener(new UnityAction(this.ProcessOut));
      this.targetSpotButton.onClick.AddListener(new UnityAction(this.ProcessOut));
    }
    if (!((Object) this.targetHotkey != (Object) null))
      return;
    this.targetHotkey.onHover.AddListener(new UnityAction(this.ProcessIn));
    this.targetHotkey.onLeave.AddListener(new UnityAction(this.ProcessOut));
    this.targetHotkey.onHotkeyPress.AddListener(new UnityAction(this.ProcessOut));
  }

  private void ProcessIn()
  {
    this.StopCoroutine("LineIn");
    this.StopCoroutine("LineOut");
    this.StopCoroutine("LineAbort");
    this.StopCoroutine("LineLoop");
    this.StartCoroutine("LineIn");
  }

  private void ProcessOut()
  {
    this.StopCoroutine("LineIn");
    this.StopCoroutine("LineOut");
    this.StopCoroutine("LineAbort");
    this.StopCoroutine("LineLoop");
    if ((double) this.line.fillAmount > (double) this.abortTolerance)
      this.StartCoroutine("LineOut");
    else
      this.StartCoroutine("LineAbort");
  }

  private void ProcessLoop()
  {
    this.StopCoroutine("LineIn");
    this.StopCoroutine("LineOut");
    this.StopCoroutine("LineAbort");
    this.StopCoroutine("LineLoop");
    this.StartCoroutine("LineLoop");
  }

  private IEnumerator LineIn()
  {
    float elapsedTime = 0.0f;
    float startingPoint = this.line.fillAmount;
    this.line.fillOrigin = 0;
    while ((double) this.line.fillAmount < 0.99900001287460327)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.line.fillAmount = Mathf.Lerp(startingPoint, 1f, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed));
      yield return (object) null;
    }
    this.line.fillAmount = 1f;
  }

  private IEnumerator LineOut()
  {
    float elapsedTime = 0.0f;
    float startingPoint = this.line.fillAmount;
    this.line.fillOrigin = 1;
    while ((double) this.line.fillAmount > 1.0 / 1000.0)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.line.fillAmount = Mathf.Lerp(startingPoint, 0.0f, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed));
      yield return (object) null;
    }
    this.line.fillAmount = 0.0f;
  }

  private IEnumerator LineAbort()
  {
    float elapsedTime = 0.0f;
    float startingPoint = this.line.fillAmount;
    this.line.fillOrigin = 0;
    while ((double) this.line.fillAmount > 1.0 / 1000.0)
    {
      elapsedTime += Time.unscaledDeltaTime;
      this.line.fillAmount = Mathf.Lerp(startingPoint, 0.0f, this.animationCurve.Evaluate(elapsedTime * this.curveSpeed));
      yield return (object) null;
    }
    this.line.fillAmount = 0.0f;
  }

  private IEnumerator LineLoop()
  {
    FluidLine fluidLine = this;
    float elapsedTime = 0.0f;
    float startingPoint = fluidLine.line.fillAmount;
    fluidLine.line.fillOrigin = 0;
    while ((double) fluidLine.line.fillAmount < 0.99900001287460327)
    {
      elapsedTime += Time.unscaledDeltaTime;
      fluidLine.line.fillAmount = Mathf.Lerp(startingPoint, 1f, fluidLine.animationCurve.Evaluate(elapsedTime * fluidLine.curveSpeed));
      yield return (object) null;
    }
    fluidLine.line.fillAmount = 1f;
    elapsedTime = 0.0f;
    startingPoint = fluidLine.line.fillAmount;
    fluidLine.line.fillOrigin = 1;
    while ((double) fluidLine.line.fillAmount > 1.0 / 1000.0)
    {
      elapsedTime += Time.unscaledDeltaTime;
      fluidLine.line.fillAmount = Mathf.Lerp(startingPoint, 0.0f, fluidLine.animationCurve.Evaluate(elapsedTime * fluidLine.curveSpeed));
      yield return (object) null;
    }
    fluidLine.line.fillAmount = 0.0f;
    yield return (object) new WaitForSecondsRealtime(fluidLine.loopRest);
    elapsedTime = 0.0f;
    startingPoint = fluidLine.line.fillAmount;
    fluidLine.line.fillOrigin = 1;
    while ((double) fluidLine.line.fillAmount < 0.99900001287460327)
    {
      elapsedTime += Time.unscaledDeltaTime;
      fluidLine.line.fillAmount = Mathf.Lerp(startingPoint, 1f, fluidLine.animationCurve.Evaluate(elapsedTime * fluidLine.curveSpeed));
      yield return (object) null;
    }
    fluidLine.line.fillAmount = 1f;
    elapsedTime = 0.0f;
    startingPoint = fluidLine.line.fillAmount;
    fluidLine.line.fillOrigin = 0;
    while ((double) fluidLine.line.fillAmount > 1.0 / 1000.0)
    {
      elapsedTime += Time.unscaledDeltaTime;
      fluidLine.line.fillAmount = Mathf.Lerp(startingPoint, 0.0f, fluidLine.animationCurve.Evaluate(elapsedTime * fluidLine.curveSpeed));
      yield return (object) null;
    }
    fluidLine.line.fillAmount = 0.0f;
    yield return (object) new WaitForSecondsRealtime(fluidLine.loopRest);
    fluidLine.StartCoroutine(nameof (LineLoop));
  }

  public enum StartAnimation
  {
    In,
    Out,
    Loop,
    ComponentDriven,
  }
}
