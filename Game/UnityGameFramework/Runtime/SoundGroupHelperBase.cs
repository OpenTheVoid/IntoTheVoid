// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.SoundGroupHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Sound;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class SoundGroupHelperBase : MonoBehaviour, ISoundGroupHelper
{
  [SerializeField]
  private AudioMixerGroup m_AudioMixerGroup;

  public AudioMixerGroup AudioMixerGroup
  {
    get => this.m_AudioMixerGroup;
    set => this.m_AudioMixerGroup = value;
  }
}
