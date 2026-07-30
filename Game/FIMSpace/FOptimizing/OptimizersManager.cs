// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.OptimizersManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace FIMSpace.FOptimizing;

[AddComponentMenu("FImpossible Creations/Optimizers 2/Optimizers Manager", 11)]
[DefaultExecutionOrder(1001)]
public class OptimizersManager : MonoBehaviour, IDropHandler, IEventSystemHandler, IFHierarchyIcon
{
  [Tooltip("(DontDestroyOnLoad - untoggled just for package examples purpose!)\n\nWith this option enabled, manager will be never destroyed, even during changing scenes. This one manager can be used as only manager in whole game time")]
  public bool ExistThroughScenes = true;
  [Tooltip("You can use this parameter for global quality settings, max distance value for all optimizers will by multiplied by this value (It's not done dynamically - only new initialized optimizers will be affected by this parameter)")]
  [Range(0.5f, 1.5f)]
  public float GlobalMaxDistanceMultiplier = 1f;
  [Tooltip("You should use as many as you can optimizers with same LOD distances and LODs counts to get best from culling containers.\n\nThis number defines how many slots should pre define each container for target optimizers components.\n\nWhen you use many components with different LOD counts or different LOD distance settings and there is only few (for example 200) objects to optimize in each distance range / lod count set you should change this number to be lower to not prepare too much slots for target optimizers (tiny bit higer RAM usage if capacity size is too big)")]
  public int SingleContainerCapacity = 300;
  [Tooltip("Drawing Human Size Reference sprite in scene view next to manager's position")]
  public bool DrawHumanSizeRefIcon;
  public bool UpdateOptimizersSystem = true;
  public static bool DrawGizmos = false;
  public static readonly LayerMask LM_TransparentFX = (LayerMask) 1;
  private static OptimizersManager _get;
  [Tooltip("Main rendering camera reference")]
  public Camera TargetCamera;
  [Tooltip("If you use VR SDK or some auto main camera creation/assign logics, increase this value to for example 3 to let engine do main camera calculations and then assign new camera for optimizers automatically")]
  public int GetCameraAfter;
  private Camera _lastcamera;
  private static Camera _mainCam;
  private Vector3 previousCameraPositionMoveTrigger;
  private List<List<Optimizer_Base>> dynamicLists;
  private bool existThroughScenes;
  private bool initialized;
  public static bool AppIsQuitting = false;
  public bool UseDOTSProgressiveCulling;
  [Tooltip("Which Layers should be treated as obstacles in sight.\nIf it's the same like 'OptimizersCullingLayer' then only objects with optimizers will be able to cover other objects with optimizers.\nUse another layers to make them cover optimized objects (without optimizers will not be hidden - they will be just sight obstacles).")]
  public LayerMask ProgressiveCullingMask = (LayerMask) 16 /*0x10*/;
  [Tooltip("Layer for optimizers detection colliders, should be unique for better performance. (this layer will be applied for culling detection colliders generated when game starts)")]
  [FPD_Layers]
  public int OptimizersCullingLayer = 4;
  [Tooltip("Allowing raycasts going through objects with 'Is Obstacle = false' under OptimizerReference component. Means it can be used for example on lights -> can be occluded but can't occlude others")]
  public bool SupportNotObstacles = true;
  [Tooltip("Higher value = shorter time for disappearing objects outside camera frustum and higher precision but slightly bigger load on performance.\nIf your scene have a lot of small detail objects for culling you should put response quality higher but if your scenes have just many medium/sized objects with optimizers on then you can lower it.\nIf some objects starts to disappear and appear every few frames that means response quality is too low.")]
  [SerializeField]
  [Range(250f, 3000f)]
  private int ProgressiveResponseQuality = 1000;
  [Tooltip("Auto Set progress delay to hide objects")]
  public bool ProgAutoDelay = true;
  [Tooltip("Target progress time delay in seconds to hide objects")]
  [SerializeField]
  private float ProgCullDelay = 1.5f;
  private float dots_debug_drawRaysTimer;
  [Tooltip("Enabling drawing raycasts done for progressive culling")]
  public bool DebugProgressiveCasting;
  [Tooltip("Interval for drawing raycasts done by algorithm")]
  [Range(0.01f, 2f)]
  public float DebugProgrFreq = 1f;
  [Tooltip("Drawing all done raycasts, not only ones which hit optimizers")]
  [Range(0.0f, 1f)]
  public float DebugProgrAllAlpha;
  [Tooltip("Automatically refresh progressive culling range when screen size changes or camera's FOV")]
  public bool AutoDetectFOVAndScreenChange;
  private Vector2 dots_preScreen;
  private float dots_preFOV = 60f;
  private bool dots_triggerRefresh;
  private bool dots_paused;
  private NativeList<int> dots_VisibleIds;
  private NativeList<int> dots_HittedId;
  private NativeList<float> dots_DelayElapsed;
  private NativeList<JobHandle> dots_JobHandles;
  private NativeList<JobHandle> dots_JobHandlesTr;
  private NativeArray<float3> dots_Rays;
  private NativeArray<RaycastHit> dots_HitsResults;
  private NativeArray<RaycastCommand> dots_RayCommands;
  private NativeList<float3> dots_TransparentHitPoints;
  private NativeArray<RaycastHit> dots_TrHitsResults;
  private NativeArray<RaycastCommand> dots_TransparentRayCommands;
  private int dots_Progressed;
  private readonly List<Optimizer_Base> dots_OptimizersList = new List<Optimizer_Base>();
  private readonly Dictionary<Optimizer_Base, int> dots_OptToId = new Dictionary<Optimizer_Base, int>();
  private readonly Dictionary<int, Optimizer_Base> dots_IdToOpt = new Dictionary<int, Optimizer_Base>();
  private readonly List<int> dots_ToRemoveOpt = new List<int>();
  private static Mesh _mesh_cube;
  private static Mesh _mesh_sphere;
  public List<Optimizer_Base> notContainedStaticOptimizers = new List<Optimizer_Base>();
  public List<Optimizer_Base> notContainedDynamicOptimizers = new List<Optimizer_Base>();
  public List<Optimizer_Base> notContainedEffectiveOptimizers = new List<Optimizer_Base>();
  public List<Optimizer_Base> notContainedTriggerOptimizers = new List<Optimizer_Base>();
  private Optimizers_CullingContainer _editorToDrawContainer;
  [Header("Dynamic Optimization Parameters")]
  public bool Advanced;
  [Tooltip("Drawing during playmode info on screen")]
  public bool Debugging;
  [Tooltip("If camera is not moving or not rotating there will be ignored some of calculations")]
  public bool DetectCameraFreeze;
  internal static int RaycastsInThisFrame = 0;
  internal static int HiddenObjects = 0;
  [Tooltip("When you adding this component, algorithm is adapting this value as MainCamera Far Clipping planes are setted*\n\nAutomatic optimization distance values basing on main character size - Check human scale gizmo in scene view next to camera (It can need other adjustement anyway - depends of project needs)")]
  public float WorldScale = 2f;
  [Tooltip("What amount of units should move camera/optimized object in previous frame to trigger checking LOD state (if camera and object doesn't move checking LOD state will be ignored - optimization for system)")]
  public float MoveTreshold;
  [Tooltip("If you want to object checking be even quicker (in some cases can affect a little performance but will reponse much quicker)")]
  [Range(0.0f, 1f)]
  public float UpdateBoost;
  [Tooltip("You can define in which distances optimized objects should be prioritized lower for checking LOD state")]
  public float[] Distances;
  private Optimizers_DynamicClock[] clocks;
  private long totalTimeConsumption;
  private readonly List<Optimizers_Transitioning> transitioning = new List<Optimizers_Transitioning>();

  public static int InstantTransition { get; private set; }

  public string EditorIconPath
  {
    get => PlayerPrefs.GetInt("OptH", 1) == 0 ? "" : "FIMSpace/Optimizers 2/OptManagerIconSmall";
  }

  public void OnDrop(PointerEventData data)
  {
  }

  public static OptimizersManager Instance
  {
    get
    {
      if ((UnityEngine.Object) OptimizersManager._get == (UnityEngine.Object) null)
        OptimizersManager.GenerateOptimizersManager();
      return (UnityEngine.Object) OptimizersManager._get == (UnityEngine.Object) null ? UnityEngine.Object.FindObjectOfType<OptimizersManager>() : OptimizersManager._get;
    }
    private set => OptimizersManager._get = value;
  }

  public static bool Exists
  {
    get
    {
      if ((UnityEngine.Object) OptimizersManager._get == (UnityEngine.Object) null)
        UnityEngine.Object.FindObjectOfType<OptimizersManager>().SetGet();
      return (UnityEngine.Object) OptimizersManager._get != (UnityEngine.Object) null;
    }
  }

  public static Camera MainCamera
  {
    get
    {
      if ((UnityEngine.Object) OptimizersManager._mainCam == (UnityEngine.Object) null)
        OptimizersManager.GetMainCamera();
      return OptimizersManager._mainCam;
    }
    private set => OptimizersManager._mainCam = value;
  }

  private static void GenerateOptimizersManager()
  {
    OptimizersManager optimizersManager = UnityEngine.Object.FindObjectOfType<OptimizersManager>();
    if (!(bool) (UnityEngine.Object) optimizersManager)
    {
      GameObject gameObject = new GameObject("Generated Optimizers Manager");
      gameObject.transform.SetAsFirstSibling();
      optimizersManager = gameObject.AddComponent<OptimizersManager>();
    }
    OptimizersManager._get = optimizersManager;
    OptimizersManager.Instance = optimizersManager;
    if (!Application.isPlaying)
      return;
    OptimizersManager.Instance.Init();
  }

  private static void GetMainCamera(bool hard = false)
  {
    Camera mainCam = OptimizersManager._mainCam;
    Camera camera1 = Camera.main;
    if ((UnityEngine.Object) camera1 == (UnityEngine.Object) null)
    {
      camera1 = UnityEngine.Object.FindObjectOfType<Camera>();
      if ((bool) (UnityEngine.Object) camera1)
        Debug.LogWarning((object) "[OPTIMIZERS] There is no object with 'MainCamera' Tag!");
      else if (FEditor_OneShotLog.CanDrawLog("OptNoCamera", 10))
        Debug.LogWarning((object) "[OPTIMIZERS] There is no camera on the scene!");
    }
    OptimizersManager._mainCam = camera1;
    OptimizersManager.Instance.TargetCamera = camera1;
    Camera camera2 = camera1;
    if (!((UnityEngine.Object) mainCam != (UnityEngine.Object) camera2))
      return;
    OptimizersManager.SetNewMainCamera(camera1);
  }

  public void SetGet()
  {
    OptimizersManager objectOfType = UnityEngine.Object.FindObjectOfType<OptimizersManager>();
    bool flag = false;
    if ((bool) (UnityEngine.Object) objectOfType && (UnityEngine.Object) objectOfType != (UnityEngine.Object) this)
    {
      if (Application.isPlaying)
      {
        Debug.LogWarning((object) "[OPTIMIZERS] There can't be two Optimizers Managers at the same time! I'm removing new one!");
        UnityEngine.Object.Destroy((UnityEngine.Object) this);
        flag = true;
      }
      else
      {
        Debug.LogWarning((object) "[OPTIMIZERS EDITOR] There can't be two Optimizers Managers at the same time! I'm removing previous one!");
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) objectOfType);
        flag = true;
      }
    }
    if (flag)
      return;
    if ((UnityEngine.Object) OptimizersManager._get != (UnityEngine.Object) null && (UnityEngine.Object) OptimizersManager._get != (UnityEngine.Object) this)
    {
      if (Application.isPlaying)
      {
        Debug.LogWarning((object) "[OPTIMIZERS] There can't be two Optimizers Managers at the same time! I'm removing new one!");
        UnityEngine.Object.Destroy((UnityEngine.Object) this);
      }
      else
      {
        Debug.LogWarning((object) "[OPTIMIZERS EDITOR] There can't be two Optimizers Managers at the same time! I'm removing previous one!");
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) OptimizersManager._get);
      }
    }
    else
      OptimizersManager.Instance = this;
  }

  public static void SetNewMainCamera(Camera camera)
  {
    if ((UnityEngine.Object) camera == (UnityEngine.Object) null)
      return;
    OptimizersManager.MainCamera = camera;
    OptimizersManager.Instance._lastcamera = OptimizersManager.MainCamera;
    OptimizersManager.Instance.TargetCamera = OptimizersManager.MainCamera;
    foreach (Optimizer_Base containedStaticOptimizer in OptimizersManager.Instance.notContainedStaticOptimizers)
      containedStaticOptimizer.RefreshCamera(camera);
    foreach (Optimizer_Base dynamicOptimizer in OptimizersManager.Instance.notContainedDynamicOptimizers)
      dynamicOptimizer.RefreshCamera(camera);
    foreach (Optimizer_Base effectiveOptimizer in OptimizersManager.Instance.notContainedEffectiveOptimizers)
      effectiveOptimizer.RefreshCamera(camera);
    foreach (Optimizer_Base triggerOptimizer in OptimizersManager.Instance.notContainedTriggerOptimizers)
      triggerOptimizer.RefreshCamera(camera);
    OptimizersManager.SetNewMainCameraForContainers(camera);
    OptimizersManager.InstantTransition = 2;
    OptimizersManager.DOTS_RefreshCamera();
  }

  public static void SetNewMainCameraForContainers(Camera camera)
  {
    OptimizersManager.MainCamera = camera;
    if (OptimizersManager.Instance.CullingContainersIDSpecific != null)
    {
      foreach (KeyValuePair<int, Optimizers_CullingContainersList> keyValuePair in OptimizersManager.Instance.CullingContainersIDSpecific)
      {
        for (int index = 0; index < keyValuePair.Value.Count; ++index)
          keyValuePair.Value[index].SetNewCamera(camera);
      }
    }
    OptimizersManager.Instance.InitCameraFrustum();
  }

  public static void SwitchOptimizersOnOrOff(bool on = true, bool unhideAll = true)
  {
    if (!(bool) (UnityEngine.Object) OptimizersManager.Instance)
      return;
    OptimizersManager.Instance.enabled = on;
    if (unhideAll)
    {
      foreach (Optimizer_Base optimizerBase in UnityEngine.Object.FindObjectsOfType<Optimizer_Base>())
      {
        if (optimizerBase.CullingGroup != null)
          optimizerBase.CullingGroup.enabled = on;
        optimizerBase.SetLODLevel(0);
      }
    }
    else
    {
      foreach (Optimizer_Base optimizerBase in UnityEngine.Object.FindObjectsOfType<Optimizer_Base>())
      {
        if (optimizerBase.CullingGroup != null)
          optimizerBase.CullingGroup.enabled = on;
      }
    }
  }

  private static int GetDistanceTypesCount() => Enum.GetValues(typeof (EOptimizingDistance)).Length;

  private void Awake()
  {
    Optimizer_Base._RefreshHandleUnityLOD();
    OptimizersManager.AppIsQuitting = false;
    if (!Application.isPlaying)
      this.SetGet();
    else
      this.Init();
  }

  private void Start()
  {
    this.Init();
    if (this.GetCameraAfter <= 0)
      return;
    this.StartCoroutine(this.CGetCamera(this.GetCameraAfter));
  }

  private void Reset()
  {
    OptimizersManager.GetMainCamera();
    if (!(bool) (UnityEngine.Object) OptimizersManager.MainCamera)
      return;
    this.WorldScale = (float) Math.Round((double) OptimizersManager.MainCamera.farClipPlane / 520.0, 2);
  }

  public void Init()
  {
    if (this.initialized || !this.UpdateOptimizersSystem)
      return;
    this.SetGet();
    if ((UnityEngine.Object) OptimizersManager.Instance != (UnityEngine.Object) this)
    {
      OptimizersManager.Instance.CleanLevelDatas();
    }
    else
    {
      if (Application.isPlaying)
      {
        if (this.ExistThroughScenes)
        {
          UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
          this.existThroughScenes = true;
        }
        this.dynamicLists = new List<List<Optimizer_Base>>();
        this.CullingContainersIDSpecific = new Dictionary<int, Optimizers_CullingContainersList>();
        this.initialized = true;
        this.GenerateClocks();
        this.RefreshDistances();
        this.RunDynamicClocks();
      }
      OptimizersManager.InstantTransition = 0;
      this.InitCameraFrustum();
      OptimizersManager.AppIsQuitting = false;
      this.DOTS_Initialize();
    }
  }

  private void InitCameraFrustum()
  {
    if ((bool) (UnityEngine.Object) OptimizersManager.MainCamera)
      OptimizersManager.Instance.CurrentFrustumPlanes = GeometryUtility.CalculateFrustumPlanes(OptimizersManager.MainCamera);
    else
      OptimizersManager.Instance.CurrentFrustumPlanes = new Plane[6];
  }

  private void Update()
  {
    if (!this.UpdateOptimizersSystem)
      return;
    this.DOTS_PreUpdate();
  }

  private void LateUpdate()
  {
    if (!this.UpdateOptimizersSystem)
      return;
    if (!this.existThroughScenes && this.ExistThroughScenes)
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    if ((UnityEngine.Object) this.TargetCamera == (UnityEngine.Object) null)
    {
      OptimizersManager.GetMainCamera();
      OptimizersManager.SetNewMainCamera(this.TargetCamera);
      if ((UnityEngine.Object) this.TargetCamera != (UnityEngine.Object) null)
        Debug.Log((object) ("[OPTIMIZERS] New Camera detected and assigned! " + this.TargetCamera.name));
    }
    else
    {
      if ((UnityEngine.Object) this.TargetCamera != (UnityEngine.Object) OptimizersManager.MainCamera)
      {
        OptimizersManager.SetNewMainCamera(this.TargetCamera);
        Debug.Log((object) ("[OPTIMIZERS] New Camera detected and assigned! " + this.TargetCamera.name));
      }
      this.DOTS_PostUpdate();
      this.TransitionsUpdate();
      this.DynamicUpdate();
    }
    if (OptimizersManager.InstantTransition <= 0)
      return;
    --OptimizersManager.InstantTransition;
  }

  public void OnValidate()
  {
    if ((UnityEngine.Object) OptimizersManager.Instance != (UnityEngine.Object) this)
      return;
    if ((UnityEngine.Object) this._lastcamera != (UnityEngine.Object) this.TargetCamera)
      OptimizersManager.SetNewMainCamera(this.TargetCamera);
    if ((UnityEngine.Object) this.TargetCamera != (UnityEngine.Object) null && (UnityEngine.Object) this.TargetCamera != (UnityEngine.Object) OptimizersManager.MainCamera)
      OptimizersManager.MainCamera = this.TargetCamera;
    if ((double) this.WorldScale <= 0.0)
      this.WorldScale = 0.1f;
    if (!this.Advanced)
      this.MoveTreshold = this.WorldScale / (float) (150.0 * (1.0 + (double) this.UpdateBoost));
    this.RefreshDistances();
    if (!this.Advanced)
      this.Debugging = false;
    if (this.GetCameraAfter < 0)
      this.GetCameraAfter = 0;
    this.TargetCamera = OptimizersManager.MainCamera;
    if (this.SingleContainerCapacity < 25)
      this.SingleContainerCapacity = 25;
    if (this.SingleContainerCapacity > 10000)
      this.SingleContainerCapacity = 10000;
    this.DOTS_AutomaticallySetCullDelayDuration();
  }

  private IEnumerator CGetCamera(int framesDelay, bool hard = false)
  {
    for (int elapsed = 0; elapsed < framesDelay; ++elapsed)
      yield return (object) null;
    OptimizersManager.GetMainCamera(hard);
  }

  private void CleanLevelDatas()
  {
    for (int index = this.transitioning.Count - 1; index >= 0; --index)
    {
      if (this.transitioning[index] == null)
        this.transitioning.RemoveAt(index);
      else if ((UnityEngine.Object) this.transitioning[index].Optimizer == (UnityEngine.Object) null)
        this.transitioning.RemoveAt(index);
      else if (this.transitioning[index].Finished)
        this.transitioning.RemoveAt(index);
    }
    for (int index = this.notContainedDynamicOptimizers.Count - 1; index >= 0; --index)
    {
      if ((UnityEngine.Object) this.notContainedDynamicOptimizers[index] == (UnityEngine.Object) null)
        this.notContainedDynamicOptimizers.RemoveAt(index);
    }
    for (int index = this.notContainedEffectiveOptimizers.Count - 1; index >= 0; --index)
    {
      if ((UnityEngine.Object) this.notContainedEffectiveOptimizers[index] == (UnityEngine.Object) null)
        this.notContainedEffectiveOptimizers.RemoveAt(index);
    }
    for (int index = this.notContainedStaticOptimizers.Count - 1; index >= 0; --index)
    {
      if ((UnityEngine.Object) this.notContainedStaticOptimizers[index] == (UnityEngine.Object) null)
        this.notContainedStaticOptimizers.RemoveAt(index);
    }
    for (int index = this.notContainedTriggerOptimizers.Count - 1; index >= 0; --index)
    {
      if ((UnityEngine.Object) this.notContainedTriggerOptimizers[index] == (UnityEngine.Object) null)
        this.notContainedTriggerOptimizers.RemoveAt(index);
    }
    OptimizersManager.GetMainCamera(true);
    if (!((UnityEngine.Object) OptimizersManager.MainCamera == (UnityEngine.Object) null))
      return;
    Debug.Log((object) "[OPTIMIZERS WARNING] NO MAIN CAMERA DETECTED!");
  }

  private void OnApplicationQuit() => OptimizersManager.AppIsQuitting = true;

  public void SetGlobalMaxDistanceMultiplier(float value)
  {
    this.GlobalMaxDistanceMultiplier = value;
  }

  private IEnumerator QueueAddCamera(Camera camera)
  {
    yield return (object) new WaitForEndOfFrame();
    yield return (object) new WaitForEndOfFrame();
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    Vector3 pos = camera.transform.position;
    Quaternion rot = camera.transform.rotation;
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    yield return (object) new WaitForEndOfFrame();
    yield return (object) new WaitForEndOfFrame();
    camera.transform.SetPositionAndRotation(Vector3.one * 10000f, Quaternion.Euler(-90f, 0.0f, 0.0f));
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    if (!((UnityEngine.Object) camera == (UnityEngine.Object) null))
    {
      OptimizersManager.MainCamera = camera;
      OptimizersManager.Instance._lastcamera = OptimizersManager.MainCamera;
      OptimizersManager.Instance.TargetCamera = OptimizersManager.MainCamera;
      foreach (Optimizer_Base containedStaticOptimizer in OptimizersManager.Instance.notContainedStaticOptimizers)
        containedStaticOptimizer.RefreshCamera(camera);
      foreach (Optimizer_Base dynamicOptimizer in OptimizersManager.Instance.notContainedDynamicOptimizers)
        dynamicOptimizer.RefreshCamera(camera);
      foreach (Optimizer_Base effectiveOptimizer in OptimizersManager.Instance.notContainedEffectiveOptimizers)
        effectiveOptimizer.RefreshCamera(camera);
      foreach (Optimizer_Base triggerOptimizer in OptimizersManager.Instance.notContainedTriggerOptimizers)
        triggerOptimizer.RefreshCamera(camera);
      OptimizersManager.SetNewMainCameraForContainers(camera);
      OptimizersManager.InstantTransition = 2;
      OptimizersManager.DOTS_RefreshCamera();
      if (pos != Vector3.one * 10000f)
        camera.transform.SetPositionAndRotation(pos, rot);
    }
  }

  private void DOTS_Initialize()
  {
    if (!OptimizersManager.Instance.UseDOTSProgressiveCulling)
      return;
    this.dots_VisibleIds = new NativeList<int>((Allocator.Persistent));
    this.dots_HittedId = new NativeList<int>((Allocator.Persistent));
    this.dots_DelayElapsed = new NativeList<float>((Allocator.Persistent));
    this.dots_JobHandles = new NativeList<JobHandle>((Allocator.Persistent));
    this.dots_JobHandlesTr = new NativeList<JobHandle>((Allocator.Persistent));
    OptimizersManager.Instance.dots_TransparentHitPoints = new NativeList<float3>((Allocator.Persistent));
    OptimizersManager._mesh_cube = OptimizersManager.CreatePrimitiveMesh(PrimitiveType.Cube);
    OptimizersManager._mesh_sphere = OptimizersManager.CreatePrimitiveMesh(PrimitiveType.Sphere);
    OptimizersManager.DOTS_RefreshCamera();
    this.DOTS_AutomaticallySetCullDelayDuration();
  }

  public static void DOTS_RefreshCamera()
  {
    if (!OptimizersManager.Instance.UseDOTSProgressiveCulling)
      return;
    if (OptimizersManager.Instance.dots_RayCommands.IsCreated)
      OptimizersManager.Instance.dots_RayCommands.Dispose();
    OptimizersManager.Instance.dots_RayCommands = new NativeArray<RaycastCommand>(OptimizersManager.Instance.ProgressiveResponseQuality, Allocator.Persistent);
    OptimizersManager.Instance.dots_HitsResults = new NativeArray<RaycastHit>(OptimizersManager.Instance.ProgressiveResponseQuality, Allocator.Persistent);
    OptimizersManager.Instance.DOTS_RefreshRaycastFrustum();
    OptimizersManager.Instance.dots_preScreen = new Vector2((float) Screen.width, (float) Screen.height);
    if (!((UnityEngine.Object) OptimizersManager.Instance.TargetCamera != (UnityEngine.Object) null))
      return;
    OptimizersManager.Instance.dots_preFOV = OptimizersManager.Instance.TargetCamera.fieldOfView;
  }

  private void DOTS_PreUpdate()
  {
    if (!OptimizersManager.Instance.UseDOTSProgressiveCulling)
      return;
    if (this.AutoDetectFOVAndScreenChange)
      this.DOTS_CheckScreenAndFOVChange();
    this.DOTS_ScheduleRaycasting();
    if (!this.SupportNotObstacles)
      return;
    this.DOTS_ScheduleTrasnparentRaycasting();
  }

  private void DOTS_PostUpdate()
  {
    if (!OptimizersManager.Instance.UseDOTSProgressiveCulling)
      return;
    JobHandle.CompleteAll((this.dots_JobHandles));
    if (this.SupportNotObstacles)
    {
      JobHandle.CompleteAll((this.dots_JobHandlesTr));
      this.dots_TransparentHitPoints.Clear();
    }
    this.ApplyHitsResults(this.dots_HitsResults);
    if (this.SupportNotObstacles)
      this.ApplyHitsResults(this.dots_TrHitsResults);
    IJobExtensions.Schedule<OptimizersManager.GetResultsJob>(new OptimizersManager.GetResultsJob()
    {
      visible = this.dots_VisibleIds,
      hitted = this.dots_HittedId,
      elapsed = this.dots_DelayElapsed
    }).Complete();
    int num = 0;
    while (num < this.dots_VisibleIds.Length)
    {
      int dotsVisibleId = this.dots_VisibleIds[num];
      try
      {
        if ((double) this.dots_DelayElapsed[num] > (double) this.ProgCullDelay)
        {
          this.dots_IdToOpt[dotsVisibleId].DOTSObstacleCheck(false);
          this.dots_VisibleIds.RemoveAtSwapBack(num);
          this.dots_DelayElapsed.RemoveAtSwapBack(num);
        }
        else
        {
          this.dots_IdToOpt[dotsVisibleId].DOTSObstacleCheck(true);
          ++num;
        }
      }
      catch (MissingReferenceException ex)
      {
        this.dots_ToRemoveOpt.Add(dotsVisibleId);
        ++num;
      }
    }
    this.DOTS_HandleRemoving();
    if (!this.DebugProgressiveCasting)
      return;
    this.dots_debug_drawRaysTimer -= Time.deltaTime;
    if ((double) this.dots_debug_drawRaysTimer >= 0.0)
      return;
    this.dots_debug_drawRaysTimer = this.DebugProgrFreq;
    this.DOTS_DebugDrawRaycasts();
  }

  private void ApplyHitsResults(NativeArray<RaycastHit> results)
  {
    for (int index = 0; index < results.Length; ++index)
    {
      RaycastHit raycastHit = results[index];
      if ((UnityEngine.Object) raycastHit.collider != (UnityEngine.Object) null)
      {
        raycastHit = results[index];
        OptimizersReference component = raycastHit.collider.GetComponent<OptimizersReference>();
        if ((bool) (UnityEngine.Object) component)
        {
          if ((UnityEngine.Object) component.Parent == (UnityEngine.Object) null)
          {
            UnityEngine.Object.Destroy((UnityEngine.Object) component);
          }
          else
          {
            ref NativeList<int> local1 = ref this.dots_HittedId;
            int num = this.dots_OptToId[component.Parent];
            ref int local2 = ref num;
            local1.Add(ref local2);
            if (this.SupportNotObstacles && !component.IsObstacle)
            {
              ref NativeList<float3> local3 = ref this.dots_TransparentHitPoints;
              raycastHit = results[index];
              Vector3 point = raycastHit.point;
              raycastHit = results[index];
              Vector3 normal = raycastHit.normal;
              raycastHit = results[index];
              double distance = (double) raycastHit.distance;
              Vector3 vector3 = normal * (float) distance * 0.01f;
              float3 float3 = (float3) (point - vector3);
              ref float3 local4 = ref float3;
              local3.Add(ref local4);
            }
          }
        }
      }
    }
  }

  private void DOTS_CheckScreenAndFOVChange()
  {
    Vector2 vector2 = new Vector2((float) Screen.width, (float) Screen.height);
    if (this.dots_preScreen != vector2)
      this.dots_triggerRefresh = true;
    else if ((UnityEngine.Object) this.TargetCamera != (UnityEngine.Object) null && (double) this.dots_preFOV != (double) this.TargetCamera.fieldOfView)
      this.dots_triggerRefresh = true;
    if (!this.dots_paused && Application.isFocused && Application.isPlaying && this.dots_triggerRefresh)
    {
      OptimizersManager.DOTS_RefreshCamera();
      this.dots_triggerRefresh = false;
    }
    if ((UnityEngine.Object) this.TargetCamera != (UnityEngine.Object) null)
      this.dots_preFOV = this.TargetCamera.fieldOfView;
    this.dots_preScreen = vector2;
  }

  private void OnApplicationPause(bool pause) => this.dots_paused = pause;

  private Transform DOTS_GenerateContainerFor(Transform parent, Vector3 localOffset)
  {
    Transform transform = new GameObject("Optimizers-DOTS Culling Helper").transform;
    transform.SetParent(parent.transform);
    transform.localPosition = localOffset;
    transform.localRotation = Quaternion.identity;
    transform.localScale = Vector3.one;
    return transform;
  }

  private void DOTS_AttachCollider(
    Transform parent,
    Mesh collision,
    Optimizer_Base optimizer,
    bool isObstacle)
  {
    MeshCollider meshCollider = parent.gameObject.AddComponent<MeshCollider>();
    meshCollider.gameObject.layer = this.OptimizersCullingLayer;
    meshCollider.sharedMesh = collision;
    OptimizersReference optimizersReference = parent.gameObject.AddComponent<OptimizersReference>();
    optimizersReference.Parent = optimizer;
    optimizersReference.IsObstacle = isObstacle;
  }

  private void DOTS_AddToCullingLists(Optimizer_Base optimizer, int id)
  {
    this.dots_IdToOpt.Add(id, optimizer);
    this.dots_OptToId.Add(optimizer, id);
    this.dots_OptimizersList.Add(optimizer);
  }

  private void DOTS_ScheduleRaycasting()
  {
    this.dots_JobHandles.Clear();
    this.dots_HittedId.Clear();
    OptimizersManager.CreateRayCommandsJob jobData1 = new OptimizersManager.CreateRayCommandsJob()
    {
      position = (float3) OptimizersManager.MainCamera.transform.position,
      rotation = (quaternion) OptimizersManager.MainCamera.transform.rotation,
      rayCastCycleOffset = this.dots_Progressed,
      rayDirs = this.dots_Rays,
      maxDistance = OptimizersManager.MainCamera.farClipPlane,
      mask = (int) this.ProgressiveCullingMask,
      rayCommands = this.dots_RayCommands
    };
    ref NativeList<JobHandle> local1 = ref this.dots_JobHandles;
    JobHandle jobHandle1 = IJobParallelForExtensions.Schedule<OptimizersManager.CreateRayCommandsJob>(jobData1, this.ProgressiveResponseQuality, 64 /*0x40*/);
    ref JobHandle local2 = ref jobHandle1;
    local1.Add(ref local2);
    this.dots_Progressed += this.ProgressiveResponseQuality;
    if (this.dots_Progressed >= this.dots_Rays.Length - this.ProgressiveResponseQuality)
      this.dots_Progressed = 0;
    JobHandle.CompleteAll((this.dots_JobHandles));
    this.dots_JobHandles.Clear();
    ref NativeList<JobHandle> local3 = ref this.dots_JobHandles;
    JobHandle jobHandle2 = RaycastCommand.ScheduleBatch(this.dots_RayCommands, this.dots_HitsResults, 1);
    ref JobHandle local4 = ref jobHandle2;
    local3.Add(ref local4);
    OptimizersManager.CullingDelayJob cullingDelayJob = new OptimizersManager.CullingDelayJob()
    {
      elapsed = this.dots_DelayElapsed,
      delta = Time.deltaTime
    };
    ref NativeList<JobHandle> local5 = ref this.dots_JobHandles;
    OptimizersManager.CullingDelayJob jobData2 = cullingDelayJob;
    jobHandle2 = new JobHandle();
    JobHandle dependsOn = jobHandle2;
    jobHandle2 = IJobExtensions.Schedule<OptimizersManager.CullingDelayJob>(jobData2, dependsOn);
    ref JobHandle local6 = ref jobHandle2;
    local5.Add(ref local6);
  }

  private void DOTS_ScheduleTrasnparentRaycasting()
  {
    this.dots_JobHandlesTr.Clear();
    if (OptimizersManager.Instance.dots_TrHitsResults.IsCreated)
      OptimizersManager.Instance.dots_TrHitsResults.Dispose();
    OptimizersManager.Instance.dots_TrHitsResults = new NativeArray<RaycastHit>(this.dots_TransparentHitPoints.Length, Allocator.Persistent);
    if (OptimizersManager.Instance.dots_TransparentRayCommands.IsCreated)
      OptimizersManager.Instance.dots_TransparentRayCommands.Dispose();
    OptimizersManager.Instance.dots_TransparentRayCommands = new NativeArray<RaycastCommand>(this.dots_TransparentHitPoints.Length, Allocator.Persistent);
    OptimizersManager.CreateTransparentRayCommandsJob jobData = new OptimizersManager.CreateTransparentRayCommandsJob()
    {
      position = (float3) OptimizersManager.MainCamera.transform.position,
      rayPoints = this.dots_TransparentHitPoints,
      maxDistance = OptimizersManager.MainCamera.farClipPlane,
      mask = (int) this.ProgressiveCullingMask,
      rayCommands = this.dots_TransparentRayCommands
    };
    ref NativeList<JobHandle> local1 = ref this.dots_JobHandlesTr;
    JobHandle jobHandle1 = IJobParallelForExtensions.Schedule<OptimizersManager.CreateTransparentRayCommandsJob>(jobData, this.dots_TransparentHitPoints.Length, 32 /*0x20*/);
    ref JobHandle local2 = ref jobHandle1;
    local1.Add(ref local2);
    JobHandle.CompleteAll((this.dots_JobHandlesTr));
    this.dots_JobHandlesTr.Clear();
    ref NativeList<JobHandle> local3 = ref this.dots_JobHandlesTr;
    JobHandle jobHandle2 = RaycastCommand.ScheduleBatch(this.dots_TransparentRayCommands, this.dots_TrHitsResults, 1);
    ref JobHandle local4 = ref jobHandle2;
    local3.Add(ref local4);
  }

  public void DOTS_AddOptimizer(Optimizer_Base optimizer)
  {
    if ((UnityEngine.Object) optimizer == (UnityEngine.Object) null || !optimizer.UseDOTS || !OptimizersManager.Instance.UseDOTSProgressiveCulling)
      return;
    int instanceId = optimizer.GetInstanceID();
    if (this.dots_IdToOpt.ContainsKey(instanceId) || this.dots_OptimizersList.Contains(optimizer))
      return;
    bool flag = true;
    if (optimizer.DOTSDetection == EDOTSDetection.Auto && optimizer.DOTSMeshData != null && optimizer.DOTSMeshData.Count != 0)
    {
      for (int index = 0; index < optimizer.DOTSMeshData.Count; ++index)
      {
        if ((UnityEngine.Object) optimizer.DOTSMeshData[index].SharedMesh != (UnityEngine.Object) null && (UnityEngine.Object) optimizer.DOTSMeshData[index].SceneTransform != (UnityEngine.Object) null)
        {
          flag = false;
          break;
        }
      }
    }
    bool isObstacle = optimizer.DOTSObstacleType == EDOTSObstacle.StopRays || optimizer.DOTSObstacleType == EDOTSObstacle.Auto;
    if (optimizer.DOTSObstacleType == EDOTSObstacle.Auto)
    {
      for (int i = 0; i < optimizer.GetToOptimizeCount() && isObstacle; ++i)
      {
        Component optimizedComponent = optimizer.GetOptimizedComponent(i);
        if (!((UnityEngine.Object) optimizedComponent == (UnityEngine.Object) null))
        {
          if ((bool) (UnityEngine.Object) (optimizedComponent as SkinnedMeshRenderer))
            isObstacle = false;
          if ((bool) (UnityEngine.Object) (optimizedComponent as Light))
            isObstacle = false;
          if ((bool) (UnityEngine.Object) (optimizedComponent as ParticleSystem))
            isObstacle = false;
        }
      }
    }
    if (!this.SupportNotObstacles && !isObstacle)
      return;
    if (optimizer.DOTSDetection == EDOTSDetection.Custom)
    {
      foreach (OptimizersReference componentsInAllChild in Optimizer_Base.FindComponentsInAllChildren<OptimizersReference>(optimizer.transform))
      {
        if (!((UnityEngine.Object) componentsInAllChild.Parent != (UnityEngine.Object) null) || !((UnityEngine.Object) componentsInAllChild.Parent != (UnityEngine.Object) optimizer))
        {
          componentsInAllChild.Parent = optimizer;
          componentsInAllChild.gameObject.layer = this.OptimizersCullingLayer;
        }
      }
    }
    else if (flag)
    {
      Transform parent = (Transform) null;
      Mesh collision = (Mesh) null;
      if (optimizer.DOTSDetection != EDOTSDetection.Auto)
      {
        parent = this.DOTS_GenerateContainerFor(optimizer.transform, optimizer.DOTSOffset);
        if (optimizer.DOTSDetection == EDOTSDetection.Cube)
        {
          parent.localScale = optimizer.DOTSSize;
          collision = OptimizersManager._mesh_cube;
        }
        else
        {
          parent.localScale = Vector3.one * optimizer.DOTSRadius * 2f;
          collision = OptimizersManager._mesh_sphere;
        }
      }
      if ((UnityEngine.Object) parent == (UnityEngine.Object) null || (UnityEngine.Object) collision == (UnityEngine.Object) null)
        return;
      this.DOTS_AttachCollider(parent, collision, optimizer, isObstacle);
    }
    else if (optimizer.DOTSDetection == EDOTSDetection.Auto)
    {
      for (int index = 0; index < optimizer.DOTSMeshData.Count; ++index)
      {
        Optimizer_Base.DOTS_DetectionData dotsDetectionData = optimizer.DOTSMeshData[index];
        if (dotsDetectionData != null && !((UnityEngine.Object) dotsDetectionData.SceneTransform == (UnityEngine.Object) null) && !((UnityEngine.Object) dotsDetectionData.SharedMesh == (UnityEngine.Object) null))
          this.DOTS_AttachCollider(this.DOTS_GenerateContainerFor(dotsDetectionData.SceneTransform, Vector3.zero), dotsDetectionData.SharedMesh, optimizer, isObstacle);
      }
    }
    this.DOTS_AddToCullingLists(optimizer, instanceId);
    optimizer.DOTSObstacleCheck(false);
  }

  public void DOTS_RemoveOptimizer(Optimizer_Base optimizer)
  {
    if (!OptimizersManager.Instance.UseDOTSProgressiveCulling)
      return;
    if (optimizer.UseDOTS && this.dots_OptimizersList.Contains(optimizer))
      this.dots_OptimizersList.Remove(optimizer);
    if (!this.dots_IdToOpt.ContainsValue(optimizer))
      return;
    this.dots_ToRemoveOpt.Add(this.dots_IdToOpt.First<KeyValuePair<int, Optimizer_Base>>((Func<KeyValuePair<int, Optimizer_Base>, bool>) (findId => (UnityEngine.Object) findId.Value == (UnityEngine.Object) optimizer)).Key);
  }

  private void DOTS_HandleRemoving()
  {
    if (!OptimizersManager.Instance.UseDOTSProgressiveCulling)
      return;
    for (int index = 0; index < this.dots_ToRemoveOpt.Count; ++index)
      this.DOTS_InternalRemove(this.dots_ToRemoveOpt[index]);
    this.dots_ToRemoveOpt.Clear();
  }

  private void DOTS_InternalRemove(int id)
  {
    if (!OptimizersManager.Instance.UseDOTSProgressiveCulling || !this.dots_IdToOpt.ContainsKey(id))
      return;
    this.dots_IdToOpt.Remove(id);
    int num = NativeArrayExtensions.IndexOf<int, int>(this.dots_VisibleIds, id);
    if (num < 0)
      return;
    this.dots_VisibleIds.RemoveAtSwapBack(num);
    this.dots_DelayElapsed.RemoveAtSwapBack(num);
  }

  private static Mesh CreatePrimitiveMesh(PrimitiveType type)
  {
    GameObject primitive = GameObject.CreatePrimitive(type);
    Mesh sharedMesh = primitive.GetComponent<MeshFilter>().sharedMesh;
    UnityEngine.Object.Destroy((UnityEngine.Object) primitive);
    return sharedMesh;
  }

  private float DOTS_PointDisperse(int index, int baseV)
  {
    float num1 = 0.0f;
    float num2 = 1f / (float) baseV;
    int num3 = index;
    while (num3 > 0)
    {
      num1 += num2 * (float) (num3 % baseV);
      num3 = Mathf.FloorToInt((float) (num3 / baseV));
      num2 /= (float) baseV;
    }
    return num1;
  }

  private void DOTS_RefreshRaycastFrustum()
  {
    int length = Mathf.RoundToInt((float) (Screen.width * Screen.height / 4) / (float) this.ProgressiveResponseQuality) * this.ProgressiveResponseQuality;
    if (this.dots_Rays.IsCreated)
      this.dots_Rays.Dispose();
    this.dots_Rays = new NativeArray<float3>(length, Allocator.Persistent);
    Vector3 position = OptimizersManager.MainCamera.transform.position;
    quaternion rotation = (quaternion) OptimizersManager.MainCamera.transform.rotation;
    float fieldOfView = OptimizersManager.MainCamera.fieldOfView;
    ++OptimizersManager.MainCamera.fieldOfView;
    OptimizersManager.MainCamera.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
    for (int index = 0; index < this.dots_Rays.Length; ++index)
    {
      Vector2 vector2 = new Vector2(this.DOTS_PointDisperse(index, 2), this.DOTS_PointDisperse(index, 3));
      Ray ray = OptimizersManager.MainCamera.ViewportPointToRay(new Vector3(vector2.x, vector2.y, 0.0f));
      this.dots_Rays[index] = (float3) ray.direction;
    }
    OptimizersManager.MainCamera.transform.SetPositionAndRotation(position, (Quaternion) rotation);
    OptimizersManager.MainCamera.fieldOfView = fieldOfView;
  }

  private void DOTS_DebugDrawRaycasts()
  {
    NativeArray<RaycastHit> dotsHitsResults = this.dots_HitsResults;
    NativeArray<RaycastHit> dotsTrHitsResults = this.dots_TrHitsResults;
    Color color1 = new Color(0.9f, 0.25f, 0.4f, 0.02f * this.DebugProgrAllAlpha);
    if ((double) this.DebugProgrAllAlpha > 0.0)
    {
      if ((double) this.DebugProgrFreq < 0.30000001192092896)
        this.DebugProgrFreq = 0.3f;
      for (int index = 0; index < this.dots_Rays.Length; ++index)
        Debug.DrawRay(OptimizersManager.MainCamera.transform.position, OptimizersManager.MainCamera.transform.rotation * (Vector3) this.dots_Rays[index] * OptimizersManager.MainCamera.farClipPlane, color1, UnityEngine.Random.Range(0.35f, 0.9f) * this.DebugProgrFreq);
    }
    Color color2 = new Color(0.0f, 1f, 0.0f, 0.75f);
    Color color3 = new Color(0.0f, 0.0f, 0.0f, 0.5f);
    Color color4 = new Color(0.8f, 0.8f, 0.8f, 0.1f);
    for (int index = 0; index < dotsHitsResults.Length; ++index)
    {
      if ((bool) (UnityEngine.Object) dotsHitsResults[index].collider)
      {
        if ((bool) (UnityEngine.Object) dotsHitsResults[index].collider.gameObject.GetComponent<OptimizersReference>())
        {
          if (dotsHitsResults[index].collider.gameObject.GetComponent<OptimizersReference>().IsObstacle)
            Debug.DrawLine(OptimizersManager.MainCamera.transform.position, dotsHitsResults[index].point, color2, UnityEngine.Random.Range(0.8f, 1f) * this.DebugProgrFreq);
          else
            Debug.DrawLine(OptimizersManager.MainCamera.transform.position, dotsHitsResults[index].point, color4, UnityEngine.Random.Range(0.8f, 1f) * this.DebugProgrFreq);
        }
        else
          Debug.DrawLine(OptimizersManager.MainCamera.transform.position, dotsHitsResults[index].point, color3, UnityEngine.Random.Range(0.8f, 1f) * this.DebugProgrFreq);
      }
    }
    if (!this.SupportNotObstacles)
      return;
    if (this.dots_TransparentHitPoints.Length > 0)
    {
      Color color5 = new Color(0.8f, 0.8f, 0.8f, 0.01f);
      for (int index = 0; index < this.dots_TransparentHitPoints.Length; ++index)
      {
        Vector3 vector3 = (Vector3) this.dots_TransparentHitPoints[index] - OptimizersManager.MainCamera.transform.position;
        Debug.DrawRay((Vector3) this.dots_TransparentHitPoints[index], vector3.normalized * (OptimizersManager.MainCamera.farClipPlane - vector3.magnitude), color5, UnityEngine.Random.Range(0.8f, 1f) * this.DebugProgrFreq);
      }
    }
    color2 = new Color(0.0f, 1f, 1f, 1f);
    for (int index = 0; index < dotsTrHitsResults.Length; ++index)
    {
      if ((bool) (UnityEngine.Object) dotsTrHitsResults[index].collider)
      {
        if ((bool) (UnityEngine.Object) dotsTrHitsResults[index].collider.gameObject.GetComponent<OptimizersReference>())
        {
          if (dotsTrHitsResults[index].collider.gameObject.GetComponent<OptimizersReference>().IsObstacle)
            Debug.DrawLine(OptimizersManager.MainCamera.transform.position, dotsTrHitsResults[index].point, color2, UnityEngine.Random.Range(0.8f, 1f) * this.DebugProgrFreq);
          else
            Debug.DrawLine(OptimizersManager.MainCamera.transform.position, dotsTrHitsResults[index].point, color4, UnityEngine.Random.Range(0.8f, 1f) * this.DebugProgrFreq);
        }
        else
          Debug.DrawLine(OptimizersManager.MainCamera.transform.position, dotsTrHitsResults[index].point, color3, UnityEngine.Random.Range(0.8f, 1f) * this.DebugProgrFreq);
      }
    }
  }

  private void DOTS_Dispose()
  {
    if (!OptimizersManager.Instance.UseDOTSProgressiveCulling)
      return;
    if (this.dots_JobHandles.IsCreated && this.dots_JobHandles.Length > 0)
    {
      JobHandle.CompleteAll((this.dots_JobHandles));
      this.dots_JobHandles.Dispose();
    }
    if (this.dots_Rays.IsCreated)
      this.dots_Rays.Dispose();
    if (this.dots_VisibleIds.IsCreated)
      this.dots_VisibleIds.Dispose();
    if (this.dots_HittedId.IsCreated)
      this.dots_HittedId.Dispose();
    if (this.dots_DelayElapsed.IsCreated)
      this.dots_DelayElapsed.Dispose();
    this.dots_RayCommands.Dispose();
    this.dots_HitsResults.Dispose();
    this.dots_TransparentHitPoints.Dispose();
    if (!this.SupportNotObstacles)
      return;
    this.dots_TransparentRayCommands.Dispose();
    this.dots_TrHitsResults.Dispose();
  }

  public void DOTS_AutomaticallySetCullDelayDuration()
  {
    if (!this.ProgAutoDelay)
      return;
    float num1 = Mathf.Lerp(1f, 0.65f, this.UpdateBoost);
    float num2 = Mathf.Lerp(1f, 0.75f, this.UpdateBoost);
    if (this.ProgressiveResponseQuality < 1000)
      this.ProgCullDelay = Mathf.Lerp(3.5f * num1, 2f * num1, Mathf.InverseLerp(100f, 1000f, (float) this.ProgressiveResponseQuality));
    else
      this.ProgCullDelay = Mathf.Lerp(2f * num1, 0.5f * num2, Mathf.InverseLerp(1000f, 6000f, (float) this.ProgressiveResponseQuality));
  }

  public Dictionary<int, Optimizers_CullingContainersList> CullingContainersIDSpecific { get; private set; }

  internal void AddToContainer(Optimizer_Base optimizer)
  {
    if (this.CullingContainersIDSpecific == null || !this.UpdateOptimizersSystem || (UnityEngine.Object) optimizer == (UnityEngine.Object) null)
      return;
    Optimizers_CullingContainer cullingContainer = (Optimizers_CullingContainer) null;
    Optimizers_CullingContainersList cullingContainersList;
    if (this.CullingContainersIDSpecific.TryGetValue(optimizer.ContainerGeneratedID, out cullingContainersList))
    {
      if (!optimizer.UseMultiShape)
      {
        for (int index = 0; index < cullingContainersList.Count; ++index)
        {
          if (cullingContainersList[index].HaveFreeSlots)
          {
            cullingContainer = cullingContainersList[index];
            break;
          }
        }
      }
      else
      {
        for (int index = 0; index < cullingContainersList.Count; ++index)
        {
          if (cullingContainersList[index].HaveFreeSlots && cullingContainersList[index].Optimizers.Length - cullingContainersList[index].SlotsTaken > optimizer.Shapes.Count + 1)
          {
            cullingContainer = cullingContainersList[index];
            break;
          }
        }
      }
      if (cullingContainer == null)
      {
        cullingContainer = this.GenerateNewContainer(optimizer);
        cullingContainersList.Add(cullingContainer);
      }
    }
    else
    {
      cullingContainersList = new Optimizers_CullingContainersList(optimizer.ContainerGeneratedID);
      cullingContainer = this.GenerateNewContainer(optimizer);
      cullingContainersList.Add(cullingContainer);
      this.CullingContainersIDSpecific.Add(optimizer.ContainerGeneratedID, cullingContainersList);
    }
    cullingContainer.AddOptimizer(optimizer);
    this.DOTS_AddOptimizer(optimizer);
  }

  private Optimizers_CullingContainer GenerateNewContainer(Optimizer_Base optimizer)
  {
    Optimizers_CullingContainer newContainer = new Optimizers_CullingContainer(this.SingleContainerCapacity);
    try
    {
      newContainer.InitializeContainer(optimizer.ContainerGeneratedID, optimizer.GetDistanceMeasures(), this.TargetCamera);
    }
    catch (Exception ex)
    {
    }
    return newContainer;
  }

  internal void RemoveFromContainer(Optimizer_Base optimizer)
  {
    if (!this.UpdateOptimizersSystem || (UnityEngine.Object) optimizer == (UnityEngine.Object) null)
      return;
    this.DOTS_RemoveOptimizer(optimizer);
    optimizer.OwnerContainer.RemoveOptimizer(optimizer);
  }

  private void OnDestroy()
  {
    this.ClearCullingContainers();
    this.DOTS_Dispose();
  }

  internal void ClearCullingContainers()
  {
    if (!this.UpdateOptimizersSystem || this.CullingContainersIDSpecific == null)
      return;
    foreach (KeyValuePair<int, Optimizers_CullingContainersList> keyValuePair in this.CullingContainersIDSpecific)
      keyValuePair.Value.Dispose();
    this.CullingContainersIDSpecific.Clear();
  }

  internal void SwitchCullingContainers(bool enable)
  {
    if (!this.UpdateOptimizersSystem || this.CullingContainersIDSpecific == null)
      return;
    foreach (KeyValuePair<int, Optimizers_CullingContainersList> keyValuePair in this.CullingContainersIDSpecific)
    {
      for (int index = 0; index < keyValuePair.Value.Count; ++index)
        keyValuePair.Value[index].CullingGroup.enabled = enable;
    }
  }

  public int[] GetContainersIDs()
  {
    int[] containersIds = new int[this.CullingContainersIDSpecific.Count];
    int num = 0;
    foreach (KeyValuePair<int, Optimizers_CullingContainersList> keyValuePair in this.CullingContainersIDSpecific)
      containersIds[num++] = keyValuePair.Key;
    return containersIds;
  }

  public void RegisterNotContainedOptimizer(Optimizer_Base optimizer, bool init = false)
  {
    switch (optimizer.OptimizingMethod)
    {
      case EOptimizingMethod.Static:
        this.RegisterNotContainedStaticOptimizer(optimizer, init);
        break;
      case EOptimizingMethod.Dynamic:
        this.RegisterNotContainedDynamicOptimizer(optimizer, init);
        break;
      case EOptimizingMethod.Effective:
        this.RegisterNotContainedEffectiveOptimizer(optimizer, init);
        break;
      case EOptimizingMethod.TriggerBased:
        this.RegisterNotContainedTriggerOptimizer(optimizer, init);
        break;
    }
  }

  public void RegisterNotContainedStaticOptimizer(Optimizer_Base optimizer, bool init = false)
  {
    if (!this.UpdateOptimizersSystem)
      return;
    if (init)
      this.notContainedStaticOptimizers.Add(optimizer);
    else if (!this.notContainedStaticOptimizers.Contains(optimizer))
      this.notContainedStaticOptimizers.Add(optimizer);
    this.DOTS_AddOptimizer(optimizer);
  }

  public void RegisterNotContainedDynamicOptimizer(Optimizer_Base optimizer, bool init = false)
  {
    if (!this.UpdateOptimizersSystem)
      return;
    if (init)
      this.notContainedDynamicOptimizers.Add(optimizer);
    else if (!this.notContainedDynamicOptimizers.Contains(optimizer))
      this.notContainedDynamicOptimizers.Add(optimizer);
    this.DOTS_AddOptimizer(optimizer);
  }

  public void RegisterNotContainedEffectiveOptimizer(Optimizer_Base optimizer, bool init = false)
  {
    if (!this.UpdateOptimizersSystem)
      return;
    if (init)
      this.notContainedEffectiveOptimizers.Add(optimizer);
    else if (!this.notContainedEffectiveOptimizers.Contains(optimizer))
      this.notContainedEffectiveOptimizers.Add(optimizer);
    this.DOTS_AddOptimizer(optimizer);
  }

  public void RegisterNotContainedTriggerOptimizer(Optimizer_Base optimizer, bool init = false)
  {
    if (!this.UpdateOptimizersSystem)
      return;
    if (init)
      this.notContainedTriggerOptimizers.Add(optimizer);
    else if (!this.notContainedTriggerOptimizers.Contains(optimizer))
      this.notContainedTriggerOptimizers.Add(optimizer);
    this.DOTS_AddOptimizer(optimizer);
  }

  public void UnRegisterOptimizer(Optimizer_Base optimizer)
  {
    if (!this.UpdateOptimizersSystem || optimizer.AddToContainer)
      return;
    switch (optimizer.OptimizingMethod)
    {
      case EOptimizingMethod.Static:
        this.UnRegisterStaticOptimizer(optimizer);
        break;
      case EOptimizingMethod.Dynamic:
        this.UnRegisterDynamicOptimizer(optimizer);
        break;
      case EOptimizingMethod.Effective:
        this.UnRegisterEffectiveOptimizer(optimizer);
        break;
      case EOptimizingMethod.TriggerBased:
        this.UnRegisterTriggerOptimizer(optimizer);
        break;
    }
  }

  public void UnRegisterStaticOptimizer(Optimizer_Base optimizer)
  {
    if (!this.UpdateOptimizersSystem)
      return;
    if (this.notContainedStaticOptimizers.Contains(optimizer))
      this.notContainedStaticOptimizers.Remove(optimizer);
    this.DOTS_RemoveOptimizer(optimizer);
  }

  public void UnRegisterDynamicOptimizer(Optimizer_Base optimizer)
  {
    if (!this.UpdateOptimizersSystem)
      return;
    if (!this.notContainedDynamicOptimizers.Contains(optimizer))
      this.notContainedDynamicOptimizers.Remove(optimizer);
    this.DOTS_RemoveOptimizer(optimizer);
  }

  public void UnRegisterEffectiveOptimizer(Optimizer_Base optimizer)
  {
    if (!this.UpdateOptimizersSystem)
      return;
    if (!this.notContainedEffectiveOptimizers.Contains(optimizer))
      this.notContainedEffectiveOptimizers.Remove(optimizer);
    this.DOTS_RemoveOptimizer(optimizer);
  }

  public void UnRegisterTriggerOptimizer(Optimizer_Base optimizer)
  {
    if (!this.UpdateOptimizersSystem)
      return;
    if (!this.notContainedTriggerOptimizers.Contains(optimizer))
      this.notContainedTriggerOptimizers.Remove(optimizer);
    this.DOTS_RemoveOptimizer(optimizer);
  }

  public void DrawBounds(Optimizers_CullingContainer cont) => this._editorToDrawContainer = cont;

  public Plane[] CurrentFrustumPlanes { get; private set; }

  private void GenerateClocks()
  {
    if (!this.UpdateOptimizersSystem || this.clocks != null)
      return;
    this.clocks = new Optimizers_DynamicClock[OptimizersManager.GetDistanceTypesCount()];
    for (int index = 0; index < this.clocks.Length; ++index)
    {
      this.dynamicLists.Add(new List<Optimizer_Base>());
      this.clocks[index] = new Optimizers_DynamicClock(this, (EOptimizingDistance) index, this.dynamicLists[index]);
    }
  }

  private void RunDynamicClocks()
  {
    if (!this.UpdateOptimizersSystem)
      return;
    this.StartCoroutine(this.InitialCall());
    for (int index = 0; index < this.clocks.Length; ++index)
      this.StartCoroutine(this.clocks[index].WatchUpdate());
  }

  private void DynamicUpdate()
  {
    if (!this.UpdateOptimizersSystem)
      return;
    OptimizersManager.RaycastsInThisFrame = 0;
    GeometryUtility.CalculateFrustumPlanes(OptimizersManager.MainCamera, this.CurrentFrustumPlanes);
    this.totalTimeConsumption = 0L;
    if (this.clocks == null)
      return;
    for (int index = 0; index < this.clocks.Length; ++index)
      this.totalTimeConsumption += this.clocks[index].FrameTicksConsumption;
  }

  public static void CallUpdateAll()
  {
    if (!(bool) (UnityEngine.Object) OptimizersManager.MainCamera)
      return;
    for (int index1 = 0; index1 < OptimizersManager.Instance.dynamicLists.Count; ++index1)
    {
      for (int index2 = OptimizersManager.Instance.dynamicLists[index1].Count - 1; index2 >= 0; --index2)
        OptimizersManager.Instance.CheckElement(OptimizersManager.Instance.dynamicLists[index1][index2], index2, false);
    }
  }

  public int AddToDynamic(Optimizer_Base optimizer)
  {
    if (!this.UpdateOptimizersSystem)
      return -1;
    this.DOTS_AddOptimizer(optimizer);
    float distance = float.MaxValue;
    if ((bool) (UnityEngine.Object) OptimizersManager.MainCamera)
      distance = (optimizer.GetReferencePosition() - OptimizersManager.MainCamera.transform.position).magnitude;
    EOptimizingDistance eoptimizingDistance1 = this.QualifyDistance(distance);
    int dynamic = -1;
    EOptimizingDistance? distanceCategory = optimizer.CurrentDynamicDistanceCategory;
    EOptimizingDistance eoptimizingDistance2 = eoptimizingDistance1;
    if ((distanceCategory ?? default) == eoptimizingDistance2 & distanceCategory.HasValue)
      return optimizer.DynamicListIndex;
    if (optimizer.CurrentDynamicDistanceCategory.HasValue)
      this.dynamicLists[(int) optimizer.CurrentDynamicDistanceCategory.Value].RemoveAt(optimizer.DynamicListIndex);
    if (this.dynamicLists[(int) eoptimizingDistance1] == null)
      return dynamic;
    this.dynamicLists[(int) eoptimizingDistance1].Add(optimizer);
    int count = this.dynamicLists[(int) eoptimizingDistance1].Count;
    if ((bool) (UnityEngine.Object) OptimizersManager.MainCamera)
      optimizer.DynamicLODUpdate(eoptimizingDistance1, distance);
    return count;
  }

  public void RemoveFromDynamic(Optimizer_Base optimizer)
  {
    if (!this.UpdateOptimizersSystem)
      return;
    this.DOTS_RemoveOptimizer(optimizer);
    EOptimizingDistance? distanceCategory = optimizer.CurrentDynamicDistanceCategory;
    if (!distanceCategory.HasValue)
      return;
    List<List<Optimizer_Base>> dynamicLists = this.dynamicLists;
    distanceCategory = optimizer.CurrentDynamicDistanceCategory;
    int index = (int) distanceCategory.Value;
    dynamicLists[index].Remove(optimizer);
  }

  public void CheckElement(Optimizer_Base optimizer, int index, bool full = true)
  {
    if (full && !optimizer.TresholdTrigger())
      return;
    float distance = Vector3.Distance(optimizer.TargetCamera.position, optimizer.GetReferencePosition());
    EOptimizingDistance eoptimizingDistance = this.QualifyDistance(distance);
    int num = (int) eoptimizingDistance;
    EOptimizingDistance? distanceCategory = optimizer.CurrentDynamicDistanceCategory;
    int valueOrDefault = (int) (distanceCategory ?? default);
    if (!(num == valueOrDefault & distanceCategory.HasValue))
    {
      if (optimizer.CurrentDynamicDistanceCategory.HasValue)
        this.dynamicLists[(int) optimizer.CurrentDynamicDistanceCategory.Value].RemoveAt(index);
      this.dynamicLists[(int) eoptimizingDistance].Add(optimizer);
    }
    optimizer.DynamicLODUpdate(eoptimizingDistance, distance);
  }

  private IEnumerator InitialCall()
  {
    yield return (object) null;
    OptimizersManager.CallUpdateAll();
  }

  private EOptimizingDistance QualifyDistance(float distance)
  {
    for (int index = 0; index < this.Distances.Length; ++index)
    {
      if ((double) distance < (double) this.Distances[index])
        return (EOptimizingDistance) index;
    }
    return EOptimizingDistance.Farthest;
  }

  public void RefreshDistances()
  {
    if (this.Advanced)
    {
      if (this.Distances != null)
      {
        for (int index = 1; index < this.Distances.Length; ++index)
        {
          if ((double) this.Distances[index] < (double) this.Distances[index - 1] * 1.0499999523162842)
            this.Distances[index] = this.Distances[index - 1] * 1.2f;
        }
      }
      else
        this.Distances = new float[OptimizersManager.GetDistanceTypesCount() - 1];
    }
    else
    {
      this.Distances = new float[OptimizersManager.GetDistanceTypesCount() - 1];
      for (int index = 0; index < this.Distances.Length; ++index)
        this.Distances[index] = Mathf.Lerp(60f * this.WorldScale, 750f * this.WorldScale, (float) index / (float) this.Distances.Length);
    }
  }

  public bool CameraMoved(Vector3 prePos, Quaternion preRot)
  {
    if (!this.DetectCameraFreeze)
      return true;
    bool flag = (double) (OptimizersManager.MainCamera.transform.position - prePos).magnitude > (double) Mathf.Max(1E-06f, OptimizersManager.Instance.MoveTreshold);
    if (!flag && (double) Quaternion.Angle(preRot, OptimizersManager.MainCamera.transform.rotation) > 0.10000000149011612)
      flag = true;
    return flag;
  }

  public void TransitionTo(Optimizer_Base optimizer, int targetLODLevel, float duration = 0.0f)
  {
    int instanceId = optimizer.GetInstanceID();
    Optimizers_Transitioning optimizersTransitioning = (Optimizers_Transitioning) null;
    for (int index = 0; index < this.transitioning.Count; ++index)
    {
      if (this.transitioning[index].Id == instanceId)
      {
        optimizersTransitioning = this.transitioning[index];
        break;
      }
    }
    if (optimizersTransitioning != null)
      optimizersTransitioning.BreakCurrentTransition(duration, targetLODLevel);
    else
      this.transitioning.Add(new Optimizers_Transitioning(instanceId, optimizer, targetLODLevel, duration, this.transitioning.Count));
  }

  public void EndTransition(Optimizer_Base optimizer)
  {
    int instanceId = optimizer.GetInstanceID();
    for (int index = 0; index < this.transitioning.Count; ++index)
    {
      if (this.transitioning[index].Id == instanceId)
      {
        this.transitioning[index].Finish();
        this.transitioning.RemoveAt(index);
        break;
      }
    }
  }

  private void TransitionsUpdate()
  {
    float unscaledDeltaTime = Time.unscaledDeltaTime;
    for (int index = this.transitioning.Count - 1; index >= 0; --index)
    {
      this.transitioning[index].Update(unscaledDeltaTime);
      if (this.transitioning[index].Finished)
        this.transitioning.RemoveAt(index);
    }
  }

  [BurstCompile]
  public struct CullingDelayJob : IJob
  {
    public NativeList<float> elapsed;
    [ReadOnly]
    public float delta;

    public void Execute()
    {
      for (int index = 0; index < this.elapsed.Length; ++index)
        this.elapsed[index] += this.delta;
    }
  }

  [BurstCompile]
  public struct CreateRayCommandsJob : IJobParallelFor
  {
    [ReadOnly]
    public float3 position;
    [ReadOnly]
    public quaternion rotation;
    [ReadOnly]
    public int rayCastCycleOffset;
    [ReadOnly]
    public NativeArray<float3> rayDirs;
    [ReadOnly]
    public int mask;
    [ReadOnly]
    public float maxDistance;
    [WriteOnly]
    public NativeArray<RaycastCommand> rayCommands;

    public void Execute(int index)
    {
      RaycastCommand raycastCommand = new RaycastCommand((Vector3) this.position, (Vector3) math.mul(this.rotation, this.rayDirs[this.rayCastCycleOffset + index]), this.maxDistance, this.mask);
      this.rayCommands[index] = raycastCommand;
    }
  }

  [BurstCompile]
  public struct CreateTransparentRayCommandsJob : IJobParallelFor
  {
    [ReadOnly]
    public float3 position;
    [ReadOnly]
    public NativeList<float3> rayPoints;
    [ReadOnly]
    public int mask;
    [ReadOnly]
    public float maxDistance;
    [WriteOnly]
    public NativeArray<RaycastCommand> rayCommands;

    public void Execute(int index)
    {
      float3 x = this.rayPoints[index] - this.position;
      RaycastCommand raycastCommand = new RaycastCommand((Vector3) this.rayPoints[index], (Vector3) math.normalize(x), this.maxDistance - math.length(x), this.mask);
      this.rayCommands[index] = raycastCommand;
    }
  }

  [BurstCompile]
  public struct GetResultsJob : IJob
  {
    public NativeList<int> visible;
    [ReadOnly]
    public NativeList<int> hitted;
    [WriteOnly]
    public NativeList<float> elapsed;

    public void Execute()
    {
      for (int index = 0; index < this.hitted.Length; ++index)
      {
        int num1 = this.hitted[index];
        int num2 = NativeArrayExtensions.IndexOf<int, int>(this.visible, num1);
        if (num2 < 0)
        {
          this.visible.Add(ref num1);
          ref NativeList<float> local1 = ref this.elapsed;
          float num3 = 0.0f;
          ref float local2 = ref num3;
          local1.Add(ref local2);
        }
        else
          this.elapsed[num2] = 0.0f;
      }
    }
  }
}
