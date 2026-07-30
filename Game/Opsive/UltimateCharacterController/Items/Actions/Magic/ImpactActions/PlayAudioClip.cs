// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.PlayAudioClip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Audio;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

public class PlayAudioClip : ImpactAction
{
  [Tooltip("The AudioClip that should be played when the impact occurs. A random AudioClip will be selected.")]
  [SerializeField]
  protected AudioClip[] m_AudioClips;

  public AudioClip[] AudioClips
  {
    get => this.m_AudioClips;
    set => this.m_AudioClips = value;
  }

  protected override void ImpactInternal(
    uint castID,
    GameObject source,
    GameObject target,
    RaycastHit hit)
  {
    if (this.m_AudioClips == null || this.m_AudioClips.Length == 0)
    {
      Debug.LogError((object) "Error: An Audio Clip must be specified", (Object) this.m_MagicItem);
    }
    else
    {
      AudioClip audioClip = this.m_AudioClips[Random.Range(0, this.m_AudioClips.Length)];
      if ((Object) audioClip == (Object) null)
        Debug.Log((object) "Error: The Audio Clip array has a null value.");
      else
        AudioManager.PlayAtPosition(audioClip, hit.point);
    }
  }
}
