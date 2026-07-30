// Decompiled with JetBrains decompiler
// Type: Chapter1Room7CinematicTriggerVolume
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class Chapter1Room7CinematicTriggerVolume : MonoBehaviour
{
  [SerializeField]
  private GameObject _light;
  [SerializeField]
  private List<ParticleSystem> _particles;
  [SerializeField]
  private List<ParticleSystem> _particlesToPlay;
  private bool _hasTriggered;

  public void OnTriggerEnter(Collider other)
  {
    if (this._hasTriggered)
      return;
    HurtBox component = other.GetComponent<HurtBox>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null || !(component.TryGetOwnerBeObject()?.beUnit is CharacterUnit))
      return;
    if ((bool) (UnityEngine.Object) this._light)
      this._light.GetComponent<MeshRenderer>().enabled = false;
    if (this._particles != null)
    {
      foreach (ParticleSystem particleSystem in this._particles.Where<ParticleSystem>((Func<ParticleSystem, bool>) (particle => (UnityEngine.Object) particle != (UnityEngine.Object) null)))
        particleSystem.Play();
    }
    if (this._particlesToPlay != null)
    {
      foreach (ParticleSystem particleSystem in this._particlesToPlay.Where<ParticleSystem>((Func<ParticleSystem, bool>) (particle => (UnityEngine.Object) particle != (UnityEngine.Object) null)))
        particleSystem.Stop();
    }
    this._hasTriggered = true;
  }
}
