// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizer_Base
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public abstract class Optimizer_Base : MonoBehaviour
{
  [Tooltip("Adding optimizer to culling container - when used a lot of objects with same max distance levels and LOD levels count it can boost performance a lot.")]
  public bool AddToContainer = true;
  protected BoundingSphere[] visibilitySpheres;
  protected BoundingSphere mainVisibilitySphere;
  protected CullingGroupEvent lastEvent;
  public static bool _HandleUnityLOD = true;
  public bool _editor_DrawSetup = true;
  public bool _editor_DrawOptimizeList = true;
  public bool _editor_DrawAddFeatures;
  public bool _editor_DrawLODLevelsSetup = true;
  public bool _editor_DrawExtra;
  public bool _editor_horizontal = true;
  public Optimizer_Base.EFOptEditorCategory _editor_category;
  private bool isQuitting;
  internal bool Editor_WasSaving;
  [HideInInspector]
  public bool Editor_InIsolatedScene;
  [HideInInspector]
  public bool Editor_JustCreated = true;
  protected bool wasDisabled;
  internal bool WasAskingForStatic;
  public static readonly Color[] lODColors = new Color[8]
  {
    new Color(0.2231376f, 0.8011768f, 0.1619608f, 1f),
    new Color(0.2070592f, 0.6333336f, 0.7556864f, 1f),
    new Color(0.159216f, 0.5578432f, 0.3435296f, 1f),
    new Color(0.1333336f, 0.4f, 0.7982352f, 1f),
    new Color(0.3827448f, 0.2886272f, 0.5239216f, 1f),
    new Color(0.8f, 0.4423528f, 0.0f, 1f),
    new Color(0.4886272f, 0.1078432f, 0.80196f, 1f),
    new Color(0.7749016f, 0.6368624f, 0.0250984f, 1f)
  };
  public static readonly Color culledLODColor = new Color(0.4f, 0.0f, 0.0f, 0.5f);
  [Tooltip("If Progressive Occlusion Culling should be applied with this optimizer")]
  public bool UseDOTS;
  [Tooltip("If this object shouldn be or not be sight obstacle. If it lets rays through it means this object is transparent and can't occlude other objects but can be occluded by other objects.\nIf 'Not Obstacles' are disabled under Optimizers Manager then Occlusion will not be triggered on the object if it will be automatically detected that it should be transparent (when particle system or light is attached to the object)")]
  public EDOTSObstacle DOTSObstacleType = EDOTSObstacle.Auto;
  [Tooltip("Detecting object's visibility with meshes or simple shapes")]
  public EDOTSDetection DOTSDetection;
  [Tooltip("List of meshes to detect visibility on with DOTS")]
  public List<Optimizer_Base.DOTS_DetectionData> DOTSMeshData;
  public Vector3 DOTSOffset = Vector3.zero;
  public Vector3 DOTSSize = Vector3.one;
  public float DOTSRadius = 1f;
  public bool UseMultiShape;
  [HideInInspector]
  [Range(0.0f, 1f)]
  [Tooltip("How many spheres should be created in auto detection process")]
  public float AutoPrecision = 0.25f;
  [HideInInspector]
  [Tooltip("[Optional] Mesh to create detection spheres on it's structure")]
  public Mesh AutoReferenceMesh;
  [HideInInspector]
  public bool DrawPositionHandles = true;
  [HideInInspector]
  public bool ScalingHandles = true;
  [HideInInspector]
  public List<Optimizer_Base.MultiShapeBound> Shapes;
  [HideInInspector]
  public List<Vector3> ShapePos;
  [HideInInspector]
  public List<float> ShapeRadius;
  protected int nearestDistanceLevel;
  protected int preNearestDistanceLevel;
  protected int[] sphereState;
  protected int spheresVisible;
  protected int[] spheresWithLOD;
  public bool UseObstacleDetection;
  [HideInInspector]
  [Range(0.0f, 5f)]
  [Tooltip("Allowing component to do more raycasts to detect obstacles covering it")]
  public int CoveragePrecision = 1;
  [HideInInspector]
  [Range(0.0f, 1.5f)]
  [Tooltip("If you want to avoid casting some raycasts from below ground")]
  public float CoverageScale = 1f;
  [HideInInspector]
  [Tooltip("Layer mask for raycasts checking obstacles in front of object in direction to camera")]
  public LayerMask CoverageMask = (LayerMask) 1;
  [HideInInspector]
  [Tooltip("Draw menu for customized raycasting points")]
  public bool CustomCoveragePoints;
  [HideInInspector]
  public List<Vector3> CoverageOffsets;
  private int currentCoveragePrecision = -1;
  public Collider[] ignoredObstacleColliders;
  private Vector3[] coverageActiveArray;
  protected int isSelected = -1;
  protected int isResizing = -1;
  protected OptimizersManager manager;
  private Bounds optimizerBounds;
  private float lastDynamicDistance;
  private Transform triggersContainer;
  [HideInInspector]
  [Tooltip("Layer for triggers container to detect intersections only with Camera layer\n(camera and containers can have the same layer but change collision matrix)")]
  public LayerMask OnlyCamCollLayer;
  protected int triggerDistanceState = -1;
  protected int preTriggerDistanceState = -1;
  protected List<int> triggersEntered;
  [Range(1f, 8f)]
  [Tooltip("Level of detail (LOD) steps to configure optimization levels")]
  public int LODLevels = 3;
  [SerializeField]
  [HideInInspector]
  protected int preLODLevels = 1;
  [Tooltip("Max distance from main camera.\nWhen exceed object will be culled")]
  public float MaxDistance = 100f;
  [Tooltip("[Static] - For models which aren't moving far from initial position or just stays in one place (method is using only CullingGroups - Very Effective for 'Cull if not see')\n\n[Dynamic] - For objects which are moving in scene's world. If object is moving very fast, use 'UpdateBost' slider in Optimizers Manager but using EFFECTIVE method more recommended in such situtation. Dynamic method can response with some delay when there are thousands of active objects to optimize.\n\n[EFFECTIVE] - Connecting features of static method and dynamic, the most resposible method when you have very mobile objects and you need quick detection if object is seen by camera\n\n[Trigger Based] Using trigger colliders to define distance levels (experimental)")]
  public EOptimizingMethod OptimizingMethod = EOptimizingMethod.Effective;
  [FPD_DrawTexture("FIMSpace/Optimizers 2/Opt_CullHelp", 128f, 20f, 120f, 165f)]
  [Tooltip("[Toggled] Changing LOD state to cull (or hidden) if camera is looking away from detection sphere/bounds\n\n[Untoggled] Only max distance will cull this object")]
  public bool CullIfNotSee = true;
  [Tooltip("CullIfNotSee: Radius of detecting object visibility for camera view (frustum - CullingGroups)")]
  public float DetectionRadius = 3f;
  [Tooltip("CullIfNotSee: Bounding Box for detecting object visibility for camera view (frustum)")]
  public Vector3 DetectionBounds = Vector3.one;
  [HideInInspector]
  public bool Hideable;
  [Tooltip("Offsetting center of detection sphere/bounds")]
  public Vector3 DetectionOffset = Vector3.zero;
  [Range(0.0f, 1f)]
  [Tooltip("Alpha for debug spheres etc. visible in scene view when object with Optimizer is selected and Optimizer is unfolded")]
  public float GizmosAlpha = 1f;
  public bool DrawGizmos = true;
  [Range(0.0f, 3f)]
  [Tooltip("How long (in seconds) should take transition between LOD levels (if transitioning for optimized component is supported)")]
  public float FadeDuration;
  [Tooltip("If you want to use transition when object goes out of camera view (camera frustum) and not fade just when distance ranges are changed.")]
  public bool FadeViewVisibility;
  [Tooltip("If at 'Culled' LOD state game object should be deactivated (after transition)\n\nWARNING: Deactivating whole game object is highly time comsuming for unity when you do it on multiple objects during one game frame\nif you use optimizers on many objects and experience lags during rotating camera then try not deactivating game object but just components inside 'To Optimize' list!")]
  public bool DeactivateObject;
  [HideInInspector]
  public List<float> LODPercent;
  protected Vector3 distancePoint = Vector3.zero;
  [HideInInspector]
  public bool AutoDistance;
  public float AutoDistanceFactor;
  [HideInInspector]
  public bool DrawAutoDistanceToggle = true;
  [HideInInspector]
  public int HiddenCullAt = -1;
  [HideInInspector]
  public int LimitLODLevels;
  protected bool drawDetectionSphere = true;
  protected float moveTreshold;
  [HideInInspector]
  public bool UnlockFirstLOD;
  protected bool WasOutOfCameraView;
  protected bool WasHidden;
  protected bool doFirstCull = true;
  [HideInInspector]
  public bool DrawGeneratedPrefabInfo;
  [HideInInspector]
  public bool DrawDeactivateToggle = true;

  public int ContainerGeneratedID { get; private set; }

  public Optimizers_CullingContainer OwnerContainer { get; private set; }

  public int ContainerSphereId { get; private set; }

  public int[] ContainerSphereIds { get; private set; }

  internal void AssignToContainer(
    Optimizers_CullingContainer container,
    int sphereId,
    ref BoundingSphere sphere)
  {
    this.OwnerContainer = container;
    this.ContainerSphereId = sphereId;
    this.mainVisibilitySphere = sphere;
  }

  internal void AssignToContainer(Optimizers_CullingContainer container, int[] sphereIds)
  {
    this.OwnerContainer = container;
    this.ContainerSphereIds = sphereIds;
  }

  public CullingGroup CullingGroup { get; protected set; }

  protected void InitStaticOptimizer()
  {
    if (!this.AddToContainer)
      OptimizersManager.Instance.RegisterNotContainedStaticOptimizer(this, true);
    this.InitCullingGroups(this.GetDistanceMeasures(), this.GetDetectionRadiusRaw(), OptimizersManager.MainCamera);
  }

  protected virtual void InitCullingGroups(
    float[] distances,
    float detectionSphereRadius = 2.5f,
    Camera targetCamera = null)
  {
    this.InitBaseCullingVariables(targetCamera);
    if (this.UseMultiShape && this.Shapes != null && this.Shapes.Count != 0)
    {
      this.InitCullingGroupsMultiShape(distances, detectionSphereRadius, targetCamera);
    }
    else
    {
      if (!this.AddToContainer)
      {
        this.SetDistanceLevels(distances);
        this.CullingGroup = new CullingGroup()
        {
          targetCamera = targetCamera
        };
        this.visibilitySpheres = new BoundingSphere[1];
        this.visibilitySpheres[0] = new BoundingSphere(this.transform.position + this.transform.TransformVector(this.DetectionOffset), detectionSphereRadius * Optimizer_Base.GetScaler(this.transform));
        this.mainVisibilitySphere = this.visibilitySpheres[0];
        this.CullingGroup.SetBoundingSpheres(this.visibilitySpheres);
        this.CullingGroup.SetBoundingSphereCount(1);
        this.CullingGroup.onStateChanged = new CullingGroup.StateChanged(this.CullingGroupStateChanged);
        this.CullingGroup.SetBoundingDistances(this.DistanceLevels);
        if ((bool) (UnityEngine.Object) targetCamera)
          this.CullingGroup.SetDistanceReferencePoint(targetCamera.transform);
      }
      else
      {
        this.SetDistanceLevels(distances);
        OptimizersManager.Instance.AddToContainer(this);
      }
      this.distancePoint = this.GetReferencePosition();
      this.PreviousPosition = this.distancePoint;
    }
  }

  public virtual void CullingGroupStateChanged(CullingGroupEvent cullingEvent)
  {
    if (this.UseMultiShape)
    {
      this.CullingGroupStateChangedMultiShape(cullingEvent);
    }
    else
    {
      this.lastEvent = cullingEvent;
      if (!this.enabled)
      {
        this.wasDisabled = true;
      }
      else
      {
        int num1 = cullingEvent.currentDistance;
        if (num1 == 0)
          num1 = 1;
        int num2 = cullingEvent.previousDistance;
        if (num2 == 0)
          num2 = 1;
        if (num1 > this.DistanceLevels.Length - 2)
        {
          this.OutOfDistance = true;
          this.FarAway = num1 > this.DistanceLevels.Length - 1;
        }
        else
        {
          this.OutOfDistance = false;
          this.FarAway = false;
        }
        if (this.CullIfNotSee)
        {
          bool flag = false;
          if (num2 == this.DistanceLevels.Length - 2 && num1 == this.DistanceLevels.Length - 1)
            flag = true;
          if (cullingEvent.hasBecomeVisible)
            this.OutOfCameraView = false;
          else if (cullingEvent.hasBecomeInvisible)
          {
            if (!flag)
              this.OutOfCameraView = true;
          }
          else if (cullingEvent.isVisible)
            this.OutOfCameraView = false;
        }
        else if (cullingEvent.hasBecomeVisible)
          this.OutOfCameraView = false;
        else if (cullingEvent.hasBecomeInvisible)
          this.OutOfCameraView = true;
        bool flag1 = false;
        int targetLODLevel = num1 - 1;
        if (targetLODLevel != this.CurrentDistanceLODLevel)
          flag1 = true;
        else if (this.WasOutOfCameraView != this.OutOfCameraView)
          flag1 = true;
        else if (this.WasHidden != this.IsHidden)
          flag1 = true;
        if (!this.doFirstCull)
        {
          if (flag1)
            this.RefreshVisibilityState(targetLODLevel);
        }
        else
          this.RefreshVisibilityState(targetLODLevel);
        this.distancePoint = this.GetReferencePosition();
        if (!this.UseObstacleDetection || !this.CullIfNotSee || this.OutOfCameraView || this.OutOfDistance || this.CoveragePrecision <= -1)
          return;
        this.ObstacleCheck();
      }
    }
  }

  private void SetDistanceLevels(float[] distances)
  {
    this.DistanceLevels = new float[distances.Length + 2];
    this.DistanceLevels[0] = Mathf.Epsilon;
    for (int index = 1; index < distances.Length + 1; ++index)
      this.DistanceLevels[index] = distances[index - 1];
    if (distances.Length == 0)
      return;
    this.DistanceLevels[this.DistanceLevels.Length - 1] = distances[distances.Length - 1] * 1.5f;
  }

  protected void CleanCullingGroup()
  {
    if (this.CullingGroup != null)
    {
      this.CullingGroup.Dispose();
      this.CullingGroup = (CullingGroup) null;
    }
    if (this.OwnerContainer == null)
      return;
    this.OwnerContainer.RemoveOptimizer(this);
  }

  public static float GetScaler(Transform transform)
  {
    return (double) transform.lossyScale.x <= (double) transform.lossyScale.y ? transform.lossyScale.x : ((double) transform.lossyScale.y <= (double) transform.lossyScale.z ? transform.lossyScale.z : transform.lossyScale.y);
  }

  public void RefreshCamera(Camera camera)
  {
    if ((UnityEngine.Object) camera == (UnityEngine.Object) null)
      return;
    this.TargetCamera = camera.transform;
    if (this.OwnerContainer != null || this.CullingGroup == null)
      return;
    this.CullingGroup.targetCamera = camera;
    this.CullingGroup.SetDistanceReferencePoint(this.TargetCamera);
  }

  public virtual float[] GetDistanceMeasures()
  {
    this.EditorResetLODValues();
    float[] distanceMeasures = new float[this.LODPercent.Count];
    for (int index = 0; index < this.LODPercent.Count; ++index)
      distanceMeasures[index] = this.MaxDistance * this.LODPercent[index];
    return distanceMeasures;
  }

  public virtual Vector3 GetReferencePosition()
  {
    if (this.UseMultiShape)
      return this.GetReferencePositionMultiShape();
    return this.OptimizingMethod == EOptimizingMethod.Static && this.visibilitySpheres != null ? this.visibilitySpheres[0].position : this.transform.position + this.transform.TransformVector(this.DetectionOffset);
  }

  public virtual float GetReferenceDistance()
  {
    if (this.OptimizingMethod != EOptimizingMethod.Static && this.OptimizingMethod != EOptimizingMethod.Effective)
      return Vector3.Distance(this.PreviousPosition, this.LastDynamicCheckCameraPosition);
    float num = Vector3.Distance(this.GetReferencePosition(), this.TargetCamera.position);
    return (double) num >= (double) this.mainVisibilitySphere.radius ? num - this.mainVisibilitySphere.radius : 0.0f;
  }

  public float GetAddRadius()
  {
    return this.OptimizingMethod == EOptimizingMethod.Static || this.OptimizingMethod == EOptimizingMethod.Effective ? this.GetDetectionRadiusRaw() * this.transform.lossyScale.x : 0.0f;
  }

  protected virtual void StartVariablesRefresh()
  {
    this.manager = (OptimizersManager) null;
    this.CurrentDynamicDistanceCategory = new EOptimizingDistance?();
    this.DynamicListIndex = 0;
    this.TransitionNextLOD = 0;
    this.TransitionPercent = -1f;
    this.ContainerGeneratedID = Optimizers_CullingContainer.GetId(this.GetDistanceMeasures());
    this.IsCulled = false;
    this.IsHidden = false;
  }

  protected virtual void InitBaseCullingVariables(Camera targetCamera)
  {
    this.OutOfDistance = true;
    this.OutOfCameraView = true;
    this.WasOutOfCameraView = false;
    this.IsHidden = false;
    this.WasHidden = false;
    this.CurrentLODLevel = 0;
    this.CurrentBackLODLevel = 0;
    this.CurrentDistanceLODLevel = 0;
    if ((UnityEngine.Object) targetCamera == (UnityEngine.Object) null)
      targetCamera = Camera.main;
    if ((UnityEngine.Object) targetCamera == (UnityEngine.Object) null)
    {
      if (!FEditor_OneShotLog.CanDrawLog("optC", 16 /*0x10*/))
        return;
      Debug.LogWarning((object) "[OPTIMIZERS] There is no main camera on scene!");
    }
    else
      this.TargetCamera = targetCamera.transform;
  }

  protected void RefreshVisibilityState(int targetLODLevel)
  {
    if (!this.enabled)
      return;
    bool flag1 = false;
    bool flag2 = false;
    bool flag3 = false;
    this.CurrentDistanceLODLevel = targetLODLevel;
    if (this.OutOfDistance)
    {
      flag1 = true;
    }
    else
    {
      if (this.CullIfNotSee && this.OutOfCameraView)
        flag2 = true;
      if (!flag2 && this.IsHidden)
        flag2 = true;
      if (flag2)
      {
        if (this.HiddenCullAt < 0)
          flag1 = true;
        else if (targetLODLevel < this.HiddenCullAt + 1)
        {
          targetLODLevel = this.LODLevels + 1;
          flag3 = true;
        }
        else
          flag1 = true;
      }
      else if (this.WasOutOfCameraView)
        flag2 = true;
    }
    if (!flag1 && !this.IsHidden && this.WasHidden)
      flag2 = true;
    if (flag2 && (double) this.TransitionPercent >= 0.0)
      OptimizersManager.Instance.EndTransition(this);
    if (!(this.IsCulled & flag1))
    {
      if (this.doFirstCull)
      {
        if (flag1)
          this.ChangeLODLevelTo(this.LODLevels);
        else
          this.ChangeLODLevelTo(targetLODLevel);
        this.doFirstCull = false;
      }
      else if (this.CullIfNotSee)
      {
        if (this.FadeViewVisibility)
          flag2 = false;
        if (flag2)
        {
          if (flag1)
          {
            this.SetCulled();
          }
          else
          {
            if ((double) this.TransitionPercent < 0.0 | flag3)
              this.ChangeLODLevelTo(targetLODLevel);
            if (!this.OutOfDistance)
              this.SetCulled(false);
          }
        }
        else if (flag1)
        {
          if ((double) this.FadeDuration > 0.0)
          {
            if (!this.OutOfDistance)
              this.TransitionOrSetLODLevel(targetLODLevel);
            else
              this.TransitionOrSetLODLevel(this.LODLevels);
          }
          else
            this.TransitionOrSetLODLevel(this.LODLevels);
        }
        else if ((double) this.FadeDuration <= 0.0)
        {
          this.SetLODLevel(targetLODLevel);
          this.SetCulled(false);
        }
        else
        {
          this.TransitionOrSetLODLevel(targetLODLevel);
          this.SetCulled(false, false);
        }
      }
      else if (flag1)
      {
        this.TransitionOrSetLODLevel(this.LODLevels);
      }
      else
      {
        this.TransitionOrSetLODLevel(targetLODLevel);
        this.SetCulled(false);
      }
    }
    this.WasOutOfCameraView = this.OutOfCameraView;
    this.WasHidden = this.IsHidden;
  }

  protected virtual void TransitionOrSetLODLevel(int lodLevel)
  {
    if ((double) this.FadeDuration <= 0.0)
    {
      this.SetLODLevel(lodLevel);
    }
    else
    {
      if (lodLevel == this.CurrentLODLevel && !this.IsCulled && (double) this.TransitionPercent == -1.0)
        return;
      if (lodLevel > this.LODLevels)
        OptimizersManager.Instance.TransitionTo(this, this.LODLevels, this.FadeDuration);
      else
        OptimizersManager.Instance.TransitionTo(this, lodLevel, this.FadeDuration);
    }
  }

  public void SetHidden(bool hide)
  {
    if (hide == this.IsHidden)
      return;
    this.IsHidden = hide;
    this.RefreshVisibilityState(this.CurrentDistanceLODLevel);
  }

  internal virtual void SetCulled(bool culled = true, bool apply = true)
  {
    if (culled && this.IsCulled == culled)
      return;
    this.IsCulled = culled;
    if (culled)
    {
      this.CurrentBackLODLevel = this.LODLevels;
      this.AllLODComponents_ApplyCulledState();
      if (!this.DeactivateObject)
        return;
      this.OnActivationChange(false);
      this.gameObject.SetActive(false);
    }
    else
    {
      this.CurrentBackLODLevel = this.CurrentLODLevel;
      if (this.DeactivateObject && !this.gameObject.activeInHierarchy)
      {
        this.OnActivationChange(true);
        this.gameObject.SetActive(true);
      }
      if (!apply)
        return;
      this.AllLODComponents_ApplyCurrentState();
    }
  }

  protected abstract void AllLODComponents_ApplyCulledState();

  protected abstract void AllLODComponents_ApplyCurrentState();

  protected abstract void AllLODComponents_RefreshChoosedLODState(int lodLevel);

  protected abstract void AllLODComponents_ChangeChoosedLODState(int lodLevel);

  internal virtual void SetLODLevel(int lodLevel)
  {
    if (lodLevel == this.LODLevels)
    {
      this.SetCulled();
      this.CurrentLODLevel = lodLevel;
    }
    else
    {
      this.CurrentLODLevel = lodLevel;
      this.AllLODComponents_RefreshChoosedLODState(lodLevel);
    }
    this.CurrentBackLODLevel = this.CurrentLODLevel;
  }

  internal virtual void ChangeLODLevelTo(int lodLevel)
  {
    this.CurrentLODLevel = Mathf.Min(lodLevel, this.LODLevels + 2);
    this.CurrentBackLODLevel = this.CurrentLODLevel;
    this.AllLODComponents_ChangeChoosedLODState(lodLevel);
    bool flag = false;
    if (lodLevel >= this.LODLevels)
      flag = lodLevel != this.LODLevels + 1;
    if (flag)
      this.CullOrUncullObject();
    else
      this.CullOrUncullObject(false);
  }

  internal virtual void CullOrUncullObject(bool cull = true)
  {
    if (this.IsCulled == cull)
      return;
    this.IsCulled = cull;
    if (cull)
    {
      if (!this.DeactivateObject || !this.gameObject.activeInHierarchy)
        return;
      this.OnActivationChange(false);
      this.gameObject.SetActive(false);
    }
    else
    {
      if (!this.DeactivateObject || this.gameObject.activeInHierarchy)
        return;
      this.OnActivationChange(true);
      this.gameObject.SetActive(true);
    }
  }

  public static void _RefreshHandleUnityLOD()
  {
    Optimizer_Base._HandleUnityLOD = Optimizer_Base._HandleUnityLODWithReload;
  }

  public static bool _HandleUnityLODWithReload
  {
    get
    {
      Optimizer_Base._HandleUnityLOD = PlayerPrefs.GetInt("FOpt_ULOD", 1) == 1;
      return Optimizer_Base._HandleUnityLOD;
    }
    set
    {
      Optimizer_Base._HandleUnityLOD = value;
      PlayerPrefs.SetInt("FOpt_ULOD", value ? 1 : 0);
    }
  }

  protected virtual void Start()
  {
    this.StartVariablesRefresh();
    this.RefreshInitialSettingsForOptimized();
    this.DOTSInit();
    switch (this.OptimizingMethod)
    {
      case EOptimizingMethod.Static:
        this.InitStaticOptimizer();
        break;
      case EOptimizingMethod.Dynamic:
        this.InitDynamicOptimizer(true);
        break;
      case EOptimizingMethod.Effective:
        this.InitEffectiveOptimizer();
        break;
      case EOptimizingMethod.TriggerBased:
        this.InitTriggerOptimizer();
        break;
    }
    this.moveTreshold = (float) ((double) this.DetectionRadius * (double) this.transform.lossyScale.x / 100.0);
    if (!(bool) (UnityEngine.Object) OptimizersManager.Instance)
      return;
    this.moveTreshold *= (float) (1.0 - (double) OptimizersManager.Instance.UpdateBoost * 0.99900001287460327);
  }

  public abstract bool OptimizationListExists();

  public virtual void OnValidate()
  {
  }

  protected virtual void Reset()
  {
  }

  public virtual void AssignComponentsToOptimizeFrom(Component target, bool includeAdvanced = false)
  {
  }

  public bool CheckIfAlreadyInUse(
    LODsControllerBase generatedController,
    List<Optimizer_Base> childOptims)
  {
    bool flag = false;
    if (childOptims != null)
    {
      for (int index1 = 0; index1 < childOptims.Count && !flag; ++index1)
      {
        if ((UnityEngine.Object) childOptims[index1] != (UnityEngine.Object) this)
        {
          ScriptableOptimizer childOptim1 = childOptims[index1] as ScriptableOptimizer;
          if ((UnityEngine.Object) childOptim1 != (UnityEngine.Object) null)
          {
            for (int index2 = 0; index2 < childOptim1.ToOptimize.Count; ++index2)
            {
              if ((UnityEngine.Object) childOptim1.ToOptimize[index2].Component == (UnityEngine.Object) generatedController.Component)
              {
                flag = true;
                break;
              }
            }
          }
          else
          {
            EssentialOptimizer childOptim2 = childOptims[index1] as EssentialOptimizer;
            if ((UnityEngine.Object) childOptim2 != (UnityEngine.Object) null)
            {
              for (int index3 = 0; index3 < childOptim2.ToOptimize.Count; ++index3)
              {
                if ((UnityEngine.Object) childOptim2.ToOptimize[index3].Component == (UnityEngine.Object) generatedController.Component)
                {
                  flag = true;
                  break;
                }
              }
            }
          }
        }
      }
    }
    return flag;
  }

  public virtual void AssignCustomComponentToOptimize(MonoBehaviour target)
  {
  }

  public virtual void AssignComponentsToBeOptimizedFromAllChildren(
    GameObject target,
    bool searchForCustom = false)
  {
    this.RefreshToOptimizeList();
    if (!searchForCustom)
    {
      foreach (Component componentsInChild in target.GetComponentsInChildren<Transform>(true))
        this.AssignComponentsToOptimizeFrom(componentsInChild);
    }
    else
    {
      foreach (Component componentsInChild in target.GetComponentsInChildren<Transform>(true))
      {
        foreach (MonoBehaviour component in componentsInChild.gameObject.GetComponents<MonoBehaviour>())
          this.AssignCustomComponentToOptimize(component);
      }
    }
    this.TryAutoComputeDetectionShape();
  }

  public virtual void AssignAnimatorToBeOptimizedFromAllChildren(GameObject target)
  {
    this.RefreshToOptimizeList();
    foreach (Component componentsInChild in target.GetComponentsInChildren<Animator>(true))
      this.AssignComponentsToOptimizeFrom(componentsInChild);
    this.TryAutoComputeDetectionShape();
  }

  public abstract bool ContainsComponent(Component component);

  public abstract void RefreshToOptimizeList();

  public bool IsPrefabed() => false;

  protected virtual void RefreshInitialSettingsForOptimized()
  {
  }

  public virtual void RemoveFromToOptimizeAt(int i)
  {
  }

  public virtual void RemoveAllComponentsFromToOptimize()
  {
  }

  protected abstract LODsControllerBase AddToOptimize(LODsControllerBase lod);

  protected abstract void ResetLODs(bool hard = false);

  protected virtual void OnActivationChange(bool active)
  {
    if (this.OptimizingMethod != EOptimizingMethod.TriggerBased)
      return;
    if (!active)
    {
      if (!((UnityEngine.Object) this.triggersContainer.transform.parent != (UnityEngine.Object) null))
        return;
      this.triggersContainer.transform.SetParent((Transform) null, true);
    }
    else
    {
      if (!((UnityEngine.Object) this.triggersContainer.transform.parent == (UnityEngine.Object) null))
        return;
      this.triggersContainer.transform.SetParent(this.transform, true);
    }
  }

  public virtual void CheckForNullsToOptimize()
  {
  }

  protected virtual void OnDestroy()
  {
    this.DisposeDynamicOptimizer();
    this.CleanCullingGroup();
    if (this.isQuitting || OptimizersManager.AppIsQuitting)
      return;
    OptimizersManager.Instance.UnRegisterOptimizer(this);
  }

  private void OnApplicationQuit()
  {
    this.isQuitting = true;
    this.CleanCullingGroup();
  }

  public virtual void CleanAsset()
  {
  }

  public static List<T> FindComponentsInAllChildren<T>(Transform transformToSearchIn) where T : Component
  {
    List<T> componentsInAllChildren = new List<T>();
    foreach (Component componentsInChild in transformToSearchIn.GetComponentsInChildren<Transform>(true))
    {
      T component = componentsInChild.GetComponent<T>();
      if ((bool) (UnityEngine.Object) component)
        componentsInAllChildren.Add(component);
    }
    return componentsInAllChildren;
  }

  protected virtual void OptimizerReset()
  {
  }

  protected virtual void OnEnable()
  {
    if (!this.wasDisabled)
      return;
    this.ApplyLastEvent();
    this.wasDisabled = false;
  }

  private void ApplyLastEvent()
  {
    if (this.OptimizingMethod == EOptimizingMethod.Dynamic)
    {
      this.OutOfCameraView = false;
      this.DynamicLODUpdate(this.CurrentDynamicDistanceCategory.Value, this.lastDynamicDistance);
    }
    else
    {
      if (this.OptimizingMethod == EOptimizingMethod.Effective)
      {
        EOptimizingDistance? distanceCategory = this.CurrentDynamicDistanceCategory;
        if (distanceCategory.HasValue)
        {
          distanceCategory = this.CurrentDynamicDistanceCategory;
          this.DynamicLODUpdate(distanceCategory.Value, this.lastDynamicDistance);
        }
      }
      this.CullingGroupStateChanged(this.lastEvent);
    }
  }

  public void OptimizerOnValidate()
  {
  }

  protected void OnValidateStart()
  {
    if (this.LODLevels <= 0)
      this.LODLevels = 2;
    if (this.LODLevels > 8)
      this.LODLevels = 8;
    if ((double) this.DetectionRadius >= 0.0)
      return;
    this.DetectionRadius = 0.0f;
  }

  protected virtual void OnValidateRefreshComponents()
  {
  }

  protected virtual void OnValidateUpdateToOptimize(bool hard = false)
  {
  }

  public void SetAutoDistance(float multiplier = 1f)
  {
    switch (this.OptimizingMethod)
    {
      case EOptimizingMethod.Static:
      case EOptimizingMethod.Effective:
        this.MaxDistance = this.DetectionRadius * 550f;
        this.MaxDistance *= Optimizer_Base.GetScaler(this.transform);
        this.MaxDistance *= multiplier;
        if (!(bool) (UnityEngine.Object) OptimizersManager.MainCamera || (double) this.MaxDistance <= (double) OptimizersManager.MainCamera.farClipPlane)
          break;
        this.MaxDistance = OptimizersManager.MainCamera.farClipPlane;
        break;
      case EOptimizingMethod.Dynamic:
      case EOptimizingMethod.TriggerBased:
        this.MaxDistance = this.DetectionBounds.magnitude * 166f;
        this.MaxDistance *= Optimizer_Base.GetScaler(this.transform);
        if ((bool) (UnityEngine.Object) OptimizersManager.MainCamera && (double) this.MaxDistance > (double) OptimizersManager.MainCamera.farClipPlane)
          this.MaxDistance = OptimizersManager.MainCamera.farClipPlane;
        this.MaxDistance *= multiplier;
        break;
    }
  }

  protected virtual void OnValidateCheckForStatic()
  {
  }

  public virtual void SyncWithReferences()
  {
  }

  public virtual void EditorUpdate()
  {
    if (this.LODLevels <= 0)
      this.LODLevels = 2;
    if (this.LODLevels > 8)
      this.LODLevels = 8;
    this.EditorResetLODValues();
  }

  public void EditorResetLODValues()
  {
    if (this.LODPercent == null)
      this.LODPercent = new List<float>();
    if (this.LODLevels == this.LODPercent.Count)
      return;
    float p = Mathf.Lerp(1f, 1.65f, Mathf.InverseLerp(1f, 7f, (float) this.LODLevels));
    this.LODPercent = new List<float>();
    for (int index = 0; index < this.LODLevels; ++index)
      this.LODPercent.Add(0.05f + Mathf.Pow((float) (index + 1) / (float) (this.LODLevels + 1), p));
    this.LODPercent[this.LODLevels - 1] = 1f;
  }

  public void DOTSInit()
  {
  }

  public void DOTSObstacleCheck(bool visible) => this.SetHidden(!visible);

  public void DOTSFindMeshes(bool force = false)
  {
    if (this.DOTSMeshData == null)
      this.DOTSMeshData = new List<Optimizer_Base.DOTS_DetectionData>();
    if (force)
      this.DOTSMeshData.Clear();
    if (this.DOTSMeshData.Count != 0)
      return;
    for (int i = 0; i < this.GetToOptimizeCount(); ++i)
    {
      Component optimizedComponent = this.GetOptimizedComponent(i);
      LODGroup lodGroup = optimizedComponent as LODGroup;
      if ((bool) (UnityEngine.Object) lodGroup)
      {
        MeshRenderer meshRenderer1 = (MeshRenderer) null;
        LOD[] loDs = lodGroup.GetLODs();
        if (loDs != null)
        {
          for (int index1 = 0; index1 < loDs.Length; ++index1)
          {
            if (loDs[index1].renderers != null)
            {
              for (int index2 = 0; index2 < loDs[index1].renderers.Length; ++index2)
              {
                Renderer renderer = loDs[index1].renderers[index2];
                if ((UnityEngine.Object) renderer != (UnityEngine.Object) null)
                {
                  MeshRenderer meshRenderer2 = renderer as MeshRenderer;
                  if ((UnityEngine.Object) meshRenderer2 != (UnityEngine.Object) null)
                  {
                    MeshFilter component = renderer.GetComponent<MeshFilter>();
                    if ((bool) (UnityEngine.Object) component && (UnityEngine.Object) component.sharedMesh != (UnityEngine.Object) null)
                    {
                      if (!this.DOTSAlreadyContains(component.transform))
                      {
                        this.DOTSMeshData.Add(new Optimizer_Base.DOTS_DetectionData().Set(component.transform, component.sharedMesh));
                        meshRenderer1 = meshRenderer2;
                      }
                      else
                        break;
                    }
                  }
                }
              }
              if ((UnityEngine.Object) meshRenderer1 != (UnityEngine.Object) null)
                break;
            }
          }
        }
      }
      else if (optimizedComponent is MeshRenderer)
      {
        MeshFilter component = optimizedComponent.GetComponent<MeshFilter>();
        if ((bool) (UnityEngine.Object) component && (bool) (UnityEngine.Object) component.sharedMesh)
        {
          bool flag = true;
          if (!force && component.name.ToLower().Contains("_lod") && !component.name.ToLower().Contains("_lod0"))
            flag = false;
          if (flag && !this.DOTSAlreadyContains(optimizedComponent.transform))
            this.DOTSMeshData.Add(new Optimizer_Base.DOTS_DetectionData().Set(component.transform, component.sharedMesh));
        }
      }
    }
  }

  public bool DOTSAlreadyContains(Transform t)
  {
    return this.DOTSMeshData.FirstOrDefault<Optimizer_Base.DOTS_DetectionData>((Func<Optimizer_Base.DOTS_DetectionData, bool>) (x => (UnityEngine.Object) x.SceneTransform == (UnityEngine.Object) t)) != null;
  }

  protected void InitCullingGroupsMultiShape(
    float[] distances,
    float detectionSphereRadius = 2.5f,
    Camera targetCamera = null)
  {
    this.distancePoint = this.transform.position;
    if (!this.AddToContainer)
    {
      this.DistanceLevels = new float[distances.Length + 2];
      this.DistanceLevels[0] = Mathf.Epsilon;
      for (int index = 1; index < distances.Length + 1; ++index)
        this.DistanceLevels[index] = distances[index - 1];
      this.DistanceLevels[this.DistanceLevels.Length - 1] = distances[distances.Length - 1] * 2f;
      this.CullingGroup = new CullingGroup()
      {
        targetCamera = targetCamera
      };
      this.visibilitySpheres = this.GetBoundingSpheresMultiShape();
      this.sphereState = new int[this.visibilitySpheres.Length];
      this.mainVisibilitySphere = this.visibilitySpheres[0];
      for (int index = 0; index < this.sphereState.Length; ++index)
        this.sphereState[index] = 0;
      this.spheresWithLOD = new int[this.LODLevels + 2];
      this.spheresWithLOD[1] = this.visibilitySpheres.Length;
      this.CullingGroup.SetBoundingSpheres(this.visibilitySpheres);
      this.CullingGroup.SetBoundingSphereCount(this.visibilitySpheres.Length);
      this.CullingGroup.onStateChanged = new CullingGroup.StateChanged(this.CullingGroupStateChangedMultiShape);
      this.CullingGroup.SetBoundingDistances(this.DistanceLevels);
      this.CullingGroup.SetDistanceReferencePoint(targetCamera.transform);
      this.spheresVisible = 0;
    }
    else
    {
      this.sphereState = new int[this.Shapes.Count];
      for (int index = 0; index < this.sphereState.Length; ++index)
        this.sphereState[index] = 0;
      this.spheresWithLOD = new int[this.LODLevels + 2];
      this.spheresWithLOD[1] = this.LODLevels + 2;
      this.spheresVisible = 0;
      this.SetDistanceLevels(distances);
      OptimizersManager.Instance.AddToContainer(this);
    }
    float[] centerPosAndFarthest = this.GetCenterPosAndFarthest();
    this.distancePoint = new Vector3(centerPosAndFarthest[0], centerPosAndFarthest[1], centerPosAndFarthest[2]);
  }

  public void CullingGroupStateChangedMultiShape(CullingGroupEvent cullingEvent)
  {
    int containerSphere = cullingEvent.index;
    if (this.OwnerContainer != null)
      containerSphere = this.GetIndexForCullEventMultiShape(containerSphere);
    else if (this.UseMultiShape)
      return;
    int index1 = cullingEvent.currentDistance;
    if (index1 == 0)
      index1 = 1;
    if (index1 >= this.spheresWithLOD.Length)
      index1 = this.spheresWithLOD.Length - 1;
    this.sphereState[containerSphere] = index1;
    int index2 = cullingEvent.previousDistance;
    if (index2 == 0)
      index2 = 1;
    if (index2 >= this.spheresWithLOD.Length)
      index2 = this.spheresWithLOD.Length - 1;
    --this.spheresWithLOD[index2];
    ++this.spheresWithLOD[index1];
    if (cullingEvent.hasBecomeInvisible)
      --this.spheresVisible;
    if (cullingEvent.hasBecomeVisible)
      ++this.spheresVisible;
    int num = 0;
    for (int index3 = this.spheresWithLOD.Length - 1; index3 >= 0; --index3)
    {
      if (this.spheresWithLOD[index3] > 0)
        num = index3;
    }
    if (num == 0)
      num = 1;
    this.nearestDistanceLevel = num;
    if (this.nearestDistanceLevel > this.DistanceLevels.Length - 2)
    {
      this.OutOfDistance = true;
      this.FarAway = this.nearestDistanceLevel > this.DistanceLevels.Length - 1;
    }
    else
    {
      this.OutOfDistance = false;
      this.FarAway = false;
    }
    this.OutOfCameraView = this.spheresVisible == 0;
    bool flag = false;
    if (this.preNearestDistanceLevel != this.nearestDistanceLevel)
      flag = true;
    else if (this.WasOutOfCameraView != this.OutOfCameraView)
      flag = true;
    else if (this.WasHidden != this.IsHidden)
      flag = true;
    if (!flag)
      return;
    this.RefreshVisibilityState(Mathf.Max(0, this.nearestDistanceLevel - 1));
    this.preNearestDistanceLevel = this.nearestDistanceLevel;
  }

  public Vector3 GetReferencePositionMultiShape() => this.distancePoint;

  public void OnValidateMultiShape()
  {
    if (this.OptimizingMethod == EOptimizingMethod.Dynamic || this.OptimizingMethod == EOptimizingMethod.TriggerBased)
    {
      Debug.LogError((object) $"[OPTIMIZERS] Optimization Method {this.OptimizingMethod.ToString()} is not supported by Complex Shape Component!");
      this.OptimizingMethod = EOptimizingMethod.Effective;
    }
    this.CullIfNotSee = true;
    this.Hideable = true;
    if (!(bool) (UnityEngine.Object) this.AutoReferenceMesh)
    {
      MeshFilter componentInChildren1 = this.GetComponentInChildren<MeshFilter>();
      if ((bool) (UnityEngine.Object) componentInChildren1)
        this.AutoReferenceMesh = componentInChildren1.sharedMesh;
      if (!(bool) (UnityEngine.Object) this.AutoReferenceMesh)
      {
        SkinnedMeshRenderer componentInChildren2 = this.gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
        if ((bool) (UnityEngine.Object) componentInChildren2)
          this.AutoReferenceMesh = componentInChildren2.sharedMesh;
      }
    }
    if (this.ShapePos.Count <= 0)
      return;
    for (int index = 0; index < this.ShapePos.Count; ++index)
    {
      this.Shapes.Add(new Optimizer_Base.MultiShapeBound());
      this.Shapes[index].position = this.ShapePos[index];
      this.Shapes[index].radius = this.ShapeRadius[index];
    }
    this.ShapePos.Clear();
    this.ShapeRadius.Clear();
  }

  public void DynamicLODUpdateMiltiShape(EOptimizingDistance category, float distance)
  {
    this.PreviousPosition = this.visibilitySpheres[0].position + Vector3.right * this.moveTreshold * 2f;
  }

  protected void RefreshEffectiveCullingGroupsMultiShape()
  {
    if (!this.AddToContainer)
    {
      for (int index = 0; index < this.Shapes.Count; ++index)
        this.visibilitySpheres[index].position = !((UnityEngine.Object) this.Shapes[index].transform == (UnityEngine.Object) null) ? this.Shapes[index].transform.TransformPoint(this.Shapes[index].position) : this.transform.TransformPoint(this.Shapes[index].position);
    }
    else
    {
      for (int index = 0; index < this.ContainerSphereIds.Length; ++index)
        this.OwnerContainer.CullingSpheres[this.ContainerSphereIds[index]].position = !((UnityEngine.Object) this.Shapes[index].transform == (UnityEngine.Object) null) ? this.Shapes[index].transform.TransformPoint(this.Shapes[index].position) : this.transform.TransformPoint(this.Shapes[index].position);
    }
  }

  private BoundingSphere GetVisibilitySphere(int i)
  {
    if (this.OwnerContainer == null)
      return this.visibilitySpheres[i];
    return !this.UseMultiShape ? this.OwnerContainer.CullingSpheres[this.ContainerSphereId] : this.OwnerContainer.CullingSpheres[this.ContainerSphereIds[i]];
  }

  internal int GetIndexForCullEventMultiShape(int containerSphere)
  {
    for (int cullEventMultiShape = 0; cullEventMultiShape < this.ContainerSphereIds.Length; ++cullEventMultiShape)
    {
      if (this.ContainerSphereIds[cullEventMultiShape] == containerSphere)
        return cullEventMultiShape;
    }
    Debug.LogWarning((object) ("[Optimizers Multi Shape Container] Wrong container sphere id! " + containerSphere.ToString()));
    return -1;
  }

  protected BoundingSphere[] GetBoundingSpheresMultiShape()
  {
    BoundingSphere[] spheresMultiShape = new BoundingSphere[this.Shapes.Count];
    for (int index = 0; index < this.Shapes.Count; ++index)
      spheresMultiShape[index] = !((UnityEngine.Object) this.Shapes[index].transform == (UnityEngine.Object) null) ? new BoundingSphere(this.Shapes[index].transform.TransformPoint(this.Shapes[index].position), this.DetectionRadius * this.Shapes[index].radius) : new BoundingSphere(this.transform.TransformPoint(this.Shapes[index].position), this.DetectionRadius * this.Shapes[index].radius);
    return spheresMultiShape;
  }

  protected float[] GetCenterPosAndFarthest()
  {
    float[] centerPosAndFarthest = new float[5];
    Vector3 zero = Vector3.zero;
    if (this.visibilitySpheres == null)
      this.visibilitySpheres = this.GetBoundingSpheresMultiShape();
    for (int i = 0; i < this.visibilitySpheres.Length; ++i)
      zero += this.GetVisibilitySphere(i).position;
    Vector3 b = zero / (float) this.Shapes.Count;
    float num1 = 0.0f;
    float num2 = 0.0f;
    for (int i = 0; i < this.visibilitySpheres.Length; ++i)
    {
      float num3 = Vector3.Distance(this.GetVisibilitySphere(i).position, b);
      if ((double) num3 > (double) num1)
        num1 = num3;
      if ((double) this.GetVisibilitySphere(i).radius > (double) num2)
        num2 = this.GetVisibilitySphere(i).radius;
    }
    centerPosAndFarthest[0] = b.x;
    centerPosAndFarthest[1] = b.y;
    centerPosAndFarthest[2] = b.z;
    centerPosAndFarthest[3] = num1;
    centerPosAndFarthest[4] = num2;
    return centerPosAndFarthest;
  }

  public void GenerateAutoShape()
  {
    if ((bool) (UnityEngine.Object) this.AutoReferenceMesh)
    {
      List<Vector3> pointsFromMesh = this.GetPointsFromMesh(this.AutoReferenceMesh, this.AutoPrecision);
      this.Shapes = new List<Optimizer_Base.MultiShapeBound>();
      for (int index = 0; index < pointsFromMesh.Count; ++index)
      {
        this.Shapes.Add(new Optimizer_Base.MultiShapeBound());
        this.Shapes[index].position = pointsFromMesh[index];
      }
    }
    else
      Debug.LogError((object) "[OPTIMIZERS] No mesh to reference from");
  }

  protected List<Vector3> GetPointsFromMesh(Mesh mesh, float precision)
  {
    try
    {
      List<Vector3> pointsFromMesh = new List<Vector3>();
      float num1 = mesh.bounds.size.magnitude / Mathf.Lerp(2f, 10f, precision);
      this.DetectionRadius = num1;
      pointsFromMesh.Add(mesh.vertices[0]);
      for (int index1 = 0; index1 < 100; ++index1)
      {
        float num2 = float.MaxValue;
        int index2 = -1;
        for (int index3 = 0; index3 < mesh.vertices.Length; ++index3)
        {
          bool flag = true;
          for (int index4 = 0; index4 < pointsFromMesh.Count; ++index4)
          {
            if ((double) Vector3.Distance(mesh.vertices[index3], pointsFromMesh[index4]) < (double) num1)
            {
              flag = false;
              break;
            }
          }
          if (flag)
          {
            float num3 = Vector3.Distance(mesh.vertices[index3], pointsFromMesh[index1]);
            if ((double) num3 < (double) num2)
            {
              num2 = num3;
              index2 = index3;
            }
          }
        }
        if (index2 != -1)
          pointsFromMesh.Add(mesh.vertices[index2]);
        else
          break;
      }
      return pointsFromMesh;
    }
    catch (Exception ex)
    {
    }
    return (List<Vector3>) null;
  }

  private void ObstacleCheck()
  {
    if (this.UseDOTS)
      return;
    this.RefreshCoverageDetectionPoints(this.CoverageOffsets, this.PreviousPosition);
    for (int index = 0; index < this.coverageActiveArray.Length; ++index)
    {
      RaycastHit hitInfo;
      Physics.Linecast(this.TargetCamera.position, this.coverageActiveArray[index], out hitInfo, (int) this.CoverageMask, QueryTriggerInteraction.Ignore);
      bool flag = false;
      if ((bool) (UnityEngine.Object) hitInfo.transform)
      {
        flag = true;
        if (this.ignoredObstacleColliders != null && this.ignoredObstacleColliders.Length != 0)
        {
          foreach (UnityEngine.Object obstacleCollider in this.ignoredObstacleColliders)
          {
            if (obstacleCollider == (UnityEngine.Object) hitInfo.collider)
            {
              flag = false;
              break;
            }
          }
        }
      }
      if (!flag)
      {
        this.SetHidden(false);
        return;
      }
    }
    this.SetHidden(true);
  }

  public void ObstacleDetectionOnValidate()
  {
    this.CullIfNotSee = true;
    if (this.OptimizingMethod != EOptimizingMethod.Static)
      return;
    Debug.LogError((object) $"[OPTIMIZERS] {this.OptimizingMethod.ToString()} method is not supported for FOptimizer_ObstacleDetection component!");
    this.OptimizingMethod = EOptimizingMethod.Effective;
  }

  public void RefreshCoverageDetectionPoints(List<Vector3> coverageOffsets, Vector3 origin)
  {
    if (this.coverageActiveArray == null)
      this.coverageActiveArray = new Vector3[0];
    if (this.coverageActiveArray.Length != this.CoverageOffsets.Count)
      this.coverageActiveArray = new Vector3[this.CoverageOffsets.Count];
    float num = this.CoverageScale * 0.7f;
    if ((UnityEngine.Object) Camera.main == (UnityEngine.Object) null)
      return;
    if (this.OptimizingMethod == EOptimizingMethod.Effective)
    {
      if (this.CustomCoveragePoints)
      {
        Quaternion quaternion = Quaternion.LookRotation(Camera.main.transform.position - origin);
        for (int index = 0; index < coverageOffsets.Count; ++index)
        {
          this.coverageActiveArray[index] = origin;
          this.coverageActiveArray[index] += quaternion * Vector3.Scale(coverageOffsets[index] * num, Vector3.one * this.DetectionRadius);
        }
      }
      else
      {
        Camera main = Camera.main;
        if ((UnityEngine.Object) main == (UnityEngine.Object) null)
          return;
        Quaternion quaternion = Quaternion.LookRotation(main.transform.position - origin);
        for (int index = 0; index < coverageOffsets.Count; ++index)
        {
          this.coverageActiveArray[index] = origin;
          this.coverageActiveArray[index] += quaternion * coverageOffsets[index].normalized * this.DetectionRadius * num;
        }
      }
    }
    else
    {
      Quaternion quaternion = Quaternion.LookRotation(Camera.main.transform.position - origin);
      for (int index = 0; index < coverageOffsets.Count; ++index)
      {
        this.coverageActiveArray[index] = origin;
        this.coverageActiveArray[index] += quaternion * Vector3.Scale(coverageOffsets[index] * num, this.DetectionBounds / 2f);
      }
    }
  }

  private void RefreshCoverageOffsets()
  {
    if (this.CustomCoveragePoints || this.currentCoveragePrecision == this.CoveragePrecision || this.CoveragePrecision == -1)
      return;
    this.currentCoveragePrecision = this.CoveragePrecision;
    this.CoverageOffsets = new List<Vector3>();
    Vector3[] vector3Array = new Vector3[0];
    if (this.OptimizingMethod == EOptimizingMethod.Effective)
    {
      if (this.CoveragePrecision == 0)
        vector3Array = new Vector3[1]
        {
          new Vector3(0.0f, 0.0f, 1f)
        };
      else if (this.CoveragePrecision == 4)
      {
        vector3Array = new Vector3[13];
        vector3Array[0] = new Vector3(0.0f, 0.0f, 1f);
        vector3Array[1] = new Vector3(-1f, 0.0f, 0.0f);
        vector3Array[2] = new Vector3(1f, 0.0f, 0.0f);
        vector3Array[3] = new Vector3(0.0f, 1f, 0.0f);
        vector3Array[4] = new Vector3(0.0f, -1f, 0.0f);
        vector3Array[5] = new Vector3(-0.5f, 0.5f, 0.85f);
        vector3Array[6] = new Vector3(0.5f, 0.5f, 0.85f);
        vector3Array[7] = new Vector3(0.5f, -0.5f, 0.85f);
        vector3Array[8] = new Vector3(-0.5f, -0.5f, 0.85f);
        vector3Array[9] = new Vector3(0.5f, 0.5f, 0.0f);
        vector3Array[11] = new Vector3(-0.5f, 0.5f, 0.0f);
        vector3Array[10] = new Vector3(-0.5f, -0.5f, 0.0f);
        vector3Array[12] = new Vector3(0.5f, -0.5f, 0.0f);
      }
      else if (this.CoveragePrecision == 5)
      {
        vector3Array = new Vector3[25];
        vector3Array[0] = new Vector3(0.0f, 0.0f, 1f);
        vector3Array[1] = new Vector3(-1f, 0.0f, 0.0f);
        vector3Array[2] = new Vector3(1f, 0.0f, 0.0f);
        vector3Array[3] = new Vector3(0.0f, 1f, 0.0f);
        vector3Array[4] = new Vector3(0.0f, -1f, 0.0f);
        vector3Array[5] = new Vector3(-0.5f, 0.5f, 0.85f);
        vector3Array[6] = new Vector3(0.5f, 0.5f, 0.85f);
        vector3Array[7] = new Vector3(0.5f, -0.5f, 0.85f);
        vector3Array[8] = new Vector3(-0.5f, -0.5f, 0.85f);
        vector3Array[9] = new Vector3(0.5f, 0.5f, 0.0f);
        vector3Array[11] = new Vector3(-0.5f, 0.5f, 0.0f);
        vector3Array[10] = new Vector3(-0.5f, -0.5f, 0.0f);
        vector3Array[12] = new Vector3(0.5f, -0.5f, 0.0f);
        for (int index = 13; index < vector3Array.Length; ++index)
          vector3Array[index] = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f));
      }
      else if (this.CoveragePrecision == 3)
        vector3Array = new Vector3[9]
        {
          new Vector3(0.0f, 0.0f, 1f),
          new Vector3(-1f, 0.0f, 0.0f),
          new Vector3(1f, 0.0f, 0.0f),
          new Vector3(0.0f, 1f, 0.0f),
          new Vector3(0.0f, -1f, 0.0f),
          new Vector3(-0.7f, 0.7f, 0.85f),
          new Vector3(0.7f, 0.7f, 0.85f),
          new Vector3(0.7f, -0.7f, 0.85f),
          new Vector3(-0.7f, -0.7f, 0.85f)
        };
      else if (this.CoveragePrecision == 2)
        vector3Array = new Vector3[5]
        {
          new Vector3(0.0f, 0.0f, 1f),
          new Vector3(-1f, 1f, 0.4f),
          new Vector3(1f, -1f, 0.4f),
          new Vector3(1f, 1f, 0.4f),
          new Vector3(-1f, -1f, 0.4f)
        };
      else if (this.CoveragePrecision == 1)
        vector3Array = new Vector3[4]
        {
          new Vector3(0.0f, 0.0f, 1f),
          new Vector3(0.0f, 0.4f, 0.1f),
          new Vector3(-0.6f, -0.3f, 0.15f),
          new Vector3(0.6f, -0.3f, 0.15f)
        };
    }
    else if (this.CoveragePrecision == 0)
      vector3Array = new Vector3[1]
      {
        new Vector3(0.0f, 0.0f, 1f)
      };
    else if (this.CoveragePrecision == 4)
      vector3Array = new Vector3[13]
      {
        new Vector3(0.0f, 0.0f, 1f),
        new Vector3(-1f, 1f, 0.4f),
        new Vector3(1f, -1f, 0.4f),
        new Vector3(1f, 1f, 0.4f),
        new Vector3(-1f, -1f, 0.4f),
        new Vector3(-0.7f, 0.4f, 0.85f),
        new Vector3(0.7f, 0.4f, 0.85f),
        new Vector3(0.7f, -0.4f, 0.85f),
        new Vector3(-0.7f, -0.4f, 0.85f),
        new Vector3(-1f, 0.0f, 0.0f),
        new Vector3(1f, 0.0f, 0.0f),
        new Vector3(0.0f, 1f, 0.0f),
        new Vector3(0.0f, -1f, 0.0f)
      };
    else if (this.CoveragePrecision == 5)
    {
      vector3Array = new Vector3[25];
      vector3Array[0] = new Vector3(0.0f, 0.0f, 1f);
      vector3Array[1] = new Vector3(-1f, 1f, 0.4f);
      vector3Array[2] = new Vector3(1f, -1f, 0.4f);
      vector3Array[3] = new Vector3(1f, 1f, 0.4f);
      vector3Array[4] = new Vector3(-1f, -1f, 0.4f);
      vector3Array[5] = new Vector3(-0.7f, 0.4f, 0.85f);
      vector3Array[6] = new Vector3(0.7f, 0.4f, 0.85f);
      vector3Array[7] = new Vector3(0.7f, -0.4f, 0.85f);
      vector3Array[8] = new Vector3(-0.7f, -0.4f, 0.85f);
      vector3Array[9] = new Vector3(-1f, 0.0f, 0.0f);
      vector3Array[10] = new Vector3(1f, 0.0f, 0.0f);
      vector3Array[11] = new Vector3(0.0f, 1f, 0.0f);
      vector3Array[12] = new Vector3(0.0f, -1f, 0.0f);
      for (int index = 13; index < vector3Array.Length; ++index)
        vector3Array[index] = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(0.0f, 1f));
    }
    else if (this.CoveragePrecision == 3)
      vector3Array = new Vector3[9]
      {
        new Vector3(0.0f, 0.0f, 1f),
        new Vector3(-1f, 1f, 0.4f),
        new Vector3(1f, -1f, 0.4f),
        new Vector3(1f, 1f, 0.4f),
        new Vector3(-1f, -1f, 0.4f),
        new Vector3(-0.7f, 0.4f, 0.85f),
        new Vector3(0.7f, 0.4f, 0.85f),
        new Vector3(0.7f, -0.4f, 0.85f),
        new Vector3(-0.7f, -0.4f, 0.85f)
      };
    else if (this.CoveragePrecision == 2)
      vector3Array = new Vector3[5]
      {
        new Vector3(0.0f, 0.0f, 1f),
        new Vector3(-1f, 1f, 0.4f),
        new Vector3(1f, -1f, 0.4f),
        new Vector3(1f, 1f, 0.4f),
        new Vector3(-1f, -1f, 0.4f)
      };
    else if (this.CoveragePrecision == 1)
      vector3Array = new Vector3[4]
      {
        new Vector3(0.0f, 0.0f, 1f),
        new Vector3(0.0f, 0.8f, 0.1f),
        new Vector3(-1f, -0.85f, 0.15f),
        new Vector3(1f, -0.85f, 0.15f)
      };
    this.CoverageOffsets.Clear();
    for (int index = 0; index < vector3Array.Length; ++index)
      this.CoverageOffsets.Add(vector3Array[index]);
  }

  public void Gizmos_IsResizingLOD(int lod) => this.isResizing = lod;

  public void Gizmos_StopChanging() => this.isResizing = -1;

  public void Gizmos_SelectLOD(int lod) => this.isSelected = lod;

  protected virtual void OnDrawGizmos()
  {
    if (!OptimizersManager.DrawGizmos || !this.DrawGizmos || (double) this.GizmosAlpha <= 0.0)
      return;
    Gizmos.DrawIcon(this.transform.position, "FIMSpace/Optimizers 2/Optimizers Gizmo Icon.png", true);
  }

  public virtual int GetToOptimizeCount() => 0;

  public abstract void RefreshLODSettings();

  public EOptimizingDistance? CurrentDynamicDistanceCategory { get; protected set; }

  public int DynamicListIndex { get; protected set; }

  public Vector3 PreviousPosition { get; protected set; }

  public Vector3 LastDynamicCheckCameraPosition { get; protected set; }

  public Vector3 LastTresholdCheckPos { get; protected set; }

  public Vector3 LastTresholdCheckCamPos { get; protected set; }

  public Quaternion LastTresholdCheckCamRot { get; protected set; }

  private void InitDynamicOptimizer(bool justDynamic)
  {
    this.PreviousPosition = this.GetReferencePosition();
    if ((UnityEngine.Object) this.manager == (UnityEngine.Object) null)
    {
      this.manager = OptimizersManager.Instance;
      if ((bool) (UnityEngine.Object) OptimizersManager.MainCamera)
        this.TargetCamera = OptimizersManager.MainCamera.transform;
    }
    if (justDynamic)
      OptimizersManager.Instance.RegisterNotContainedDynamicOptimizer(this, true);
    if ((bool) (UnityEngine.Object) this.TargetCamera)
    {
      this.LastTresholdCheckPos = this.transform.position + Vector3.forward * 100f;
      this.LastTresholdCheckCamPos = this.TargetCamera.position + Vector3.forward * 100f;
      this.LastTresholdCheckCamRot = this.TargetCamera.rotation * Quaternion.Euler(180f, 0.0f, 0.0f);
    }
    this.DynamicListIndex = this.manager.AddToDynamic(this);
    if (this.OptimizingMethod == EOptimizingMethod.Effective)
      return;
    this.RefreshDetectionBounds();
  }

  public void RefreshDetectionBounds()
  {
    this.optimizerBounds = new Bounds(this.GetReferencePosition(), Vector3.Scale(this.DetectionBounds, this.transform.lossyScale));
  }

  protected void RefreshDistances()
  {
    float[] distanceMeasures = this.GetDistanceMeasures();
    this.DistanceLevels = new float[distanceMeasures.Length];
    for (int index = 0; index < distanceMeasures.Length; ++index)
      this.DistanceLevels[index] = distanceMeasures[index];
  }

  internal abstract Optimizers_LODTransition GetLodTransitionFor(int optimizedIndex, int targetLOD);

  internal abstract ILODInstance GetLODInstance(int i, int targetLODLevel);

  public abstract Component GetOptimizedComponent(int i);

  internal abstract void RemoveToOptimize(LODsControllerBase lODsControllerBase);

  private void DisposeDynamicOptimizer()
  {
    if (this.isQuitting || !(bool) (UnityEngine.Object) this.manager)
      return;
    this.manager.RemoveFromDynamic(this);
  }

  public virtual void DynamicLODUpdate(EOptimizingDistance category, float distance)
  {
    if (this.UseMultiShape)
      this.DynamicLODUpdateMiltiShape(category, distance);
    this.lastDynamicDistance = distance;
    this.CurrentDynamicDistanceCategory = new EOptimizingDistance?(category);
    if (!this.enabled)
    {
      this.wasDisabled = true;
    }
    else
    {
      Vector3 referencePosition = this.GetReferencePosition();
      int lodForDistance = this.GetLODForDistance(distance);
      if (this.OptimizingMethod == EOptimizingMethod.Dynamic)
      {
        if ((double) distance > (double) this.DistanceLevels[this.DistanceLevels.Length - 1])
        {
          this.OutOfDistance = true;
          this.FarAway = true;
        }
        else
        {
          this.OutOfDistance = false;
          this.FarAway = false;
        }
        if (this.CullIfNotSee)
        {
          this.optimizerBounds.center = referencePosition;
          this.OutOfCameraView = !GeometryUtility.TestPlanesAABB(this.manager.CurrentFrustumPlanes, this.optimizerBounds);
        }
        else
          this.OutOfCameraView = false;
        bool flag = false;
        if (lodForDistance != this.CurrentDistanceLODLevel)
          flag = true;
        else if (this.WasOutOfCameraView != this.OutOfCameraView)
          flag = true;
        else if (this.WasHidden != this.IsHidden)
          flag = true;
        if (flag)
          this.RefreshVisibilityState(lodForDistance);
      }
      else if (this.OptimizingMethod == EOptimizingMethod.Effective)
        this.EffectiveLODUpdate();
      else
        this.TriggerLODUpdate();
      this.PreviousPosition = referencePosition;
      this.LastDynamicCheckCameraPosition = this.TargetCamera.position;
      this.distancePoint = this.PreviousPosition;
      if (!this.UseObstacleDetection || this.CoveragePrecision == -1 || this.OutOfCameraView || this.OutOfDistance)
        return;
      this.ObstacleCheck();
    }
  }

  private int GetLODForDistance(float distance)
  {
    if (this.DistanceLevels == null)
    {
      Debug.LogWarning((object) $"[OPTIMIZERS] There was something wrong with distance ranges of this object ({this.name})");
      this.RefreshDistances();
    }
    for (int lodForDistance = 0; lodForDistance < this.DistanceLevels.Length; ++lodForDistance)
    {
      if ((double) distance < (double) this.DistanceLevels[lodForDistance])
        return lodForDistance;
    }
    return this.LODLevels;
  }

  internal bool TresholdTrigger()
  {
    bool flag = this.manager.CameraMoved(this.LastTresholdCheckCamPos, this.LastTresholdCheckCamRot);
    if ((UnityEngine.Object) this.TargetCamera == (UnityEngine.Object) null)
      return false;
    this.LastTresholdCheckCamPos = this.TargetCamera.position;
    this.LastTresholdCheckCamRot = this.TargetCamera.rotation;
    if (flag)
    {
      this.LastTresholdCheckPos = this.transform.position;
      return true;
    }
    double magnitude = (double) (this.LastTresholdCheckPos - this.transform.position).magnitude;
    this.LastTresholdCheckPos = this.transform.position;
    double moveTreshold = (double) this.manager.MoveTreshold;
    if (magnitude >= moveTreshold)
      return true;
    this.LastTresholdCheckPos = this.transform.position;
    return false;
  }

  private void InitEffectiveOptimizer()
  {
    if (!this.AddToContainer)
      OptimizersManager.Instance.RegisterNotContainedEffectiveOptimizer(this, true);
    this.InitCullingGroups(this.GetDistanceMeasures(), this.GetDetectionRadiusRaw(), OptimizersManager.MainCamera);
    this.InitDynamicOptimizer(false);
  }

  private void EffectiveLODUpdate()
  {
    if ((double) (this.PreviousPosition - this.mainVisibilitySphere.position).magnitude <= (double) this.moveTreshold)
      return;
    this.RefreshEffectiveCullingGroups();
  }

  protected virtual void RefreshEffectiveCullingGroups()
  {
    if (!this.UseMultiShape)
    {
      if (this.OwnerContainer != null)
        this.OwnerContainer.CullingSpheres[this.ContainerSphereId].position = this.GetReferencePosition();
      else
        this.mainVisibilitySphere.position = this.GetReferencePosition();
    }
    else
      this.RefreshEffectiveCullingGroupsMultiShape();
  }

  private void InitTriggerOptimizer()
  {
    if (this.triggersEntered == null)
      this.triggersEntered = new List<int>();
    Transform transform = (UnityEngine.Object) OptimizersManager.MainCamera != (UnityEngine.Object) null ? OptimizersManager.MainCamera.transform : (Transform) null;
    if ((bool) (UnityEngine.Object) transform)
      this.OnlyCamCollLayer = (LayerMask) transform.gameObject.layer;
    this.TargetCamera = transform;
    float[] distanceMeasures = this.GetDistanceMeasures();
    this.DistanceLevels = new float[distanceMeasures.Length];
    for (int index = 0; index < distanceMeasures.Length; ++index)
      this.DistanceLevels[index] = distanceMeasures[index];
    OptimizersManager.Instance.RegisterNotContainedTriggerOptimizer(this, true);
    if (this.CullIfNotSee)
      this.InitDynamicOptimizer(false);
    this.TriggerLODUpdate();
    this.GenerateTriggerHelpers();
    this.OutOfDistance = true;
    this.RefreshVisibilityState(this.CurrentDistanceLODLevel);
  }

  private void TriggerLODUpdate()
  {
    if (this.CullIfNotSee)
    {
      this.optimizerBounds.center = this.GetReferencePosition();
      this.OutOfCameraView = !GeometryUtility.TestPlanesAABB(this.manager.CurrentFrustumPlanes, this.optimizerBounds);
      if (this.WasOutOfCameraView == this.OutOfCameraView)
        return;
      this.RefreshVisibilityState(this.CurrentDistanceLODLevel);
    }
    else
      this.OutOfCameraView = false;
  }

  internal virtual void OnTriggerChange(Optimizers_TriggerHelper helper, bool exit)
  {
    int targetLODLevel;
    if (!exit)
    {
      if (!this.triggersEntered.Contains(helper.TriggerIndex))
        this.triggersEntered.Add(helper.TriggerIndex);
      targetLODLevel = helper.TriggerIndex;
    }
    else
    {
      this.triggersEntered.Remove(helper.TriggerIndex);
      targetLODLevel = this.triggersEntered.Count != 0 ? this.triggersEntered[this.triggersEntered.Count - 1] : this.LODLevels;
    }
    if (targetLODLevel >= this.LODLevels + 1)
      targetLODLevel = this.LODLevels;
    this.triggerDistanceState = targetLODLevel;
    bool flag = false;
    if (this.preTriggerDistanceState != targetLODLevel)
      flag = true;
    this.OutOfDistance = this.triggersEntered.Count == 0;
    if (!flag)
      return;
    this.RefreshVisibilityState(targetLODLevel);
    this.preTriggerDistanceState = targetLODLevel;
  }

  protected void GenerateTriggerHelpers()
  {
    if (!((UnityEngine.Object) this.triggersContainer == (UnityEngine.Object) null))
      return;
    this.triggersContainer = new GameObject($"Optimizers-{this.name}-Triggers").transform;
    this.triggersContainer.SetParent(this.transform);
    this.triggersContainer.localPosition = this.DetectionOffset;
    this.triggersContainer.localRotation = Quaternion.identity;
    this.triggersContainer.localScale = Vector3.one;
    this.triggersContainer.gameObject.layer = (int) this.OnlyCamCollLayer;
    for (int index = 0; index < this.DistanceLevels.Length; ++index)
    {
      GameObject gameObject = new GameObject(index.ToString());
      Transform transform = gameObject.transform;
      transform.SetParent(this.triggersContainer, false);
      transform.localPosition = Vector3.zero;
      transform.localRotation = Quaternion.identity;
      transform.localScale = Vector3.one;
      SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
      sphereCollider.isTrigger = true;
      float num = this.transform.lossyScale.x;
      if ((double) num == 0.0)
        num = 1f;
      sphereCollider.radius = this.DistanceLevels[index] / num;
      gameObject.AddComponent<Optimizers_TriggerHelper>().Initialize(this, index);
    }
  }

  public float GetDetectionRadiusRaw() => !this.CullIfNotSee ? 0.0f : this.DetectionRadius;

  public void TryAutoComputeDetectionShape(float scaleUp = 1f)
  {
    float num = 0.0f;
    Vector3[] vector3Array1 = (Vector3[]) null;
    Component component = (Component) null;
    List<Vector3[]> vector3ArrayList = new List<Vector3[]>();
    for (int i = 0; i < this.GetToOptimizeCount(); ++i)
    {
      Component optimizedComponent = this.GetOptimizedComponent(i);
      if (!((UnityEngine.Object) optimizedComponent == (UnityEngine.Object) null))
      {
        Vector3[] vector3Array2 = Optimizer_Base.MeasureBiggest(optimizedComponent.transform, false, checkOnly: optimizedComponent.GetType());
        float x = vector3Array2[0].x;
        vector3ArrayList.Add(vector3Array2);
        if ((double) x > (double) num)
        {
          num = x;
          vector3Array1 = vector3Array2;
          component = optimizedComponent;
        }
      }
    }
    if (this.GetToOptimizeCount() > 1)
    {
      Vector3 zero1 = Vector3.zero;
      Vector3 zero2 = Vector3.zero;
      Bounds bounds1 = new Bounds(vector3ArrayList[0][2], Vector3.zero);
      Bounds bounds2 = new Bounds(vector3ArrayList[0][2] + Vector3.up * vector3ArrayList[0][0].x, Vector3.zero);
      for (int index = 0; index < vector3ArrayList.Count; ++index)
      {
        if (index > 0)
          bounds1.Encapsulate(vector3ArrayList[index][2]);
        Vector3 vector3_1 = this.transform.InverseTransformPoint(vector3ArrayList[index][2]);
        Vector3 vector3_2 = this.transform.InverseTransformVector(Vector3.one * vector3ArrayList[index][0].x);
        if ((double) vector3_1.x + (double) vector3_2.x > (double) zero1.x)
          zero1.x = vector3_1.x + vector3_2.x;
        else if ((double) vector3_1.x - (double) vector3_2.x < (double) zero2.x)
          zero2.x = vector3_1.x - vector3_2.x;
        if ((double) vector3_1.y + (double) vector3_2.y > (double) zero1.y)
          zero1.y = vector3_1.y + vector3_2.y;
        else if ((double) vector3_1.y - (double) vector3_2.y < (double) zero2.y)
          zero2.y = vector3_1.y - vector3_2.y;
        if ((double) vector3_1.z + (double) vector3_2.z > (double) zero1.z)
          zero1.z = vector3_1.z + vector3_2.z;
        else if ((double) vector3_1.z - (double) vector3_2.z < (double) zero2.z)
          zero2.z = vector3_1.z - vector3_2.z;
        if (index > 0)
          bounds2.Encapsulate(vector3ArrayList[index][2] + Vector3.up * vector3ArrayList[index][0].x);
        bounds2.Encapsulate(vector3ArrayList[index][2] + Vector3.down * vector3ArrayList[index][0].x);
        bounds2.Encapsulate(vector3ArrayList[index][2] - Vector3.right * vector3ArrayList[index][0].x);
        bounds2.Encapsulate(vector3ArrayList[index][2] + Vector3.right * vector3ArrayList[index][0].x);
        bounds2.Encapsulate(vector3ArrayList[index][2] - Vector3.forward * vector3ArrayList[index][0].x);
        bounds2.Encapsulate(vector3ArrayList[index][2] + Vector3.forward * vector3ArrayList[index][0].x);
      }
      this.DetectionRadius = Optimizer_Base.GetBiggest(zero1);
      if ((double) Optimizer_Base.GetBiggest(zero2, true) > (double) this.DetectionRadius)
        this.DetectionRadius = Optimizer_Base.GetBiggest(zero2, true);
      this.DetectionBounds = Vector3.zero;
      this.DetectionOffset = this.transform.InverseTransformPoint(bounds1.center);
      this.DetectionOffset = this.transform.InverseTransformPoint(bounds2.center);
      this.DetectionRadius = bounds2.extents.magnitude;
      this.DetectionBounds = bounds2.extents * 2f;
    }
    else if (vector3Array1 != null)
    {
      this.DetectionRadius = vector3Array1[0].x;
      this.DetectionBounds = vector3Array1[1] * 2f;
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        this.DetectionOffset = this.transform.InverseTransformPoint(vector3Array1[2]);
    }
    this.DetectionRadius /= this.transform.lossyScale.x;
    this.DetectionRadius *= scaleUp;
    this.DetectionBounds.x /= this.transform.lossyScale.x;
    this.DetectionBounds.y /= this.transform.lossyScale.y;
    this.DetectionBounds.z /= this.transform.lossyScale.z;
    this.DetectionBounds *= scaleUp;
  }

  public static float GetBiggest(Vector3 from, bool abs = false)
  {
    if (abs)
    {
      from.x = Mathf.Abs(from.x);
      from.y = Mathf.Abs(from.y);
      from.z = Mathf.Abs(from.z);
    }
    return (double) from.x > (double) from.y ? ((double) from.z > (double) from.x ? from.z : from.x) : ((double) from.z > (double) from.y ? from.z : from.y);
  }

  public static Vector3[] MeasureBiggest(
    Transform t,
    bool withLodGroups = true,
    float limitTo = 0.0f,
    System.Type checkOnly = null)
  {
    Vector3[] vector3Array = new Vector3[3]
    {
      new Vector3(),
      new Vector3(),
      new Vector3()
    };
    float num1 = 0.0f;
    float num2 = 0.0f;
    float num3 = 0.0f;
    Vector3 vector3_1 = Vector3.zero;
    Vector3 vector3_2 = Vector3.zero;
    bool flag1 = true;
    if (checkOnly != (System.Type) null && typeof (Collider) == checkOnly)
      flag1 = true;
    Vector3 vector3_3;
    if (flag1)
    {
      Collider component = t.gameObject.GetComponent<Collider>();
      if ((bool) (UnityEngine.Object) component)
      {
        vector3_3 = component.bounds.extents;
        num1 = vector3_3.magnitude;
        if ((double) num1 > (double) num2)
        {
          num2 = num1;
          if ((double) num1 > (double) num3)
            num3 = num1;
        }
        vector3_3 = component.bounds.extents;
        if ((double) vector3_3.magnitude > (double) vector3_1.magnitude)
        {
          vector3_1 = component.bounds.extents;
          vector3_2 = component.bounds.center;
        }
      }
    }
    bool flag2 = true;
    if (checkOnly != (System.Type) null)
    {
      if (typeof (Renderer) == checkOnly)
        flag2 = true;
      if (typeof (MeshRenderer) == checkOnly)
        flag2 = true;
      if (typeof (SkinnedMeshRenderer) == checkOnly)
        flag2 = true;
    }
    if (flag2)
    {
      Renderer component = t.gameObject.GetComponent<Renderer>();
      if ((bool) (UnityEngine.Object) component)
      {
        vector3_3 = component.bounds.extents;
        num1 = vector3_3.magnitude;
        if ((double) num1 > (double) num2)
        {
          num2 = num1;
          if ((double) num1 > (double) num3)
            num3 = num1;
        }
        vector3_3 = component.bounds.extents;
        if ((double) vector3_3.magnitude > (double) vector3_1.magnitude)
        {
          vector3_1 = component.bounds.extents;
          vector3_2 = component.bounds.center;
        }
      }
    }
    bool flag3 = true;
    if (checkOnly != (System.Type) null && typeof (Light) == checkOnly)
      flag3 = true;
    if (flag3)
    {
      Light component = t.gameObject.GetComponent<Light>();
      if ((bool) (UnityEngine.Object) component)
        num1 = component.range * 1.2f;
      if ((double) num1 > (double) num2)
        num2 = num1;
    }
    bool flag4 = true;
    if (checkOnly != (System.Type) null && typeof (ParticleSystem) == checkOnly)
      flag4 = true;
    if (flag4)
    {
      ParticleSystem component1 = t.gameObject.GetComponent<ParticleSystem>();
      if ((bool) (UnityEngine.Object) component1)
      {
        ParticleSystemRenderer component2 = ((Component) component1).GetComponent<ParticleSystemRenderer>();
        if ((bool) (UnityEngine.Object) component2)
        {
          vector3_3 = Vector3.Scale(((Renderer) component2).bounds.extents, t.lossyScale);
          float num4 = vector3_3.magnitude * 2f;
          if ((double) num4 > (double) num2)
          {
            num2 = num4;
            if ((double) num4 > (double) num3)
              ;
          }
          vector3_3 = ((Renderer) component2).bounds.extents;
          if ((double) vector3_3.magnitude > (double) vector3_1.magnitude)
          {
            vector3_1 = Vector3.Scale(((Renderer) component2).bounds.extents, t.lossyScale);
            vector3_2 = ((Renderer) component2).bounds.center;
          }
        }
      }
    }
    if (withLodGroups)
    {
      LODGroup component = t.gameObject.GetComponent<LODGroup>();
      if ((bool) (UnityEngine.Object) component)
      {
        component.RecalculateBounds();
        float transitionHeight = component.GetLODs()[component.GetLODs().Length - 1].screenRelativeTransitionHeight;
        float num5 = 60f;
        if ((bool) (UnityEngine.Object) Camera.main)
          num5 = Camera.main.fieldOfView;
        float num6 = 100f / num5;
        float num7 = 0.3f * component.size * num6 * component.transform.lossyScale.x / transitionHeight;
        if (component.GetLODs().Length == 1)
          num7 *= 0.75f;
        if ((double) num7 > (double) num2)
          num2 = num7;
      }
    }
    if ((double) limitTo > 0.0 && (double) num2 > (double) limitTo)
      num2 = limitTo;
    if (vector3_2 == Vector3.zero)
      vector3_2 = t.position;
    if ((double) t.lossyScale.x == 0.0 || (double) t.lossyScale.y == 0.0 || (double) t.lossyScale.z == 0.0)
    {
      Debug.Log((object) $"[Optimizers] Object can't have zero scale in any axis! ({t.name})");
      vector3Array[0].x = num2;
      if ((double) vector3_1.magnitude == 0.0)
        vector3_1 = Vector3.one * num2;
      vector3Array[1] = vector3_1;
      vector3Array[2] = vector3_1;
      return vector3Array;
    }
    vector3Array[0].x = num2;
    if ((double) vector3_1.magnitude == 0.0)
      vector3_1 = Vector3.one * num2;
    vector3Array[1] = vector3_1;
    vector3Array[2] = vector3_2;
    return vector3Array;
  }

  public void CheckAndRemoveRenderersAlreadyInOtherLODGroup()
  {
    for (int i = 0; i < this.GetToOptimizeCount(); ++i)
    {
      LODGroup optimizedComponent1 = this.GetOptimizedComponent(i) as LODGroup;
      if ((UnityEngine.Object) optimizedComponent1 != (UnityEngine.Object) null)
      {
        for (int toOptimizeCount = this.GetToOptimizeCount(); toOptimizeCount >= 0; --toOptimizeCount)
        {
          Renderer optimizedComponent2 = this.GetOptimizedComponent(toOptimizeCount) as Renderer;
          if ((bool) (UnityEngine.Object) optimizedComponent2 && Optimizer_Base.IsRendererInLODGroup(optimizedComponent2, optimizedComponent1))
            this.RemoveFromToOptimizeAt(toOptimizeCount);
        }
        if (optimizedComponent1.lodCount > this.LODLevels)
          this.LODLevels = optimizedComponent1.lodCount;
      }
    }
    this.EditorUpdate();
  }

  public static bool IsRendererInLODGroup(Renderer r, LODGroup lod)
  {
    for (int index1 = 0; index1 < lod.lodCount; ++index1)
    {
      for (int index2 = 0; index2 < lod.GetLODs()[index1].renderers.Length; ++index2)
      {
        if ((UnityEngine.Object) lod.GetLODs()[index1].renderers[index2] == (UnityEngine.Object) r)
          return true;
      }
    }
    return false;
  }

  public float GetMaxDistance
  {
    get
    {
      return (double) OptimizersManager.Instance.GlobalMaxDistanceMultiplier == 1.0 ? this.MaxDistance : this.MaxDistance * OptimizersManager.Instance.GlobalMaxDistanceMultiplier;
    }
  }

  public bool OutOfDistance { get; protected set; }

  public bool OutOfCameraView { get; protected set; }

  public float[] DistanceLevels { get; protected set; }

  public int CurrentLODLevel { get; protected set; }

  public int CurrentBackLODLevel { get; protected set; }

  public int CurrentDistanceLODLevel { get; protected set; }

  public bool IsCulled { get; protected set; }

  public bool IsHidden { get; protected set; }

  public bool FarAway { get; protected set; }

  public Transform TargetCamera { get; protected set; }

  public int TransitionNextLOD { get; internal set; }

  public float TransitionPercent { get; internal set; }

  public enum EFOptEditorCategory
  {
    Setup,
    List,
    Features,
    LODs,
  }

  [Serializable]
  public class DOTS_DetectionData
  {
    public Mesh SharedMesh;
    public Transform SceneTransform;

    public Optimizer_Base.DOTS_DetectionData Set(Transform t, Mesh m)
    {
      this.SharedMesh = m;
      this.SceneTransform = t;
      return this;
    }
  }

  [Serializable]
  public class MultiShapeBound
  {
    public Vector3 position;
    public float radius = 1f;
    public Transform transform;
  }
}
