// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AudioBankLoad
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AudioBankLoad : IReference
{
  private const float BANK_UNLOAD_TIMEOUT = 10f;
  private static readonly HashSet<string> CommonBanks = new HashSet<string>()
  {
    "normal_sound",
    "hitenemy",
    "hitground"
  };
  private readonly HashSet<string> _loadedBanks = new HashSet<string>();
  private readonly Dictionary<string, int> _bankRefCounts = new Dictionary<string, int>();
  private readonly Dictionary<string, float> _bankLastUsedTime = new Dictionary<string, float>();
  private float _autoUnloadCheckInterval = 1f;
  private float _lastAutoUnloadCheckTime;
  private WwiseEventBankMapping _eventBankMapping;

  public bool EnableDynamicBankLoading { get; set; } = true;

  public bool EnableAutoBankUnloading { get; set; } = true;

  public bool EnableDebugLog { get; set; } = true;

  public float AutoUnloadCheckInterval
  {
    get => this._autoUnloadCheckInterval;
    set => this._autoUnloadCheckInterval = Mathf.Max(0.1f, value);
  }

  public void Initialize() => this.LoadEventBankMapping();

  public void LoadBankOnEnter()
  {
    if (!this.EnableDynamicBankLoading)
    {
      this.LoadBasicBanks();
    }
    else
    {
      this.LoadBank("normal_sound");
      this.LoadBank("hitcharacter");
      this.LoadBank("hitenemy");
      this.LoadBank("hitground");
    }
  }

  public void Clear()
  {
    foreach (string bankName in new List<string>((IEnumerable<string>) this._loadedBanks))
      this.UnloadBankForce(bankName);
    this._loadedBanks.Clear();
    this._bankRefCounts.Clear();
    this._bankLastUsedTime.Clear();
    this._eventBankMapping = (WwiseEventBankMapping) null;
  }

  public bool LoadBank(string bankName)
  {
    if (string.IsNullOrEmpty(bankName))
      return false;
    this.UpdateBankUsageTime(bankName);
    if (this.IsBankLoaded(bankName))
    {
      this.IncrementBankRefCount(bankName);
      return true;
    }
    uint num;
    AKRESULT akresult = AkSoundEngine.LoadBank(bankName, out num);
    if (akresult == (AKRESULT)1)
    {
      this._loadedBanks.Add(bankName);
      this.IncrementBankRefCount(bankName);
      return true;
    }
    this.LogError($"Failed to load bank {bankName}: {akresult}");
    return false;
  }

  public bool UnloadBank(string bankName, bool forceUnload = false)
  {
    return !string.IsNullOrEmpty(bankName) && (!this.IsCommonBank(bankName) || forceUnload) && this.DecrementBankRefCount(bankName) <= 0 | forceUnload && this.UnloadBankInternal(bankName, forceUnload);
  }

  public bool UnloadBankForce(string bankName) => this.UnloadBank(bankName, true);

  public string LoadBankForEvent(string eventName)
  {
    string bankForEvent = this.DetermineBankForEvent(eventName);
    if (!string.IsNullOrEmpty(bankForEvent))
      this.LoadBank(bankForEvent);
    return bankForEvent;
  }

  public void UnloadBankForEvent(string eventName)
  {
    string bankForEvent = this.DetermineBankForEvent(eventName);
    if (string.IsNullOrEmpty(bankForEvent))
      return;
    this.UnloadBank(bankForEvent);
  }

  public bool IsBankLoaded(string bankName)
  {
    return !string.IsNullOrEmpty(bankName) && this._loadedBanks.Contains(bankName);
  }

  public int GetBankRefCount(string bankName)
  {
    int num;
    return string.IsNullOrEmpty(bankName) || !this._bankRefCounts.TryGetValue(bankName, out num) ? 0 : num;
  }

  public void Update()
  {
    if (!this.EnableAutoBankUnloading)
      return;
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    if ((double) realtimeSinceStartup - (double) this._lastAutoUnloadCheckTime < (double) this._autoUnloadCheckInterval)
      return;
    this.CheckAndUnloadUnusedBanks();
    this._lastAutoUnloadCheckTime = realtimeSinceStartup;
  }

  public string GetBankStats()
  {
    string bankStats = $"Loaded Banks: {this._loadedBanks.Count}\n";
    foreach (string loadedBank in this._loadedBanks)
    {
      int bankRefCount = this.GetBankRefCount(loadedBank);
      float num;
      string str = this._bankLastUsedTime.TryGetValue(loadedBank, out num) ? num.ToString("F2") : "N/A";
      bankStats += $"  {loadedBank}: RefCount={bankRefCount}, LastUsed={str}\n";
    }
    return bankStats;
  }

  private void LoadBasicBanks()
  {
    this.LoadBank("normal_sound");
    this.LoadBank("bgm");
    this.LoadBank("amb");
    this.LoadBank("ui_common");
    this.LoadBank("ui_outside");
    this.LoadBank("main_voc");
    this.LoadBank("enemy_voc");
    this.LoadBank("Fungus_stream");
    this.LoadBank("hitcharacter");
    this.LoadBank("hitenemy");
    this.LoadBank("hitground");
  }

  private bool IsCommonBank(string bankName) => AudioBankLoad.CommonBanks.Contains(bankName);

  private bool IsBasicBank(string bankName)
  {
    return bankName == "normal_sound" || bankName == "bgm" || bankName == "amb" || bankName == "ui_common" || bankName == "ui_outside" || bankName == "main_voc" || bankName == "enemy_voc" || bankName == "Fungus_stream";
  }

  private bool UnloadBankInternal(string bankName, bool forceUnload)
  {
    if (!this.IsBankLoaded(bankName))
      return false;
    AKRESULT akresult = AkSoundEngine.UnloadBank(bankName, IntPtr.Zero);
    if (akresult == (AKRESULT)1)
    {
      this._loadedBanks.Remove(bankName);
      this._bankLastUsedTime.Remove(bankName);
      if (forceUnload)
        this._bankRefCounts[bankName] = 0;
      return true;
    }
    this.LogError($"Failed to unload bank {bankName}: {akresult}");
    return false;
  }

  private void IncrementBankRefCount(string bankName)
  {
    if (string.IsNullOrEmpty(bankName))
      return;
    int num;
    if (this._bankRefCounts.TryGetValue(bankName, out num))
      this._bankRefCounts[bankName] = num + 1;
    else
      this._bankRefCounts[bankName] = 1;
  }

  public int DecrementBankRefCount(string bankName)
  {
    int num1;
    if (string.IsNullOrEmpty(bankName) || !this._bankRefCounts.TryGetValue(bankName, out num1))
      return 0;
    int num2 = Mathf.Max(0, num1 - 1);
    this._bankRefCounts[bankName] = num2;
    return num2;
  }

  public void UpdateBankUsageTime(string bankName)
  {
    if (string.IsNullOrEmpty(bankName))
      return;
    this._bankLastUsedTime[bankName] = Time.realtimeSinceStartup;
  }

  public string DetermineBankForEvent(string eventName)
  {
    if (string.IsNullOrEmpty(eventName))
      return "normal_sound";
    return !((UnityEngine.Object) this._eventBankMapping != (UnityEngine.Object) null) ? this.GetBankNameByEventPrefix(eventName) : this._eventBankMapping.GetBankName(eventName);
  }

  private string GetBankNameByEventPrefix(string eventName)
  {
    if (eventName.StartsWith("Play_BGM_"))
      return "bgm";
    if (eventName.StartsWith("Play_AMB_"))
      return "amb";
    if (eventName.StartsWith("Play_UI_"))
      return "ui_common";
    if (eventName.StartsWith("Play_VOC_"))
      return "main_voc";
    if (eventName.StartsWith("Play_Enemy_"))
      return "enemy_voc";
    return eventName.StartsWith("Play_Fungus_") ? "Fungus_stream" : "normal_sound";
  }

  private void CheckAndUnloadUnusedBanks()
  {
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    List<string> stringList = new List<string>();
    foreach (KeyValuePair<string, float> keyValuePair in this._bankLastUsedTime)
    {
      string key = keyValuePair.Key;
      float num = keyValuePair.Value;
      if (!this.IsCommonBank(key) && (double) realtimeSinceStartup - (double) num > 10.0 && this.GetBankRefCount(key) <= 0)
        stringList.Add(key);
    }
    foreach (string bankName in stringList)
      this.UnloadBankInternal(bankName, false);
  }

  private void LoadEventBankMapping()
  {
    this._eventBankMapping = ResourceManager.LoadAssetSync<WwiseEventBankMapping>("Assets/ABResources/Data/Audio/WwiseEventBankMapping.asset");
    int num = (UnityEngine.Object) this._eventBankMapping == (UnityEngine.Object) null ? 1 : 0;
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  private void LogDebug(string message)
  {
    int num = this.EnableDebugLog ? 1 : 0;
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  private void LogWarning(string message)
  {
  }

  private void LogError(string message) => LogManager.LogError("[AudioBankLoad] " + message);

  public static class BankNames
  {
    public const string CommonBank = "normal_sound";
    public const string BgmBank = "bgm";
    public const string AmbBank = "amb";
    public const string UICommonBank = "ui_common";
    public const string UIOutsideBank = "ui_outside";
    public const string MainVocBank = "main_voc";
    public const string EnemyVocBank = "enemy_voc";
    public const string FungusStreamBank = "Fungus_stream";
    public const string HitCharacterBank = "hitcharacter";
    public const string HitEnemyBank = "hitenemy";
    public const string HitGroundBank = "hitground";
  }
}
