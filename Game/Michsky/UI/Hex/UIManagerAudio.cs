// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIManagerAudio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;

#nullable disable
namespace Michsky.UI.Hex;

[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
[RequireComponent(typeof (AudioSource))]
public class UIManagerAudio : MonoBehaviour
{
  public static UIManagerAudio instance;
  public UIManager UIManagerAsset;
  [SerializeField]
  private AudioMixer audioMixer;
  public AudioSource audioSource;
  [SerializeField]
  private SliderManager masterSlider;
  [SerializeField]
  private SliderManager musicSlider;
  [SerializeField]
  private SliderManager SFXSlider;
  [SerializeField]
  private SliderManager UISlider;

  private void Awake()
  {
    if ((Object) this.UIManagerAsset != (Object) null)
      UIManagerAudio.instance = this;
    else
      LogManager.LogError("[UIManagerAudio]=> UIManagerAsset is missing, please assign it in the inspector");
  }

  private void Start()
  {
    if ((Object) this.audioSource == (Object) null)
      this.gameObject.GetComponent<AudioSource>();
    this.InitVolume();
  }

  public void InitVolume()
  {
    if ((Object) this.audioMixer == (Object) null)
    {
      Debug.Log((object) "Audio Mixer is missing, cannot initialize the volume.", (Object) this);
    }
    else
    {
      if ((Object) this.masterSlider != (Object) null)
      {
        this.audioMixer.SetFloat("Master", Mathf.Log10(PlayerPrefs.GetFloat("Slider_" + this.masterSlider.saveKey)) * 20f);
        this.masterSlider.mainSlider.onValueChanged.AddListener(new UnityAction<float>(this.SetMasterVolume));
      }
      if ((Object) this.musicSlider != (Object) null)
      {
        this.audioMixer.SetFloat("Music", Mathf.Log10(PlayerPrefs.GetFloat("Slider_" + this.musicSlider.saveKey)) * 20f);
        this.musicSlider.mainSlider.onValueChanged.AddListener(new UnityAction<float>(this.SetMusicVolume));
      }
      if ((Object) this.SFXSlider != (Object) null)
      {
        this.audioMixer.SetFloat("SFX", Mathf.Log10(PlayerPrefs.GetFloat("Slider_" + this.SFXSlider.saveKey)) * 20f);
        this.SFXSlider.mainSlider.onValueChanged.AddListener(new UnityAction<float>(this.SetSFXVolume));
      }
      if (!((Object) this.UISlider != (Object) null))
        return;
      this.audioMixer.SetFloat("UI", Mathf.Log10(PlayerPrefs.GetFloat("Slider_" + this.UISlider.saveKey)) * 20f);
      this.UISlider.mainSlider.onValueChanged.AddListener(new UnityAction<float>(this.SetUIVolume));
    }
  }

  public void SetMasterVolume(float volume)
  {
    this.audioMixer.SetFloat("Master", Mathf.Log10(volume) * 20f);
  }

  public void SetMusicVolume(float volume)
  {
    this.audioMixer.SetFloat("Music", Mathf.Log10(volume) * 20f);
  }

  public void SetSFXVolume(float volume)
  {
    this.audioMixer.SetFloat("SFX", Mathf.Log10(volume) * 20f);
  }

  public void SetUIVolume(float volume)
  {
    this.audioMixer.SetFloat("UI", Mathf.Log10(volume) * 20f);
  }
}
