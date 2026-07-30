// Decompiled with JetBrains decompiler
// Type: SafeParticleAutoPlay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
[DisallowMultipleComponent]
[DefaultExecutionOrder(-100)]
public class SafeParticleAutoPlay : MonoBehaviour
{
  [Header("播放保底设置")]
  [Tooltip("启用时立即检查并播放所有粒子")]
  public bool playOnEnable = true;
  [Tooltip("在 Update 中周期检查未播放的粒子并触发播放")]
  public bool watchdogEnabled = true;
  [Tooltip("检查间隔（秒），过小会稍增开销")]
  [Range(0.02f, 2f)]
  public float checkInterval = 0.5f;
  [Tooltip("在 Play 前执行 Clear，以避免停滞状态下不刷新")]
  public bool clearBeforePlay;
  private ParticleSystem[] _particles;
  private float _nextCheck;

  private void Awake() => this.RefreshParticleList();

  private void OnEnable()
  {
    if (this.playOnEnable)
      this.EnsurePlaying();
    this._nextCheck = Time.unscaledTime + this.checkInterval;
  }

  private void Update()
  {
    if (!this.watchdogEnabled || (double) Time.unscaledTime < (double) this._nextCheck)
      return;
    this._nextCheck = Time.unscaledTime + this.checkInterval;
    this.EnsurePlaying();
  }

  private void EnsurePlaying()
  {
    if (this._particles == null || this._particles.Length == 0)
      return;
    foreach (ParticleSystem particle in this._particles)
    {
      if ((bool) (Object) particle && ((Component) particle).gameObject.activeInHierarchy && (!particle.isPlaying || particle.particleCount <= 0))
      {
        if (this.clearBeforePlay)
        {
          try
          {
            particle.Clear(true);
          }
          catch
          {
          }
        }
        try
        {
          particle.Play(true);
        }
        catch
        {
        }
      }
    }
  }

  [ContextMenu("刷新粒子列表")]
  public void RefreshParticleList()
  {
    this._particles = this.GetComponentsInChildren<ParticleSystem>(true);
  }
}
