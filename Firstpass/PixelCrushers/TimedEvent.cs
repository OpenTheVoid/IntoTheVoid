// Decompiled with JetBrains decompiler
// Type: PixelCrushers.TimedEvent
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class TimedEvent : MonoBehaviour
{
  [Tooltip("Count duration in seconds or number of frames.")]
  [SerializeField]
  private TimedEvent.TimingMode m_mode;
  [Tooltip("After starting timer, wait this many seconds before firing event. Mode must be set to Seconds.")]
  [SerializeField]
  private float m_duration;
  [Tooltip("After starting timer, wait this many frames before firing event. Mode must be set to Frames.")]
  [SerializeField]
  private int m_frames;
  [Tooltip("Start timer when this component starts.")]
  [SerializeField]
  private bool m_activateOnStart = true;
  [SerializeField]
  private UnityEvent m_onTimeReached = new UnityEvent();

  public TimedEvent.TimingMode mode
  {
    get => this.m_mode;
    set => this.m_mode = value;
  }

  public float duration
  {
    get => this.m_duration;
    set => this.m_duration = value;
  }

  public int frames
  {
    get => this.m_frames;
    set => this.m_frames = value;
  }

  public bool activateOnStart
  {
    get => this.m_activateOnStart;
    set => this.m_activateOnStart = value;
  }

  private UnityEvent onTimeReached
  {
    get => this.m_onTimeReached;
    set => this.m_onTimeReached = value;
  }

  protected virtual void Start()
  {
    if (!this.activateOnStart)
      return;
    this.StartTimer(this.duration);
  }

  protected virtual void OnDisable() => this.CancelTimer();

  public virtual void StartTimer() => this.StartTimer(this.duration);

  public virtual void StartTimer(float duration)
  {
    if (this.mode == TimedEvent.TimingMode.Frames)
      this.StartCoroutine(this.CountFrames());
    else
      this.Invoke("TimeReached", duration);
  }

  private IEnumerator CountFrames()
  {
    for (int i = 0; i < this.frames; ++i)
      yield return (object) null;
    this.TimeReached();
  }

  protected virtual void CancelTimer()
  {
    this.CancelInvoke("TimeReached");
    this.StopAllCoroutines();
  }

  protected virtual void TimeReached() => this.onTimeReached.Invoke();

  public void DestroyUnityObject(Object o) => Object.Destroy(o);

  public enum TimingMode
  {
    Seconds,
    Frames,
  }
}
