// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Audio.AudioClipSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Audio;

[Serializable]
public class AudioClipSet
{
  [Tooltip("The delay before the AudioClip should be played.")]
  [SerializeField]
  protected float m_Delay;
  [Tooltip("An array of AudioClips which belong to the state.")]
  [SerializeField]
  protected AudioClip[] m_AudioClips;

  public float Delay
  {
    get => this.m_Delay;
    set => this.m_Delay = value;
  }

  public AudioClip[] AudioClips
  {
    get => this.m_AudioClips;
    set => this.m_AudioClips = value;
  }

  public AudioSource PlayAudioClip(GameObject gameObject) => this.PlayAudioClip(gameObject, -1);

  public AudioSource PlayAudioClip(GameObject gameObject, bool loop)
  {
    return this.PlayAudioClip(gameObject, -1, loop);
  }

  public AudioSource PlayAudioClip(GameObject gameObject, int reservedIndex)
  {
    return this.PlayAudioClip(gameObject, reservedIndex, false);
  }

  public AudioSource PlayAudioClip(GameObject gameObject, int reservedIndex, bool loop)
  {
    AudioClip audioClip = this.GetAudioClip();
    return (UnityEngine.Object) audioClip == (UnityEngine.Object) null ? (AudioSource) null : AudioManager.Play(gameObject, audioClip, 1f, loop, this.m_Delay, reservedIndex);
  }

  public AudioSource PlayAtPosition(Vector3 position)
  {
    AudioClip audioClip = this.GetAudioClip();
    return (UnityEngine.Object) audioClip == (UnityEngine.Object) null ? (AudioSource) null : AudioManager.PlayAtPosition(audioClip, position);
  }

  private AudioClip GetAudioClip()
  {
    return this.m_AudioClips == null || this.m_AudioClips.Length == 0 ? (AudioClip) null : this.m_AudioClips[UnityEngine.Random.Range(0, this.m_AudioClips.Length)];
  }

  public void Stop(GameObject gameObject) => AudioManager.Stop(gameObject);

  public void Stop(GameObject gameObject, int reservedIndex)
  {
    AudioManager.Stop(gameObject, reservedIndex);
  }
}
