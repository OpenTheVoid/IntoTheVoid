// Decompiled with JetBrains decompiler
// Type: GameEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using DG.Tweening;
using JahroConsole;
using TPS.RunTime;
using TPSFramework;
using UGFExtensions.Await;
using UniRx.Async;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
public class GameEntry : MonoBehaviour
{
  public static BaseComponent Base { get; private set; }

  public static ConfigComponent Config { get; private set; }

  public static DataNodeComponent DataNode { get; private set; }

  public static DataTableComponent DataTable { get; private set; }

  public static DebuggerComponent Debugger { get; private set; }

  public static DownloadComponent Download { get; private set; }

  public static EntityComponent Entity { get; private set; }

  public static EventComponent Event { get; private set; }

  public static FsmComponent Fsm { get; private set; }

  public static LocalizationComponent Localization { get; private set; }

  public static NetworkComponent Network { get; private set; }

  public static ObjectPoolComponent ObjectPool { get; private set; }

  public static ProcedureComponent Procedure { get; private set; }

  public static ResourceComponent Resource { get; private set; }

  public static SceneComponent Scene { get; private set; }

  public static SettingComponent Setting { get; private set; }

  public static SoundComponent Sound { get; private set; }

  public static UIComponent UI { get; private set; }

  public static WebRequestComponent WebRequest { get; private set; }

  public static LuaComponent Lua { get; private set; }

  public static RendererComponent renderer { get; private set; }

  private static void InitBuiltinComponents()
  {
    GameEntry.Base = UnityGameFramework.Runtime.GameEntry.GetComponent<BaseComponent>();
    GameEntry.Config = UnityGameFramework.Runtime.GameEntry.GetComponent<ConfigComponent>();
    GameEntry.DataNode = UnityGameFramework.Runtime.GameEntry.GetComponent<DataNodeComponent>();
    GameEntry.DataTable = UnityGameFramework.Runtime.GameEntry.GetComponent<DataTableComponent>();
    GameEntry.Debugger = UnityGameFramework.Runtime.GameEntry.GetComponent<DebuggerComponent>();
    GameEntry.Download = UnityGameFramework.Runtime.GameEntry.GetComponent<DownloadComponent>();
    GameEntry.Entity = UnityGameFramework.Runtime.GameEntry.GetComponent<EntityComponent>();
    GameEntry.Event = UnityGameFramework.Runtime.GameEntry.GetComponent<EventComponent>();
    GameEntry.Fsm = UnityGameFramework.Runtime.GameEntry.GetComponent<FsmComponent>();
    GameEntry.Localization = UnityGameFramework.Runtime.GameEntry.GetComponent<LocalizationComponent>();
    GameEntry.Network = UnityGameFramework.Runtime.GameEntry.GetComponent<NetworkComponent>();
    GameEntry.ObjectPool = UnityGameFramework.Runtime.GameEntry.GetComponent<ObjectPoolComponent>();
    GameEntry.Procedure = UnityGameFramework.Runtime.GameEntry.GetComponent<ProcedureComponent>();
    GameEntry.Resource = UnityGameFramework.Runtime.GameEntry.GetComponent<ResourceComponent>();
    GameEntry.Scene = UnityGameFramework.Runtime.GameEntry.GetComponent<SceneComponent>();
    GameEntry.Setting = UnityGameFramework.Runtime.GameEntry.GetComponent<SettingComponent>();
    GameEntry.Sound = UnityGameFramework.Runtime.GameEntry.GetComponent<SoundComponent>();
    GameEntry.UI = UnityGameFramework.Runtime.GameEntry.GetComponent<UIComponent>();
    GameEntry.WebRequest = UnityGameFramework.Runtime.GameEntry.GetComponent<WebRequestComponent>();
    GameEntry.Lua = UnityGameFramework.Runtime.GameEntry.GetComponent<LuaComponent>();
    GameEntry.renderer = UnityGameFramework.Runtime.GameEntry.GetComponent<RendererComponent>();
  }

  private void Start()
  {
    this.InitConfig();
    GameEntry.InitBuiltinComponents();
    GameEntry.InitCustomComponents();
  }

  private void InitConfig() => UniTaskScheduler.UnobservedExceptionWriteLogType = LogType.Error;

  public static BuiltinDataComponent BuiltinData { get; private set; }

  private static void InitCustomComponents() => UniRx.Async.UniTaskExtensions.Forget(GameEntry.InitGame());

  private static async UniTask InitGame()
  {
    int num = await UniTask.DelayFrame(2);
    Debug.Log((object) $"[DevicePerformance] Current Device Level: {DevicePerformanceUtil.GetDevicePerformanceLevel()}, GPU: {SystemInfo.graphicsDeviceName}, RAM: {SystemInfo.systemMemorySize}MB");
    Debug.Log((object) "InitCustomComponents");
    UnityGameFramework.Runtime.GameEntry.GetComponent<LuaComponent>().Init();
    Debug.developerConsoleVisible = false;
    DOTween.Init();
    DOTween.useSafeMode = true;
    DOTween.debugMode = true;
    DOTween.logBehaviour = LogBehaviour.ErrorsOnly;
    DOTween.defaultRecyclable = true;
    DOTween.SetTweensCapacity(2000, 1000);
    MonoEventManager instance = MonoSingleton<MonoEventManager>.Instance;
    Singleton<LogManager>.GetInstance();
    InputManager.Init();
    AwaitableExtensions.SubscribeEvent();
    if ((bool) (Object) LoginSceneManager.Instance)
      LoginSceneManager.Instance.Init();
    if (!APPCofing.instance.debug)
      GameEntry.Debugger.ActiveWindow = false;
    else
      Jahro.OnRuntimeMethodLoad();
  }
}
