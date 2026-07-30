// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AudioCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AudioCtrl
{
  public static void SoundCtrl(bool bSwitch)
  {
    Singleton<AudioManager>.instance.PlaySound(bSwitch ? AudioManager.SoundOn : AudioManager.SoundOff);
  }

  public static void VoiceCtrl(bool bSwitch)
  {
    Singleton<AudioManager>.instance.PlaySound(bSwitch ? AudioManager.VoiceOn : AudioManager.VoiceOff);
  }

  public static void MusicCtrl(bool bSwitch)
  {
    Singleton<AudioManager>.instance.PlaySound(bSwitch ? AudioManager.MusicOn : AudioManager.MusicOff);
  }

  public static void SetSoundVolume(int volume)
  {
    Singleton<AudioManager>.instance.SetMainVolume(volume);
  }

  public static void SetVoiceVolume(int volume)
  {
    Singleton<AudioManager>.instance.SetSfxVolume(volume);
  }

  public static void SetMusicVolume(int volume)
  {
    Singleton<AudioManager>.instance.SetMusicVolume(volume);
  }

  public static AKRESULT StopSound(string eventName, GameObject gameObj)
  {
    return Singleton<AudioManager>.instance.StopSound(eventName, gameObj);
  }

  public static AKRESULT StopSound(string eventName)
  {
    return Singleton<AudioManager>.instance.StopSound(eventName);
  }

  public static void SetState(string stateGroup, string state)
  {
    AkSoundEngine.SetState(stateGroup, state);
  }

  public static void SetSwitch(string switchGroup, string switchValue, GameObject gameObj)
  {
    AkSoundEngine.SetSwitch(switchGroup, switchValue, gameObj);
  }

  public static void SetRTPCValue(string RTPC, float parameter, GameObject gameObj)
  {
    AkSoundEngine.SetRTPCValue(RTPC, parameter, gameObj);
  }

  public static void SetRTPCValue(string RTPC, float parameter)
  {
    AkSoundEngine.SetRTPCValue(RTPC, parameter);
  }

  public static void SetDefaultAudioListener(GameObject gameObj)
  {
    Singleton<AudioManager>.instance.AddDefaultAudioListener(gameObj);
  }

  public delegate void EventCallback();
}
