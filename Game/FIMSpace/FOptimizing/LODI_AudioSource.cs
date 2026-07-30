// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.LODI_AudioSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public sealed class LODI_AudioSource : ILODInstance
{
  internal int index = -1;
  internal string LODName = "";
  [HideInInspector]
  public bool SetDisabled;
  [HideInInspector]
  [SerializeField]
  private bool _Locked;
  [SerializeField]
  [HideInInspector]
  private AudioSource cmp;
  [Range(0.0f, 1f)]
  [Tooltip("Setted to zero will result with priority = 256 so marked as NOT important audio source, marked as 100% will result with priority level like audio source had when initialized")]
  public float PriorityFactor = 1f;
  [HideInInspector]
  public float Volume = 1f;
  private bool unPause;

  public int Index
  {
    get => this.index;
    set => this.index = value;
  }

  public string Name
  {
    get => this.LODName;
    set => this.LODName = value;
  }

  public bool CustomEditor => false;

  public bool Disable
  {
    get => this.SetDisabled;
    set => this.SetDisabled = value;
  }

  public bool DrawDisableOption => true;

  public bool SupportingTransitions => true;

  public bool DrawLowererSlider => false;

  public float QualityLowerer
  {
    get => 1f;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public string HeaderText => "AudioSource LOD Settings";

  public bool SupportVersions => false;

  public int DrawingVersion
  {
    get => 1;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public float ToCullDelay => 0.0f;

  public bool LockSettings
  {
    get => this._Locked;
    set => this._Locked = value;
  }

  public Texture Icon => (Texture) null;

  public Component TargetComponent => (Component) this.cmp;

  public void SetSameValuesAsComponent(Component component)
  {
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    AudioSource audioSource = component as AudioSource;
    this.cmp = audioSource;
    this.PriorityFactor = (float) audioSource.priority;
    this.Volume = audioSource.volume;
  }

  public void InterpolateBetween(ILODInstance a, ILODInstance b, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, a, b, transitionToB);
    LODI_AudioSource lodiAudioSource1 = a as LODI_AudioSource;
    LODI_AudioSource lodiAudioSource2 = b as LODI_AudioSource;
    this.PriorityFactor = lodiAudioSource2.PriorityFactor;
    this.Volume = Mathf.Lerp(lodiAudioSource1.Volume, lodiAudioSource2.Volume, transitionToB);
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettings)
  {
    AudioSource audioSource = component as AudioSource;
    LODI_AudioSource lodiAudioSource = initialSettings as LODI_AudioSource;
    audioSource.priority = (int) Mathf.Lerp((float) byte.MaxValue, lodiAudioSource.PriorityFactor, this.PriorityFactor);
    audioSource.volume = lodiAudioSource.Volume * this.Volume;
    if (this.Disable)
    {
      if (audioSource.isPlaying && audioSource.loop)
      {
        audioSource.Pause();
        this.unPause = true;
      }
      audioSource.enabled = false;
    }
    else
    {
      if (this.unPause)
      {
        this.unPause = false;
        audioSource.UnPause();
      }
      audioSource.enabled = true;
    }
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component source)
  {
    if ((UnityEngine.Object) (source as AudioSource) == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component for reference values is null or is not AudioSource Component!");
    float valueForLodLevel = FLOD.GetValueForLODLevel(1f, 0.0f, (float) (lodIndex - 1), (float) lodCount);
    if (lodIndex > 0)
      this.PriorityFactor = valueForLodLevel;
    this.Volume = 1f;
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    this.PriorityFactor = 0.0f;
    this.Volume = 0.0f;
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
    this.PriorityFactor = 1f;
    this.Volume = 1f;
  }

  public ILODInstance GetCopy() => this.MemberwiseClone() as ILODInstance;

  public void AssignSettingsAsForHidden(Component component)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
  }
}
