// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.SoundComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;
using GameFramework.Scene;
using GameFramework.Sound;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Sound")]
public sealed class SoundComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private ISoundManager m_SoundManager;
  private EventComponent m_EventComponent;
  private AudioListener m_AudioListener;
  [SerializeField]
  private bool m_EnablePlaySoundUpdateEvent;
  [SerializeField]
  private bool m_EnablePlaySoundDependencyAssetEvent;
  [SerializeField]
  private Transform m_InstanceRoot;
  [SerializeField]
  private AudioMixer m_AudioMixer;
  [SerializeField]
  private string m_SoundHelperTypeName = "UnityGameFramework.Runtime.DefaultSoundHelper";
  [SerializeField]
  private SoundHelperBase m_CustomSoundHelper;
  [SerializeField]
  private string m_SoundGroupHelperTypeName = "UnityGameFramework.Runtime.DefaultSoundGroupHelper";
  [SerializeField]
  private SoundGroupHelperBase m_CustomSoundGroupHelper;
  [SerializeField]
  private string m_SoundAgentHelperTypeName = "UnityGameFramework.Runtime.DefaultSoundAgentHelper";
  [SerializeField]
  private SoundAgentHelperBase m_CustomSoundAgentHelper;
  [SerializeField]
  private SoundComponent.SoundGroup[] m_SoundGroups;

  public int SoundGroupCount => this.m_SoundManager.SoundGroupCount;

  public AudioMixer AudioMixer => this.m_AudioMixer;

  protected override void Awake()
  {
    base.Awake();
    this.m_SoundManager = GameFrameworkEntry.GetModule<ISoundManager>();
    if (this.m_SoundManager == null)
    {
      Log.Fatal("Sound manager is invalid.");
    }
    else
    {
      this.m_SoundManager.PlaySoundSuccess += new EventHandler<GameFramework.Sound.PlaySoundSuccessEventArgs>(this.OnPlaySoundSuccess);
      this.m_SoundManager.PlaySoundFailure += new EventHandler<GameFramework.Sound.PlaySoundFailureEventArgs>(this.OnPlaySoundFailure);
      if (this.m_EnablePlaySoundUpdateEvent)
        this.m_SoundManager.PlaySoundUpdate += new EventHandler<GameFramework.Sound.PlaySoundUpdateEventArgs>(this.OnPlaySoundUpdate);
      if (this.m_EnablePlaySoundDependencyAssetEvent)
        this.m_SoundManager.PlaySoundDependencyAsset += new EventHandler<GameFramework.Sound.PlaySoundDependencyAssetEventArgs>(this.OnPlaySoundDependencyAsset);
      this.m_AudioListener = this.gameObject.SafeAddComponent<AudioListener>();
      this.RefreshAudioListener();
      SceneManager.sceneLoaded += new UnityAction<UnityEngine.SceneManagement.Scene, LoadSceneMode>(this.OnSceneLoaded);
      SceneManager.sceneUnloaded += new UnityAction<UnityEngine.SceneManagement.Scene>(this.OnSceneUnloaded);
    }
  }

  private void Start()
  {
    BaseComponent component = GameEntry.GetComponent<BaseComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Base component is invalid.");
    }
    else
    {
      this.m_EventComponent = GameEntry.GetComponent<EventComponent>();
      if ((UnityEngine.Object) this.m_EventComponent == (UnityEngine.Object) null)
      {
        Log.Fatal("Event component is invalid.");
      }
      else
      {
        if (component.EditorResourceMode)
          this.m_SoundManager.SetResourceManager(component.EditorResourceHelper);
        else
          this.m_SoundManager.SetResourceManager(GameFrameworkEntry.GetModule<IResourceManager>());
        SoundHelperBase helper = Helper.CreateHelper<SoundHelperBase>(this.m_SoundHelperTypeName, this.m_CustomSoundHelper);
        if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
        {
          Log.Error("Can not create sound helper.");
        }
        else
        {
          helper.name = "Sound Helper";
          Transform transform = helper.transform;
          transform.SetParent(this.transform);
          transform.localScale = Vector3.one;
          this.m_SoundManager.SetSoundHelper((ISoundHelper) helper);
          if ((UnityEngine.Object) this.m_InstanceRoot == (UnityEngine.Object) null)
          {
            this.m_InstanceRoot = new GameObject("Sound Instances").transform;
            this.m_InstanceRoot.SetParent(this.gameObject.transform);
            this.m_InstanceRoot.localScale = Vector3.one;
          }
          for (int index = 0; index < this.m_SoundGroups.Length; ++index)
            this.AddSoundGroup(this.m_SoundGroups[index].Name, this.m_SoundGroups[index].AvoidBeingReplacedBySamePriority, this.m_SoundGroups[index].Mute, this.m_SoundGroups[index].Volume, this.m_SoundGroups[index].AgentHelperCount);
        }
      }
    }
  }

  private void OnDestroy()
  {
    SceneManager.sceneLoaded -= new UnityAction<UnityEngine.SceneManagement.Scene, LoadSceneMode>(this.OnSceneLoaded);
    SceneManager.sceneUnloaded -= new UnityAction<UnityEngine.SceneManagement.Scene>(this.OnSceneUnloaded);
  }

  public bool HasSoundGroup(string soundGroupName)
  {
    return this.m_SoundManager.HasSoundGroup(soundGroupName);
  }

  public ISoundGroup GetSoundGroup(string soundGroupName)
  {
    return this.m_SoundManager.GetSoundGroup(soundGroupName);
  }

  public ISoundGroup[] GetAllSoundGroups() => this.m_SoundManager.GetAllSoundGroups();

  public void GetAllSoundGroups(List<ISoundGroup> results)
  {
    this.m_SoundManager.GetAllSoundGroups(results);
  }

  public bool AddSoundGroup(string soundGroupName, int soundAgentHelperCount)
  {
    return this.AddSoundGroup(soundGroupName, false, false, 1f, soundAgentHelperCount);
  }

  public bool AddSoundGroup(
    string soundGroupName,
    bool soundGroupAvoidBeingReplacedBySamePriority,
    bool soundGroupMute,
    float soundGroupVolume,
    int soundAgentHelperCount)
  {
    if (this.m_SoundManager.HasSoundGroup(soundGroupName))
      return false;
    SoundGroupHelperBase helper = Helper.CreateHelper<SoundGroupHelperBase>(this.m_SoundGroupHelperTypeName, this.m_CustomSoundGroupHelper, this.SoundGroupCount);
    if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
    {
      Log.Error("Can not create sound group helper.");
      return false;
    }
    helper.name = GameFramework.Utility.Text.Format<string>("Sound Group - {0}", soundGroupName);
    Transform transform = helper.transform;
    transform.SetParent(this.m_InstanceRoot);
    transform.localScale = Vector3.one;
    if ((UnityEngine.Object) this.m_AudioMixer != (UnityEngine.Object) null)
    {
      AudioMixerGroup[] matchingGroups = this.m_AudioMixer.FindMatchingGroups (GameFramework.Utility.Text.Format<string>("Master/{0}", soundGroupName));
      helper.AudioMixerGroup = matchingGroups.Length == 0 ? this.m_AudioMixer.FindMatchingGroups("Master")[0] : matchingGroups[0];
    }
    if (!this.m_SoundManager.AddSoundGroup(soundGroupName, soundGroupAvoidBeingReplacedBySamePriority, soundGroupMute, soundGroupVolume, (ISoundGroupHelper) helper))
      return false;
    for (int index = 0; index < soundAgentHelperCount; ++index)
    {
      if (!this.AddSoundAgentHelper(soundGroupName, helper, index))
        return false;
    }
    return true;
  }

  public int[] GetAllLoadingSoundSerialIds() => this.m_SoundManager.GetAllLoadingSoundSerialIds();

  public void GetAllLoadingSoundSerialIds(List<int> results)
  {
    this.m_SoundManager.GetAllLoadingSoundSerialIds(results);
  }

  public bool IsLoadingSound(int serialId) => this.m_SoundManager.IsLoadingSound(serialId);

  public int PlaySound(string soundAssetName, string soundGroupName)
  {
    return this.PlaySound(soundAssetName, soundGroupName, 0, (PlaySoundParams) null, (Entity) null, (object) null);
  }

  public int PlaySound(string soundAssetName, string soundGroupName, int priority)
  {
    return this.PlaySound(soundAssetName, soundGroupName, priority, (PlaySoundParams) null, (Entity) null, (object) null);
  }

  public int PlaySound(
    string soundAssetName,
    string soundGroupName,
    PlaySoundParams playSoundParams)
  {
    return this.PlaySound(soundAssetName, soundGroupName, 0, playSoundParams, (Entity) null, (object) null);
  }

  public int PlaySound(string soundAssetName, string soundGroupName, Entity bindingEntity)
  {
    return this.PlaySound(soundAssetName, soundGroupName, 0, (PlaySoundParams) null, bindingEntity, (object) null);
  }

  public int PlaySound(string soundAssetName, string soundGroupName, Vector3 worldPosition)
  {
    return this.PlaySound(soundAssetName, soundGroupName, 0, (PlaySoundParams) null, worldPosition, (object) null);
  }

  public int PlaySound(string soundAssetName, string soundGroupName, object userData)
  {
    return this.PlaySound(soundAssetName, soundGroupName, 0, (PlaySoundParams) null, (Entity) null, userData);
  }

  public int PlaySound(
    string soundAssetName,
    string soundGroupName,
    int priority,
    PlaySoundParams playSoundParams)
  {
    return this.PlaySound(soundAssetName, soundGroupName, priority, playSoundParams, (Entity) null, (object) null);
  }

  public int PlaySound(
    string soundAssetName,
    string soundGroupName,
    int priority,
    PlaySoundParams playSoundParams,
    object userData)
  {
    return this.PlaySound(soundAssetName, soundGroupName, priority, playSoundParams, (Entity) null, userData);
  }

  public int PlaySound(
    string soundAssetName,
    string soundGroupName,
    int priority,
    PlaySoundParams playSoundParams,
    Entity bindingEntity)
  {
    return this.PlaySound(soundAssetName, soundGroupName, priority, playSoundParams, bindingEntity, (object) null);
  }

  public int PlaySound(
    string soundAssetName,
    string soundGroupName,
    int priority,
    PlaySoundParams playSoundParams,
    Entity bindingEntity,
    object userData)
  {
    return this.m_SoundManager.PlaySound(soundAssetName, soundGroupName, priority, playSoundParams, (object) PlaySoundInfo.Create(bindingEntity, Vector3.zero, userData));
  }

  public int PlaySound(
    string soundAssetName,
    string soundGroupName,
    int priority,
    PlaySoundParams playSoundParams,
    Vector3 worldPosition)
  {
    return this.PlaySound(soundAssetName, soundGroupName, priority, playSoundParams, worldPosition, (object) null);
  }

  public int PlaySound(
    string soundAssetName,
    string soundGroupName,
    int priority,
    PlaySoundParams playSoundParams,
    Vector3 worldPosition,
    object userData)
  {
    return this.m_SoundManager.PlaySound(soundAssetName, soundGroupName, priority, playSoundParams, (object) PlaySoundInfo.Create((Entity) null, worldPosition, userData));
  }

  public bool StopSound(int serialId) => this.m_SoundManager.StopSound(serialId);

  public bool StopSound(int serialId, float fadeOutSeconds)
  {
    return this.m_SoundManager.StopSound(serialId, fadeOutSeconds);
  }

  public void StopAllLoadedSounds() => this.m_SoundManager.StopAllLoadedSounds();

  public void StopAllLoadedSounds(float fadeOutSeconds)
  {
    this.m_SoundManager.StopAllLoadedSounds(fadeOutSeconds);
  }

  public void StopAllLoadingSounds() => this.m_SoundManager.StopAllLoadingSounds();

  public void PauseSound(int serialId) => this.m_SoundManager.PauseSound(serialId);

  public void PauseSound(int serialId, float fadeOutSeconds)
  {
    this.m_SoundManager.PauseSound(serialId, fadeOutSeconds);
  }

  public void ResumeSound(int serialId) => this.m_SoundManager.ResumeSound(serialId);

  public void ResumeSound(int serialId, float fadeInSeconds)
  {
    this.m_SoundManager.ResumeSound(serialId, fadeInSeconds);
  }

  private bool AddSoundAgentHelper(
    string soundGroupName,
    SoundGroupHelperBase soundGroupHelper,
    int index)
  {
    SoundAgentHelperBase helper = Helper.CreateHelper<SoundAgentHelperBase>(this.m_SoundAgentHelperTypeName, this.m_CustomSoundAgentHelper, index);
    if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
    {
      Log.Error("Can not create sound agent helper.");
      return false;
    }
    helper.name = GameFramework.Utility.Text.Format<string, int>("Sound Agent Helper - {0} - {1}", soundGroupName, index);
    Transform transform = helper.transform;
    transform.SetParent(soundGroupHelper.transform);
    transform.localScale = Vector3.one;
    if ((UnityEngine.Object) this.m_AudioMixer != (UnityEngine.Object) null)
    {
      AudioMixerGroup[] matchingGroups = this.m_AudioMixer.FindMatchingGroups (GameFramework.Utility.Text.Format<string, int>("Master/{0}/{1}", soundGroupName, index));
      helper.AudioMixerGroup = matchingGroups.Length == 0 ? soundGroupHelper.AudioMixerGroup : matchingGroups[0];
    }
    this.m_SoundManager.AddSoundAgentHelper(soundGroupName, (ISoundAgentHelper) helper);
    return true;
  }

  private void OnPlaySoundSuccess(object sender, GameFramework.Sound.PlaySoundSuccessEventArgs e)
  {
    PlaySoundInfo userData = (PlaySoundInfo) e.UserData;
    if (userData != null)
    {
      SoundAgentHelperBase helper = (SoundAgentHelperBase) e.SoundAgent.Helper;
      if ((UnityEngine.Object) userData.BindingEntity != (UnityEngine.Object) null)
        helper.SetBindingEntity(userData.BindingEntity);
      else
        helper.SetWorldPosition(userData.WorldPosition);
    }
    this.m_EventComponent.Fire((object) this, (GameEventArgs) PlaySoundSuccessEventArgs.Create(e));
  }

  private void OnPlaySoundFailure(object sender, GameFramework.Sound.PlaySoundFailureEventArgs e)
  {
    GameFramework.Utility.Text.Format<string, string, PlaySoundErrorCode, string>("Play sound failure, asset name '{0}', sound group name '{1}', error code '{2}', error message '{3}'.", e.SoundAssetName, e.SoundGroupName, e.ErrorCode, e.ErrorMessage);
    PlaySoundErrorCode errorCode = e.ErrorCode;
    this.m_EventComponent.Fire((object) this, (GameEventArgs) PlaySoundFailureEventArgs.Create(e));
  }

  private void OnPlaySoundUpdate(object sender, GameFramework.Sound.PlaySoundUpdateEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) PlaySoundUpdateEventArgs.Create(e));
  }

  private void OnPlaySoundDependencyAsset(object sender, GameFramework.Sound.PlaySoundDependencyAssetEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) PlaySoundDependencyAssetEventArgs.Create(e));
  }

  private void OnLoadSceneSuccess(object sender, LoadSceneSuccessEventArgs e)
  {
    this.RefreshAudioListener();
  }

  private void OnLoadSceneFailure(object sender, LoadSceneFailureEventArgs e)
  {
    this.RefreshAudioListener();
  }

  private void OnUnloadSceneSuccess(object sender, UnloadSceneSuccessEventArgs e)
  {
    this.RefreshAudioListener();
  }

  private void OnUnloadSceneFailure(object sender, UnloadSceneFailureEventArgs e)
  {
    this.RefreshAudioListener();
  }

  private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode loadSceneMode)
  {
    this.RefreshAudioListener();
  }

  private void OnSceneUnloaded(UnityEngine.SceneManagement.Scene scene)
  {
    this.RefreshAudioListener();
  }

  private void RefreshAudioListener()
  {
    this.m_AudioListener.enabled = UnityEngine.Object.FindObjectsOfType<AudioListener>().Length <= 1;
  }

  [Serializable]
  private sealed class SoundGroup
  {
    [SerializeField]
    private string m_Name;
    [SerializeField]
    private bool m_AvoidBeingReplacedBySamePriority;
    [SerializeField]
    private bool m_Mute;
    [SerializeField]
    [Range(0.0f, 1f)]
    private float m_Volume = 1f;
    [SerializeField]
    private int m_AgentHelperCount = 1;

    public string Name => this.m_Name;

    public bool AvoidBeingReplacedBySamePriority => this.m_AvoidBeingReplacedBySamePriority;

    public bool Mute => this.m_Mute;

    public float Volume => this.m_Volume;

    public int AgentHelperCount => this.m_AgentHelperCount;
  }
}
