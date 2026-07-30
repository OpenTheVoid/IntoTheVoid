// Decompiled with JetBrains decompiler
// Type: RoomBaseVoiceSound
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class RoomBaseVoiceSound : MonoBehaviour
{
  public int StartStaticResID;
  public bool STPlay;
  public int EnStaticResID;
  public int ExStaticResID;
  public InteractiveObject InteractiveOBJ = new InteractiveObject();
  private bool playstate;
  private bool palyNo1;
  private bool isdead;

  public void Start()
  {
    this.InteractiveOBJ = this.GetComponent<InteractiveObject>();
    if (this.STPlay)
      this.StPlaySound();
    MonoSingleton<RoomBaseVoiceTrigger>.Instance.AllVoiceList.Add(this);
  }

  public void SetDade(bool dade) => this.isdead = dade;

  public bool GetDade() => this.isdead;

  public void StPlaySound()
  {
    Singleton<AudioManager>.GetInstance().PlayVoice(this.StartStaticResID, this.gameObject);
    this.playstate = true;
    this.palyNo1 = true;
  }

  public void EnPlaySound()
  {
    if (this.isdead || this.playstate)
      return;
    if (!this.playstate && this.STPlay && !this.palyNo1)
    {
      this.StPlaySound();
    }
    else
    {
      Singleton<AudioManager>.GetInstance().PlayVoice(this.EnStaticResID, this.gameObject);
      this.playstate = true;
    }
  }

  public void ExPlaySound()
  {
    if (this.isdead)
      return;
    Singleton<AudioManager>.GetInstance().PlayStopVoice(61250281, this.gameObject);
    if (!this.playstate)
      return;
    Singleton<AudioManager>.GetInstance().PlayVoice(this.ExStaticResID, this.gameObject);
    this.playstate = false;
  }

  private static IEnumerable GetAudioID()
  {
    ValueDropdownList<int> audioId = new ValueDropdownList<int>();
    foreach (ResourceSht resourceSht in Singleton<ExcelDataLoader>.instance.GetList<ResourceSht>())
    {
      if (resourceSht.ResourceType == ResourceType.Audio)
        audioId.Add($"{resourceSht.Name}_{resourceSht.ID}", resourceSht.ID);
    }
    return (IEnumerable) audioId;
  }

  private void OnDestroy() => this.StopVoice();

  public void PauseVoice()
  {
    Singleton<AudioManager>.GetInstance().PlayVoice("Pause_interactable", this.gameObject);
  }

  public void ResumeVoice()
  {
    Singleton<AudioManager>.GetInstance().PlayVoice("Resume_interactable", this.gameObject);
  }

  public void StopVoice()
  {
    Singleton<AudioManager>.GetInstance().PlayVoice("Stop_interactable", this.gameObject);
  }

  private void OnDisable()
  {
  }
}
