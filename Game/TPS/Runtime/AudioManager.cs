// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AudioManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AK.Wwise;
using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using MEC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPSData;
using UniRx.Async;
using UnityEngine;

using Event = AK.Wwise.Event;

#nullable disable
namespace TPS.RunTime;

public class AudioManager : BattleSingletonBase<AudioManager>
{
  private GameObject mGlobalObject;
  private GameObject mMusicEmitter;
  private GameObject mVoiceEmitter;
  private GameObject mSoundEmitter;
  public bool disEnableWeakVoice;
  public static Dictionary<AudioManager.AudioKey, AudioManager.CachedAudioData> RuntimeDic = new Dictionary<AudioManager.AudioKey, AudioManager.CachedAudioData>();
  protected ScriptableObjectGroup<int, AudioResAsset> _group;
  private readonly Dictionary<int, string> CharacterSwitchValueDic = new Dictionary<int, string>()
  {
    {
      61250243,
      "MainInterface_{CharacterID}_land"
    },
    {
      61250244,
      "MainInterface_{CharacterID}_commission"
    },
    {
      61250245,
      "MainInterface_{CharacterID}_@{FrameIndex}_UnlockCharacter"
    },
    {
      61250240,
      "MainInterface_{CharacterID}"
    },
    {
      61250246,
      "Formation_{CharacterID}_@{FrameIndex}_Developmentpage"
    },
    {
      61250247,
      "MainInterface_{CharacterID}_SwitchSkin"
    },
    {
      61250248,
      "Formation_{CharacterID}_@{FrameIndex}_first"
    },
    {
      61250249,
      "Formation_{CharacterID}_@{FrameIndex}_reserve"
    },
    {
      61250490,
      "MainInterface_{CharacterID}_@{FrameIndex}_ShopWindow"
    },
    {
      61250492,
      "MainInterface_{CharacterID}_@{FrameIndex}_EnterMain"
    },
    {
      61250250,
      "Formation_{CharacterID}_@{FrameIndex}_Start"
    }
  };
  public bool EnableDynamicBankLoading = true;
  public bool EnableAutoBankUnloading = true;
  private Dictionary<string, HashSet<uint>> _bankPlayingIDs = new Dictionary<string, HashSet<uint>>();
  private Dictionary<uint, string> _playingIDToBank = new Dictionary<uint, string>();
  private Dictionary<uint, string> _playingEventNames;
  private AudioBankLoad _bankManager;
  private Queue<AudioManager.VoiceInfo> cache;
  private const int MaxCountPerFrame = 5;
  private bool CDChaterVoice = true;
  private bool EnemyMoveVoice = true;
  private bool EnemySpawnVoice = true;
  private bool EnemyBeHitVoice = true;
  private const int minVolume = 0;
  private const int maxVolume = 100;
  public static string SoundOn = "Sound_On";
  public static string SoundOff = "Sound_Off";
  public static string VoiceOn = "Voice_On";
  public static string VoiceOff = "Voice_Off";
  public static string MusicOn = "Music_On";
  public static string MusicOff = "Music_Off";
  private int _cachedMainVolume = 100;
  private bool bgmPlaying;
  private bool inkPlaying;

  public override void Init()
  {
    this._group = new ScriptableObjectGroup<int, AudioResAsset>();
    this._group.Init(new ScriptableObjectGroup<int, AudioResAsset>.LoadDataSync(this._SyncAudioData), new ScriptableObjectGroup<int, AudioResAsset>.LoadDataAsync(this._LoadAudioDataAsync));
    this._playingEventNames = new Dictionary<uint, string>();
    this._bankPlayingIDs = new Dictionary<string, HashSet<uint>>();
    this._playingIDToBank = new Dictionary<uint, string>();
    this.SetMonitoringCallback();
    this._bankManager = ReferencePool.Acquire<AudioBankLoad>();
    this._bankManager.EnableDebugLog = false;
    this._bankManager.EnableDynamicBankLoading = this.EnableDynamicBankLoading;
    this._bankManager.EnableAutoBankUnloading = this.EnableAutoBankUnloading;
    this._bankManager.Initialize();
    this.cache = new Queue<AudioManager.VoiceInfo>();
    base.Init();
  }

  public override void UnInit()
  {
    this._bankManager?.Clear();
    ReferencePool.Release((IReference) this._bankManager);
    this._bankManager = (AudioBankLoad) null;
    this.cache?.Clear();
    this.cache = (Queue<AudioManager.VoiceInfo>) null;
    GlobalEvent.RemoveEvent((Enum) GameSettingTag.Sound, new EventHandle(this.ChangeMainVolume));
    base.UnInit();
  }

  public uint PlayEvent(
    string eventName,
    GameObject gameObj = null,
    AudioCtrl.EventCallback callback = null,
    object cookie = null,
    bool fromStop = false)
  {
    if (string.IsNullOrEmpty(eventName))
      return 0;
    AudioManager.PlayingEventInfo reference = ReferencePool.Acquire<AudioManager.PlayingEventInfo>();
    reference.EventName = eventName;
    reference.Callback = callback;
    string bankForEvent = this.DetermineBankForEvent(eventName);
    if (string.IsNullOrEmpty(bankForEvent))
    {
      if (reference != null)
        ((IReference) reference).Release();
      return 0;
    }
    reference.BankName = bankForEvent;
    bool flag = false;
    if (fromStop)
    {
      if (this.GetBankRefCount(bankForEvent) == 0)
      {
        if (reference != null)
          ((IReference) reference).Release();
        return 0;
      }
    }
    else
    {
      this.LoadBank(bankForEvent);
      flag = true;
    }
    uint key = AkSoundEngine.PostEvent(eventName, (UnityEngine.Object) gameObj != (UnityEngine.Object) null ? gameObj : this.mGlobalObject, 1U, new AkCallbackManager.EventCallback(this.OnEventEnded), (object) reference);
    if (key != 0U)
    {
      this._playingEventNames[key] = eventName;
      if (fromStop)
      {
        this.DecrementBankRefCount(bankForEvent);
        if (this.GetBankRefCount(bankForEvent) == 0)
          this.UpdateBankUsageTime(bankForEvent);
      }
      else
      {
        HashSet<uint> uintSet;
        if (!this._bankPlayingIDs.TryGetValue(bankForEvent, out uintSet))
        {
          uintSet = new HashSet<uint>();
          this._bankPlayingIDs[bankForEvent] = uintSet;
        }
        uintSet.Add(key);
        this._playingIDToBank[key] = bankForEvent;
      }
    }
    else
    {
      if (flag)
        this.DecrementBankRefCount(bankForEvent);
      if (reference != null)
        ((IReference) reference).Release();
    }
    return key;
  }

  private void OnEventEnded(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
  {
    if (!(in_cookie is AudioManager.PlayingEventInfo reference))
      return;
    if (reference.Callback != null)
      AudioManager.InvokeOnMainThread(reference.Callback);
    if (in_type != (AkCallbackType)1)
      return;
    if (!(in_info is AkEventCallbackInfo eventCallbackInfo))
    {
      LogManager.LogError("无法获取事件回调信息");
    }
    else
    {
      uint playingId = eventCallbackInfo.playingID;
      HashSet<uint> uintSet;
      if (!string.IsNullOrEmpty(reference.BankName) && this._bankPlayingIDs.TryGetValue(reference.BankName, out uintSet))
      {
        uintSet.Remove(playingId);
        this.DecrementBankRefCount(reference.BankName);
        if (this.GetBankRefCount(reference.BankName) == 0)
          this.UpdateBankUsageTime(reference.BankName);
      }
      this._playingEventNames.Remove(playingId);
      this._playingIDToBank.Remove(playingId);
      ((IReference) reference).Release();
    }
  }

  public void ResetDic() => AudioManager.RuntimeDic?.Clear();

  public override void OnEnter()
  {
    this.InitAudioRoot();
    this.InitSoundSetting();
    this._bankManager.LoadBankOnEnter();
  }

  private void BattleReset()
  {
    AudioManager.RuntimeDic.Clear();
    this._group?.Unload();
  }

  public void BattleUpdate()
  {
    this._bankManager?.Update();
    this.PlayLimitedVoice();
  }

  private void PlayLimitedVoice()
  {
    if (this.cache == null)
      return;
    int count = this.cache.Count;
    for (int index = 0; index < count; ++index)
    {
      AudioManager.VoiceInfo voiceInfo = this.cache.Dequeue();
      if (index < 5)
        this.PlayBeUnitVoice(voiceInfo.resID, voiceInfo.beUnitID, voiceInfo.gameObject, voiceInfo.index, voiceInfo.cb, voiceInfo.eventNameCbFun, voiceInfo.dynamicsID, voiceInfo.beUnit, voiceInfo.fromStop);
      else
        break;
    }
    this.cache.Clear();
  }

  private void InitSoundSetting()
  {
    GameSettingSound soundSetting = Singleton<GameSettingManager>.GetInstance().GetSoundSetting();
    this.SetMainVolume(soundSetting.MainVolume);
    this.SetMusicVolume(soundSetting.BGMVolume);
    this.SetSfxVolume(soundSetting.SoundEffectVolume);
    this.SetVoiceVolume(soundSetting.DialogueVolume);
    this.SetCutsceneVolume(soundSetting.CutsceneVolume);
    this.SetUIVolume(soundSetting.UIVolume);
    this.SetAmbVolume((float) soundSetting.AmbVolume);
    GlobalEvent.AddEvent((Enum) GameSettingTag.Sound, new EventHandle(this.ChangeMainVolume));
  }

  private void InitAudioRoot()
  {
    if ((UnityEngine.Object) this.mGlobalObject == (UnityEngine.Object) null)
    {
      this.mGlobalObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Res/Prefabs/WwiseGlobalGo"));
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.mGlobalObject);
      this.mMusicEmitter = this.CreateEmitter("MusicEmitter");
      this.mSoundEmitter = this.CreateEmitter("SoundEmitter");
      this.mVoiceEmitter = this.CreateEmitter("VoiceEmitter");
    }
    else
    {
      this.mMusicEmitter = GameObject.Find("MusicEmitter");
      this.mSoundEmitter = GameObject.Find("SoundEmitter");
      this.mVoiceEmitter = GameObject.Find("VoiceEmitter");
      if ((UnityEngine.Object) this.mMusicEmitter == (UnityEngine.Object) null)
        this.mMusicEmitter = this.CreateEmitter("MusicEmitter");
      if ((UnityEngine.Object) this.mSoundEmitter == (UnityEngine.Object) null)
        this.mSoundEmitter = this.CreateEmitter("SoundEmitter");
      if ((UnityEngine.Object) this.mVoiceEmitter == (UnityEngine.Object) null)
        this.mVoiceEmitter = this.CreateEmitter("VoiceEmitter");
    }
    Camera uiCamera = Singleton<UICameraManager>.instance.uiCamera;
    if (!(bool) (UnityEngine.Object) uiCamera)
      return;
    uiCamera.gameObject.SafeAddComponent<AkAudioListener>().isDefaultListener = true;
  }

  protected override void OnExit()
  {
    base.OnExit();
    this.BattleReset();
  }

  public AudioResAsset GetData(int excelID) => this._group.GetData(excelID);

  public async UniTask<AudioResAsset> GetDataAsync(int excelID)
  {
    return await this._group.GetDataAsync(excelID);
  }

  private AudioResAsset _SyncAudioData(int excelID)
  {
    string assetName = GameFramework.Utility.Text.Format<string>("Assets/ABResources/Data/Scriptables/AudioData/Audio{0}.asset", excelID.ToString());
    AudioResAsset audioResAsset = ResourceManager.LoadAssetSync<AudioResAsset>(assetName);
    if (!((UnityEngine.Object) audioResAsset == (UnityEngine.Object) null))
      return audioResAsset;
    LogManager.LogError($"获取Audio配置失败{excelID} path{assetName}, 请记得上传！！！");
    return (AudioResAsset) null;
  }

  private async UniTask<AudioResAsset> _LoadAudioDataAsync(int excelID)
  {
    string resPath = GameFramework.Utility.Text.Format<string>("Assets/ABResources/Data/Scriptables/AudioData/Audio{0}.asset", excelID.ToString());
    AudioResAsset audioResAsset = await ResourceManager.LoadScriptableObjectAsync<AudioResAsset>(resPath);
    if (!((UnityEngine.Object) audioResAsset == (UnityEngine.Object) null))
      return audioResAsset;
    LogManager.LogError($"[AudioManager] 异步获取Audio配置失败 {excelID} path:{resPath}");
    return (AudioResAsset) null;
  }

  public UniTask<bool> PreloadAsync(int excelID) => this._group.PreloadAsync(excelID);

  public UniTask<int> PreloadBatchAsync(IEnumerable<int> ids) => this._group.PreloadBatchAsync(ids);

  private void ChangeMainVolume(params object[] param)
  {
    SettingSoundType settingSoundType = (SettingSoundType) param[0];
    int volume = (int) param[1];
    switch (settingSoundType)
    {
      case SettingSoundType.MainVolume:
        this.SetMainVolume(volume);
        break;
      case SettingSoundType.BGMVolume:
        this.SetMusicVolume(volume);
        break;
      case SettingSoundType.SoundEffectVolume:
        this.SetSfxVolume(volume);
        break;
      case SettingSoundType.DialogueVolume:
        this.SetVoiceVolume(volume);
        break;
      case SettingSoundType.CutsceneVolume:
        this.SetCutsceneVolume(volume);
        break;
      case SettingSoundType.UIVolume:
        this.SetUIVolume(volume);
        break;
      case SettingSoundType.AmbVolume:
        this.SetAmbVolume((float) volume);
        break;
      default:
        Debug.LogError((object) $"未实现{settingSoundType}");
        break;
    }
  }

  private GameObject CreateEmitter(string name)
  {
    if ((UnityEngine.Object) this.mGlobalObject == (UnityEngine.Object) null || string.IsNullOrEmpty(name))
      return (GameObject) null;
    return new GameObject(name)
    {
      transform = {
        parent = this.mGlobalObject.transform
      }
    };
  }

  private void InitBasePath()
  {
  }

  private void Callback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
  {
    if (in_type <= (AkCallbackType)4)
    {
      if (in_type != (AkCallbackType)1)
      {
        if (in_type == (AkCallbackType)4)
          return;
      }
      else
      {
        if (in_info is AkEventCallbackInfo eventCallbackInfo)
        {
          uint playingId = eventCallbackInfo.playingID;
          if (playingId != 0U)
          {
            string str;
            if (this._playingIDToBank.TryGetValue(playingId, out str))
            {
              HashSet<uint> uintSet;
              if (!string.IsNullOrEmpty(str) && this._bankPlayingIDs.TryGetValue(str, out uintSet))
              {
                uintSet.Remove(playingId);
                if (uintSet.Count == 0)
                {
                  this.DecrementBankRefCount(str);
                  if (this.GetBankRefCount(str) == 0)
                    this.UpdateBankUsageTime(str);
                }
              }
              this._playingIDToBank.Remove(playingId);
            }
            this._playingEventNames.Remove(playingId);
          }
        }
        if (in_cookie == null)
          return;
        AudioManager.InvokeOnMainThread((AudioCtrl.EventCallback) in_cookie);
        return;
      }
    }
    else
    {
      if (in_type == (AkCallbackType)256 /*0x0100*/)
        return;
      if (in_type == (AkCallbackType)536870912 /*0x20000000*/)
      {
        if (in_cookie == null)
          return;
        AudioManager.InvokeOnMainThread((AudioCtrl.EventCallback) in_cookie);
        return;
      }
    }
    if (in_cookie == null)
      return;
    AkEventCallbackInfo eventCallbackInfo1 = in_info as AkEventCallbackInfo;
  }

  private static void InvokeOnMainThread(AudioCtrl.EventCallback cb)
  {
    if (cb == null)
      return;
    UniTask.Void((Func<UniTask>) (async () =>
    {
      await UniTask.SwitchToMainThread();
      try
      {
        cb();
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[AudioManager] 主线程回调异常: {ex}");
      }
    }));
  }

  private bool CheckAndLoadBank(string eventName)
  {
    if (string.IsNullOrEmpty(eventName))
      return false;
    string bankForEvent = this.DetermineBankForEvent(eventName);
    if (string.IsNullOrEmpty(bankForEvent))
      return true;
    this.LoadBank(bankForEvent);
    return true;
  }

  private void CheckAndUnloadBank(string eventName)
  {
    if (string.IsNullOrEmpty(eventName))
      return;
    string bankForEvent = this.DetermineBankForEvent(eventName);
    if (string.IsNullOrEmpty(bankForEvent))
      return;
    this.UnloadBank(bankForEvent);
  }

  private string DetermineBankForEvent(string eventName)
  {
    return this._bankManager.DetermineBankForEvent(eventName);
  }

  public UniTask<uint> PlaySound(string eventName, GameObject gameObj = null)
  {
    if (string.IsNullOrEmpty(eventName))
      return UniTask.FromResult<uint>(0U);
    if ((UnityEngine.Object) gameObj == (UnityEngine.Object) null)
      gameObj = this.mGlobalObject;
    return UniTask.FromResult<uint>(this.PlayEvent(eventName, gameObj));
  }

  public UniTask<uint> PlaySound(string eventName, AudioCtrl.EventCallback cb, GameObject gameObj = null)
  {
    if (string.IsNullOrEmpty(eventName))
      return UniTask.FromResult<uint>(0U);
    if ((UnityEngine.Object) gameObj == (UnityEngine.Object) null)
      gameObj = this.mGlobalObject;
    return UniTask.FromResult<uint>(this.PlayEvent(eventName, gameObj, cb));
  }

  public AKRESULT StopSound(
    string eventName,
    GameObject gameObj = null,
    int transitionDuration = 300,
    AkCurveInterpolation curveInterpolation = (AkCurveInterpolation) 4)
  {
    if (!this.CheckAndLoadBank(eventName))
      return (AKRESULT) 2;
    string bankForEvent = this.DetermineBankForEvent(eventName);
    if (!string.IsNullOrEmpty(bankForEvent) && !this.IsBankLoaded(bankForEvent))
      return (AKRESULT) 2;
    transitionDuration = Mathf.Clamp(transitionDuration, 0, 10000);
    if ((UnityEngine.Object) gameObj == (UnityEngine.Object) null)
      gameObj = this.mGlobalObject;
    if (!((UnityEngine.Object) gameObj != (UnityEngine.Object) null))
      return (AKRESULT) 2;
    AKRESULT akresult = AkSoundEngine.ExecuteActionOnEvent(eventName, (AkActionOnEventType) 0, gameObj, transitionDuration, curveInterpolation);
    if (akresult != (AKRESULT)1)
      return akresult;
    this.CheckAndUnloadBank(eventName);
    return akresult;
  }

  public void ReleaseEventReference(uint eventID)
  {
    string eventName;
    if (eventID == 0U || !this._playingEventNames.TryGetValue(eventID, out eventName))
      return;
    this.CheckAndUnloadBank(eventName);
    this._playingEventNames.Remove(eventID);
  }

  public async UniTask PlayBeUnitVoiceSwitchSurfaceType(
    int resID,
    int beUnitID = 0,
    SurfaceType surfaceType = SurfaceType.Null,
    GameObject gameObject = null,
    int magazineIndex = 0)
  {
    if (resID == 0)
      return;
    if (beUnitID == 0)
      beUnitID = Singleton<CharacterManager>.GetInstance().Character.ExcelID;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return;
    this.SetSwitch("footstep_material", surfaceType.ToString(), gameObject);
    string eventName = dataAsync.GetEventName(beUnitID, magazineIndex: magazineIndex);
    if (eventName.StringIsNull())
      return;
    int num = (int) await this.PlayVoice(eventName, gameObject);
  }

  public async UniTask PlayBeUnitVoiceSwitchMaterial(
    int resID,
    int beUnitID = 0,
    MaterialType materialType = MaterialType.Null,
    GameObject gameObject = null,
    int magazineIndex = 0)
  {
    if (resID == 0)
      return;
    if (beUnitID == 0)
      beUnitID = Singleton<CharacterManager>.GetInstance().Character.ExcelID;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return;
    this.SetSwitch("enemy_material", materialType.ToString(), gameObject);
    string eventName = dataAsync.GetEventName(beUnitID, magazineIndex: magazineIndex);
    if (eventName.StringIsNull())
      return;
    int num = (int) await this.PlayVoice(eventName, gameObject);
  }

  public async UniTask PlayStepVoiceSwitchSurface(
    int resID,
    GameObject collider,
    int beUnitID,
    GameObject gameObject)
  {
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
    {
      LogManager.LogError($"获取音效配置失败{resID}, 请记得上传！！！");
    }
    else
    {
      SurfaceType surfaceType = SurfaceType.Metal;
      if (Singleton<SurfaceManager>.instance.GetSurfaceIdentifier(collider) is SceneSurfaceIdentifier surfaceIdentifier)
        surfaceType = Singleton<SurfaceManager>.instance.GetSceneSurfaceType(surfaceIdentifier).Item1;
      this.SetSwitch("footstep_material", surfaceType.ToString(), gameObject);
      string eventName = dataAsync.GetEventName(beUnitID);
      if (eventName.StringIsNull())
        return;
      int num = (int) await this.PlayVoice(eventName, gameObject);
    }
  }

  public async UniTask PlayHitWeaknessVoice(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    AudioManager audioManager = this;
    if (!audioManager.CDChaterVoice)
      return;
    audioManager.CDChaterVoice = false;
    await audioManager.PlayBeUnitVoice(resID, beUnitID, gameObject, index, cb, eventNameCbFun);
    // ISSUE: reference to a compiler-generated method
    Timing.CallDelayed(5f, new Action(() =>
    {
      audioManager.CDChaterVoice = true;
    }));
  }

  public async UniTask PlayCharacterBeHitVoice(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    AudioManager audioManager = this;
    if (!audioManager.CDChaterVoice)
      return;
    audioManager.CDChaterVoice = false;
    await audioManager.PlayBeUnitVoice(resID, beUnitID, gameObject, index, cb, eventNameCbFun);
    // ISSUE: reference to a compiler-generated method
    Timing.CallDelayed(5f, new Action(() =>
    {
      audioManager.CDChaterVoice = true;
    }));
  }

  public async UniTask PlayHitFreezeVoice(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    AudioManager audioManager = this;
    if (!audioManager.CDChaterVoice)
      return;
    audioManager.CDChaterVoice = false;
    await audioManager.PlayBeUnitVoice(resID, beUnitID, gameObject, index, cb, eventNameCbFun);
    // ISSUE: reference to a compiler-generated method
    Timing.CallDelayed(5f, new Action(() =>
    {
      audioManager.CDChaterVoice = true;
    }));
  }

  public async UniTask PlayEnemyMoveVoice(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    AudioManager audioManager = this;
    if (!audioManager.EnemyMoveVoice)
      return;
    audioManager.EnemyMoveVoice = false;
    await audioManager.PlayBeUnitVoice(resID, beUnitID, gameObject, index, cb, eventNameCbFun);
    // ISSUE: reference to a compiler-generated method
    Timing.CallDelayed(3f, new Action(() =>
    {
      audioManager.EnemyMoveVoice = true;
    }));
  }

  public async UniTask PlayEnemySpawnVoice(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    AudioManager audioManager = this;
    if (!audioManager.EnemySpawnVoice)
      return;
    audioManager.EnemySpawnVoice = false;
    await audioManager.PlayBeUnitVoice(resID, beUnitID, gameObject, index, cb, eventNameCbFun);
    // ISSUE: reference to a compiler-generated method
    Timing.CallDelayed(5f, new Action(() =>
    {
      audioManager.EnemySpawnVoice = true;
    }));
  }

  public async UniTask PlayEnemyBeHitVoice(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    AudioManager audioManager = this;
    if (!audioManager.EnemyBeHitVoice)
      return;
    audioManager.EnemyBeHitVoice = false;
    await audioManager.PlayBeUnitVoice(resID, beUnitID, gameObject, index, cb, eventNameCbFun);
    // ISSUE: reference to a compiler-generated method
    Timing.CallDelayed(5f, new Action(() =>
    {
      audioManager.EnemyBeHitVoice = true;
    }));
  }

  public async UniTask PlayStopBeUnitVoice(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null,
    int dynamicsID = 0,
    BeUnit beUnit = null)
  {
    AudioManager.AudioKey key = new AudioManager.AudioKey(resID, beUnitID, index, dynamicsID);
    AudioManager.CachedAudioData cachedAudioData;
    string eventName;
    if (AudioManager.RuntimeDic.TryGetValue(key, out cachedAudioData))
    {
      eventName = cachedAudioData.AudioEventName;
    }
    else
    {
      AudioResAsset dataAsync = await this.GetDataAsync(resID);
      if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
        return;
      eventName = dataAsync.GetEventName(beUnitID, dynamicsID);
    }
    if (string.IsNullOrEmpty(eventName))
    {
      LogManager.LogError($"@策划 播放了Event为空的音效哦 {gameObject?.transform.parent.name ?? "null"} {resID}");
    }
    else
    {
      string bankForEvent = this.DetermineBankForEvent(eventName);
      if (string.IsNullOrEmpty(bankForEvent) || !this.IsBankLoaded(bankForEvent) || !((UnityEngine.Object) gameObject != (UnityEngine.Object) null))
        return;
      await this.PlayBeUnitVoice(resID, beUnitID, gameObject, index, cb, eventNameCbFun, dynamicsID, beUnit);
    }
  }

  public async UniTask PlayBeUnitVoc(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null,
    int dynamicsID = 0,
    BeUnit beUnit = null,
    bool fromStop = false)
  {
    if (resID == 0)
      return;
    int characterFrameSuitId = Singleton<CharacterManager>.GetInstance().Character.GetCharacterFrameSuitID();
    if (characterFrameSuitId == 0)
      return;
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSuitSht>(characterFrameSuitId);
    if (frameSuitSht == null)
      return;
    if (dynamicsID > 0)
      dynamicsID %= 1000;
    index = frameSuitSht.SuitOrder - 2;
    await this._PlayBeUnitVoice(resID, beUnitID, gameObject, index, cb, eventNameCbFun, dynamicsID, fromStop);
  }

  public async UniTask PlayCharacterSkillVoice(
    int resID,
    int beUnitID,
    int frameID = 0,
    int index = -1,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    if (resID == 0)
      return;
    int characterFrameSuitId = Singleton<CharacterManager>.GetInstance().Character.GetCharacterFrameSuitID();
    if (characterFrameSuitId == 0)
      return;
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSuitSht>(characterFrameSuitId);
    if (frameSuitSht == null)
      return;
    int suitOrder = frameSuitSht.SuitOrder - 1;
    gameObject = Singleton<CameraManager>.instance._MainCamera.gameObject;
    if (beUnitID == 0)
      beUnitID = Singleton<CharacterManager>.GetInstance().Character.ExcelID;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return;
    if (frameID > 0)
      frameID %= 1000;
    string eventName = dataAsync.GetEventName(beUnitID, frameID);
    if (string.IsNullOrEmpty(eventName))
    {
      LogManager.LogError($"@策划 播放了Event为空的音效哦 {gameObject?.transform.parent.name ?? "null"} {resID}");
    }
    else
    {
      string eventIndex = dataAsync.GetEventIndex(eventName);
      (string, string) state = dataAsync.GetState(beUnitID, index);
      this.SetState(state.Item1, state.Item2 + (suitOrder > 0 ? $"_{suitOrder}" : string.Empty));
      Action<string> action = eventNameCbFun;
      if (action != null)
        action(eventIndex);
      int num = (int) await this.PlayVoice(eventIndex, gameObject, cb);
    }
  }

  public async UniTask PlayBeUnitVoice(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null,
    int dynamicsID = 0,
    BeUnit beUnit = null,
    bool fromStop = false)
  {
    if (resID == 0)
      return;
    if (Singleton<RoomManagerDemo>.GetInstance().isInMultiplayerBattle && beUnit is CharacterUnit)
    {
      int networkedId = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedId(beUnit);
      await this.PlayBeUnitVoiceMultiplayer(resID, networkedId, gameObject, index, cb, eventNameCbFun, dynamicsID);
    }
    else
      await this._PlayBeUnitVoice(resID, beUnitID, gameObject, index, cb, eventNameCbFun, dynamicsID, fromStop);
  }

  public void PlayBeUnitVoiceLimited(
    int resID,
    int beUnitID = 0,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null,
    int dynamicsID = 0,
    BeUnit beUnit = null,
    bool fromStop = false)
  {
    if (resID == 0)
      return;
    this.cache.Enqueue(new AudioManager.VoiceInfo()
    {
      resID = resID,
      beUnitID = beUnitID,
      gameObject = gameObject,
      index = index,
      cb = cb,
      eventNameCbFun = eventNameCbFun,
      dynamicsID = dynamicsID,
      beUnit = beUnit,
      fromStop = fromStop
    });
  }

  private async UniTask _PlayBeUnitVoice(
    int resID,
    int beUnitID,
    GameObject gameObject,
    int index,
    AudioCtrl.EventCallback cb,
    Action<string> eventNameCbFun,
    int dynamicsID,
    bool fromStop = false)
  {
    if (beUnitID == 0)
      beUnitID = Singleton<CharacterManager>.GetInstance().Character.ExcelID;
    AudioManager.AudioKey tupleKey = new AudioManager.AudioKey(resID, beUnitID, index, dynamicsID);
    AudioManager.CachedAudioData cachedAudioData;
    if (AudioManager.RuntimeDic.TryGetValue(tupleKey, out cachedAudioData))
    {
      this.SetState(cachedAudioData.StateGroup, cachedAudioData.StateValue);
      Action<string> action = eventNameCbFun;
      if (action != null)
        action(cachedAudioData.AudioEventName);
      int num = (int) await this.PlayVoice(cachedAudioData.AudioEventName, gameObject, cb, fromStop);
    }
    else
    {
      AudioResAsset dataAsync = await this.GetDataAsync(resID);
      if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
        return;
      (string stateGroup, string str) = dataAsync.GetState(beUnitID, index, dynamicsID);
      this.SetState(stateGroup, str);
      string eventName = dataAsync.GetEventName(beUnitID, dynamicsID);
      if (string.IsNullOrEmpty(eventName))
      {
        LogManager.LogError($"@策划 播放了Event为空的音效哦 {gameObject?.transform.parent.name ?? "null"} {resID}");
      }
      else
      {
        string eventIndex = dataAsync.GetEventIndex(eventName, index);
        AudioManager.RuntimeDic[tupleKey] = new AudioManager.CachedAudioData(stateGroup, str, eventIndex, dynamicsID.ToString());
        Action<string> action = eventNameCbFun;
        if (action != null)
          action(eventIndex);
        int num = (int) await this.PlayVoice(eventIndex, gameObject, cb, fromStop);
      }
    }
  }

  public async UniTask PlayBeUnitVoiceMultiplayer(
    int resID,
    int networkId,
    GameObject gameObject = null,
    int index = -1,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null,
    int dynamicsID = 0)
  {
    if (resID == 0)
      return;
    int beUnitID = 0;
    CharacterUnit p;
    beUnitID = !Singleton<RoomManagerDemo>.GetInstance().isInMultiplayerBattle ? Singleton<CharacterManager>.GetInstance().Character.ExcelID : (networkId != 0 ? (!Singleton<RoomManagerDemo>.instance._networkedUnitManager.TryGetCharacterUnit(networkId, out p) ? Singleton<CharacterManager>.GetInstance().Character.ExcelID : p.ExcelID) : Singleton<CharacterManager>.GetInstance().Character.ExcelID);
    AudioManager.AudioKey tupleKey = new AudioManager.AudioKey(resID, beUnitID, index, dynamicsID);
    AudioManager.CachedAudioData cachedAudioData;
    if (AudioManager.RuntimeDic.TryGetValue(tupleKey, out cachedAudioData))
    {
      this.SetState(cachedAudioData.StateGroup, cachedAudioData.StateValue);
      Action<string> action = eventNameCbFun;
      if (action != null)
        action(cachedAudioData.AudioEventName);
      int num = (int) await this.PlayVoice(cachedAudioData.AudioEventName, gameObject, cb);
    }
    else
    {
      AudioResAsset dataAsync = await this.GetDataAsync(resID);
      if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
        return;
      (string stateGroup, string str) = dataAsync.GetState(beUnitID, index, dynamicsID, networkId);
      this.SetState(stateGroup, str);
      string eventName = dataAsync.GetEventName(beUnitID, dynamicsID, networkId);
      if (string.IsNullOrEmpty(eventName))
      {
        LogManager.LogError($"@策划 播放了Event为空的音效哦 {gameObject?.transform.parent.name ?? "null"} {resID}");
      }
      else
      {
        string eventIndex = dataAsync.GetEventIndex(eventName, index);
        AudioManager.RuntimeDic[tupleKey] = new AudioManager.CachedAudioData(stateGroup, str, eventIndex, dynamicsID.ToString());
        Action<string> action = eventNameCbFun;
        if (action != null)
          action(eventIndex);
        int num = (int) await this.PlayVoice(eventIndex, gameObject, cb);
      }
    }
  }

  public async UniTask PlayBeUnitInteractiveVoice(
    int resID,
    InteractorType interactorType,
    int beUnitID = 0,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    if (resID == 0)
      return;
    if (beUnitID == 0)
      beUnitID = Singleton<CharacterManager>.GetInstance().Character.ExcelID;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return;
    string eventName1 = dataAsync.GetEventName(beUnitID);
    if (eventName1.StringIsNull())
      return;
    string eventName2 = $"{eventName1}_{interactorType.ToString()}";
    Action<string> action = eventNameCbFun;
    if (action != null)
      action(eventName2);
    int num = (int) await this.PlayVoice(eventName2, gameObject, cb);
  }

  public async UniTask PlayBeUnitVoice(
    int resID,
    int beUnitID,
    int StateValue,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    if (resID == 0)
      return;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return;
    string state = dataAsync.stateValue;
    if (StateValue > 0)
    {
      string str = StateValue.ToString();
      if (state.Contains("@{FrameIndex}"))
        state = state.Replace("@{FrameIndex}", str.Substring(str.Length - 3, 3));
      if (state.Contains("@{WeaponIndex}"))
        state = state.Replace("@{WeaponIndex}", str.Substring(str.Length - 3, 3));
    }
    this.SetState(dataAsync.stateGroup, state);
    string eventName = dataAsync.GetEventName(beUnitID);
    if (eventName.StringIsNull())
      return;
    string eventIndex = dataAsync.GetEventIndex(eventName);
    Action<string> action = eventNameCbFun;
    if (action != null)
      action(eventIndex);
    int num = (int) await this.PlayVoice(eventIndex, gameObject, cb);
  }

  public async UniTask PlayUICharacterVoice(
    int resID,
    int beUnitID,
    int frameID = 0,
    int suitOrder = -1,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    if (resID == 0)
      return;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return;
    if (frameID > 0)
      frameID %= 1000;
    string eventName1 = AudioResAsset.ReplaceStateName(beUnitID, this.CharacterSwitchValueDic[resID], frameID, suitOrder: suitOrder);
    this.SetSwitch("voc", dataAsync.GetEventIndex(eventName1, suitOrder), gameObject);
    string eventName2 = dataAsync.GetEventName(0);
    if (eventName2.StringIsNull())
      return;
    Action<string> action = eventNameCbFun;
    if (action != null)
      action(eventName2);
    int num = (int) await this.PlayVoice(eventName2, gameObject, cb);
  }

  public async UniTask PlayUICharacterVoiceEvent(
    int resID,
    int beUnitID,
    int frameID = 0,
    int suitOrder = -1,
    int index = -1,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    if (resID == 0)
      return;
    gameObject = Singleton<CameraManager>.instance._MainCamera.gameObject;
    if (beUnitID == 0)
      beUnitID = Singleton<CharacterManager>.GetInstance().Character.ExcelID;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return;
    if (frameID > 0)
      frameID %= 1000;
    string eventName1 = dataAsync.GetEventName(beUnitID, frameID);
    if (string.IsNullOrEmpty(eventName1))
    {
      LogManager.LogError($"@策划 播放了Event为空的音效哦 {gameObject?.transform.parent.name ?? "null"} {resID}");
    }
    else
    {
      string eventName2 = dataAsync.GetEventIndex(eventName1, index) + (suitOrder > 0 ? $"_{suitOrder}" : string.Empty);
      Action<string> action = eventNameCbFun;
      if (action != null)
        action(eventName2);
      int num = (int) await this.PlayVoice(eventName2, gameObject, cb);
    }
  }

  public void StopUICharacterVoice() => this.SetSwitch("voc", "none");

  public void StopUICharacterVoice2() => this.PlayVoice("Stop_voc");

  public void StopVoiceByEventName(string name)
  {
    if (name == "")
      return;
    this.PlayVoice(name);
  }

  public async UniTask<uint> PlayCharacterFungusVoice(
    int resID,
    string knotName,
    string characterName,
    int index,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null,
    bool isState = false)
  {
    if (resID == 0)
      return 0;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return 0;
    (string switchGroup, string switchState) = dataAsync.GetState(characterName, index);
    string str = dataAsync.GetEventName(knotName);
    if (str.StringIsNull())
      return 0;
    Action<string> action = eventNameCbFun;
    if (action != null)
      action(str);
    if (isState)
      this.SetSwitch(switchGroup, switchState, gameObject);
    else
      str = GameFramework.Utility.Text.Format<string, string, string>("{0}{1}{2}", str, "_", switchState);
    return await this.PlayVoice(str, gameObject, cb);
  }

  public async UniTask<uint> PlayIndexVoice(
    int resID,
    int index,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null,
    bool isState = false)
  {
    if (resID == 0)
      return 0;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return 0;
    (string stateGroup, string state) = dataAsync.GetState("", index);
    string eventName = dataAsync.GetEventName(0);
    if (eventName.StringIsNull())
      return 0;
    Action<string> action = eventNameCbFun;
    if (action != null)
      action(eventName);
    this.SetState(stateGroup, state);
    return await this.PlayVoice(eventName, gameObject, cb);
  }

  public void StopCharacterFungusVoice(uint playingID)
  {
    if (playingID <= 0U)
      return;
    AkSoundEngine.StopPlayingID(playingID);
    AkSoundEngine.CancelEventCallback(playingID);
  }

  public async UniTask PlayStopVoice(
    int resID,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return;
    string eventName = dataAsync.GetEventName(0);
    if (string.IsNullOrEmpty(eventName))
    {
      LogManager.LogError($"@策划 播放了Event为空的音效哦 {gameObject?.transform.parent.name ?? "null"} {resID}");
    }
    else
    {
      string bankForEvent = this.DetermineBankForEvent(eventName);
      if (string.IsNullOrEmpty(bankForEvent) || !this.IsBankLoaded(bankForEvent) || !((UnityEngine.Object) gameObject != (UnityEngine.Object) null))
        return;
      int num = (int) await this.PlayVoice(resID, gameObject, cb, eventNameCbFun);
    }
  }

  public async UniTask<uint> PlayVoice(
    int resID,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    if (resID == 0)
      return 0;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return 0;
    (string, string) state = dataAsync.GetState(0);
    this.SetState(state.Item1, state.Item2);
    string eventName = dataAsync.GetEventName(0);
    if (eventName.StringIsNull())
      return 0;
    string eventIndex = dataAsync.GetEventIndex(eventName);
    Action<string> action = eventNameCbFun;
    if (action != null)
      action(eventIndex);
    return await this.PlayVoice(eventIndex, gameObject, cb);
  }

  public async UniTask<uint> PlayVoice(
    int resID,
    int eventIndex,
    GameObject gameObject = null,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    if (resID == 0)
      return 0;
    AudioResAsset dataAsync = await this.GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return 0;
    (string, string) state = dataAsync.GetState(0);
    this.SetState(state.Item1, state.Item2);
    string eventName = dataAsync.GetEventName(0);
    if (eventName.StringIsNull())
      return 0;
    string eventIndex1 = dataAsync.GetEventIndex(eventName, eventIndex);
    Action<string> action = eventNameCbFun;
    if (action != null)
      action(eventIndex1);
    return await this.PlayVoice(eventIndex1, gameObject, cb);
  }

  public void SetMonitoringCallback(AudioCtrl.EventCallback cb = null)
  {
    AkCallbackManager.SetMonitoringCallback((AkMonitorErrorLevel) 3, (AkCallbackManager.MonitoringCallback) ((in_errorCode, in_errorLevel, in_playingID, in_gameObjID, in_msg) =>
    {
      if (in_errorLevel != (AkMonitorErrorLevel)2)
        return;
      if (in_errorCode == (AkMonitorErrorCode)47)
        this.HandleEventNotFound(in_playingID);
      else if (in_errorCode == (AkMonitorErrorCode)50)
        this.HandleNodeNotAvailable(in_playingID);
      else
        this.HandleEventNotFound(in_playingID);
    }));
  }

  private void HandleEventNotFound(uint playingID)
  {
    if (playingID == 0U)
      return;
    string str;
    if (this._playingIDToBank.TryGetValue(playingID, out str))
    {
      HashSet<uint> uintSet;
      if (!string.IsNullOrEmpty(str) && this._bankPlayingIDs.TryGetValue(str, out uintSet))
      {
        uintSet.Remove(playingID);
        if (uintSet.Count == 0)
        {
          this.DecrementBankRefCount(str);
          if (this.GetBankRefCount(str) == 0)
            this.UpdateBankUsageTime(str);
        }
      }
      this._playingIDToBank.Remove(playingID);
    }
    this._playingEventNames.Remove(playingID);
  }

  private void HandleNodeNotAvailable(uint playingID)
  {
    string eventName;
    if (playingID == 0U || !this._playingEventNames.TryGetValue(playingID, out eventName))
      return;
    string bankForEvent = this.DetermineBankForEvent(eventName);
    if (!string.IsNullOrEmpty(bankForEvent))
      this.DecrementBankRefCount(bankForEvent);
    this._playingEventNames.Remove(playingID);
    this._playingIDToBank.Remove(playingID);
  }

  public UniTask<uint> PlayVoice(
    string eventName,
    GameObject gameObj = null,
    AudioCtrl.EventCallback cb = null,
    bool fromStop = false)
  {
    if (string.IsNullOrEmpty(eventName))
      return UniTask.FromResult<uint>(0U);
    if ((UnityEngine.Object) gameObj == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.mGlobalObject == (UnityEngine.Object) null)
        return UniTask.FromResult<uint>(0U);
      gameObj = this.mGlobalObject;
    }
    return cb != null ? UniTask.FromResult<uint>(this.PlayEvent(eventName, gameObj, cb)) : UniTask.FromResult<uint>(this.PlayEvent(eventName, gameObj, fromStop: fromStop));
  }

  public AKRESULT StopVoice(string eventName, GameObject gameObj = null, int transitionDuration = 200)
  {
    if (string.IsNullOrEmpty(eventName))
      return (AKRESULT) 2;
    transitionDuration = Mathf.Clamp(transitionDuration, 0, 10000);
    if ((UnityEngine.Object) gameObj == (UnityEngine.Object) null)
      gameObj = this.mGlobalObject;
    return AkSoundEngine.ExecuteActionOnEvent(eventName, (AkActionOnEventType) 0, gameObj, transitionDuration, (AkCurveInterpolation) 4);
  }

  public AKRESULT SetRTPC(string name, float value) => AkSoundEngine.SetRTPCValue(name, value);

  public AKRESULT SetSwitch(string switchGroup, string switchState, GameObject gameObj = null)
  {
    if (string.IsNullOrEmpty(switchGroup) || string.IsNullOrEmpty(switchState))
    {
      Debug.LogError((object) "没有传Switch参数");
      return (AKRESULT) 2;
    }
    if ((UnityEngine.Object) gameObj == (UnityEngine.Object) null)
      gameObj = this.mGlobalObject;
    return AkSoundEngine.SetSwitch(switchGroup, switchState, gameObj);
  }

  public AKRESULT SetState(string stateGroup, string state)
  {
    return !string.IsNullOrEmpty(stateGroup) && !string.IsNullOrEmpty(state) ? AkSoundEngine.SetState(stateGroup, state) : (AKRESULT) 0;
  }

  public bool LoadBank(string bankName)
  {
    AudioBankLoad bankManager = this._bankManager;
    return bankManager != null && bankManager.LoadBank(bankName);
  }

  public bool UnloadBank(string bankName, bool forceUnload = false)
  {
    AudioBankLoad bankManager = this._bankManager;
    return bankManager != null && bankManager.UnloadBank(bankName, forceUnload);
  }

  public bool IsBankLoaded(string bankName)
  {
    AudioBankLoad bankManager = this._bankManager;
    return bankManager != null && bankManager.IsBankLoaded(bankName);
  }

  public int GetBankRefCount(string bankName)
  {
    AudioBankLoad bankManager = this._bankManager;
    return bankManager == null ? 0 : bankManager.GetBankRefCount(bankName);
  }

  private int DecrementBankRefCount(string bankName)
  {
    return this._bankManager.DecrementBankRefCount(bankName);
  }

  private void UpdateBankUsageTime(string bankName)
  {
    this._bankManager.UpdateBankUsageTime(bankName);
  }

  public void AddDefaultAudioListener(GameObject gameObj)
  {
    if (!((UnityEngine.Object) gameObj != (UnityEngine.Object) null))
      return;
    gameObj.SafeAddComponent<AkAudioListener>().isDefaultListener = true;
  }

  public bool CanPlay() => this._cachedMainVolume <= 0;

  public void SetAmbVolume(float volume)
  {
    volume = Mathf.Clamp(volume, 0.0f, 100f);
    AkSoundEngine.SetRTPCValue(AudioManager.VolumeParam.AmbVolume, volume);
  }

  public void SetMainVolume(int volume)
  {
    volume = Mathf.Clamp(volume, 0, 100);
    this._cachedMainVolume = volume;
    AkSoundEngine.SetRTPCValue(AudioManager.VolumeParam.MainVolume, (float) volume);
  }

  public void SetSfxVolume(int volume)
  {
    volume = Mathf.Clamp(volume, 0, 100);
    AkSoundEngine.SetRTPCValue(AudioManager.VolumeParam.SfxVolume, (float) volume);
  }

  public void SetMusicVolume(int volume)
  {
    volume = Mathf.Clamp(volume, 0, 100);
    AkSoundEngine.SetRTPCValue(AudioManager.VolumeParam.MusicVolume, (float) volume);
  }

  public void SetVoiceVolume(int volume)
  {
    volume = Mathf.Clamp(volume, 0, 100);
    AkSoundEngine.SetRTPCValue(AudioManager.VolumeParam.voiceVolume, (float) volume);
  }

  public void SetUIVolume(int volume)
  {
    volume = Mathf.Clamp(volume, 0, 100);
    AkSoundEngine.SetRTPCValue(AudioManager.VolumeParam.UIVolume, (float) volume);
  }

  public void SetCutsceneVolume(int volume)
  {
  }

  public void AudioPause()
  {
    int num = (int) AkSoundEngine.PostEvent("Stop_Sound", this.mGlobalObject);
    AkSoundEngine.Suspend();
  }

  public void AudioResume() => AkSoundEngine.WakeupFromSuspend();

  public void InteractableAudioPause()
  {
    MonoSingleton<RoomBaseVoiceTrigger>.Instance.PauseVoiceVoice();
    IReadOnlyList<EntityUnit> allUnit = Singleton<EntityManager>.instance.GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<EntityUnit>) allUnit).Count; ++index)
    {
      if ((bool) (UnityEngine.Object) allUnit[index].beObject && (bool) (UnityEngine.Object) allUnit[index].beObject.gameObject)
        this.PlayVoice("Pause_interactable", allUnit[index].beObject.gameObject);
    }
    Singleton<InteractiveManager>.instance.PauseVoice();
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null || !(bool) (UnityEngine.Object) character.beObject)
      return;
    this.PlayVoice("Pause_player", character.beObject.gameObject);
  }

  public void InteractableAudioResume()
  {
    MonoSingleton<RoomBaseVoiceTrigger>.Instance.ResumeVoiceVoice();
    IReadOnlyList<EntityUnit> allUnit = Singleton<EntityManager>.instance.GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<EntityUnit>) allUnit).Count; ++index)
    {
      if ((bool) (UnityEngine.Object) allUnit[index].beObject && (bool) (UnityEngine.Object) allUnit[index].beObject.gameObject)
        this.PlayVoice("Resume_interactable", allUnit[index].beObject.gameObject);
    }
    Singleton<InteractiveManager>.instance.ResumeVoice();
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null || !(bool) (UnityEngine.Object) character.beObject)
      return;
    this.PlayVoice("Resume_player", character.beObject.gameObject);
  }

  public void InteractableAudioStop()
  {
    MonoSingleton<RoomBaseVoiceTrigger>.Instance.StopVoiceVoice();
    IReadOnlyList<EntityUnit> allUnit = Singleton<EntityManager>.instance.GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<EntityUnit>) allUnit).Count; ++index)
    {
      if ((bool) (UnityEngine.Object) allUnit[index].beObject && (bool) (UnityEngine.Object) allUnit[index].beObject.gameObject)
        this.PlayVoice("Stop_interactable", allUnit[index].beObject.gameObject, fromStop: true);
    }
    Singleton<InteractiveManager>.instance.StopVoice();
  }

  public void PauseEnemyVoice()
  {
    int num = (int) AkSoundEngine.PostEvent("LowPass_Filter_Set_sfx", (GameObject) null, 1U, new AkCallbackManager.EventCallback(this.Callback), (object) null);
  }

  public void ResumeEnemyVoice()
  {
    int num = (int) AkSoundEngine.PostEvent("LowPass_Filter_Reset_sfx", (GameObject) null, 1U, new AkCallbackManager.EventCallback(this.Callback), (object) null);
  }

  public void DialogueAudioPause() => this.PlayVoice("Pause_Fungus");

  public void DialogueAudioResume() => this.PlayVoice("Resume_Fungus");

  public void PostEvents(GameObject obj, Event[] events)
  {
    if (!AkSoundEngine.IsInitialized() || events == null)
      return;
    for (int index = 0; index < events.Length; ++index)
    {
      int num = (int) events[index].Post(obj);
    }
  }

  public void CloseEngine() => AkSoundEngine.Term();

  public async UniTask<uint> PlayBGM(int resID)
  {
    AudioResAsset dataAsync = await Singleton<AudioManager>.GetInstance().GetDataAsync(resID);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return 0;
    string config = dataAsync.GetConfig();
    if (config.StringIsNull())
      return 0;
    (string str1, string str2) = dataAsync.GetState(0);
    AkSoundEngine.SetState(str1, "None");
    AkSoundEngine.SetState(str1, str2);
    return await this.PlayBGM(config);
  }

  public UniTask<uint> PlayBGM(string eventName)
  {
    if (!this.CheckAndLoadBank(eventName))
      return UniTask.FromResult<uint>(0U);
    uint num = 0;
    if (!string.IsNullOrEmpty(eventName) && !this.bgmPlaying)
    {
      num = AkSoundEngine.PostEvent(eventName, this.mMusicEmitter);
      this.bgmPlaying = true;
    }
    return UniTask.FromResult<uint>(num);
  }

  public void StopBGM()
  {
    this.bgmPlaying = false;
    this.PlayVoice("Stop_bgm", this.mMusicEmitter, fromStop: true);
  }

  public void PauseBGM() => this.PlayVoice("Pause_bgm", this.mMusicEmitter);

  public void ResumeBGM() => this.PlayVoice("Resume_bgm", this.mMusicEmitter);

  public async UniTask<uint> PlayAMB(string _event)
  {
    return _event.StringIsNull() ? 0U : await this.PlayVoice(_event, this.mMusicEmitter);
  }

  public async UniTask<uint> PlayAMB(int resID)
  {
    if (resID == 0)
      return 0;
    this.StopAMB();
    return await this.PlayVoice(resID, this.mMusicEmitter);
  }

  public void StopAMB()
  {
    if ((UnityEngine.Object) this.mMusicEmitter != (UnityEngine.Object) null)
      this.PlayVoice("Stop_amb", this.mMusicEmitter);
    else
      this.PlayVoice("Stop_amb");
  }

  public void RoomAudioPause()
  {
    int num1 = (int) AkSoundEngine.PostEvent("Pause_amb", this.mGlobalObject);
    int num2 = (int) AkSoundEngine.PostEvent("Pause_bgm", this.mMusicEmitter);
  }

  public void RoomAudioResume()
  {
    int num1 = (int) AkSoundEngine.PostEvent("Resume_amb", this.mGlobalObject);
    int num2 = (int) AkSoundEngine.PostEvent("Resume_bgm", this.mMusicEmitter);
  }

  public void PlayLPF() => this.PlayVoice("Music_LPF_set", this.mMusicEmitter);

  public void StopLPF() => this.PlayVoice("Music_LPF_reset", this.mMusicEmitter);

  public async UniTask<uint> PlayFungusBGM(
    string stateValue,
    AudioCtrl.EventCallback cb = null,
    Action<string> eventNameCbFun = null)
  {
    AudioResAsset dataAsync = await this.GetDataAsync(61257000);
    if ((UnityEngine.Object) dataAsync == (UnityEngine.Object) null)
      return 0;
    string config = dataAsync.GetConfig();
    if (config.StringIsNull())
      return 0;
    Action<string> action = eventNameCbFun;
    if (action != null)
      action(config);
    AkSoundEngine.SetState("ink_music", stateValue);
    if (!this.CheckAndLoadBank(config))
      return 0;
    uint num = 0;
    if (!string.IsNullOrEmpty(config) && !this.inkPlaying)
    {
      num = AkSoundEngine.PostEvent(config, this.mMusicEmitter);
      this.inkPlaying = true;
    }
    return num;
  }

  public void StopInkBGM()
  {
    this.inkPlaying = false;
    this.PlayVoice("Stop_InkBgm", this.mMusicEmitter);
  }

  public void PauseInkBGM() => this.PlayVoice("Pause_InkBgm", this.mMusicEmitter);

  public void ResumeInkBGM() => this.PlayVoice("Resume_InkBgm", this.mMusicEmitter);

  public void StopTimelineBGM()
  {
    this.PlayVoice("Stop_TimelineTalk", this.mMusicEmitter);
    this.PlayVoice("Stop_RealTimeCutscene", this.mMusicEmitter);
  }

  public void StopTimelineBGM(GameObject obj)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
      return;
    this.PlayVoice("Stop_TimelineTalk", obj);
    this.PlayVoice("Stop_RealTimeCutscene", obj);
  }

  public void CutsceneAudioPause(int cutsceneID)
  {
    if (cutsceneID == 0)
      return;
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    bool flag = !((IEnumerable<int>) levelSht.BattleCutscenes).Where<int>((Func<int, int, bool>) ((t, i) => t == cutsceneID && i < levelSht.IsBattleCutsceneContinueBGM.Length && levelSht.IsBattleCutsceneContinueBGM[i] != 0)).Any<int>();
    if (((IEnumerable<int>) levelSht.EndCutscene).Where<int>((Func<int, int, bool>) ((t, i) => t == cutsceneID && i < levelSht.IsEndCutsceneContinueBGM.Length && levelSht.IsEndCutsceneContinueBGM[i] != 0)).Any<int>())
      flag = false;
    if (!flag)
      return;
    this.InteractableAudioPause();
    this.RoomAudioPause();
  }

  private class PlayingEventInfo : IReference
  {
    public string EventName;
    public string BankName;
    public AudioCtrl.EventCallback Callback;

    public void Clear()
    {
      this.EventName = (string) null;
      this.BankName = (string) null;
      this.Callback = (AudioCtrl.EventCallback) null;
    }
  }

  public struct VoiceInfo
  {
    public int resID;
    public int beUnitID;
    public GameObject gameObject;
    public int index;
    public AudioCtrl.EventCallback cb;
    public Action<string> eventNameCbFun;
    public int dynamicsID;
    public BeUnit beUnit;
    public bool fromStop;
  }

  public struct AudioKey(int resID, int beUnitID, int index, int dynamicsID) : 
    IEquatable<AudioManager.AudioKey>
  {
    public int ResID = resID;
    public int BeUnitID = beUnitID;
    public int Index = index;
    public int DynamicsID = dynamicsID;

    public override int GetHashCode()
    {
      return (((17 * 31 /*0x1F*/ + this.ResID.GetHashCode()) * 31 /*0x1F*/ + this.BeUnitID.GetHashCode()) * 31 /*0x1F*/ + this.Index.GetHashCode()) * 31 /*0x1F*/ + this.DynamicsID.GetHashCode();
    }

    public override bool Equals(object obj)
    {
      return obj is AudioManager.AudioKey other && this.Equals(other);
    }

    public bool Equals(AudioManager.AudioKey other)
    {
      return this.ResID == other.ResID && this.BeUnitID == other.BeUnitID && this.Index == other.Index && this.DynamicsID == other.DynamicsID;
    }
  }

  public struct CachedAudioData(
    string stateGroup,
    string stateValue,
    string audioEventName,
    string dynamicsID)
  {
    public string StateGroup = stateGroup;
    public string StateValue = stateValue;
    public string AudioEventName = audioEventName;
    public string DynamicsID = dynamicsID;
  }

  [StructLayout(LayoutKind.Sequential, Size = 1)]
  public struct VolumeParam
  {
    public static string AmbVolume = "amb";
    public static string MainVolume = "main";
    public static string MusicVolume = "music";
    public static string SfxVolume = "sfx";
    public static string voiceVolume = "voice";
    public static string CutsceneVolume = "cutscene";
    public static string UIVolume = "ui";
  }
}
