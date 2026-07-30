// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.BeginEndActions.PlayAudioClip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Audio;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.BeginEndActions;

[Serializable]
public class PlayAudioClip : BeginEndAction
{
  [Tooltip("The AudioClip that should be played. A random AudioClip will be selected.")]
  [SerializeField]
  protected AudioClip[] m_AudioClips;
  [Tooltip("Plays the AudioClip at the origin. If the value is false the character position will be used.")]
  [SerializeField]
  protected bool m_PlayAtOrigin = true;
  [Tooltip("Should the AudioClip loop?")]
  [SerializeField]
  protected bool m_Loop;
  private Transform m_CharacterTransform;
  private AudioSource m_AudioSource;

  public AudioClip[] AudioClips
  {
    get => this.m_AudioClips;
    set => this.m_AudioClips = value;
  }

  public bool PlayAtOrigin
  {
    get => this.m_PlayAtOrigin;
    set => this.m_PlayAtOrigin = value;
  }

  public bool Loop
  {
    get => this.m_Loop;
    set => this.m_Loop = value;
  }

  public override void Initialize(
    GameObject character,
    MagicItem magicItem,
    bool beginAction,
    int index)
  {
    base.Initialize(character, magicItem, beginAction, index);
    this.m_CharacterTransform = character.transform;
  }

  public override void Start(Transform origin)
  {
    if ((UnityEngine.Object) this.m_AudioSource != (UnityEngine.Object) null)
      return;
    if (this.m_AudioClips == null || this.m_AudioClips.Length == 0)
    {
      Debug.LogError((object) "Error: An Audio Clip must be specified", (UnityEngine.Object) this.m_MagicItem);
    }
    else
    {
      AudioClip audioClip = this.m_AudioClips[UnityEngine.Random.Range(0, this.m_AudioClips.Length)];
      if ((UnityEngine.Object) audioClip == (UnityEngine.Object) null)
      {
        Debug.Log((object) "Error: The Audio Clip array has a null value.");
      }
      else
      {
        this.m_AudioSource = AudioManager.PlayAtPosition(audioClip, this.m_PlayAtOrigin ? origin.position : this.m_CharacterTransform.position);
        if (!((UnityEngine.Object) this.m_AudioSource != (UnityEngine.Object) null))
          return;
        this.m_AudioSource.loop = this.m_Loop;
      }
    }
  }

  public override void Stop()
  {
    if (!((UnityEngine.Object) this.m_AudioSource != (UnityEngine.Object) null))
      return;
    this.m_AudioSource.Stop();
    this.m_AudioSource = (AudioSource) null;
  }
}
