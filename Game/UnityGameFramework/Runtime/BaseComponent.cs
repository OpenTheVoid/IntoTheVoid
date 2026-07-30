// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.BaseComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Localization;
using GameFramework.Resource;
using System;
using System.Collections;
using UnityEngine;

using Version = GameFramework.Version;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Base")]
[DefaultExecutionOrder(-500)]
public sealed class BaseComponent : GameFrameworkComponent
{
  private const int DefaultDpi = 96 /*0x60*/;
  private float m_GameSpeedBeforePause = 1f;
  [SerializeField]
  private bool m_EditorResourceMode = true;
  [SerializeField]
  private LanguageEnum mEditorLanguageEnum;
  [SerializeField]
  private string m_TextHelperTypeName = "UnityGameFramework.Runtime.DefaultTextHelper";
  [SerializeField]
  private string m_VersionHelperTypeName = "UnityGameFramework.Runtime.DefaultVersionHelper";
  [SerializeField]
  private string m_LogHelperTypeName = "UnityGameFramework.Runtime.DefaultLogHelper";
  [SerializeField]
  private string m_CompressionHelperTypeName = "UnityGameFramework.Runtime.DefaultCompressionHelper";
  [SerializeField]
  private string m_JsonHelperTypeName = "UnityGameFramework.Runtime.DefaultJsonHelper";
  [SerializeField]
  private int m_FrameRate = 30;
  [SerializeField]
  private float m_GameSpeed = 1f;
  [SerializeField]
  private bool m_RunInBackground = true;
  [SerializeField]
  private bool m_NeverSleep = true;
  private float _lastLowMemoryCallTime;
  private bool m_IsHandlingLowMemory;
  private static float m_LowMemoryCooldownSeconds = 10f;

  public bool EditorResourceMode
  {
    get => this.m_EditorResourceMode;
    set => this.m_EditorResourceMode = value;
  }

  public LanguageEnum EditorLanguageEnum
  {
    get => this.mEditorLanguageEnum;
    set => this.mEditorLanguageEnum = value;
  }

  public IResourceManager EditorResourceHelper { get; set; }

  public int FrameRate
  {
    get => this.m_FrameRate;
    set => Application.targetFrameRate = this.m_FrameRate = value;
  }

  public float GameSpeed
  {
    get => this.m_GameSpeed;
    set => Time.timeScale = this.m_GameSpeed = (double) value >= 0.0 ? value : 0.0f;
  }

  public bool IsGamePaused => (double) this.m_GameSpeed <= 0.0;

  public bool IsNormalGameSpeed => (double) this.m_GameSpeed == 1.0;

  public bool RunInBackground
  {
    get => this.m_RunInBackground;
    set => Application.runInBackground = this.m_RunInBackground = value;
  }

  public bool NeverSleep
  {
    get => this.m_NeverSleep;
    set
    {
      this.m_NeverSleep = value;
      Screen.sleepTimeout = value ? -1 : -2;
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this.InitTextHelper();
    this.InitVersionHelper();
    this.InitLogHelper();
    this.InitCompressionHelper();
    this.InitJsonHelper();
    Utility.Converter.ScreenDpi = Screen.dpi;
    if ((double) Utility.Converter.ScreenDpi <= 0.0)
      Utility.Converter.ScreenDpi = 96f;
    this.m_EditorResourceMode &= Application.isEditor;
    int num = this.m_EditorResourceMode ? 1 : 0;
    Application.targetFrameRate = this.m_FrameRate;
    Time.timeScale = this.m_GameSpeed;
    Application.runInBackground = this.m_RunInBackground;
    Screen.sleepTimeout = this.m_NeverSleep ? -1 : -2;
    Application.lowMemory += new Application.LowMemoryCallback(this.OnLowMemory);
  }

  private void Start()
  {
  }

  private void Update() => GameFrameworkEntry.Update(Time.deltaTime, Time.unscaledDeltaTime);

  private void OnApplicationQuit()
  {
    Application.lowMemory -= new Application.LowMemoryCallback(this.OnLowMemory);
    this.StopAllCoroutines();
  }

  private void OnDestroy()
  {
  }

  public void PauseGame()
  {
    if (this.IsGamePaused)
      return;
    this.m_GameSpeedBeforePause = this.GameSpeed;
    this.GameSpeed = 0.0f;
  }

  public void ResumeGame()
  {
    if (!this.IsGamePaused)
      return;
    this.GameSpeed = this.m_GameSpeedBeforePause;
  }

  public void ResetNormalGameSpeed()
  {
    if (this.IsNormalGameSpeed)
      return;
    this.GameSpeed = 1f;
  }

  internal void Shutdown() => UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);

  private void InitTextHelper()
  {
    if (string.IsNullOrEmpty(this.m_TextHelperTypeName))
      return;
    System.Type type = Utility.Assembly.GetType(this.m_TextHelperTypeName);
    if (type == (System.Type) null)
    {
      Log.Error<string>("Can not find text helper type '{0}'.", this.m_TextHelperTypeName);
    }
    else
    {
      GameFramework.Utility.Text.ITextHelper instance =  (GameFramework.Utility.Text.ITextHelper) Activator.CreateInstance(type);
      if (instance == null)
        Log.Error<string>("Can not create text helper instance '{0}'.", this.m_TextHelperTypeName);
      else
        GameFramework.Utility.Text.SetTextHelper(instance);
    }
  }

  private void InitVersionHelper()
  {
    if (string.IsNullOrEmpty(this.m_VersionHelperTypeName))
      return;
    System.Type type = Utility.Assembly.GetType(this.m_VersionHelperTypeName);
    Version.SetVersionHelper((!(type == (System.Type) null) ? (Version.IVersionHelper) Activator.CreateInstance(type) : throw new GameFrameworkException (GameFramework.Utility.Text.Format<string>("Can not find version helper type '{0}'.", this.m_VersionHelperTypeName))) ?? throw new GameFrameworkException (GameFramework.Utility.Text.Format<string>("Can not create version helper instance '{0}'.", this.m_VersionHelperTypeName)));
  }

  private void InitLogHelper()
  {
    if (string.IsNullOrEmpty(this.m_LogHelperTypeName))
      return;
    System.Type type = Utility.Assembly.GetType(this.m_LogHelperTypeName);
    GameFrameworkLog.SetLogHelper((!(type == (System.Type) null) ? (GameFrameworkLog.ILogHelper) Activator.CreateInstance(type) : throw new GameFrameworkException (GameFramework.Utility.Text.Format<string>("Can not find log helper type '{0}'.", this.m_LogHelperTypeName))) ?? throw new GameFrameworkException (GameFramework.Utility.Text.Format<string>("Can not create log helper instance '{0}'.", this.m_LogHelperTypeName)));
  }

  private void InitCompressionHelper()
  {
    if (string.IsNullOrEmpty(this.m_CompressionHelperTypeName))
      return;
    System.Type type = Utility.Assembly.GetType(this.m_CompressionHelperTypeName);
    if (type == (System.Type) null)
    {
      Log.Error<string>("Can not find compression helper type '{0}'.", this.m_CompressionHelperTypeName);
    }
    else
    {
      Utility.Compression.ICompressionHelper instance = (Utility.Compression.ICompressionHelper) Activator.CreateInstance(type);
      if (instance == null)
        Log.Error<string>("Can not create compression helper instance '{0}'.", this.m_CompressionHelperTypeName);
      else
        Utility.Compression.SetCompressionHelper(instance);
    }
  }

  private void InitJsonHelper()
  {
    if (string.IsNullOrEmpty(this.m_JsonHelperTypeName))
      return;
    System.Type type = Utility.Assembly.GetType(this.m_JsonHelperTypeName);
    if (type == (System.Type) null)
    {
      Log.Error<string>("Can not find JSON helper type '{0}'.", this.m_JsonHelperTypeName);
    }
    else
    {
      GameFramework.Utility.Json.IJsonHelper instance = (Utility.Json.IJsonHelper) Activator.CreateInstance(type);
      if (instance == null)
        Log.Error<string>("Can not create JSON helper instance '{0}'.", this.m_JsonHelperTypeName);
      else
        GameFramework.Utility.Json.SetJsonHelper(instance);
    }
  }

  private void OnLowMemory()
  {
    if ((double) Time.realtimeSinceStartup - (double) this._lastLowMemoryCallTime < (double) BaseComponent.m_LowMemoryCooldownSeconds)
      return;
    this._lastLowMemoryCallTime = Time.realtimeSinceStartup;
    if (this.m_IsHandlingLowMemory)
      return;
    this.StartCoroutine(this.HandleLowMemory());
  }

  private IEnumerator HandleLowMemory()
  {
    this.m_IsHandlingLowMemory = true;
    yield return (object) null;
    double realtimeSinceStartup = (double) Time.realtimeSinceStartup;
    ObjectPoolComponent component1 = GameEntry.GetComponent<ObjectPoolComponent>();
    if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
    {
      try
      {
        component1.ReleaseAllUnused();
      }
      catch (Exception ex)
      {
      }
    }
    ResourceComponent component2 = GameEntry.GetComponent<ResourceComponent>();
    if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
    {
      try
      {
        component2.ForceUnloadUnusedAssets(true);
      }
      catch (Exception ex)
      {
      }
    }
    this.m_IsHandlingLowMemory = false;
  }
}
