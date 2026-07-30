// Decompiled with JetBrains decompiler
// Type: MyInk.TextDisplay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace MyInk;

[RequireComponent(typeof (TMP_Text))]
public class TextDisplay : MonoBehaviour
{
  [NonSerialized]
  protected TMP_Text m_textUI;
  public float speed = 15f;
  private string m_parsedText;
  private Action m_onComplete;
  private CoroutineHandle timer;
  private float timeValue;
  private float duration;
  protected Action<int> _SetCharCallBack;

  protected virtual void Awake() => this.m_textUI = this.GetComponent<TMP_Text>();

  private void Update()
  {
  }

  private void OnDestroy()
  {
    Timing.KillCoroutines(this.timer);
    this.m_onComplete = (Action) null;
  }

  public virtual void Play(string text, Action onComplete)
  {
    this.m_textUI.text = text;
    this.m_onComplete = onComplete;
    this.m_textUI.ForceMeshUpdate();
    this.m_parsedText = this.m_textUI.GetParsedText();
    this.duration = 1f / this.speed * (float) this.m_parsedText.Length;
    this.OnUpdate(0.0f);
    Timing.KillCoroutines(this.timer);
    this.timeValue = 0.0f;
    this.timer = Timing.CallPeriodically(this.duration, 0.0f, new Action(this.OnUpdate), Segment.Update, new Action(this.OnComplete));
  }

  public void Skip(bool withCallbacks = true)
  {
    if (this.m_parsedText == null)
      return;
    Timing.KillCoroutines(this.timer);
    this.OnUpdate(1f);
    if (!withCallbacks)
      return;
    Action onComplete = this.m_onComplete;
    if (onComplete != null)
      onComplete();
    this.m_onComplete = (Action) null;
  }

  public void Pause() => Timing.KillCoroutines(this.timer);

  public void Resume()
  {
    this.duration = 1f / this.speed * (float) (this.m_parsedText.Length - this.m_textUI.maxVisibleCharacters);
    this.timer = Timing.CallPeriodically(this.duration, 0.0f, new Action(this.OnUpdate), Segment.Update, new Action(this.OnComplete));
  }

  private void OnUpdate()
  {
    this.timeValue += Time.deltaTime;
    this.OnUpdate(this.timeValue / this.duration);
  }

  private void OnUpdate(float value)
  {
    int num = Mathf.FloorToInt(Mathf.Lerp(0.0f, (float) this.m_parsedText.Length, value));
    this.m_textUI.maxVisibleCharacters = num;
    Action<int> setCharCallBack = this._SetCharCallBack;
    if (setCharCallBack == null)
      return;
    setCharCallBack(num);
  }

  protected virtual void OnComplete()
  {
    Timing.KillCoroutines(this.timer);
    this.m_textUI.maxVisibleCharacters = this.m_parsedText.Length;
    Action onComplete = this.m_onComplete;
    if (onComplete != null)
      onComplete();
    this.m_onComplete = (Action) null;
  }
}
