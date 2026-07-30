// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIElementSound
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Michsky.UI.Hex;

[DisallowMultipleComponent]
[AddComponentMenu("Hex UI/Audio/UI Element Sound")]
public class UIElementSound : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler
{
  [Header("Resources")]
  public AudioSource audioSource;
  [Header("Custom SFX")]
  public AudioClip hoverSFX;
  public AudioClip clickSFX;
  [Header("Settings")]
  public bool enableHoverSound = true;
  public bool enableClickSound = true;

  private void OnEnable()
  {
    if (!((Object) UIManagerAudio.instance != (Object) null) || !((Object) this.audioSource == (Object) null))
      return;
    this.audioSource = UIManagerAudio.instance.audioSource;
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!this.enableHoverSound)
      return;
    if ((Object) this.hoverSFX == (Object) null)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    else
      this.audioSource.PlayOneShot(this.hoverSFX);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.enableClickSound)
      return;
    if ((Object) this.clickSFX == (Object) null)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    else
      this.audioSource.PlayOneShot(this.clickSFX);
  }
}
