// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DebuggerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Debugger;
using GameFramework.Network;
using GameFramework.ObjectPool;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

using Version = GameFramework.Version;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Debugger")]
public sealed class DebuggerComponent : GameFrameworkComponent
{
  internal static readonly Rect DefaultIconRect = new Rect(10f, 10f, 60f, 60f);
  internal static readonly Rect DefaultWindowRect = new Rect(10f, 10f, 640f, 480f);
  internal static readonly float DefaultWindowScale = 1f;
  private static readonly TextEditor s_TextEditor = new TextEditor();
  private IDebuggerManager m_DebuggerManager;
  private Rect m_DragRect = new Rect(0.0f, 0.0f, float.MaxValue, 25f);
  private Rect m_IconRect = DebuggerComponent.DefaultIconRect;
  private Rect m_WindowRect = DebuggerComponent.DefaultWindowRect;
  private float m_WindowScale = DebuggerComponent.DefaultWindowScale;
  [SerializeField]
  private GUISkin m_Skin;
  [SerializeField]
  private DebuggerActiveWindowType m_ActiveWindow;
  [SerializeField]
  private bool m_ShowFullWindow;
  [SerializeField]
  private DebuggerComponent.ConsoleWindow m_ConsoleWindow = new DebuggerComponent.ConsoleWindow();
  private DebuggerComponent.SystemInformationWindow m_SystemInformationWindow = new DebuggerComponent.SystemInformationWindow();
  private DebuggerComponent.EnvironmentInformationWindow m_EnvironmentInformationWindow = new DebuggerComponent.EnvironmentInformationWindow();
  private DebuggerComponent.ScreenInformationWindow m_ScreenInformationWindow = new DebuggerComponent.ScreenInformationWindow();
  private DebuggerComponent.GraphicsInformationWindow m_GraphicsInformationWindow = new DebuggerComponent.GraphicsInformationWindow();
  private DebuggerComponent.InputSummaryInformationWindow m_InputSummaryInformationWindow = new DebuggerComponent.InputSummaryInformationWindow();
  private DebuggerComponent.InputTouchInformationWindow m_InputTouchInformationWindow = new DebuggerComponent.InputTouchInformationWindow();
  private DebuggerComponent.InputLocationInformationWindow m_InputLocationInformationWindow = new DebuggerComponent.InputLocationInformationWindow();
  private DebuggerComponent.InputAccelerationInformationWindow m_InputAccelerationInformationWindow = new DebuggerComponent.InputAccelerationInformationWindow();
  private DebuggerComponent.InputGyroscopeInformationWindow m_InputGyroscopeInformationWindow = new DebuggerComponent.InputGyroscopeInformationWindow();
  private DebuggerComponent.InputCompassInformationWindow m_InputCompassInformationWindow = new DebuggerComponent.InputCompassInformationWindow();
  private DebuggerComponent.PathInformationWindow m_PathInformationWindow = new DebuggerComponent.PathInformationWindow();
  private DebuggerComponent.SceneInformationWindow m_SceneInformationWindow = new DebuggerComponent.SceneInformationWindow();
  private DebuggerComponent.TimeInformationWindow m_TimeInformationWindow = new DebuggerComponent.TimeInformationWindow();
  private DebuggerComponent.QualityInformationWindow m_QualityInformationWindow = new DebuggerComponent.QualityInformationWindow();
  private DebuggerComponent.ProfilerInformationWindow m_ProfilerInformationWindow = new DebuggerComponent.ProfilerInformationWindow();
  private DebuggerComponent.WebPlayerInformationWindow m_WebPlayerInformationWindow = new DebuggerComponent.WebPlayerInformationWindow();
  private DebuggerComponent.RuntimeMemorySummaryWindow m_RuntimeMemorySummaryWindow = new DebuggerComponent.RuntimeMemorySummaryWindow();
  private DebuggerComponent.RuntimeMemoryInformationWindow<UnityEngine.Object> m_RuntimeMemoryAllInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<UnityEngine.Object>();
  private DebuggerComponent.RuntimeMemoryInformationWindow<Texture> m_RuntimeMemoryTextureInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<Texture>();
  private DebuggerComponent.RuntimeMemoryInformationWindow<Mesh> m_RuntimeMemoryMeshInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<Mesh>();
  private DebuggerComponent.RuntimeMemoryInformationWindow<Material> m_RuntimeMemoryMaterialInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<Material>();
  private DebuggerComponent.RuntimeMemoryInformationWindow<Shader> m_RuntimeMemoryShaderInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<Shader>();
  private DebuggerComponent.RuntimeMemoryInformationWindow<AnimationClip> m_RuntimeMemoryAnimationClipInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<AnimationClip>();
  private DebuggerComponent.RuntimeMemoryInformationWindow<AudioClip> m_RuntimeMemoryAudioClipInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<AudioClip>();
  private DebuggerComponent.RuntimeMemoryInformationWindow<Font> m_RuntimeMemoryFontInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<Font>();
  private DebuggerComponent.RuntimeMemoryInformationWindow<TextAsset> m_RuntimeMemoryTextAssetInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<TextAsset>();
  private DebuggerComponent.RuntimeMemoryInformationWindow<ScriptableObject> m_RuntimeMemoryScriptableObjectInformationWindow = new DebuggerComponent.RuntimeMemoryInformationWindow<ScriptableObject>();
  private DebuggerComponent.ObjectPoolInformationWindow m_ObjectPoolInformationWindow = new DebuggerComponent.ObjectPoolInformationWindow();
  private DebuggerComponent.ReferencePoolInformationWindow m_ReferencePoolInformationWindow = new DebuggerComponent.ReferencePoolInformationWindow();
  private DebuggerComponent.NetworkInformationWindow m_NetworkInformationWindow = new DebuggerComponent.NetworkInformationWindow();
  private DebuggerComponent.SettingsWindow m_SettingsWindow = new DebuggerComponent.SettingsWindow();
  private DebuggerComponent.OperationsWindow m_OperationsWindow = new DebuggerComponent.OperationsWindow();
  private DebuggerComponent.FpsCounter m_FpsCounter;

  public bool ActiveWindow
  {
    get => this.m_DebuggerManager.ActiveWindow;
    set
    {
      this.m_DebuggerManager.ActiveWindow = value;
      this.enabled = value;
    }
  }

  public bool ShowFullWindow
  {
    get => this.m_ShowFullWindow;
    set => this.m_ShowFullWindow = value;
  }

  public Rect IconRect
  {
    get => this.m_IconRect;
    set => this.m_IconRect = value;
  }

  public Rect WindowRect
  {
    get => this.m_WindowRect;
    set => this.m_WindowRect = value;
  }

  public float WindowScale
  {
    get => this.m_WindowScale;
    set => this.m_WindowScale = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_DebuggerManager = GameFrameworkEntry.GetModule<IDebuggerManager>();
    if (this.m_DebuggerManager == null)
      Log.Fatal("Debugger manager is invalid.");
    else
      this.m_FpsCounter = new DebuggerComponent.FpsCounter(0.5f);
  }

  private void Start()
  {
    this.RegisterDebuggerWindow("Console", (IDebuggerWindow) this.m_ConsoleWindow);
    this.RegisterDebuggerWindow("Information/System", (IDebuggerWindow) this.m_SystemInformationWindow);
    this.RegisterDebuggerWindow("Information/Environment", (IDebuggerWindow) this.m_EnvironmentInformationWindow);
    this.RegisterDebuggerWindow("Information/Screen", (IDebuggerWindow) this.m_ScreenInformationWindow);
    this.RegisterDebuggerWindow("Information/Graphics", (IDebuggerWindow) this.m_GraphicsInformationWindow);
    this.RegisterDebuggerWindow("Information/Input/Summary", (IDebuggerWindow) this.m_InputSummaryInformationWindow);
    this.RegisterDebuggerWindow("Information/Input/Touch", (IDebuggerWindow) this.m_InputTouchInformationWindow);
    this.RegisterDebuggerWindow("Information/Input/Location", (IDebuggerWindow) this.m_InputLocationInformationWindow);
    this.RegisterDebuggerWindow("Information/Input/Acceleration", (IDebuggerWindow) this.m_InputAccelerationInformationWindow);
    this.RegisterDebuggerWindow("Information/Input/Gyroscope", (IDebuggerWindow) this.m_InputGyroscopeInformationWindow);
    this.RegisterDebuggerWindow("Information/Input/Compass", (IDebuggerWindow) this.m_InputCompassInformationWindow);
    this.RegisterDebuggerWindow("Information/Other/Scene", (IDebuggerWindow) this.m_SceneInformationWindow);
    this.RegisterDebuggerWindow("Information/Other/Path", (IDebuggerWindow) this.m_PathInformationWindow);
    this.RegisterDebuggerWindow("Information/Other/Time", (IDebuggerWindow) this.m_TimeInformationWindow);
    this.RegisterDebuggerWindow("Information/Other/Quality", (IDebuggerWindow) this.m_QualityInformationWindow);
    this.RegisterDebuggerWindow("Information/Other/Web Player", (IDebuggerWindow) this.m_WebPlayerInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Summary", (IDebuggerWindow) this.m_ProfilerInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/Summary", (IDebuggerWindow) this.m_RuntimeMemorySummaryWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/All", (IDebuggerWindow) this.m_RuntimeMemoryAllInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/Texture", (IDebuggerWindow) this.m_RuntimeMemoryTextureInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/Mesh", (IDebuggerWindow) this.m_RuntimeMemoryMeshInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/Material", (IDebuggerWindow) this.m_RuntimeMemoryMaterialInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/Shader", (IDebuggerWindow) this.m_RuntimeMemoryShaderInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/AnimationClip", (IDebuggerWindow) this.m_RuntimeMemoryAnimationClipInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/AudioClip", (IDebuggerWindow) this.m_RuntimeMemoryAudioClipInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/Font", (IDebuggerWindow) this.m_RuntimeMemoryFontInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/TextAsset", (IDebuggerWindow) this.m_RuntimeMemoryTextAssetInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Memory/ScriptableObject", (IDebuggerWindow) this.m_RuntimeMemoryScriptableObjectInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Object Pool", (IDebuggerWindow) this.m_ObjectPoolInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Reference Pool", (IDebuggerWindow) this.m_ReferencePoolInformationWindow);
    this.RegisterDebuggerWindow("Profiler/Network", (IDebuggerWindow) this.m_NetworkInformationWindow);
    this.RegisterDebuggerWindow("Other/Settings", (IDebuggerWindow) this.m_SettingsWindow);
    this.RegisterDebuggerWindow("Other/Operations", (IDebuggerWindow) this.m_OperationsWindow);
    switch (this.m_ActiveWindow)
    {
      case DebuggerActiveWindowType.AlwaysOpen:
        this.ActiveWindow = true;
        break;
      case DebuggerActiveWindowType.OnlyOpenWhenDevelopment:
        this.ActiveWindow = Debug.isDebugBuild;
        break;
      case DebuggerActiveWindowType.OnlyOpenInEditor:
        this.ActiveWindow = Application.isEditor;
        break;
      default:
        this.ActiveWindow = false;
        break;
    }
  }

  private void Update() => this.m_FpsCounter.Update(Time.deltaTime, Time.unscaledDeltaTime);

  private void OnGUI()
  {
    if (this.m_DebuggerManager == null || !this.m_DebuggerManager.ActiveWindow)
      return;
    GUISkin skin = GUI.skin;
    Matrix4x4 matrix = GUI.matrix;
    GUI.skin = this.m_Skin;
    GUI.matrix = Matrix4x4.Scale(new Vector3(this.m_WindowScale, this.m_WindowScale, 1f));
    if (this.m_ShowFullWindow)
      this.m_WindowRect = GUILayout.Window(0, this.m_WindowRect, new GUI.WindowFunction(this.DrawWindow), "<b>GAME FRAMEWORK DEBUGGER</b>", Array.Empty<GUILayoutOption>());
    else
      this.m_IconRect = GUILayout.Window(0, this.m_IconRect, new GUI.WindowFunction(this.DrawDebuggerWindowIcon), "<b>DEBUGGER</b>", Array.Empty<GUILayoutOption>());
    GUI.matrix = matrix;
    GUI.skin = skin;
  }

  public void RegisterDebuggerWindow(
    string path,
    IDebuggerWindow debuggerWindow,
    params object[] args)
  {
    this.m_DebuggerManager.RegisterDebuggerWindow(path, debuggerWindow, args);
  }

  public bool UnregisterDebuggerWindow(string path)
  {
    return this.m_DebuggerManager.UnregisterDebuggerWindow(path);
  }

  public IDebuggerWindow GetDebuggerWindow(string path)
  {
    return this.m_DebuggerManager.GetDebuggerWindow(path);
  }

  public bool SelectDebuggerWindow(string path)
  {
    return this.m_DebuggerManager.SelectDebuggerWindow(path);
  }

  public void ResetLayout()
  {
    this.IconRect = DebuggerComponent.DefaultIconRect;
    this.WindowRect = DebuggerComponent.DefaultWindowRect;
    this.WindowScale = DebuggerComponent.DefaultWindowScale;
  }

  public void GetRecentLogs(List<DebuggerComponent.LogNode> results)
  {
    this.m_ConsoleWindow.GetRecentLogs(results);
  }

  public void GetRecentLogs(List<DebuggerComponent.LogNode> results, int count)
  {
    this.m_ConsoleWindow.GetRecentLogs(results, count);
  }

  private void DrawWindow(int windowId)
  {
    GUI.DragWindow(this.m_DragRect);
    this.DrawDebuggerWindowGroup(this.m_DebuggerManager.DebuggerWindowRoot);
  }

  private void DrawDebuggerWindowGroup(IDebuggerWindowGroup debuggerWindowGroup)
  {
    if (debuggerWindowGroup == null)
      return;
    List<string> stringList = new List<string>();
    foreach (string debuggerWindowName in debuggerWindowGroup.GetDebuggerWindowNames())
      stringList.Add (GameFramework.Utility.Text.Format<string>("<b>{0}</b>", debuggerWindowName));
    if (debuggerWindowGroup == this.m_DebuggerManager.DebuggerWindowRoot)
      stringList.Add("<b>Close</b>");
    int num = GUILayout.Toolbar(debuggerWindowGroup.SelectedIndex, stringList.ToArray(), new GUILayoutOption[2]
    {
      GUILayout.Height(30f),
      GUILayout.MaxWidth((float) Screen.width)
    });
    if (num >= debuggerWindowGroup.DebuggerWindowCount)
    {
      this.m_ShowFullWindow = false;
    }
    else
    {
      if (debuggerWindowGroup.SelectedWindow == null)
        return;
      if (debuggerWindowGroup.SelectedIndex != num)
      {
        debuggerWindowGroup.SelectedWindow.OnLeave();
        debuggerWindowGroup.SelectedIndex = num;
        debuggerWindowGroup.SelectedWindow.OnEnter();
      }
      if (debuggerWindowGroup.SelectedWindow is IDebuggerWindowGroup selectedWindow)
        this.DrawDebuggerWindowGroup(selectedWindow);
      debuggerWindowGroup.SelectedWindow.OnDraw();
    }
  }

  private void DrawDebuggerWindowIcon(int windowId)
  {
    GUI.DragWindow(this.m_DragRect);
    GUILayout.Space(5f);
    Color32 white = (Color32) Color.white;
    this.m_ConsoleWindow.RefreshCount();
    Color32 color32 = this.m_ConsoleWindow.FatalCount <= 0 ? (this.m_ConsoleWindow.ErrorCount <= 0 ? (this.m_ConsoleWindow.WarningCount <= 0 ? this.m_ConsoleWindow.GetLogStringColor(LogType.Log) : this.m_ConsoleWindow.GetLogStringColor(LogType.Warning)) : this.m_ConsoleWindow.GetLogStringColor(LogType.Error)) : this.m_ConsoleWindow.GetLogStringColor(LogType.Exception);
    if (!GUILayout.Button (GameFramework.Utility.Text.Format<byte, byte, byte, byte, float>("<color=#{0:x2}{1:x2}{2:x2}{3:x2}><b>FPS: {4:F2}</b></color>", color32.r, color32.g, color32.b, color32.a, this.m_FpsCounter.CurrentFps), new GUILayoutOption[2]
    {
      GUILayout.Width(100f),
      GUILayout.Height(40f)
    }))
      return;
    this.m_ShowFullWindow = true;
  }

  private static void CopyToClipboard(string content)
  {
    DebuggerComponent.s_TextEditor.text = content;
    DebuggerComponent.s_TextEditor.OnFocus();
    DebuggerComponent.s_TextEditor.Copy();
    DebuggerComponent.s_TextEditor.text = string.Empty;
  }

  [Serializable]
  private sealed class ConsoleWindow : IDebuggerWindow
  {
    private readonly Queue<DebuggerComponent.LogNode> m_LogNodes = new Queue<DebuggerComponent.LogNode>();
    private SettingComponent m_SettingComponent;
    private Vector2 m_LogScrollPosition = Vector2.zero;
    private Vector2 m_StackScrollPosition = Vector2.zero;
    private int m_InfoCount;
    private int m_WarningCount;
    private int m_ErrorCount;
    private int m_FatalCount;
    private DebuggerComponent.LogNode m_SelectedNode;
    private bool m_LastLockScroll = true;
    private bool m_LastInfoFilter = true;
    private bool m_LastWarningFilter = true;
    private bool m_LastErrorFilter = true;
    private bool m_LastFatalFilter = true;
    [SerializeField]
    private bool m_LockScroll = true;
    [SerializeField]
    private int m_MaxLine = 100;
    [SerializeField]
    private bool m_InfoFilter = true;
    [SerializeField]
    private bool m_WarningFilter = true;
    [SerializeField]
    private bool m_ErrorFilter = true;
    [SerializeField]
    private bool m_FatalFilter = true;
    [SerializeField]
    private Color32 m_InfoColor = (Color32) Color.white;
    [SerializeField]
    private Color32 m_WarningColor = (Color32) Color.yellow;
    [SerializeField]
    private Color32 m_ErrorColor = (Color32) Color.red;
    [SerializeField]
    private Color32 m_FatalColor = (Color32) new Color(0.7f, 0.2f, 0.2f);

    public bool LockScroll
    {
      get => this.m_LockScroll;
      set => this.m_LockScroll = value;
    }

    public int MaxLine
    {
      get => this.m_MaxLine;
      set => this.m_MaxLine = value;
    }

    public bool InfoFilter
    {
      get => this.m_InfoFilter;
      set => this.m_InfoFilter = value;
    }

    public bool WarningFilter
    {
      get => this.m_WarningFilter;
      set => this.m_WarningFilter = value;
    }

    public bool ErrorFilter
    {
      get => this.m_ErrorFilter;
      set => this.m_ErrorFilter = value;
    }

    public bool FatalFilter
    {
      get => this.m_FatalFilter;
      set => this.m_FatalFilter = value;
    }

    public int InfoCount => this.m_InfoCount;

    public int WarningCount => this.m_WarningCount;

    public int ErrorCount => this.m_ErrorCount;

    public int FatalCount => this.m_FatalCount;

    public Color32 InfoColor
    {
      get => this.m_InfoColor;
      set => this.m_InfoColor = value;
    }

    public Color32 WarningColor
    {
      get => this.m_WarningColor;
      set => this.m_WarningColor = value;
    }

    public Color32 ErrorColor
    {
      get => this.m_ErrorColor;
      set => this.m_ErrorColor = value;
    }

    public Color32 FatalColor
    {
      get => this.m_FatalColor;
      set => this.m_FatalColor = value;
    }

    public void Initialize(params object[] args)
    {
      this.m_SettingComponent = GameEntry.GetComponent<SettingComponent>();
      if ((UnityEngine.Object) this.m_SettingComponent == (UnityEngine.Object) null)
      {
        Log.Fatal("Setting component is invalid.");
      }
      else
      {
        Application.logMessageReceived += new Application.LogCallback(this.OnLogMessageReceived);
        this.m_LockScroll = this.m_LastLockScroll = this.m_SettingComponent.GetBool("Debugger.Console.LockScroll", true);
        this.m_InfoFilter = this.m_LastInfoFilter = this.m_SettingComponent.GetBool("Debugger.Console.InfoFilter", true);
        this.m_WarningFilter = this.m_LastWarningFilter = this.m_SettingComponent.GetBool("Debugger.Console.WarningFilter", true);
        this.m_ErrorFilter = this.m_LastErrorFilter = this.m_SettingComponent.GetBool("Debugger.Console.ErrorFilter", true);
        this.m_FatalFilter = this.m_LastFatalFilter = this.m_SettingComponent.GetBool("Debugger.Console.FatalFilter", true);
      }
    }

    public void Shutdown()
    {
      Application.logMessageReceived -= new Application.LogCallback(this.OnLogMessageReceived);
      this.Clear();
    }

    public void OnEnter()
    {
    }

    public void OnLeave()
    {
    }

    public void OnUpdate(float elapseSeconds, float realElapseSeconds)
    {
      if (this.m_LastLockScroll != this.m_LockScroll)
      {
        this.m_LastLockScroll = this.m_LockScroll;
        this.m_SettingComponent.SetBool("Debugger.Console.LockScroll", this.m_LockScroll);
      }
      if (this.m_LastInfoFilter != this.m_InfoFilter)
      {
        this.m_LastInfoFilter = this.m_InfoFilter;
        this.m_SettingComponent.SetBool("Debugger.Console.InfoFilter", this.m_InfoFilter);
      }
      if (this.m_LastWarningFilter != this.m_WarningFilter)
      {
        this.m_LastWarningFilter = this.m_WarningFilter;
        this.m_SettingComponent.SetBool("Debugger.Console.WarningFilter", this.m_WarningFilter);
      }
      if (this.m_LastErrorFilter != this.m_ErrorFilter)
      {
        this.m_LastErrorFilter = this.m_ErrorFilter;
        this.m_SettingComponent.SetBool("Debugger.Console.ErrorFilter", this.m_ErrorFilter);
      }
      if (this.m_LastFatalFilter == this.m_FatalFilter)
        return;
      this.m_LastFatalFilter = this.m_FatalFilter;
      this.m_SettingComponent.SetBool("Debugger.Console.FatalFilter", this.m_FatalFilter);
    }

    public void OnDraw()
    {
      this.RefreshCount();
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      if (GUILayout.Button("Clear All", new GUILayoutOption[1]
      {
        GUILayout.Width(100f)
      }))
        this.Clear();
      this.m_LockScroll = GUILayout.Toggle((this.m_LockScroll ? 1 : 0) != 0, "Lock Scroll", new GUILayoutOption[1]
      {
        GUILayout.Width(90f)
      });
      GUILayout.FlexibleSpace();
      this.m_InfoFilter = GUILayout.Toggle((this.m_InfoFilter ? 1 : 0) != 0, GameFramework.Utility.Text.Format<int>("Info ({0})", this.m_InfoCount), new GUILayoutOption[1]
      {
        GUILayout.Width(90f)
      });
      this.m_WarningFilter = GUILayout.Toggle((this.m_WarningFilter ? 1 : 0) != 0, GameFramework.Utility.Text.Format<int>("Warning ({0})", this.m_WarningCount), new GUILayoutOption[1]
      {
        GUILayout.Width(90f)
      });
      this.m_ErrorFilter = GUILayout.Toggle((this.m_ErrorFilter ? 1 : 0) != 0, GameFramework.Utility.Text.Format<int>("Error ({0})", this.m_ErrorCount), new GUILayoutOption[1]
      {
        GUILayout.Width(90f)
      });
      this.m_FatalFilter = GUILayout.Toggle((this.m_FatalFilter ? 1 : 0) != 0, GameFramework.Utility.Text.Format<int>("Fatal ({0})", this.m_FatalCount), new GUILayoutOption[1]
      {
        GUILayout.Width(90f)
      });
      GUILayout.EndHorizontal();
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      if (this.m_LockScroll)
        this.m_LogScrollPosition.y = float.MaxValue;
      this.m_LogScrollPosition = GUILayout.BeginScrollView(this.m_LogScrollPosition, Array.Empty<GUILayoutOption>());
      bool flag = false;
      foreach (DebuggerComponent.LogNode logNode in this.m_LogNodes)
      {
        switch (logNode.LogType)
        {
          case LogType.Error:
            if (this.m_ErrorFilter)
              break;
            continue;
          case LogType.Warning:
            if (this.m_WarningFilter)
              break;
            continue;
          case LogType.Log:
            if (this.m_InfoFilter)
              break;
            continue;
          case LogType.Exception:
            if (!this.m_FatalFilter)
              continue;
            break;
        }
        if (GUILayout.Toggle(this.m_SelectedNode == logNode, this.GetLogString(logNode), Array.Empty<GUILayoutOption>()))
        {
          flag = true;
          if (this.m_SelectedNode != logNode)
          {
            this.m_SelectedNode = logNode;
            this.m_StackScrollPosition = Vector2.zero;
          }
        }
      }
      if (!flag)
        this.m_SelectedNode = (DebuggerComponent.LogNode) null;
      GUILayout.EndScrollView();
      GUILayout.EndVertical();
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      this.m_StackScrollPosition = GUILayout.BeginScrollView(this.m_StackScrollPosition, new GUILayoutOption[1]
      {
        GUILayout.Height(100f)
      });
      if (this.m_SelectedNode != null)
      {
        Color32 logStringColor = this.GetLogStringColor(this.m_SelectedNode.LogType);
        if (GUILayout.Button (GameFramework.Utility.Text.Format<byte, byte, byte, byte, string, string, string>("<color=#{0:x2}{1:x2}{2:x2}{3:x2}><b>{4}</b></color>{6}{6}{5}", logStringColor.r, logStringColor.g, logStringColor.b, logStringColor.a, this.m_SelectedNode.LogMessage, this.m_SelectedNode.StackTrack, Environment.NewLine), (GUIStyle) "label", Array.Empty<GUILayoutOption>()))
          DebuggerComponent.CopyToClipboard (GameFramework.Utility.Text.Format<string, string, string>("{0}{2}{2}{1}", this.m_SelectedNode.LogMessage, this.m_SelectedNode.StackTrack, Environment.NewLine));
      }
      GUILayout.EndScrollView();
      GUILayout.EndVertical();
    }

    private void Clear() => this.m_LogNodes.Clear();

    public void RefreshCount()
    {
      this.m_InfoCount = 0;
      this.m_WarningCount = 0;
      this.m_ErrorCount = 0;
      this.m_FatalCount = 0;
      foreach (DebuggerComponent.LogNode logNode in this.m_LogNodes)
      {
        switch (logNode.LogType)
        {
          case LogType.Error:
            ++this.m_ErrorCount;
            continue;
          case LogType.Warning:
            ++this.m_WarningCount;
            continue;
          case LogType.Log:
            ++this.m_InfoCount;
            continue;
          case LogType.Exception:
            ++this.m_FatalCount;
            continue;
          default:
            continue;
        }
      }
    }

    public void GetRecentLogs(List<DebuggerComponent.LogNode> results)
    {
      if (results == null)
      {
        Log.Error("Results is invalid.");
      }
      else
      {
        results.Clear();
        foreach (DebuggerComponent.LogNode logNode in this.m_LogNodes)
          results.Add(logNode);
      }
    }

    public void GetRecentLogs(List<DebuggerComponent.LogNode> results, int count)
    {
      if (results == null)
        Log.Error("Results is invalid.");
      else if (count <= 0)
      {
        Log.Error("Count is invalid.");
      }
      else
      {
        int num1 = this.m_LogNodes.Count - count;
        if (num1 < 0)
          num1 = 0;
        int num2 = 0;
        results.Clear();
        foreach (DebuggerComponent.LogNode logNode in this.m_LogNodes)
        {
          if (num2++ >= num1)
            results.Add(logNode);
        }
      }
    }

    private void OnLogMessageReceived(string logMessage, string stackTrace, LogType logType)
    {
      if (logType == LogType.Assert)
        logType = LogType.Error;
      this.m_LogNodes.Enqueue(DebuggerComponent.LogNode.Create(logType, logMessage, stackTrace));
      while (this.m_LogNodes.Count > this.m_MaxLine)
        ReferencePool.Release((IReference) this.m_LogNodes.Dequeue());
    }

    private string GetLogString(DebuggerComponent.LogNode logNode)
    {
      Color32 logStringColor = this.GetLogStringColor(logNode.LogType);
      return GameFramework.Utility.Text.Format<byte, byte, byte, byte, DateTime, int, string>("<color=#{0:x2}{1:x2}{2:x2}{3:x2}>[{4:HH:mm:ss.fff}][{5}] {6}</color>", logStringColor.r, logStringColor.g, logStringColor.b, logStringColor.a, logNode.LogTime.ToLocalTime(), logNode.LogFrameCount, logNode.LogMessage);
    }

    internal Color32 GetLogStringColor(LogType logType)
    {
      Color32 logStringColor = (Color32) Color.white;
      switch (logType)
      {
        case LogType.Error:
          logStringColor = this.m_ErrorColor;
          break;
        case LogType.Warning:
          logStringColor = this.m_WarningColor;
          break;
        case LogType.Log:
          logStringColor = this.m_InfoColor;
          break;
        case LogType.Exception:
          logStringColor = this.m_FatalColor;
          break;
      }
      return logStringColor;
    }
  }

  private sealed class EnvironmentInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    private BaseComponent m_BaseComponent;
    private ResourceComponent m_ResourceComponent;

    public override void Initialize(params object[] args)
    {
      this.m_BaseComponent = GameEntry.GetComponent<BaseComponent>();
      if ((UnityEngine.Object) this.m_BaseComponent == (UnityEngine.Object) null)
      {
        Log.Fatal("Base component is invalid.");
      }
      else
      {
        this.m_ResourceComponent = GameEntry.GetComponent<ResourceComponent>();
        if (!((UnityEngine.Object) this.m_ResourceComponent == (UnityEngine.Object) null))
          return;
        Log.Fatal("Resource component is invalid.");
      }
    }

    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Environment Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Product Name", Application.productName);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Company Name", Application.companyName);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Game Identifier", Application.identifier);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Game Framework Version", Version.GameFrameworkVersion);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Game Version", GameFramework.Utility.Text.Format<string, int>("{0} ({1})", Version.GameVersion, Version.InternalGameVersion));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Resource Version", this.m_BaseComponent.EditorResourceMode ? "Unavailable in editor resource mode" : (string.IsNullOrEmpty(this.m_ResourceComponent.ApplicableGameVersion) ? "Unknown" : GameFramework.Utility.Text.Format<string, int>("{0} ({1})", this.m_ResourceComponent.ApplicableGameVersion, this.m_ResourceComponent.InternalResourceVersion)));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Application Version", Application.version);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Unity Version", Application.unityVersion);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Platform", Application.platform.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("System Language", Application.systemLanguage.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Cloud Project Id", Application.cloudProjectId);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Build Guid", Application.buildGUID);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Target Frame Rate", Application.targetFrameRate.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Internet Reachability", Application.internetReachability.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Background Loading Priority", Application.backgroundLoadingPriority.ToString());
      bool flag = Application.isPlaying;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Is Playing", flag.ToString());
      flag = SplashScreen.isFinished;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Splash Screen Is Finished", flag.ToString());
      flag = Application.runInBackground;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Run In Background", flag.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Install Name", Application.installerName);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Install Mode", Application.installMode.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Sandbox Type", Application.sandboxType.ToString());
      flag = Application.isMobilePlatform;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Is Mobile Platform", flag.ToString());
      flag = Application.isConsolePlatform;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Is Console Platform", flag.ToString());
      flag = Application.isEditor;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Is Editor", flag.ToString());
      flag = Debug.isDebugBuild;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Is Debug Build", flag.ToString());
      flag = Application.isFocused;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Is Focused", flag.ToString());
      flag = Application.isBatchMode;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Is Batch Mode", flag.ToString());
      GUILayout.EndVertical();
    }
  }

  private sealed class FpsCounter
  {
    private float m_UpdateInterval;
    private float m_CurrentFps;
    private int m_Frames;
    private float m_Accumulator;
    private float m_TimeLeft;

    public FpsCounter(float updateInterval)
    {
      if ((double) updateInterval <= 0.0)
      {
        Log.Error("Update interval is invalid.");
      }
      else
      {
        this.m_UpdateInterval = updateInterval;
        this.Reset();
      }
    }

    public float UpdateInterval
    {
      get => this.m_UpdateInterval;
      set
      {
        if ((double) value <= 0.0)
        {
          Log.Error("Update interval is invalid.");
        }
        else
        {
          this.m_UpdateInterval = value;
          this.Reset();
        }
      }
    }

    public float CurrentFps => this.m_CurrentFps;

    public void Update(float elapseSeconds, float realElapseSeconds)
    {
      ++this.m_Frames;
      this.m_Accumulator += realElapseSeconds;
      this.m_TimeLeft -= realElapseSeconds;
      if ((double) this.m_TimeLeft > 0.0)
        return;
      this.m_CurrentFps = (double) this.m_Accumulator > 0.0 ? (float) this.m_Frames / this.m_Accumulator : 0.0f;
      this.m_Frames = 0;
      this.m_Accumulator = 0.0f;
      this.m_TimeLeft += this.m_UpdateInterval;
    }

    private void Reset()
    {
      this.m_CurrentFps = 0.0f;
      this.m_Frames = 0;
      this.m_Accumulator = 0.0f;
      this.m_TimeLeft = 0.0f;
    }
  }

  private sealed class GraphicsInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Graphics Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device ID", SystemInfo.graphicsDeviceID.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Name", SystemInfo.graphicsDeviceName);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Vendor ID", SystemInfo.graphicsDeviceVendorID.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Vendor", SystemInfo.graphicsDeviceVendor);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Type", SystemInfo.graphicsDeviceType.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Version", SystemInfo.graphicsDeviceVersion);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Memory Size", GameFramework.Utility.Text.Format<int>("{0} MB", SystemInfo.graphicsMemorySize));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Multi Threaded", SystemInfo.graphicsMultiThreaded.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Rendering Threading Mode", SystemInfo.renderingThreadingMode.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("HRD Display Support Flags", SystemInfo.hdrDisplaySupportFlags.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shader Level", this.GetShaderLevelString(SystemInfo.graphicsShaderLevel));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Global Maximum LOD", Shader.globalMaximumLOD.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Global Render Pipeline", Shader.globalRenderPipeline);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Min OpenGLES Version", Graphics.minOpenGLESVersion.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Tier", Graphics.activeTier.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Color Gamut", Graphics.activeColorGamut.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Preserve Frame Buffer Alpha", Graphics.preserveFramebufferAlpha.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("NPOT Support", SystemInfo.npotSupport.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Texture Size", SystemInfo.maxTextureSize.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supported Render Target Count", SystemInfo.supportedRenderTargetCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supported Random Write Target Count", SystemInfo.supportedRandomWriteTargetCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Copy Texture Support", SystemInfo.copyTextureSupport.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Uses Reversed ZBuffer", SystemInfo.usesReversedZBuffer.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Cubemap Size", SystemInfo.maxCubemapSize.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Graphics UV Starts At Top", SystemInfo.graphicsUVStartsAtTop.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Constant Buffer Offset Alignment", SystemInfo.constantBufferOffsetAlignment.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Has Hidden Surface Removal On GPU", SystemInfo.hasHiddenSurfaceRemovalOnGPU.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Has Dynamic Uniform Array Indexing In Fragment Shaders", SystemInfo.hasDynamicUniformArrayIndexingInFragmentShaders.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Has Mip Max Level", SystemInfo.hasMipMaxLevel.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Uses Load Store Actions", SystemInfo.usesLoadStoreActions.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Buffer Inputs Compute", SystemInfo.maxComputeBufferInputsCompute.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Buffer Inputs Domain", SystemInfo.maxComputeBufferInputsDomain.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Buffer Inputs Fragment", SystemInfo.maxComputeBufferInputsFragment.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Buffer Inputs Geometry", SystemInfo.maxComputeBufferInputsGeometry.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Buffer Inputs Hull", SystemInfo.maxComputeBufferInputsHull.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Buffer Inputs Vertex", SystemInfo.maxComputeBufferInputsVertex.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Work Group Size", SystemInfo.maxComputeWorkGroupSize.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Work Group Size X", SystemInfo.maxComputeWorkGroupSizeX.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Work Group Size Y", SystemInfo.maxComputeWorkGroupSizeY.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Compute Work Group Size Z", SystemInfo.maxComputeWorkGroupSizeZ.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Sparse Textures", SystemInfo.supportsSparseTextures.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports 3D Textures", SystemInfo.supports3DTextures.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Shadows", SystemInfo.supportsShadows.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Raw Shadow Depth Sampling", SystemInfo.supportsRawShadowDepthSampling.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Compute Shader", SystemInfo.supportsComputeShaders.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Instancing", SystemInfo.supportsInstancing.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports 2D Array Textures", SystemInfo.supports2DArrayTextures.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Motion Vectors", SystemInfo.supportsMotionVectors.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Cubemap Array Textures", SystemInfo.supportsCubemapArrayTextures.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports 3D Render Textures", SystemInfo.supports3DRenderTextures.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Texture Wrap Mirror Once", SystemInfo.supportsTextureWrapMirrorOnce.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Graphics Fence", SystemInfo.supportsGraphicsFence.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Async Compute", SystemInfo.supportsAsyncCompute.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Multi-sampled Textures", SystemInfo.supportsMultisampledTextures.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Async GPU Readback", SystemInfo.supportsAsyncGPUReadback.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports 32bits Index Buffer", SystemInfo.supports32bitsIndexBuffer.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Hardware Quad Topology", SystemInfo.supportsHardwareQuadTopology.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Mip Streaming", SystemInfo.supportsMipStreaming.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Multi-sample Auto Resolve", SystemInfo.supportsMultisampleAutoResolve.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Separated Render Targets Blend", SystemInfo.supportsSeparatedRenderTargetsBlend.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Set Constant Buffer", SystemInfo.supportsSetConstantBuffer.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Geometry Shaders", SystemInfo.supportsGeometryShaders.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Ray Tracing", SystemInfo.supportsRayTracing.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Tessellation Shaders", SystemInfo.supportsTessellationShaders.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Compressed 3D Textures", SystemInfo.supportsCompressed3DTextures.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Conservative Raster", SystemInfo.supportsConservativeRaster.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports GPU Recorder", SystemInfo.supportsGpuRecorder.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Multi-sampled 2D Array Textures", SystemInfo.supportsMultisampled2DArrayTextures.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Multiview", SystemInfo.supportsMultiview.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Render Target Array Index From Vertex Shader", SystemInfo.supportsRenderTargetArrayIndexFromVertexShader.ToString());
      GUILayout.EndVertical();
    }

    private string GetShaderLevelString(int shaderLevel)
    {
      return GameFramework.Utility.Text.Format<int, int>("Shader Model {0}.{1}", shaderLevel / 10, shaderLevel % 10);
    }
  }

  private sealed class InputAccelerationInformationWindow : 
    DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Input Acceleration Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Acceleration", Input.acceleration.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Acceleration Event Count", Input.accelerationEventCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Acceleration Events", this.GetAccelerationEventsString(Input.accelerationEvents));
      GUILayout.EndVertical();
    }

    private string GetAccelerationEventString(AccelerationEvent accelerationEvent)
    {
      return GameFramework.Utility.Text.Format<Vector3, float>("{0}, {1}", accelerationEvent.acceleration, accelerationEvent.deltaTime);
    }

    private string GetAccelerationEventsString(AccelerationEvent[] accelerationEvents)
    {
      string[] strArray = new string[accelerationEvents.Length];
      for (int index = 0; index < accelerationEvents.Length; ++index)
        strArray[index] = this.GetAccelerationEventString(accelerationEvents[index]);
      return string.Join("; ", strArray);
    }
  }

  private sealed class InputCompassInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Input Compass Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      if (GUILayout.Button("Enable", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        Input.compass.enabled = true;
      if (GUILayout.Button("Disable", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        Input.compass.enabled = false;
      GUILayout.EndHorizontal();
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Enabled", Input.compass.enabled.ToString());
      if (Input.compass.enabled)
      {
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Heading Accuracy", Input.compass.headingAccuracy.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Magnetic Heading", Input.compass.magneticHeading.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Raw Vector", Input.compass.rawVector.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Timestamp", Input.compass.timestamp.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("True Heading", Input.compass.trueHeading.ToString());
      }
      GUILayout.EndVertical();
    }
  }

  private sealed class InputGyroscopeInformationWindow : 
    DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Input Gyroscope Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      if (GUILayout.Button("Enable", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        Input.gyro.enabled = true;
      if (GUILayout.Button("Disable", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        Input.gyro.enabled = false;
      GUILayout.EndHorizontal();
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Enabled", Input.gyro.enabled.ToString());
      if (Input.gyro.enabled)
      {
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Update Interval", Input.gyro.updateInterval.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Attitude", Input.gyro.attitude.eulerAngles.ToString());
        Vector3 vector3 = Input.gyro.gravity;
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Gravity", vector3.ToString());
        vector3 = Input.gyro.rotationRate;
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Rotation Rate", vector3.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Rotation Rate Unbiased", Input.gyro.rotationRateUnbiased.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("User Acceleration", Input.gyro.userAcceleration.ToString());
      }
      GUILayout.EndVertical();
    }
  }

  private sealed class InputLocationInformationWindow : 
    DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Input Location Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      if (GUILayout.Button("Enable", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        Input.location.Start();
      if (GUILayout.Button("Disable", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        Input.location.Stop();
      GUILayout.EndHorizontal();
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Is Enabled By User", Input.location.isEnabledByUser.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Status", Input.location.status.ToString());
      if (Input.location.status == LocationServiceStatus.Running)
      {
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Horizontal Accuracy", Input.location.lastData.horizontalAccuracy.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Vertical Accuracy", Input.location.lastData.verticalAccuracy.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Longitude", Input.location.lastData.longitude.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Latitude", Input.location.lastData.latitude.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Altitude", Input.location.lastData.altitude.ToString());
        DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Timestamp", Input.location.lastData.timestamp.ToString());
      }
      GUILayout.EndVertical();
    }
  }

  private sealed class InputSummaryInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Input Summary Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Back Button Leaves App", Input.backButtonLeavesApp.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Orientation", Input.deviceOrientation.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Mouse Present", Input.mousePresent.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Mouse Position", Input.mousePosition.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Mouse Scroll Delta", Input.mouseScrollDelta.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Any Key", Input.anyKey.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Any Key Down", Input.anyKeyDown.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Input String", Input.inputString);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("IME Is Selected", Input.imeIsSelected.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("IME Composition Mode", Input.imeCompositionMode.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Compensate Sensors", Input.compensateSensors.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Composition Cursor Position", Input.compositionCursorPos.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Composition String", Input.compositionString);
      GUILayout.EndVertical();
    }
  }

  private sealed class InputTouchInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Input Touch Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Touch Supported", Input.touchSupported.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Touch Pressure Supported", Input.touchPressureSupported.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Stylus Touch Supported", Input.stylusTouchSupported.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Simulate Mouse With Touches", Input.simulateMouseWithTouches.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Multi Touch Enabled", Input.multiTouchEnabled.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Touch Count", Input.touchCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Touches", this.GetTouchesString(Input.touches));
      GUILayout.EndVertical();
    }

    private string GetTouchString(Touch touch)
    {
      return GameFramework.Utility.Text.Format<Vector2, Vector2, Vector2, float, TouchPhase>("{0}, {1}, {2}, {3}, {4}", touch.position, touch.deltaPosition, touch.rawPosition, touch.pressure, touch.phase);
    }

    private string GetTouchesString(Touch[] touches)
    {
      string[] strArray = new string[touches.Length];
      for (int index = 0; index < touches.Length; ++index)
        strArray[index] = this.GetTouchString(touches[index]);
      return string.Join("; ", strArray);
    }
  }

  public sealed class LogNode : IReference
  {
    private DateTime m_LogTime;
    private int m_LogFrameCount;
    private LogType m_LogType;
    private string m_LogMessage;
    private string m_StackTrack;

    public LogNode()
    {
      this.m_LogTime = new DateTime();
      this.m_LogFrameCount = 0;
      this.m_LogType = LogType.Error;
      this.m_LogMessage = (string) null;
      this.m_StackTrack = (string) null;
    }

    public DateTime LogTime => this.m_LogTime;

    public int LogFrameCount => this.m_LogFrameCount;

    public LogType LogType => this.m_LogType;

    public string LogMessage => this.m_LogMessage;

    public string StackTrack => this.m_StackTrack;

    public static DebuggerComponent.LogNode Create(
      LogType logType,
      string logMessage,
      string stackTrack)
    {
      DebuggerComponent.LogNode logNode = ReferencePool.Acquire<DebuggerComponent.LogNode>();
      logNode.m_LogTime = DateTime.UtcNow;
      logNode.m_LogFrameCount = Time.frameCount;
      logNode.m_LogType = logType;
      logNode.m_LogMessage = logMessage;
      logNode.m_StackTrack = stackTrack;
      return logNode;
    }

    public void Clear()
    {
      this.m_LogTime = new DateTime();
      this.m_LogFrameCount = 0;
      this.m_LogType = LogType.Error;
      this.m_LogMessage = (string) null;
      this.m_StackTrack = (string) null;
    }
  }

  private sealed class NetworkInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    private NetworkComponent m_NetworkComponent;

    public override void Initialize(params object[] args)
    {
      this.m_NetworkComponent = GameEntry.GetComponent<NetworkComponent>();
      if (!((UnityEngine.Object) this.m_NetworkComponent == (UnityEngine.Object) null))
        return;
      Log.Fatal("Network component is invalid.");
    }

    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Network Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Network Channel Count", this.m_NetworkComponent.NetworkChannelCount.ToString());
      GUILayout.EndVertical();
      foreach (INetworkChannel allNetworkChannel in this.m_NetworkComponent.GetAllNetworkChannels())
        this.DrawNetworkChannel(allNetworkChannel);
    }

    private void DrawNetworkChannel(INetworkChannel networkChannel)
    {
      GUILayout.Label (GameFramework.Utility.Text.Format<string, string>("<b>Network Channel: {0} ({1})</b>", networkChannel.Name, networkChannel.Connected ? "Connected" : "Disconnected"), Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Service Type", networkChannel.ServiceType.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Address Family", networkChannel.AddressFamily.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Local Address", networkChannel.Connected ? networkChannel.Socket.LocalEndPoint.ToString() : "Unavailable");
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Remote Address", networkChannel.Connected ? networkChannel.Socket.RemoteEndPoint.ToString() : "Unavailable");
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Send Packet", GameFramework.Utility.Text.Format<int, int>("{0} / {1}", networkChannel.SendPacketCount, networkChannel.SentPacketCount));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Receive Packet", GameFramework.Utility.Text.Format<int, int>("{0} / {1}", networkChannel.ReceivePacketCount, networkChannel.ReceivedPacketCount));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Miss Heart Beat Count", networkChannel.MissHeartBeatCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Heart Beat", GameFramework.Utility.Text.Format<float, float>("{0:F2} / {1:F2}", networkChannel.HeartBeatElapseSeconds, networkChannel.HeartBeatInterval));
      if (networkChannel.Connected)
      {
        if (GUILayout.Button("Disconnect", new GUILayoutOption[1]
        {
          GUILayout.Height(30f)
        }))
          networkChannel.Close();
      }
      GUILayout.EndVertical();
    }
  }

  private sealed class ObjectPoolInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    private ObjectPoolComponent m_ObjectPoolComponent;

    public override void Initialize(params object[] args)
    {
      this.m_ObjectPoolComponent = GameEntry.GetComponent<ObjectPoolComponent>();
      if (!((UnityEngine.Object) this.m_ObjectPoolComponent == (UnityEngine.Object) null))
        return;
      Log.Fatal("Object pool component is invalid.");
    }

    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Object Pool Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Object Pool Count", this.m_ObjectPoolComponent.Count.ToString());
      GUILayout.EndVertical();
      foreach (ObjectPoolBase allObjectPool in this.m_ObjectPoolComponent.GetAllObjectPools(true))
        this.DrawObjectPool(allObjectPool);
    }

    private void DrawObjectPool(ObjectPoolBase objectPool)
    {
      GUILayout.Label (GameFramework.Utility.Text.Format<string>("<b>Object Pool: {0}</b>", objectPool.FullName), Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Name", objectPool.Name);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Type", objectPool.ObjectType.FullName);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Auto Release Interval", objectPool.AutoReleaseInterval.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Capacity", objectPool.Capacity.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Used Count", objectPool.Count.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Can Release Count", objectPool.CanReleaseCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Expire Time", objectPool.ExpireTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Priority", objectPool.Priority.ToString());
      ObjectInfo[] allObjectInfos = objectPool.GetAllObjectInfos();
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label("<b>Name</b>", Array.Empty<GUILayoutOption>());
      GUILayout.Label("<b>Locked</b>", new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      GUILayout.Label(objectPool.AllowMultiSpawn ? "<b>Count</b>" : "<b>In Use</b>", new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      GUILayout.Label("<b>Flag</b>", new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      GUILayout.Label("<b>Priority</b>", new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      GUILayout.Label("<b>Last Use Time</b>", new GUILayoutOption[1]
      {
        GUILayout.Width(120f)
      });
      GUILayout.EndHorizontal();
      if (allObjectInfos.Length != 0)
      {
        for (int index = 0; index < allObjectInfos.Length; ++index)
        {
          GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
          GUILayout.Label(string.IsNullOrEmpty((allObjectInfos[index]).Name) ? "<None>" : (allObjectInfos[index]).Name, Array.Empty<GUILayoutOption>());
          bool flag = (allObjectInfos[index]).Locked;
          GUILayout.Label(flag.ToString(), new GUILayoutOption[1]
          {
            GUILayout.Width(60f)
          });
          int num;
          string text;
          if (!objectPool.AllowMultiSpawn)
          {
            flag = (allObjectInfos[index]).IsInUse;
            text = flag.ToString();
          }
          else
          {
            num = (allObjectInfos[index]).SpawnCount;
            text = num.ToString();
          }
          GUILayoutOption[] options = new GUILayoutOption[1]
          {
            GUILayout.Width(60f)
          };
          GUILayout.Label(text, options);
          flag = (allObjectInfos[index]).CustomCanReleaseFlag;
          GUILayout.Label(flag.ToString(), new GUILayoutOption[1]
          {
            GUILayout.Width(60f)
          });
          num = (allObjectInfos[index]).Priority;
          GUILayout.Label(num.ToString(), new GUILayoutOption[1]
          {
            GUILayout.Width(60f)
          });
          DateTime dateTime = (allObjectInfos[index]).LastUseTime;
          dateTime = dateTime.ToLocalTime();
          GUILayout.Label(dateTime.ToString("yyyy-MM-dd HH:mm:ss"), new GUILayoutOption[1]
          {
            GUILayout.Width(120f)
          });
          GUILayout.EndHorizontal();
        }
      }
      else
        GUILayout.Label("<i>Object Pool is Empty ...</i>", Array.Empty<GUILayoutOption>());
      GUILayout.EndVertical();
    }
  }

  private sealed class OperationsWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Operations</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      ObjectPoolComponent component1 = GameEntry.GetComponent<ObjectPoolComponent>();
      if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      {
        if (GUILayout.Button("Object Pool Release", new GUILayoutOption[1]
        {
          GUILayout.Height(30f)
        }))
          component1.Release();
        if (GUILayout.Button("Object Pool Release All Unused", new GUILayoutOption[1]
        {
          GUILayout.Height(30f)
        }))
          component1.ReleaseAllUnused();
      }
      ResourceComponent component2 = GameEntry.GetComponent<ResourceComponent>();
      if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
      {
        if (GUILayout.Button("Unload Unused Assets", new GUILayoutOption[1]
        {
          GUILayout.Height(30f)
        }))
          component2.ForceUnloadUnusedAssets(false);
        if (GUILayout.Button("Unload Unused Assets and Garbage Collect", new GUILayoutOption[1]
        {
          GUILayout.Height(30f)
        }))
          component2.ForceUnloadUnusedAssets(true);
      }
      if (GUILayout.Button("Shutdown Game Framework (None)", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        GameEntry.Shutdown(ShutdownType.None);
      if (GUILayout.Button("Shutdown Game Framework (Restart)", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        GameEntry.Shutdown(ShutdownType.Restart);
      if (GUILayout.Button("Shutdown Game Framework (Quit)", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        GameEntry.Shutdown(ShutdownType.Quit);
      GUILayout.EndVertical();
    }
  }

  private sealed class PathInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Path Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Current Directory", Utility.Path.GetRegularPath(Environment.CurrentDirectory));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Data Path", Utility.Path.GetRegularPath(Application.dataPath));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Persistent Data Path", Utility.Path.GetRegularPath(Application.persistentDataPath));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Streaming Assets Path", Utility.Path.GetRegularPath(Application.streamingAssetsPath));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Temporary Cache Path", Utility.Path.GetRegularPath(Application.temporaryCachePath));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Console Log Path", Utility.Path.GetRegularPath(Application.consoleLogPath));
      GUILayout.EndVertical();
    }
  }

  private sealed class ProfilerInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Profiler Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supported", Profiler.supported.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Enabled", Profiler.enabled.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Enable Binary Log", Profiler.enableBinaryLog ? GameFramework.Utility.Text.Format<string>("True, {0}", Profiler.logFile) : "False");
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Enable Allocation Callstacks", Profiler.enableAllocationCallstacks.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Area Count", Profiler.areaCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Used Memory", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString((long) Profiler.maxUsedMemory));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Mono Used Size", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(Profiler.GetMonoUsedSizeLong()));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Mono Heap Size", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(Profiler.GetMonoHeapSizeLong()));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Used Heap Size", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(Profiler.usedHeapSizeLong));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Total Allocated Memory", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(Profiler.GetTotalAllocatedMemoryLong()));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Total Reserved Memory", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(Profiler.GetTotalReservedMemoryLong()));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Total Unused Reserved Memory", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(Profiler.GetTotalUnusedReservedMemoryLong()));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Allocated Memory For Graphics Driver", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(Profiler.GetAllocatedMemoryForGraphicsDriver()));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Temp Allocator Size", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString((long) Profiler.GetTempAllocatorSize()));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Marshal Cached HGlobal Size", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString((long) Utility.Marshal.CachedHGlobalSize));
      GUILayout.EndVertical();
    }
  }

  private sealed class QualityInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    private bool m_ApplyExpensiveChanges;

    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Quality Level</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      int qualityLevel = QualitySettings.GetQualityLevel();
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Current Quality Level", QualitySettings.names[qualityLevel]);
      this.m_ApplyExpensiveChanges = GUILayout.Toggle(this.m_ApplyExpensiveChanges, "Apply expensive changes on quality level change.", Array.Empty<GUILayoutOption>());
      int index = GUILayout.SelectionGrid(qualityLevel, QualitySettings.names, 3, (GUIStyle) "toggle", Array.Empty<GUILayoutOption>());
      if (index != qualityLevel)
        QualitySettings.SetQualityLevel(index, this.m_ApplyExpensiveChanges);
      GUILayout.EndVertical();
      GUILayout.Label("<b>Rendering Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Color Space", QualitySettings.activeColorSpace.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Desired Color Space", QualitySettings.desiredColorSpace.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Max Queued Frames", QualitySettings.maxQueuedFrames.ToString());
      int num1 = QualitySettings.pixelLightCount;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Pixel Light Count", num1.ToString());
      num1 = QualitySettings.masterTextureLimit;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Master Texture Limit", num1.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Anisotropic Filtering", QualitySettings.anisotropicFiltering.ToString());
      num1 = QualitySettings.antiAliasing;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Anti Aliasing", num1.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Soft Particles", QualitySettings.softParticles.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Soft Vegetation", QualitySettings.softVegetation.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Realtime Reflection Probes", QualitySettings.realtimeReflectionProbes.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Billboards Face Camera Position", QualitySettings.billboardsFaceCameraPosition.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Resolution Scaling Fixed DPI Factor", QualitySettings.resolutionScalingFixedDPIFactor.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Texture Streaming Enabled", QualitySettings.streamingMipmapsActive.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Texture Streaming Add All Cameras", QualitySettings.streamingMipmapsAddAllCameras.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Texture Streaming Memory Budget", QualitySettings.streamingMipmapsMemoryBudget.ToString());
      num1 = QualitySettings.streamingMipmapsRenderersPerFrame;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Texture Streaming Renderers Per Frame", num1.ToString());
      num1 = QualitySettings.streamingMipmapsMaxLevelReduction;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Texture Streaming Max Level Reduction", num1.ToString());
      num1 = QualitySettings.streamingMipmapsMaxFileIORequests;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Texture Streaming Max File IO Requests", num1.ToString());
      GUILayout.EndVertical();
      GUILayout.Label("<b>Shadows Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shadowmask Mode", QualitySettings.shadowmaskMode.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shadow Quality", QualitySettings.shadows.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shadow Resolution", QualitySettings.shadowResolution.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shadow Projection", QualitySettings.shadowProjection.ToString());
      float num2 = QualitySettings.shadowDistance;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shadow Distance", num2.ToString());
      num2 = QualitySettings.shadowNearPlaneOffset;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shadow Near Plane Offset", num2.ToString());
      num1 = QualitySettings.shadowCascades;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shadow Cascades", num1.ToString());
      num2 = QualitySettings.shadowCascade2Split;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shadow Cascade 2 Split", num2.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Shadow Cascade 4 Split", QualitySettings.shadowCascade4Split.ToString());
      GUILayout.EndVertical();
      GUILayout.Label("<b>Other Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Skin Weights", QualitySettings.skinWeights.ToString());
      num1 = QualitySettings.vSyncCount;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("VSync Count", num1.ToString());
      num2 = QualitySettings.lodBias;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("LOD Bias", num2.ToString());
      num1 = QualitySettings.maximumLODLevel;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Maximum LOD Level", num1.ToString());
      num1 = QualitySettings.particleRaycastBudget;
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Particle Raycast Budget", num1.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Async Upload Time Slice", GameFramework.Utility.Text.Format<int>("{0} ms", QualitySettings.asyncUploadTimeSlice));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Async Upload Buffer Size", GameFramework.Utility.Text.Format<int>("{0} MB", QualitySettings.asyncUploadBufferSize));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Async Upload Persistent Buffer", QualitySettings.asyncUploadPersistentBuffer.ToString());
      GUILayout.EndVertical();
    }
  }

  private sealed class ReferencePoolInformationWindow : 
    DebuggerComponent.ScrollableDebuggerWindowBase
  {
    private readonly Dictionary<string, List<ReferencePoolInfo>> m_ReferencePoolInfos = new Dictionary<string, List<ReferencePoolInfo>>((IEqualityComparer<string>) StringComparer.Ordinal);
    private readonly Comparison<ReferencePoolInfo> m_NormalClassNameComparer = new Comparison<ReferencePoolInfo>(DebuggerComponent.ReferencePoolInformationWindow.NormalClassNameComparer);
    private readonly Comparison<ReferencePoolInfo> m_FullClassNameComparer = new Comparison<ReferencePoolInfo>(DebuggerComponent.ReferencePoolInformationWindow.FullClassNameComparer);
    private bool m_ShowFullClassName;

    public override void Initialize(params object[] args)
    {
    }

    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Reference Pool Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Enable Strict Check", ReferencePool.EnableStrictCheck.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Reference Pool Count", ReferencePool.Count.ToString());
      GUILayout.EndVertical();
      this.m_ShowFullClassName = GUILayout.Toggle(this.m_ShowFullClassName, "Show Full Class Name", Array.Empty<GUILayoutOption>());
      this.m_ReferencePoolInfos.Clear();
      foreach (ReferencePoolInfo referencePoolInfo in ReferencePool.GetAllReferencePoolInfos())
      {
        string name = (referencePoolInfo).Type.Assembly.GetName().Name;
        List<ReferencePoolInfo> referencePoolInfoList = (List<ReferencePoolInfo>) null;
        if (!this.m_ReferencePoolInfos.TryGetValue(name, out referencePoolInfoList))
        {
          referencePoolInfoList = new List<ReferencePoolInfo>();
          this.m_ReferencePoolInfos.Add(name, referencePoolInfoList);
        }
        referencePoolInfoList.Add(referencePoolInfo);
      }
      foreach (KeyValuePair<string, List<ReferencePoolInfo>> referencePoolInfo1 in this.m_ReferencePoolInfos)
      {
        GUILayout.Label (GameFramework.Utility.Text.Format<string>("<b>Assembly: {0}</b>", referencePoolInfo1.Key), Array.Empty<GUILayoutOption>());
        GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
        GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
        GUILayout.Label(this.m_ShowFullClassName ? "<b>Full Class Name</b>" : "<b>Class Name</b>", Array.Empty<GUILayoutOption>());
        GUILayout.Label("<b>Unused</b>", new GUILayoutOption[1]
        {
          GUILayout.Width(60f)
        });
        GUILayout.Label("<b>Using</b>", new GUILayoutOption[1]
        {
          GUILayout.Width(60f)
        });
        GUILayout.Label("<b>Acquire</b>", new GUILayoutOption[1]
        {
          GUILayout.Width(60f)
        });
        GUILayout.Label("<b>Release</b>", new GUILayoutOption[1]
        {
          GUILayout.Width(60f)
        });
        GUILayout.Label("<b>Add</b>", new GUILayoutOption[1]
        {
          GUILayout.Width(60f)
        });
        GUILayout.Label("<b>Remove</b>", new GUILayoutOption[1]
        {
          GUILayout.Width(60f)
        });
        GUILayout.EndHorizontal();
        if (referencePoolInfo1.Value.Count > 0)
        {
          referencePoolInfo1.Value.Sort(this.m_ShowFullClassName ? this.m_FullClassNameComparer : this.m_NormalClassNameComparer);
          foreach (ReferencePoolInfo referencePoolInfo2 in referencePoolInfo1.Value)
            this.DrawReferencePoolInfo(referencePoolInfo2);
        }
        else
          GUILayout.Label("<i>Reference Pool is Empty ...</i>", Array.Empty<GUILayoutOption>());
        GUILayout.EndVertical();
      }
    }

    private void DrawReferencePoolInfo(ReferencePoolInfo referencePoolInfo)
    {
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label(this.m_ShowFullClassName ? (referencePoolInfo).Type.FullName : (referencePoolInfo).Type.Name, Array.Empty<GUILayoutOption>());
      int num = (referencePoolInfo).UnusedReferenceCount;
      GUILayout.Label(num.ToString(), new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      num = (referencePoolInfo).UsingReferenceCount;
      GUILayout.Label(num.ToString(), new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      num = (referencePoolInfo).AcquireReferenceCount;
      GUILayout.Label(num.ToString(), new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      num = (referencePoolInfo).ReleaseReferenceCount;
      GUILayout.Label(num.ToString(), new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      num = (referencePoolInfo).AddReferenceCount;
      GUILayout.Label(num.ToString(), new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      num = (referencePoolInfo).RemoveReferenceCount;
      GUILayout.Label(num.ToString(), new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      GUILayout.EndHorizontal();
    }

    private static int NormalClassNameComparer(ReferencePoolInfo a, ReferencePoolInfo b)
    {
      return (a).Type.Name.CompareTo((b).Type.Name);
    }

    private static int FullClassNameComparer(ReferencePoolInfo a, ReferencePoolInfo b)
    {
      return (a).Type.FullName.CompareTo((b).Type.FullName);
    }
  }

  private sealed class RuntimeMemoryInformationWindow<T> : 
    DebuggerComponent.ScrollableDebuggerWindowBase
    where T : UnityEngine.Object
  {
    private const int ShowSampleCount = 300;
    private readonly List<DebuggerComponent.RuntimeMemoryInformationWindow<T>.Sample> m_Samples = new List<DebuggerComponent.RuntimeMemoryInformationWindow<T>.Sample>();
    private readonly Comparison<DebuggerComponent.RuntimeMemoryInformationWindow<T>.Sample> m_SampleComparer = new Comparison<DebuggerComponent.RuntimeMemoryInformationWindow<T>.Sample>(DebuggerComponent.RuntimeMemoryInformationWindow<T>.SampleComparer);
    private DateTime m_SampleTime = DateTime.MinValue;
    private long m_SampleSize;
    private long m_DuplicateSampleSize;
    private int m_DuplicateSimpleCount;

    protected override void OnDrawScrollableWindow()
    {
      string name = typeof (T).Name;
      GUILayout.Label (GameFramework.Utility.Text.Format<string>("<b>{0} Runtime Memory Information</b>", name), Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      if (GUILayout.Button (GameFramework.Utility.Text.Format<string>("Take Sample for {0}", name), new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        this.TakeSample();
      if (this.m_SampleTime <= DateTime.MinValue)
      {
        GUILayout.Label (GameFramework.Utility.Text.Format<string>("<b>Please take sample for {0} first.</b>", name), Array.Empty<GUILayoutOption>());
      }
      else
      {
        if (this.m_DuplicateSimpleCount > 0)
          GUILayout.Label (GameFramework.Utility.Text.Format<int, string, string, DateTime, int, string>("<b>{0} {1}s ({2}) obtained at {3:yyyy-MM-dd HH:mm:ss}, while {4} {1}s ({5}) might be duplicated.</b>", this.m_Samples.Count, name, DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(this.m_SampleSize), this.m_SampleTime.ToLocalTime(), this.m_DuplicateSimpleCount, DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(this.m_DuplicateSampleSize)), Array.Empty<GUILayoutOption>());
        else
          GUILayout.Label (GameFramework.Utility.Text.Format<int, string, string, DateTime>("<b>{0} {1}s ({2}) obtained at {3:yyyy-MM-dd HH:mm:ss}.</b>", this.m_Samples.Count, name, DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(this.m_SampleSize), this.m_SampleTime.ToLocalTime()), Array.Empty<GUILayoutOption>());
        if (this.m_Samples.Count > 0)
        {
          GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
          GUILayout.Label (GameFramework.Utility.Text.Format<string>("<b>{0} Name</b>", name), Array.Empty<GUILayoutOption>());
          GUILayout.Label("<b>Type</b>", new GUILayoutOption[1]
          {
            GUILayout.Width(240f)
          });
          GUILayout.Label("<b>Size</b>", new GUILayoutOption[1]
          {
            GUILayout.Width(80f)
          });
          GUILayout.EndHorizontal();
        }
        int num = 0;
        for (int index = 0; index < this.m_Samples.Count; ++index)
        {
          GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
          GUILayout.Label(this.m_Samples[index].Highlight ? GameFramework.Utility.Text.Format<string>("<color=yellow>{0}</color>", this.m_Samples[index].Name) : this.m_Samples[index].Name, Array.Empty<GUILayoutOption>());
          GUILayout.Label(this.m_Samples[index].Highlight ? GameFramework.Utility.Text.Format<string>("<color=yellow>{0}</color>", this.m_Samples[index].Type) : this.m_Samples[index].Type, new GUILayoutOption[1]
          {
            GUILayout.Width(240f)
          });
          GUILayout.Label(this.m_Samples[index].Highlight ? GameFramework.Utility.Text.Format<string>("<color=yellow>{0}</color>", DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(this.m_Samples[index].Size)) : DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(this.m_Samples[index].Size), new GUILayoutOption[1]
          {
            GUILayout.Width(80f)
          });
          GUILayout.EndHorizontal();
          ++num;
          if (num >= 300)
            break;
        }
      }
      GUILayout.EndVertical();
    }

    private void TakeSample()
    {
      this.m_SampleTime = DateTime.UtcNow;
      this.m_SampleSize = 0L;
      this.m_DuplicateSampleSize = 0L;
      this.m_DuplicateSimpleCount = 0;
      this.m_Samples.Clear();
      T[] objectsOfTypeAll = Resources.FindObjectsOfTypeAll<T>();
      for (int index = 0; index < objectsOfTypeAll.Length; ++index)
      {
        long runtimeMemorySizeLong = Profiler.GetRuntimeMemorySizeLong((UnityEngine.Object) objectsOfTypeAll[index]);
        this.m_SampleSize += runtimeMemorySizeLong;
        this.m_Samples.Add(new DebuggerComponent.RuntimeMemoryInformationWindow<T>.Sample(objectsOfTypeAll[index].name, objectsOfTypeAll[index].GetType().Name, runtimeMemorySizeLong));
      }
      this.m_Samples.Sort(this.m_SampleComparer);
      for (int index = 1; index < this.m_Samples.Count; ++index)
      {
        if (this.m_Samples[index].Name == this.m_Samples[index - 1].Name && this.m_Samples[index].Type == this.m_Samples[index - 1].Type && this.m_Samples[index].Size == this.m_Samples[index - 1].Size)
        {
          this.m_Samples[index].Highlight = true;
          this.m_DuplicateSampleSize += this.m_Samples[index].Size;
          ++this.m_DuplicateSimpleCount;
        }
      }
    }

    private static int SampleComparer(
      DebuggerComponent.RuntimeMemoryInformationWindow<T>.Sample a,
      DebuggerComponent.RuntimeMemoryInformationWindow<T>.Sample b)
    {
      int num1 = b.Size.CompareTo(a.Size);
      if (num1 != 0)
        return num1;
      int num2 = a.Type.CompareTo(b.Type);
      return num2 != 0 ? num2 : a.Name.CompareTo(b.Name);
    }

    private sealed class Sample
    {
      private readonly string m_Name;
      private readonly string m_Type;
      private readonly long m_Size;
      private bool m_Highlight;

      public Sample(string name, string type, long size)
      {
        this.m_Name = name;
        this.m_Type = type;
        this.m_Size = size;
        this.m_Highlight = false;
      }

      public string Name => this.m_Name;

      public string Type => this.m_Type;

      public long Size => this.m_Size;

      public bool Highlight
      {
        get => this.m_Highlight;
        set => this.m_Highlight = value;
      }
    }
  }

  private sealed class RuntimeMemorySummaryWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    private readonly List<DebuggerComponent.RuntimeMemorySummaryWindow.Record> m_Records = new List<DebuggerComponent.RuntimeMemorySummaryWindow.Record>();
    private readonly Comparison<DebuggerComponent.RuntimeMemorySummaryWindow.Record> m_RecordComparer = new Comparison<DebuggerComponent.RuntimeMemorySummaryWindow.Record>(DebuggerComponent.RuntimeMemorySummaryWindow.RecordComparer);
    private DateTime m_SampleTime = DateTime.MinValue;
    private int m_SampleCount;
    private long m_SampleSize;

    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Runtime Memory Summary</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      if (GUILayout.Button("Take Sample", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        this.TakeSample();
      if (this.m_SampleTime <= DateTime.MinValue)
      {
        GUILayout.Label("<b>Please take sample first.</b>", Array.Empty<GUILayoutOption>());
      }
      else
      {
        GUILayout.Label (GameFramework.Utility.Text.Format<int, string, DateTime>("<b>{0} Objects ({1}) obtained at {2:yyyy-MM-dd HH:mm:ss}.</b>", this.m_SampleCount, DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(this.m_SampleSize), this.m_SampleTime.ToLocalTime()), Array.Empty<GUILayoutOption>());
        GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
        GUILayout.Label("<b>Type</b>", Array.Empty<GUILayoutOption>());
        GUILayout.Label("<b>Count</b>", new GUILayoutOption[1]
        {
          GUILayout.Width(120f)
        });
        GUILayout.Label("<b>Size</b>", new GUILayoutOption[1]
        {
          GUILayout.Width(120f)
        });
        GUILayout.EndHorizontal();
        for (int index = 0; index < this.m_Records.Count; ++index)
        {
          GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
          GUILayout.Label(this.m_Records[index].Name, Array.Empty<GUILayoutOption>());
          GUILayout.Label(this.m_Records[index].Count.ToString(), new GUILayoutOption[1]
          {
            GUILayout.Width(120f)
          });
          GUILayout.Label(DebuggerComponent.ScrollableDebuggerWindowBase.GetByteLengthString(this.m_Records[index].Size), new GUILayoutOption[1]
          {
            GUILayout.Width(120f)
          });
          GUILayout.EndHorizontal();
        }
      }
      GUILayout.EndVertical();
    }

    private void TakeSample()
    {
      this.m_Records.Clear();
      this.m_SampleTime = DateTime.UtcNow;
      this.m_SampleCount = 0;
      this.m_SampleSize = 0L;
      UnityEngine.Object[] objectsOfTypeAll = Resources.FindObjectsOfTypeAll<UnityEngine.Object>();
      for (int index = 0; index < objectsOfTypeAll.Length; ++index)
      {
        long runtimeMemorySizeLong = Profiler.GetRuntimeMemorySizeLong(objectsOfTypeAll[index]);
        string name = objectsOfTypeAll[index].GetType().Name;
        ++this.m_SampleCount;
        this.m_SampleSize += runtimeMemorySizeLong;
        DebuggerComponent.RuntimeMemorySummaryWindow.Record record1 = (DebuggerComponent.RuntimeMemorySummaryWindow.Record) null;
        foreach (DebuggerComponent.RuntimeMemorySummaryWindow.Record record2 in this.m_Records)
        {
          if (record2.Name == name)
          {
            record1 = record2;
            break;
          }
        }
        if (record1 == null)
        {
          record1 = new DebuggerComponent.RuntimeMemorySummaryWindow.Record(name);
          this.m_Records.Add(record1);
        }
        ++record1.Count;
        record1.Size += runtimeMemorySizeLong;
      }
      this.m_Records.Sort(this.m_RecordComparer);
    }

    private static int RecordComparer(
      DebuggerComponent.RuntimeMemorySummaryWindow.Record a,
      DebuggerComponent.RuntimeMemorySummaryWindow.Record b)
    {
      int num1 = b.Size.CompareTo(a.Size);
      if (num1 != 0)
        return num1;
      int num2 = a.Count.CompareTo(b.Count);
      return num2 != 0 ? num2 : a.Name.CompareTo(b.Name);
    }

    private sealed class Record
    {
      private readonly string m_Name;
      private int m_Count;
      private long m_Size;

      public Record(string name)
      {
        this.m_Name = name;
        this.m_Count = 0;
        this.m_Size = 0L;
      }

      public string Name => this.m_Name;

      public int Count
      {
        get => this.m_Count;
        set => this.m_Count = value;
      }

      public long Size
      {
        get => this.m_Size;
        set => this.m_Size = value;
      }
    }
  }

  private sealed class SceneInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Scene Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Scene Count", SceneManager.sceneCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Scene Count In Build Settings", SceneManager.sceneCountInBuildSettings.ToString());
      Scene activeScene = SceneManager.GetActiveScene();
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Scene Handle", activeScene.handle.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Scene Name", activeScene.name);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Scene Path", activeScene.path);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Scene Build Index", activeScene.buildIndex.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Scene Is Dirty", activeScene.isDirty.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Scene Is Loaded", activeScene.isLoaded.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Scene Is Valid", activeScene.IsValid().ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Scene Root Count", activeScene.rootCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Active Scene Is Sub Scene", activeScene.isSubScene.ToString());
      GUILayout.EndVertical();
    }
  }

  private sealed class ScreenInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Screen Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Current Resolution", this.GetResolutionString(Screen.currentResolution));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Screen Width", GameFramework.Utility.Text.Format<int, float, float>("{0} px / {1:F2} in / {2:F2} cm", Screen.width, Utility.Converter.GetInchesFromPixels((float) Screen.width), Utility.Converter.GetCentimetersFromPixels((float) Screen.width)));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Screen Height", GameFramework.Utility.Text.Format<int, float, float>("{0} px / {1:F2} in / {2:F2} cm", Screen.height, Utility.Converter.GetInchesFromPixels((float) Screen.height), Utility.Converter.GetCentimetersFromPixels((float) Screen.height)));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Screen DPI", Screen.dpi.ToString("F2"));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Screen Orientation", Screen.orientation.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Is Full Screen", Screen.fullScreen.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Full Screen Mode", Screen.fullScreenMode.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Sleep Timeout", this.GetSleepTimeoutDescription(Screen.sleepTimeout));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Brightness", Screen.brightness.ToString("F2"));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Cursor Visible", Cursor.visible.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Cursor Lock State", Cursor.lockState.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Auto Landscape Left", Screen.autorotateToLandscapeLeft.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Auto Landscape Right", Screen.autorotateToLandscapeRight.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Auto Portrait", Screen.autorotateToPortrait.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Auto Portrait Upside Down", Screen.autorotateToPortraitUpsideDown.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Safe Area", Screen.safeArea.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Cutouts", this.GetCutoutsString(Screen.cutouts));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Support Resolutions", this.GetResolutionsString(Screen.resolutions));
      GUILayout.EndVertical();
    }

    private string GetSleepTimeoutDescription(int sleepTimeout)
    {
      if (sleepTimeout == -1)
        return "Never Sleep";
      return sleepTimeout == -2 ? "System Setting" : sleepTimeout.ToString();
    }

    private string GetResolutionString(Resolution resolution)
    {
      return GameFramework.Utility.Text.Format<int, int, int>("{0} x {1} @ {2}Hz", resolution.width, resolution.height, resolution.refreshRate);
    }

    private string GetCutoutsString(Rect[] cutouts)
    {
      string[] strArray = new string[cutouts.Length];
      for (int index = 0; index < cutouts.Length; ++index)
        strArray[index] = cutouts[index].ToString();
      return string.Join("; ", strArray);
    }

    private string GetResolutionsString(Resolution[] resolutions)
    {
      string[] strArray = new string[resolutions.Length];
      for (int index = 0; index < resolutions.Length; ++index)
        strArray[index] = this.GetResolutionString(resolutions[index]);
      return string.Join("; ", strArray);
    }
  }

  private abstract class ScrollableDebuggerWindowBase : IDebuggerWindow
  {
    private const float TitleWidth = 240f;
    private Vector2 m_ScrollPosition = Vector2.zero;

    public virtual void Initialize(params object[] args)
    {
    }

    public virtual void Shutdown()
    {
    }

    public virtual void OnEnter()
    {
    }

    public virtual void OnLeave()
    {
    }

    public virtual void OnUpdate(float elapseSeconds, float realElapseSeconds)
    {
    }

    public void OnDraw()
    {
      this.m_ScrollPosition = GUILayout.BeginScrollView(this.m_ScrollPosition, Array.Empty<GUILayoutOption>());
      this.OnDrawScrollableWindow();
      GUILayout.EndScrollView();
    }

    protected abstract void OnDrawScrollableWindow();

    protected static void DrawItem(string title, string content)
    {
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label(title, new GUILayoutOption[1]
      {
        GUILayout.Width(240f)
      });
      if (GUILayout.Button(content, (GUIStyle) "label", Array.Empty<GUILayoutOption>()))
        DebuggerComponent.CopyToClipboard(content);
      GUILayout.EndHorizontal();
    }

    protected static string GetByteLengthString(long byteLength)
    {
      if (byteLength < 1024L /*0x0400*/)
        return GameFramework.Utility.Text.Format<long>("{0} Bytes", byteLength);
      if (byteLength < 1048576L /*0x100000*/)
        return GameFramework.Utility.Text.Format<float>("{0:F2} KB", (float) byteLength / 1024f);
      if (byteLength < 1073741824L /*0x40000000*/)
        return GameFramework.Utility.Text.Format<float>("{0:F2} MB", (float) byteLength / 1048576f);
      if (byteLength < 1099511627776L /*0x010000000000*/)
        return GameFramework.Utility.Text.Format<float>("{0:F2} GB", (float) byteLength / 1.07374182E+09f);
      if (byteLength < 1125899906842624L /*0x04000000000000*/)
        return GameFramework.Utility.Text.Format<float>("{0:F2} TB", (float) byteLength / 1.09951163E+12f);
      return byteLength < 1152921504606846976L /*0x1000000000000000*/ ? GameFramework.Utility.Text.Format<float>("{0:F2} PB", (float) byteLength / 1.12589991E+15f) : GameFramework.Utility.Text.Format<float>("{0:F2} EB", (float) byteLength / 1.1529215E+18f);
    }
  }

  private sealed class SettingsWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    private DebuggerComponent m_DebuggerComponent;
    private SettingComponent m_SettingComponent;
    private float m_LastIconX;
    private float m_LastIconY;
    private float m_LastWindowX;
    private float m_LastWindowY;
    private float m_LastWindowWidth;
    private float m_LastWindowHeight;
    private float m_LastWindowScale;

    public override void Initialize(params object[] args)
    {
      this.m_DebuggerComponent = GameEntry.GetComponent<DebuggerComponent>();
      if ((UnityEngine.Object) this.m_DebuggerComponent == (UnityEngine.Object) null)
      {
        Log.Fatal("Debugger component is invalid.");
      }
      else
      {
        this.m_SettingComponent = GameEntry.GetComponent<SettingComponent>();
        if ((UnityEngine.Object) this.m_SettingComponent == (UnityEngine.Object) null)
        {
          Log.Fatal("Setting component is invalid.");
        }
        else
        {
          this.m_LastIconX = this.m_SettingComponent.GetFloat("Debugger.Icon.X", DebuggerComponent.DefaultIconRect.x);
          this.m_LastIconY = this.m_SettingComponent.GetFloat("Debugger.Icon.Y", DebuggerComponent.DefaultIconRect.y);
          this.m_LastWindowX = this.m_SettingComponent.GetFloat("Debugger.Window.X", DebuggerComponent.DefaultWindowRect.x);
          this.m_LastWindowY = this.m_SettingComponent.GetFloat("Debugger.Window.Y", DebuggerComponent.DefaultWindowRect.y);
          this.m_LastWindowWidth = this.m_SettingComponent.GetFloat("Debugger.Window.Width", DebuggerComponent.DefaultWindowRect.width);
          this.m_LastWindowHeight = this.m_SettingComponent.GetFloat("Debugger.Window.Height", DebuggerComponent.DefaultWindowRect.height);
          this.m_DebuggerComponent.WindowScale = this.m_LastWindowScale = this.m_SettingComponent.GetFloat("Debugger.Window.Scale", DebuggerComponent.DefaultWindowScale);
          DebuggerComponent debuggerComponent = this.m_DebuggerComponent;
          double lastIconX = (double) this.m_LastIconX;
          double lastIconY = (double) this.m_LastIconY;
          Rect defaultIconRect = DebuggerComponent.DefaultIconRect;
          double width = (double) defaultIconRect.width;
          defaultIconRect = DebuggerComponent.DefaultIconRect;
          double height = (double) defaultIconRect.height;
          Rect rect = new Rect((float) lastIconX, (float) lastIconY, (float) width, (float) height);
          debuggerComponent.IconRect = rect;
          this.m_DebuggerComponent.WindowRect = new Rect(this.m_LastWindowX, this.m_LastWindowY, this.m_LastWindowWidth, this.m_LastWindowHeight);
        }
      }
    }

    public override void OnUpdate(float elapseSeconds, float realElapseSeconds)
    {
      if ((double) this.m_LastIconX != (double) this.m_DebuggerComponent.IconRect.x)
      {
        this.m_LastIconX = this.m_DebuggerComponent.IconRect.x;
        this.m_SettingComponent.SetFloat("Debugger.Icon.X", this.m_DebuggerComponent.IconRect.x);
      }
      if ((double) this.m_LastIconY != (double) this.m_DebuggerComponent.IconRect.y)
      {
        this.m_LastIconY = this.m_DebuggerComponent.IconRect.y;
        this.m_SettingComponent.SetFloat("Debugger.Icon.Y", this.m_DebuggerComponent.IconRect.y);
      }
      if ((double) this.m_LastWindowX != (double) this.m_DebuggerComponent.WindowRect.x)
      {
        this.m_LastWindowX = this.m_DebuggerComponent.WindowRect.x;
        this.m_SettingComponent.SetFloat("Debugger.Window.X", this.m_DebuggerComponent.WindowRect.x);
      }
      if ((double) this.m_LastWindowY != (double) this.m_DebuggerComponent.WindowRect.y)
      {
        this.m_LastWindowY = this.m_DebuggerComponent.WindowRect.y;
        this.m_SettingComponent.SetFloat("Debugger.Window.Y", this.m_DebuggerComponent.WindowRect.y);
      }
      if ((double) this.m_LastWindowWidth != (double) this.m_DebuggerComponent.WindowRect.width)
      {
        this.m_LastWindowWidth = this.m_DebuggerComponent.WindowRect.width;
        this.m_SettingComponent.SetFloat("Debugger.Window.Width", this.m_DebuggerComponent.WindowRect.width);
      }
      if ((double) this.m_LastWindowHeight != (double) this.m_DebuggerComponent.WindowRect.height)
      {
        this.m_LastWindowHeight = this.m_DebuggerComponent.WindowRect.height;
        this.m_SettingComponent.SetFloat("Debugger.Window.Height", this.m_DebuggerComponent.WindowRect.height);
      }
      if ((double) this.m_LastWindowScale == (double) this.m_DebuggerComponent.WindowScale)
        return;
      this.m_LastWindowScale = this.m_DebuggerComponent.WindowScale;
      this.m_SettingComponent.SetFloat("Debugger.Window.Scale", this.m_DebuggerComponent.WindowScale);
    }

    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Window Settings</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      GUILayout.Label("Position:", new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      GUILayout.Label("Drag window caption to move position.", Array.Empty<GUILayoutOption>());
      GUILayout.EndHorizontal();
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      float width1 = this.m_DebuggerComponent.WindowRect.width;
      GUILayout.Label("Width:", new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      if (GUILayout.RepeatButton("-", new GUILayoutOption[1]
      {
        GUILayout.Width(30f)
      }))
        --width1;
      float num1 = GUILayout.HorizontalSlider(width1, 100f, (float) Screen.width - 20f, Array.Empty<GUILayoutOption>());
      if (GUILayout.RepeatButton("+", new GUILayoutOption[1]
      {
        GUILayout.Width(30f)
      }))
        ++num1;
      float num2 = Mathf.Clamp(num1, 100f, (float) Screen.width - 20f);
      double num3 = (double) num2;
      Rect windowRect = this.m_DebuggerComponent.WindowRect;
      double width2 = (double) windowRect.width;
      if (num3 != width2)
      {
        DebuggerComponent debuggerComponent = this.m_DebuggerComponent;
        windowRect = this.m_DebuggerComponent.WindowRect;
        double x = (double) windowRect.x;
        windowRect = this.m_DebuggerComponent.WindowRect;
        double y = (double) windowRect.y;
        double width3 = (double) num2;
        windowRect = this.m_DebuggerComponent.WindowRect;
        double height = (double) windowRect.height;
        Rect rect = new Rect((float) x, (float) y, (float) width3, (float) height);
        debuggerComponent.WindowRect = rect;
      }
      GUILayout.EndHorizontal();
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      windowRect = this.m_DebuggerComponent.WindowRect;
      float height1 = windowRect.height;
      GUILayout.Label("Height:", new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      if (GUILayout.RepeatButton("-", new GUILayoutOption[1]
      {
        GUILayout.Width(30f)
      }))
        --height1;
      float num4 = GUILayout.HorizontalSlider(height1, 100f, (float) Screen.height - 20f, Array.Empty<GUILayoutOption>());
      if (GUILayout.RepeatButton("+", new GUILayoutOption[1]
      {
        GUILayout.Width(30f)
      }))
        ++num4;
      float num5 = Mathf.Clamp(num4, 100f, (float) Screen.height - 20f);
      double num6 = (double) num5;
      windowRect = this.m_DebuggerComponent.WindowRect;
      double height2 = (double) windowRect.height;
      if (num6 != height2)
      {
        DebuggerComponent debuggerComponent = this.m_DebuggerComponent;
        windowRect = this.m_DebuggerComponent.WindowRect;
        double x = (double) windowRect.x;
        windowRect = this.m_DebuggerComponent.WindowRect;
        double y = (double) windowRect.y;
        windowRect = this.m_DebuggerComponent.WindowRect;
        double width4 = (double) windowRect.width;
        double height3 = (double) num5;
        Rect rect = new Rect((float) x, (float) y, (float) width4, (float) height3);
        debuggerComponent.WindowRect = rect;
      }
      GUILayout.EndHorizontal();
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      float windowScale = this.m_DebuggerComponent.WindowScale;
      GUILayout.Label("Scale:", new GUILayoutOption[1]
      {
        GUILayout.Width(60f)
      });
      if (GUILayout.RepeatButton("-", new GUILayoutOption[1]
      {
        GUILayout.Width(30f)
      }))
        windowScale -= 0.01f;
      float num7 = GUILayout.HorizontalSlider(windowScale, 0.5f, 4f, Array.Empty<GUILayoutOption>());
      if (GUILayout.RepeatButton("+", new GUILayoutOption[1]
      {
        GUILayout.Width(30f)
      }))
        num7 += 0.01f;
      float num8 = Mathf.Clamp(num7, 0.5f, 4f);
      if ((double) num8 != (double) this.m_DebuggerComponent.WindowScale)
        this.m_DebuggerComponent.WindowScale = num8;
      GUILayout.EndHorizontal();
      GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
      if (GUILayout.Button("0.5x", new GUILayoutOption[1]
      {
        GUILayout.Height(60f)
      }))
        this.m_DebuggerComponent.WindowScale = 0.5f;
      if (GUILayout.Button("1.0x", new GUILayoutOption[1]
      {
        GUILayout.Height(60f)
      }))
        this.m_DebuggerComponent.WindowScale = 1f;
      if (GUILayout.Button("1.5x", new GUILayoutOption[1]
      {
        GUILayout.Height(60f)
      }))
        this.m_DebuggerComponent.WindowScale = 1.5f;
      if (GUILayout.Button("2.0x", new GUILayoutOption[1]
      {
        GUILayout.Height(60f)
      }))
        this.m_DebuggerComponent.WindowScale = 2f;
      if (GUILayout.Button("2.5x", new GUILayoutOption[1]
      {
        GUILayout.Height(60f)
      }))
        this.m_DebuggerComponent.WindowScale = 2.5f;
      if (GUILayout.Button("3.0x", new GUILayoutOption[1]
      {
        GUILayout.Height(60f)
      }))
        this.m_DebuggerComponent.WindowScale = 3f;
      if (GUILayout.Button("3.5x", new GUILayoutOption[1]
      {
        GUILayout.Height(60f)
      }))
        this.m_DebuggerComponent.WindowScale = 3.5f;
      if (GUILayout.Button("4.0x", new GUILayoutOption[1]
      {
        GUILayout.Height(60f)
      }))
        this.m_DebuggerComponent.WindowScale = 4f;
      GUILayout.EndHorizontal();
      if (GUILayout.Button("Reset Layout", new GUILayoutOption[1]
      {
        GUILayout.Height(30f)
      }))
        this.m_DebuggerComponent.ResetLayout();
      GUILayout.EndVertical();
    }
  }

  private sealed class SystemInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>System Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Unique ID", SystemInfo.deviceUniqueIdentifier);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Name", SystemInfo.deviceName);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Type", SystemInfo.deviceType.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Device Model", SystemInfo.deviceModel);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Processor Type", SystemInfo.processorType);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Processor Count", SystemInfo.processorCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Processor Frequency", GameFramework.Utility.Text.Format<int>("{0} MHz", SystemInfo.processorFrequency));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("System Memory Size", GameFramework.Utility.Text.Format<int>("{0} MB", SystemInfo.systemMemorySize));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Operating System Family", SystemInfo.operatingSystemFamily.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Operating System", SystemInfo.operatingSystem);
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Battery Status", SystemInfo.batteryStatus.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Battery Level", this.GetBatteryLevelString(SystemInfo.batteryLevel));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Audio", SystemInfo.supportsAudio.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Location Service", SystemInfo.supportsLocationService.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Accelerometer", SystemInfo.supportsAccelerometer.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Gyroscope", SystemInfo.supportsGyroscope.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Supports Vibration", SystemInfo.supportsVibration.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Genuine", Application.genuine.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Genuine Check Available", Application.genuineCheckAvailable.ToString());
      GUILayout.EndVertical();
    }

    private string GetBatteryLevelString(float batteryLevel)
    {
      return (double) batteryLevel < 0.0 ? "Unavailable" : batteryLevel.ToString("P0");
    }
  }

  private sealed class TimeInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Time Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Time Scale", GameFramework.Utility.Text.Format<float, string>("{0} [{1}]", Time.timeScale, this.GetTimeScaleDescription(Time.timeScale)));
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Realtime Since Startup", Time.realtimeSinceStartup.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Time Since Level Load", Time.timeSinceLevelLoad.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Time", Time.time.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Fixed Time", Time.fixedTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Unscaled Time", Time.unscaledTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Fixed Unscaled Time", Time.fixedUnscaledTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Delta Time", Time.deltaTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Fixed Delta Time", Time.fixedDeltaTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Unscaled Delta Time", Time.unscaledDeltaTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Fixed Unscaled Delta Time", Time.fixedUnscaledDeltaTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Smooth Delta Time", Time.smoothDeltaTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Maximum Delta Time", Time.maximumDeltaTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Maximum Particle Delta Time", Time.maximumParticleDeltaTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Frame Count", Time.frameCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Rendered Frame Count", Time.renderedFrameCount.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Capture Framerate", Time.captureFramerate.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Capture Delta Time", Time.captureDeltaTime.ToString());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("In Fixed Time Step", Time.inFixedTimeStep.ToString());
      GUILayout.EndVertical();
    }

    private string GetTimeScaleDescription(float timeScale)
    {
      if ((double) timeScale <= 0.0)
        return "Pause";
      if ((double) timeScale < 1.0)
        return "Slower";
      return (double) timeScale > 1.0 ? "Faster" : "Normal";
    }
  }

  private sealed class WebPlayerInformationWindow : DebuggerComponent.ScrollableDebuggerWindowBase
  {
    protected override void OnDrawScrollableWindow()
    {
      GUILayout.Label("<b>Web Player Information</b>", Array.Empty<GUILayoutOption>());
      GUILayout.BeginVertical((GUIStyle) "box", Array.Empty<GUILayoutOption>());
      DebuggerComponent.ScrollableDebuggerWindowBase.DrawItem("Absolute URL", Application.absoluteURL);
      GUILayout.EndVertical();
    }
  }
}
