// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Audio.AudioManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Opsive.UltimateCharacterController.Audio;

public class AudioManager : MonoBehaviour
{
  private static AudioManager s_Instance;
  private static bool s_Initialized;
  private Dictionary<GameObject, AudioManager.AudioSourcesIndex> m_GameObjectAudioSourcesMap = new Dictionary<GameObject, AudioManager.AudioSourcesIndex>();
  private GameObject m_GameObject;

  private static AudioManager Instance
  {
    get
    {
      if (!AudioManager.s_Initialized)
      {
        AudioManager.s_Instance = new GameObject("Audio Manager").AddComponent<AudioManager>();
        AudioManager.s_Initialized = true;
      }
      return AudioManager.s_Instance;
    }
  }

  private void OnEnable()
  {
    if (!((UnityEngine.Object) AudioManager.s_Instance == (UnityEngine.Object) null))
      return;
    AudioManager.s_Instance = this;
    AudioManager.s_Initialized = true;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  private void Start()
  {
    this.m_GameObject = this.gameObject;
    this.RegisterInternal(this.m_GameObject, 1f);
  }

  public static void Register(GameObject gameObject)
  {
    AudioManager.Instance.RegisterInternal(gameObject, 1f);
  }

  public static void Register(GameObject gameObject, float volume)
  {
    AudioManager.Instance.RegisterInternal(gameObject, volume);
  }

  protected virtual void RegisterInternal(GameObject gameObject, float volume)
  {
    if (this.m_GameObjectAudioSourcesMap.ContainsKey(gameObject))
      return;
    AudioManager.AudioSourcesIndex audioSourcesIndex = new AudioManager.AudioSourcesIndex(gameObject, (UnityEngine.Object) gameObject == (UnityEngine.Object) this.m_GameObject, volume);
    this.m_GameObjectAudioSourcesMap.Add(gameObject, audioSourcesIndex);
  }

  public static void SetReserveCount(GameObject gameObject, int count)
  {
    AudioManager.Instance.SetReserveCountInternal(gameObject, count);
  }

  public void SetReserveCountInternal(GameObject gameObject, int count)
  {
    AudioManager.AudioSourcesIndex audioSourcesIndex;
    if (!this.m_GameObjectAudioSourcesMap.TryGetValue(gameObject, out audioSourcesIndex))
      Debug.LogError((object) $"Error: The GameObject {gameObject.name} has not been registered with the AudioManager.");
    else
      audioSourcesIndex.ReserveCount = count;
  }

  public static AudioSource Play(GameObject gameObject, AudioClip clip)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, 1f, false, 0.0f, -1);
  }

  public static AudioSource Play(GameObject gameObject, AudioClip clip, bool loop)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, 1f, loop, 0.0f, -1);
  }

  public static AudioSource PlayDelayed(GameObject gameObject, AudioClip clip, float delay)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, 1f, false, delay, -1);
  }

  public static AudioSource PlayDelayed(
    GameObject gameObject,
    AudioClip clip,
    float delay,
    bool loop)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, 1f, loop, delay, -1);
  }

  public static AudioSource PlayDelayed(
    GameObject gameObject,
    AudioClip clip,
    float delay,
    int reservedIndex)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, 1f, false, delay, reservedIndex);
  }

  public static AudioSource Play(GameObject gameObject, AudioClip clip, float pitch)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, pitch, false, 0.0f, -1);
  }

  public static AudioSource Play(GameObject gameObject, AudioClip clip, float pitch, bool loop)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, pitch, loop, 0.0f, -1);
  }

  public static AudioSource Play(GameObject gameObject, AudioClip clip, float pitch, float delay)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, pitch, false, delay, -1);
  }

  public static AudioSource Play(
    GameObject gameObject,
    AudioClip clip,
    float pitch,
    float delay,
    int reservedIndex)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, pitch, false, delay, reservedIndex);
  }

  public static AudioSource Play(
    GameObject gameObject,
    AudioClip clip,
    float pitch,
    bool loop,
    float delay,
    int reservedIndex)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, pitch, loop, delay, reservedIndex);
  }

  public static AudioSource Play(
    GameObject gameObject,
    AudioClip clip,
    float pitch,
    int reservedIndex)
  {
    return AudioManager.Instance.PlayInternal(gameObject, clip, pitch, false, 0.0f, reservedIndex);
  }

  protected virtual AudioSource PlayInternal(
    GameObject gameObject,
    AudioClip clip,
    float pitch,
    bool loop,
    float delay,
    int reservedIndex)
  {
    if ((UnityEngine.Object) clip == (UnityEngine.Object) null)
      return (AudioSource) null;
    AudioSource availableAudioSource;
    if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null && gameObject.activeInHierarchy)
    {
      AudioManager.AudioSourcesIndex objectAudioSources;
      if (!this.m_GameObjectAudioSourcesMap.TryGetValue(gameObject, out objectAudioSources))
      {
        this.RegisterInternal(gameObject, 1f);
        objectAudioSources = this.m_GameObjectAudioSourcesMap[gameObject];
      }
      availableAudioSource = objectAudioSources.GetAvailableAudioSource(reservedIndex);
    }
    else
    {
      AudioManager.AudioSourcesIndex objectAudioSources = this.m_GameObjectAudioSourcesMap[this.m_GameObject];
      availableAudioSource = objectAudioSources.GetAvailableAudioSource(reservedIndex, objectAudioSources.AudioSources[0], true);
      availableAudioSource.transform.localPosition = Vector3.zero;
    }
    availableAudioSource.clip = clip;
    availableAudioSource.pitch = pitch;
    availableAudioSource.loop = loop;
    if ((double) delay == 0.0)
      availableAudioSource.Play();
    else
      availableAudioSource.PlayDelayed(delay);
    return availableAudioSource;
  }

  public static AudioSource PlayAtPosition(AudioClip clip, Vector3 position)
  {
    return AudioManager.Instance.PlayAtPositionInternal(clip, position, 1f, 1f);
  }

  public static AudioSource PlayAtPosition(
    AudioClip clip,
    Vector3 position,
    float volume,
    float pitch)
  {
    return AudioManager.Instance.PlayAtPositionInternal(clip, position, volume, pitch);
  }

  protected virtual AudioSource PlayAtPositionInternal(
    AudioClip clip,
    Vector3 position,
    float volume,
    float pitch)
  {
    AudioManager.AudioSourcesIndex objectAudioSources = this.m_GameObjectAudioSourcesMap[this.m_GameObject];
    AudioSource availableAudioSource = objectAudioSources.GetAvailableAudioSource(-1, objectAudioSources.AudioSources[0], true);
    availableAudioSource.transform.position = position;
    availableAudioSource.loop = false;
    availableAudioSource.clip = clip;
    availableAudioSource.volume = volume;
    availableAudioSource.pitch = pitch;
    availableAudioSource.spatialBlend = 1f;
    availableAudioSource.maxDistance = 500f;
    availableAudioSource.Play();
    return availableAudioSource;
  }

  public static void Stop(GameObject gameObject)
  {
    AudioManager.Instance.StopInternal(gameObject, -1);
  }

  public static void Stop(GameObject gameObject, int reservedIndex)
  {
    AudioManager.Instance.StopInternal(gameObject, reservedIndex);
  }

  private void StopInternal(GameObject gameObject, int reservedIndex)
  {
    AudioManager.AudioSourcesIndex audioSourcesIndex;
    if (!this.m_GameObjectAudioSourcesMap.TryGetValue(gameObject, out audioSourcesIndex))
      return;
    audioSourcesIndex.Stop(reservedIndex);
  }

  private void SceneUnloaded(Scene scene)
  {
    AudioManager.s_Initialized = false;
    AudioManager.s_Instance = (AudioManager) null;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  private void OnDisable()
  {
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.SceneUnloaded);
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset()
  {
    AudioManager.s_Initialized = false;
    AudioManager.s_Instance = (AudioManager) null;
  }

  private class AudioSourcesIndex
  {
    private GameObject m_GameObject;
    private AudioSource[] m_AudioSources;
    private int m_ReserveCount;
    private int m_Index;
    private bool m_AudioManagerGameObject;

    public AudioSource[] AudioSources => this.m_AudioSources;

    public int ReserveCount
    {
      set => this.m_ReserveCount = value;
    }

    public AudioSourcesIndex(GameObject gameObject, bool audioManagerGameObject, float volume)
    {
      this.m_GameObject = gameObject;
      this.m_AudioManagerGameObject = audioManagerGameObject;
      this.m_AudioSources = this.m_GameObject.GetComponents<AudioSource>();
      if (this.m_AudioSources.Length == 0)
      {
        this.AddAudioSource(volume);
      }
      else
      {
        for (int index = 0; index < this.m_AudioSources.Length; ++index)
          this.m_AudioSources[index].playOnAwake = false;
      }
    }

    public AudioSource GetAvailableAudioSource(int reservedIndex)
    {
      return this.GetAvailableAudioSource(reservedIndex, this.m_AudioSources[this.m_Index], false);
    }

    public AudioSource GetAvailableAudioSource(
      int reservedIndex,
      AudioSource copyFromAudioSource,
      bool forceCopyProperties)
    {
      AudioSource newAudioSource = (AudioSource) null;
      if (reservedIndex != -1)
      {
        while (reservedIndex >= this.m_AudioSources.Length)
          this.AddAudioSource(1f);
        if (forceCopyProperties)
          this.CopyAudioProperties(copyFromAudioSource, this.m_AudioSources[reservedIndex]);
        return this.m_AudioSources[reservedIndex];
      }
      if (this.m_Index < this.m_ReserveCount)
      {
        this.m_Index = this.m_ReserveCount % this.m_AudioSources.Length;
        if (this.m_Index < this.m_ReserveCount)
        {
          newAudioSource = this.AddAudioSource(1f);
          this.CopyAudioProperties(copyFromAudioSource, newAudioSource);
          this.m_Index = this.m_AudioSources.Length - 1;
        }
      }
      else
        newAudioSource = this.m_AudioSources[this.m_Index];
      int num = 0;
      bool flag = forceCopyProperties;
      while (newAudioSource.isPlaying)
      {
        if (num < this.m_AudioSources.Length && (UnityEngine.Object) newAudioSource != (UnityEngine.Object) null)
        {
          this.m_Index = (this.m_Index + 1) % this.m_AudioSources.Length;
          if (this.m_Index < this.m_ReserveCount)
          {
            this.m_Index = this.m_ReserveCount % this.m_AudioSources.Length;
            if (this.m_Index < this.m_ReserveCount)
            {
              num = this.m_AudioSources.Length;
              continue;
            }
          }
          newAudioSource = this.m_AudioSources[this.m_Index];
          ++num;
        }
        else
        {
          newAudioSource = this.AddAudioSource(1f);
          flag = true;
        }
      }
      if (flag)
        this.CopyAudioProperties(copyFromAudioSource, newAudioSource);
      newAudioSource.spatialBlend = this.m_AudioManagerGameObject ? 0.0f : 1f;
      return newAudioSource;
    }

    private AudioSource AddAudioSource(float volume)
    {
      GameObject gameObject = this.m_GameObject;
      if (this.m_AudioManagerGameObject)
      {
        gameObject = new GameObject("AudioSource");
        gameObject.transform.parent = this.m_GameObject.transform;
      }
      AudioSource audioSource = gameObject.AddComponent<AudioSource>();
      audioSource.playOnAwake = false;
      audioSource.volume = volume;
      if (!this.m_AudioManagerGameObject)
      {
        audioSource.spatialBlend = 1f;
        audioSource.maxDistance = 20f;
      }
      audioSource.Stop();
      Array.Resize<AudioSource>(ref this.m_AudioSources, this.m_AudioSources.Length + 1);
      this.m_AudioSources[this.m_AudioSources.Length - 1] = audioSource;
      return audioSource;
    }

    private void CopyAudioProperties(AudioSource originalAudioSource, AudioSource newAudioSource)
    {
      newAudioSource.bypassEffects = originalAudioSource.bypassEffects;
      newAudioSource.bypassListenerEffects = originalAudioSource.bypassListenerEffects;
      newAudioSource.bypassReverbZones = originalAudioSource.bypassReverbZones;
      newAudioSource.dopplerLevel = originalAudioSource.dopplerLevel;
      newAudioSource.ignoreListenerPause = originalAudioSource.ignoreListenerPause;
      newAudioSource.ignoreListenerVolume = originalAudioSource.ignoreListenerVolume;
      newAudioSource.loop = originalAudioSource.loop;
      newAudioSource.maxDistance = originalAudioSource.maxDistance;
      newAudioSource.minDistance = originalAudioSource.minDistance;
      newAudioSource.mute = originalAudioSource.mute;
      newAudioSource.outputAudioMixerGroup = originalAudioSource.outputAudioMixerGroup;
      newAudioSource.panStereo = originalAudioSource.panStereo;
      newAudioSource.playOnAwake = originalAudioSource.playOnAwake;
      newAudioSource.pitch = originalAudioSource.pitch;
      newAudioSource.priority = originalAudioSource.priority;
      newAudioSource.reverbZoneMix = originalAudioSource.reverbZoneMix;
      newAudioSource.rolloffMode = originalAudioSource.rolloffMode;
      newAudioSource.spatialBlend = originalAudioSource.spatialBlend;
      newAudioSource.spatialize = originalAudioSource.spatialize;
      newAudioSource.spatializePostEffects = originalAudioSource.spatializePostEffects;
      newAudioSource.spread = originalAudioSource.spread;
      newAudioSource.velocityUpdateMode = originalAudioSource.velocityUpdateMode;
      newAudioSource.volume = originalAudioSource.volume;
    }

    public void Stop(int reservedIndex)
    {
      if (reservedIndex == -1)
      {
        for (int index = 0; index < this.m_AudioSources.Length; ++index)
          this.m_AudioSources[index].Stop();
      }
      else
        this.m_AudioSources[reservedIndex].Stop();
    }
  }
}
