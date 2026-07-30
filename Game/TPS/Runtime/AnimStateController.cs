// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimStateController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using RootMotion.FinalIK;
using System.Collections.Generic;
using System.Threading.Tasks;
using TPS.RunTime.Skill;
using TPSData;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (Animator))]
[DisallowMultipleComponent]
public class AnimStateController : MonoBehaviour
{
  private static AvatarMask _emptyMask;
  private static AnimationClip _placeholderClip;
  [SerializeField]
  private Vector3 animatedDirection = new Vector3(0.0f, 0.0f, 1f);
  [SerializeField]
  public Transform pinPoint;
  [SerializeField]
  public AimIK aimIK;
  [SerializeField]
  public bool needIk;
  [SerializeField]
  public bool overrideIKWeight;
  [SerializeField]
  public float overrideIKValue;
  private CondCheckFrameIDDelegate _checkLoadBaseDelegate;
  private CondCheckSkillIDDelegate _checkLoadSkillDelegate;
  private UltimateCharacterLocomotionHandler _handler;
  private bool _init;
  private string _path;
  private int _updateCounter;
  private AimIKTranslateBase _aimIKTranslate;
  private float _animSpeed;
  private bool _needCopy;
  private AnimGraph_StackRoot _baseanimStateDefinition;
  private AnimGraph_StackRoot _animStateDefinition;
  private AnimationClip[] _clipResources;
  private string[] _clipPaths;
  private List<AnimationClip> _exClipResources;
  private List<string> _exClipPaths;
  private float _lerpTime;
  private ILookSource _lookSource;
  private Animator _mAnimator;
  private AnimatorMonitor _mMonitor;
  private IAnimGraphInstance _mAnimGraph;
  private PlayableGraph _mPlayableGraph;
  private bool _pause;
  private Dictionary<int, HashSet<int>> skillIKIndexMapping = new Dictionary<int, HashSet<int>>();
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("AnimStateCtrl.Update");
  private static readonly ProfilerMarker s_PreparePerfMarker2 = new ProfilerMarker("AnimStateCtrl.UpdateAnim");
  [SerializeField]
  private GameObject gunPoint;
  [SerializeField]
  private GameObject gunTail;
  private Vector3 dynamicAnimatedDirection;
  public float ExtraRootOffsetAngle;

  public int UpdateIntervalFrame { get; set; } = 1;

  public float AnimSpeed
  {
    get => this._animSpeed;
    set => this._animSpeed = Mathf.Max(0.0f, value);
  }

  public Vector3 AnimatedDirection
  {
    get => this.animatedDirection;
    set => this.animatedDirection = value;
  }

  public static AvatarMask EmptyMask
  {
    get
    {
      if ((UnityEngine.Object) AnimStateController._emptyMask == (UnityEngine.Object) null)
        AnimStateController._emptyMask = new AvatarMask();
      return AnimStateController._emptyMask;
    }
  }

  public static AnimationClip PLACEHOLDER_CLIP
  {
    get
    {
      if ((UnityEngine.Object) AnimStateController._placeholderClip == (UnityEngine.Object) null)
        AnimStateController._placeholderClip = new AnimationClip();
      return AnimStateController._placeholderClip;
    }
  }

  public bool Initialized => this._mAnimGraph != null && this._mPlayableGraph.IsValid();

  public GrounderFBBIK footIK { get; private set; }

  public BeUnit OwnerUnit
  {
    get
    {
      if ((bool) (UnityEngine.Object) this._mMonitor && this._mMonitor.BeUnit != null)
        return this._mMonitor.BeUnit;
      BeObject cachedComponent = GameObjectExtensions.GetCachedComponent<BeObject>(this.gameObject);
      return !(bool) (UnityEngine.Object) cachedComponent ? (BeUnit) null : cachedComponent.beUnit;
    }
  }

  public static Dictionary<string, int> PathInfo { set; get; }

  private void Start()
  {
    this._handler = this.gameObject.GetComponent<UltimateCharacterLocomotionHandler>();
  }

  private void LateUpdate()
  {
    if ((UnityEngine.Object) this._mMonitor == (UnityEngine.Object) null || this._mMonitor.BeUnit == null || this._mMonitor.BeUnit.Invalid())
      return;
    if (this.overrideIKWeight)
    {
      this._aimIKTranslate?.OverrideIKWeight(this.overrideIKValue);
    }
    else
    {
      if (!this.needIk || this._updateCounter != 0 || this._aimIKTranslate == null || this._mMonitor.BeUnit == null || this._mMonitor.BeUnit.Invalid())
        return;
      int num = this._aimIKTranslate.RefreshIK(this._mMonitor.BeUnit.beObject, this._mMonitor) ? 1 : 0;
      this._aimIKTranslate.lastIKTargetType = this._mMonitor.IKTarget;
      if (num == 0 || !(bool) (UnityEngine.Object) this.footIK)
        return;
      this.footIK.weight = this._mMonitor.HasFlag(AnimatorMonitor.AnimatorState.InJump | AnimatorMonitor.AnimatorState.InFall) ? 0.0f : 1f;
    }
  }

  public void SetBrakeCd(float _brakCd)
  {
    if (!(this._mMonitor is PlayerAnimatorMonitor mMonitor))
      return;
    mMonitor.SetBrakeCd(_brakCd);
  }

  public void StopSkill(int skillID, SkillUnitBase skillUnit, int frame)
  {
    if ((UnityEngine.Object) this._animStateDefinition == (UnityEngine.Object) null || this._animStateDefinition.SkillVisuals == null)
      return;
    HashSet<int> intSet;
    if (this.skillIKIndexMapping.TryGetValue(skillID, out intSet))
    {
      if (this._aimIKTranslate is EmyAimIK aimIkTranslate)
      {
        foreach (int index in intSet)
          aimIkTranslate.RmvIKDataByPriority(AnimatorMonitor.IKPriority.Skill, index);
      }
      this.UnregisterSkillIKMapping(skillID);
    }
    foreach (SkillVisualDefinition skillVisual in this._animStateDefinition.SkillVisuals)
    {
      if (!((UnityEngine.Object) skillVisual == (UnityEngine.Object) null) && skillVisual.SkillId == skillID)
      {
        foreach (KeyValuePair<int, SkillControlComponent[]> keyValuePair in skillVisual.SkillControlDef.SkillCompsUpdate)
        {
          foreach (SkillControlComponent controlComponent in keyValuePair.Value)
            controlComponent?.Stop(skillUnit, frame);
        }
        if (skillVisual.ChildSkillVisualDefinitions != null)
        {
          foreach (KeyValuePair<int, SkillVisualDefinition> visualDefinition in skillVisual.ChildSkillVisualDefinitions)
          {
            if (!((UnityEngine.Object) visualDefinition.Value == (UnityEngine.Object) null) && visualDefinition.Value.SkillControlDef != null)
            {
              foreach (KeyValuePair<int, SkillControlComponent[]> keyValuePair in visualDefinition.Value.SkillControlDef.SkillCompsUpdate)
              {
                foreach (SkillControlComponent controlComponent in keyValuePair.Value)
                  controlComponent?.Stop(skillUnit, frame);
              }
            }
          }
        }
      }
    }
  }

  public SkillControlDefinition GetSkillControlDef(
    int id,
    int index,
    out int totalFrames,
    out int logicEndFrame,
    out int restartFrame,
    out SkillMotionDefinition[] skillMotionDef)
  {
    if (!this._init)
    {
      totalFrames = 0;
      logicEndFrame = 0;
      restartFrame = 0;
      skillMotionDef = (SkillMotionDefinition[]) null;
      this.GetOwnerId();
      return (SkillControlDefinition) null;
    }
    if ((UnityEngine.Object) this._animStateDefinition == (UnityEngine.Object) null || this._animStateDefinition.SkillVisuals == null)
    {
      totalFrames = 0;
      logicEndFrame = 0;
      restartFrame = 0;
      skillMotionDef = (SkillMotionDefinition[]) null;
      LogManager.LogError($"@策划 animStateDefinition 丢失,请检查角色 {this.gameObject.name} id:{this.GetOwnerId()}");
      return (SkillControlDefinition) null;
    }
    foreach (SkillVisualDefinition skillVisual in this._animStateDefinition.SkillVisuals)
    {
      if ((UnityEngine.Object) skillVisual == (UnityEngine.Object) null)
        LogManager.LogError($"@策划 SkillVisuals 存在空配置,请检查角色 {this.gameObject.name} id:{this.GetOwnerId()}");
      else if (skillVisual.SkillId == id)
      {
        if (index == 0)
        {
          totalFrames = (int) skillVisual.TotalFrames;
          logicEndFrame = (int) skillVisual.LogicEndFrame;
          restartFrame = (int) skillVisual.RestartFrame;
          skillMotionDef = skillVisual.SkillMotionDef;
          return skillVisual.SkillControlDef;
        }
        SkillVisualDefinition child = skillVisual.GetChild(index);
        if ((UnityEngine.Object) child == (UnityEngine.Object) null)
        {
          LogManager.LogError($"@策划 子技能配置丢失,请检查角色 {this.gameObject.name}skillID{skillVisual.SkillId} index:{index}");
        }
        else
        {
          totalFrames = (int) child.TotalFrames;
          logicEndFrame = (int) child.LogicEndFrame;
          restartFrame = (int) child.RestartFrame;
          skillMotionDef = child.SkillMotionDef;
          return child.SkillControlDef;
        }
      }
    }
    totalFrames = 0;
    logicEndFrame = 0;
    restartFrame = 0;
    skillMotionDef = (SkillMotionDefinition[]) null;
    return (SkillControlDefinition) null;
  }

  private async void TryLoadGraph(int ownerId, bool editor = false)
  {
    AnimStateController animStateController = this;
    System.Type type = Singleton<ExcelDataLoader>.GetInstance().GetIDType(ownerId);
    if (type == (System.Type) null)
      Debug.LogError((object) $"【判断类型出错】 {ownerId}");
    animStateController.TryGetActorType(type);
    animStateController._path = AssetPathUtility.GetClipFullPath(ownerId, type);
    await animStateController.TryLoadAnimStateDefinition(animStateController._path);
    if (animStateController.CheckAnimStateDefinition())
    {
      type = (System.Type) null;
    }
    else
    {
      AnimatorMonitor.State state = AnimatorMonitor.State.Combat;
      if (type == typeof (CharacterSht))
        state = LevelManager.InCity ? AnimatorMonitor.State.City : AnimatorMonitor.State.Combat;
      string[] animPaths = animStateController._animStateDefinition.GetAnimPaths(animStateController._checkLoadSkillDelegate, animStateController._checkLoadBaseDelegate, state);
      if (animPaths == null)
      {
        LogManager.LogError($"【动画加载失败】 {ownerId} 动画配置路径为 AnimPaths == null");
        type = (System.Type) null;
      }
      else
      {
        if (animStateController._clipResources == null)
        {
          animStateController._clipResources = new AnimationClip[animPaths.Length];
          animStateController._clipPaths = animPaths;
          if (!editor)
          {
            for (int index = 0; index < animPaths.Length; ++index)
            {
              AnimationClip clipSync = AnimClipPreloadManager.Instance.GetClipSync(animPaths[index]);
              if ((UnityEngine.Object) clipSync == (UnityEngine.Object) null)
                LogManager.LogError($"[加载动画] @动画文件丢失 {animStateController.gameObject.name} 失败{animPaths[index]} ID {ownerId}");
              animStateController._clipResources[index] = clipSync;
            }
          }
        }
        else
        {
          int num = Application.isPlaying ? 1 : 0;
        }
        animStateController.AfterLoad(ownerId, type);
        type = (System.Type) null;
      }
    }
  }

  private void AfterLoad(int ownerId, System.Type type)
  {
    if (this._clipResources == null)
      return;
    if ((UnityEngine.Object) this == (UnityEngine.Object) null)
      this.ReleaseAll();
    else if ((UnityEngine.Object) this.gameObject == (UnityEngine.Object) null)
    {
      this.ReleaseAll();
    }
    else
    {
      this._init = true;
      this._mMonitor.SetClips(ownerId, this._clipResources);
      if (!this._animStateDefinition.NeedAnimator())
        return;
      this._mPlayableGraph = PlayableGraph.Create(this.name);
      this._mAnimator.fireEvents = false;
      this._mAnimGraph = this._animStateDefinition.CreateInstance(this._mMonitor, this._mPlayableGraph);
      if (type == typeof (EnemySht))
        this.needIk = this._mMonitor.VfxIKValid;
      Playable playable = Playable.Null;
      int playablePort = 0;
      this._mAnimGraph.GetPlayableOutput(0, ref playable, ref playablePort);
      PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, Playable>(AnimationPlayableOutput.Create(this._mPlayableGraph, "Animator:", this._mAnimator), playable);
      this._mPlayableGraph.Play();
      this.ForceUpdate();
      this.OwnerUnit?.AfterLoadClip();
    }
  }

  private void ReleaseAll()
  {
    if (this._mAnimGraph != null)
    {
      this._mAnimGraph.Shutdown();
      this._mAnimGraph = (IAnimGraphInstance) null;
    }
    this.UnloadClips();
    this.UnloadAnimState();
  }

  public async void ExpandSkillAnimationClip(int skillID)
  {
    AnimStateController animStateController = this;
    string[] paths;
    if ((UnityEngine.Object) animStateController._animStateDefinition == (UnityEngine.Object) null)
    {
      paths = (string[]) null;
    }
    else
    {
      paths = animStateController._animStateDefinition.GetSkillAnimPath(skillID);
      if (paths == null)
      {
        LogManager.LogError($"【动画加载失败】缺少skillID {skillID} 技能动画配置 ");
        paths = (string[]) null;
      }
      else
      {
        AnimationClip[] animationClipArray;
        if (Application.isPlaying)
          animationClipArray = await AnimClipPreloadManager.Instance.GetClipsAsync(paths);
        else
          animationClipArray = await ResourceManager.LoadAssetsAsync<AnimationClip>(paths);
        if (animationClipArray == null)
        {
          paths = (string[]) null;
        }
        else
        {
          if (animStateController._exClipResources == null)
            animStateController._exClipResources = new List<AnimationClip>();
          animStateController._exClipResources.AddRange((IEnumerable<AnimationClip>) animationClipArray);
          if (animStateController._exClipPaths == null)
            animStateController._exClipPaths = new List<string>();
          animStateController._exClipPaths.AddRange((IEnumerable<string>) paths);
          if ((UnityEngine.Object) animStateController == (UnityEngine.Object) null)
            paths = (string[]) null;
          else if ((UnityEngine.Object) animStateController.gameObject == (UnityEngine.Object) null)
          {
            paths = (string[]) null;
          }
          else
          {
            animStateController._mMonitor.SetClips(animStateController.GetOwnerId(), animationClipArray);
            paths = (string[]) null;
          }
        }
      }
    }
  }

  private bool CheckAnimStateDefinition()
  {
    if ((UnityEngine.Object) this._animStateDefinition == (UnityEngine.Object) null)
    {
      LogManager.LogError("【动画加载失败】 graphAsset == null!! " + this.gameObject.name);
      return true;
    }
    if (this._animStateDefinition.rootNodes != null)
      return false;
    LogManager.LogError("【动画加载失败】rootNodes == null!! " + this.gameObject.name);
    return true;
  }

  private async Task TryLoadAnimStateDefinition(string path)
  {
    this._needCopy = this.IsNeedCopy(path);
    if (!Application.isPlaying)
      return;
    this._baseanimStateDefinition = await ResourceManager.LoadAssetsAsync<AnimGraph_StackRoot>(path);
    if (this._needCopy)
      this.CloneAnimState(this._baseanimStateDefinition, out this._animStateDefinition);
    else
      this._animStateDefinition = this._baseanimStateDefinition;
  }

  private bool CloneAnimState(
    AnimGraph_StackRoot _animStateDefinition,
    out AnimGraph_StackRoot copy)
  {
    bool isDefaultFrame = false;
    bool isNetWorkEntity = this.OwnerUnit.IsNetworkedPlayer();
    if (this.OwnerUnit is CharacterUnit ownerUnit)
    {
      if (ownerUnit.characterSht == null)
      {
        copy = _animStateDefinition;
        return false;
      }
      isDefaultFrame = ownerUnit.IsDefaultFrame(ownerUnit.frameID);
    }
    copy = _animStateDefinition.Clone(isNetWorkEntity, isDefaultFrame);
    return true;
  }

  private bool IsNeedCopy(string path)
  {
    if (this.OwnerUnit is CharacterUnit)
    {
      if (LevelManager.InCity)
        return true;
      if (AnimStateController.PathInfo == null)
        AnimStateController.PathInfo = new Dictionary<string, int>(10);
      if (!AnimStateController.PathInfo.TryAdd(path, this.OwnerUnit.UID))
        return true;
    }
    return false;
  }

  private void TryGetActorType(System.Type type)
  {
    if (type == typeof (CharacterSht))
    {
      if (!Application.isPlaying)
        return;
      this.aimIK = this.gameObject.GetComponentInChildren<AimIK>();
      this.footIK = this.gameObject.GetComponent<GrounderFBBIK>();
      if ((bool) (UnityEngine.Object) this.aimIK && this._aimIKTranslate == null)
        this._aimIKTranslate = (AimIKTranslateBase) new CharacterAimIK(this);
      if (!(bool) (UnityEngine.Object) this.aimIK)
      {
        LogManager.LogError("@策划 角色 缺少AimIk");
        this.needIk = false;
      }
      else
        this.needIk = true;
    }
    else if (type == typeof (EnemySht))
    {
      if (!Application.isPlaying)
        return;
      this.aimIK = this.gameObject.GetComponentInChildren<AimIK>();
      this.footIK = this.gameObject.GetComponent<GrounderFBBIK>();
      if (this._aimIKTranslate == null && (bool) (UnityEngine.Object) this.aimIK)
        this._aimIKTranslate = (AimIKTranslateBase) new EmyAimIK(this);
      if (!(bool) (UnityEngine.Object) this.footIK || !this._mMonitor.VfxIKValid || !(bool) (UnityEngine.Object) this.aimIK)
        this.needIk = false;
      else
        this.needIk = true;
    }
    else if (type == typeof (InteractionSht))
    {
      this.needIk = false;
      if (!Application.isPlaying)
        return;
      this.aimIK = this.gameObject.GetComponentInChildren<AimIK>();
      if (!((UnityEngine.Object) this.aimIK != (UnityEngine.Object) null))
        return;
      if (this._aimIKTranslate == null && (bool) (UnityEngine.Object) this.aimIK)
        this._aimIKTranslate = (AimIKTranslateBase) new EmyAimIK(this);
      this.needIk = true;
    }
    else
    {
      if (!(type == typeof (AlliedSht)))
        return;
      this.needIk = false;
      if (!Application.isPlaying)
        return;
      this.aimIK = this.gameObject.GetComponentInChildren<AimIK>();
      if (!((UnityEngine.Object) this.aimIK != (UnityEngine.Object) null))
        return;
      if (this._aimIKTranslate == null && (bool) (UnityEngine.Object) this.aimIK)
        this._aimIKTranslate = (AimIKTranslateBase) new EmyAimIK(this);
      this.needIk = true;
    }
  }

  private int GetOwnerId()
  {
    BeUnit ownerUnit = this.OwnerUnit;
    return ownerUnit == null ? 0 : ownerUnit.ExcelID;
  }

  public void StartAnim(CondCheckSkillIDDelegate cond = null, CondCheckFrameIDDelegate cond2 = null)
  {
    this._checkLoadSkillDelegate = cond;
    this._checkLoadBaseDelegate = cond2;
    if (this._init)
      return;
    this.Initialize(this.GetOwnerId());
  }

  public void Initialize(int ownerId, bool editor = false)
  {
    if (ownerId == 0)
    {
      LogManager.LogError($"初始化动画失败 {this.name} id:{ownerId}");
    }
    else
    {
      this.TryGetComponent();
      this.TryLoadGraph(ownerId, editor);
    }
  }

  private void TryGetComponent()
  {
    this._mAnimator = this.gameObject.GetComponent<Animator>();
    this._mMonitor = this.gameObject.GetComponent<AnimatorMonitor>();
  }

  private void InitializeBodyTilt()
  {
    if (!(this.OwnerUnit is CharacterUnit) || (UnityEngine.Object) this.gameObject.GetComponent<BodyTilt>() != (UnityEngine.Object) null)
      return;
    BodyTilt bodyTilt = this.gameObject.AddComponent<BodyTilt>();
    bodyTilt.weight = 0.3f;
    bodyTilt.tiltSensitivity = 0.07f;
    bodyTilt.tiltSpeed = 5f;
    bodyTilt.ik = this.gameObject.GetComponent<FullBodyBipedIK>();
    OffsetPose offsetPose1 = new GameObject("LeftOffsetPose").AddComponent<OffsetPose>();
    OffsetPose offsetPose2 = new GameObject("RightOffsetPose").AddComponent<OffsetPose>();
    bodyTilt.poseLeft = offsetPose1;
    bodyTilt.poseRight = offsetPose2;
    offsetPose1.effectorLinks = new OffsetPose.EffectorLink[8]
    {
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.LeftShoulder,
        offset = new Vector3(-0.3f, -0.1f, 0.0f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.RightShoulder,
        offset = new Vector3(-0.2f, 0.0f, 0.0f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.LeftHand,
        offset = new Vector3(-0.4f, 0.0f, 0.0f),
        pin = new Vector3(-0.2f, 0.8f, 0.1f),
        pinWeight = new Vector3(0.3f, 0.3f, 0.3f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.RightHand,
        offset = new Vector3(-0.2f, 0.0f, -0.1f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.Body,
        offset = new Vector3(-0.25f, 0.0f, -0.1f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.LeftThigh,
        offset = new Vector3(0.1f, -0.1f, 0.1f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.RightThigh,
        offset = new Vector3(0.1f, 0.0f, 0.1f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.LeftFoot,
        offset = new Vector3(0.0f, 0.0f, 0.0f),
        pin = new Vector3(-0.1f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.1f, 0.0f, 0.1f)
      }
    };
    offsetPose2.effectorLinks = new OffsetPose.EffectorLink[8]
    {
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.LeftShoulder,
        offset = new Vector3(0.2f, 0.0f, 0.0f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.RightShoulder,
        offset = new Vector3(0.3f, -0.1f, 0.0f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.LeftHand,
        offset = new Vector3(0.2f, 0.0f, -0.1f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.RightHand,
        offset = new Vector3(0.4f, 0.0f, 0.0f),
        pin = new Vector3(0.4f, 0.8f, 0.1f),
        pinWeight = new Vector3(0.3f, 0.3f, 0.3f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.Body,
        offset = new Vector3(0.25f, 0.0f, 0.1f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.LeftThigh,
        offset = new Vector3(-0.1f, 0.0f, 0.1f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.RightThigh,
        offset = new Vector3(-0.1f, -0.1f, 0.1f),
        pin = new Vector3(0.0f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.0f, 0.0f, 0.0f)
      },
      new OffsetPose.EffectorLink()
      {
        effector = FullBodyBipedEffector.RightFoot,
        offset = new Vector3(0.0f, 0.0f, 0.0f),
        pin = new Vector3(0.1f, 0.0f, 0.0f),
        pinWeight = new Vector3(0.1f, 0.0f, 0.1f)
      }
    };
  }

  public void RegisterSkillIKIndex(int skillID, int ikIndex)
  {
    if (!this.skillIKIndexMapping.ContainsKey(skillID))
      this.skillIKIndexMapping[skillID] = new HashSet<int>();
    this.skillIKIndexMapping[skillID].Add(ikIndex);
  }

  public void RegisterSkillIKIndexes(int skillID, int[] ikIndexes)
  {
    if (ikIndexes == null || ikIndexes.Length == 0)
      return;
    if (!this.skillIKIndexMapping.ContainsKey(skillID))
      this.skillIKIndexMapping[skillID] = new HashSet<int>();
    foreach (int ikIndex in ikIndexes)
      this.skillIKIndexMapping[skillID].Add(ikIndex);
  }

  public HashSet<int> GetSkillIKIndexes(int skillID)
  {
    HashSet<int> intSet;
    return !this.skillIKIndexMapping.TryGetValue(skillID, out intSet) ? new HashSet<int>() : intSet;
  }

  public void UnregisterSkillIKMapping(int skillID)
  {
    if (!this.skillIKIndexMapping.ContainsKey(skillID))
      return;
    this.skillIKIndexMapping.Remove(skillID);
  }

  public void SetSkillIKTarget(int skillID, int ikIndex, Transform target)
  {
    if (!(this._aimIKTranslate is EmyAimIK aimIkTranslate))
      return;
    aimIkTranslate.SetFixedTarget(ikIndex, AnimatorMonitor.IKPriority.Skill, target);
    this.RegisterSkillIKIndex(skillID, ikIndex);
  }

  public void SetSkillIKPosition(int skillID, int ikIndex, Vector3 position)
  {
    if (!(this._aimIKTranslate is EmyAimIK aimIkTranslate))
      return;
    aimIkTranslate.SetFixedVec(ikIndex, AnimatorMonitor.IKPriority.Skill, position);
    this.RegisterSkillIKIndex(skillID, ikIndex);
  }

  public void SetIKAimTarget(Transform target, AnimatorMonitor.IKPriority priority = AnimatorMonitor.IKPriority.Normal, int index = 0)
  {
    if (this._aimIKTranslate is CharacterAimIK aimIkTranslate1)
    {
      aimIkTranslate1.SetIKObj(target, priority);
    }
    else
    {
      if (!(this._aimIKTranslate is EmyAimIK aimIkTranslate))
        return;
      aimIkTranslate.SetFixedTarget(index, priority, target);
    }
  }

  public void SkillSetIKAimTarget(
    int skillID,
    Transform target,
    AnimatorMonitor.IKPriority priority = AnimatorMonitor.IKPriority.Normal,
    int index = 0)
  {
    if (this._aimIKTranslate is CharacterAimIK aimIkTranslate2)
      aimIkTranslate2.SetIKObj(target, priority);
    else if (this._aimIKTranslate is EmyAimIK aimIkTranslate1)
      aimIkTranslate1.SetFixedTarget(index, priority, target);
    if (skillID == -1)
      return;
    this.RegisterSkillIKIndex(skillID, index);
  }

  public void SetIKAimTargetUnit(
    BeUnit unit,
    TPSData.PointType point,
    AnimatorMonitor.IKPriority priority = AnimatorMonitor.IKPriority.Normal,
    int index = 0)
  {
    if (!(this._aimIKTranslate is EmyAimIK aimIkTranslate))
      return;
    aimIkTranslate.SetLookAtUnit(index, priority, unit, point);
  }

  public void SkillSetIKAimTargetUnit(
    int skillID,
    BeUnit unit,
    TPSData.PointType point,
    AnimatorMonitor.IKPriority priority = AnimatorMonitor.IKPriority.Normal,
    int index = 0)
  {
    if (this._aimIKTranslate is EmyAimIK aimIkTranslate)
      aimIkTranslate.SetLookAtUnit(index, priority, unit, point);
    if (skillID == -1)
      return;
    this.RegisterSkillIKIndex(skillID, index);
  }

  public void SkillSetIKAimPos(
    int skillID,
    Vector3 pos,
    AnimatorMonitor.IKPriority priority = AnimatorMonitor.IKPriority.Normal,
    int index = 0)
  {
    if (this._aimIKTranslate is EmyAimIK aimIkTranslate)
      aimIkTranslate.SetFixedVec(index, priority, pos);
    if (skillID == -1)
      return;
    this.RegisterSkillIKIndex(skillID, index);
  }

  public void ForceSetIKAimTarget(Transform trans)
  {
    if (!(bool) (UnityEngine.Object) this.aimIK)
      return;
    this.aimIK.solver.target = trans;
  }

  public void RmvIKDataByPriority(AnimatorMonitor.IKPriority priority, int index)
  {
    if (this._aimIKTranslate is EmyAimIK aimIkTranslate1)
    {
      aimIkTranslate1.RmvIKDataByPriority(priority, index);
    }
    else
    {
      if (!(this._aimIKTranslate is CharacterAimIK aimIkTranslate))
        return;
      aimIkTranslate.RmvIKByPriority(priority);
    }
  }

  public void Exit()
  {
    this.ReleaseAll();
    if (this._mPlayableGraph.IsValid())
      this._mPlayableGraph.Destroy();
    if (this._aimIKTranslate != null)
    {
      this._aimIKTranslate.Dispose();
      this._aimIKTranslate = (AimIKTranslateBase) null;
    }
    if (!this._init)
      return;
    this._init = false;
    if ((UnityEngine.Object) this._mMonitor != (UnityEngine.Object) null)
    {
      this._mMonitor.SetDead(false);
      this._mMonitor.SetHitReset(false, AnimatorMonitor.HitStateEnum.None);
    }
    this.needIk = false;
    int num;
    if (AnimStateController.PathInfo == null || !AnimStateController.PathInfo.TryGetValue(this._path, out num) || num != this.OwnerUnit.UID)
      return;
    AnimStateController.PathInfo.Remove(this._path);
  }

  private void UnloadClips()
  {
    if (Application.isPlaying)
    {
      if (this._clipPaths != null)
      {
        foreach (string clipPath in this._clipPaths)
          AnimClipPreloadManager.Instance.ReleaseClip(clipPath);
      }
      if (this._exClipPaths != null)
      {
        foreach (string exClipPath in this._exClipPaths)
          AnimClipPreloadManager.Instance.ReleaseClip(exClipPath);
      }
    }
    else
    {
      if (this._clipResources != null)
      {
        lock (this._clipResources)
        {
          foreach (AnimationClip clipResource in this._clipResources)
          {
            if ((UnityEngine.Object) clipResource != (UnityEngine.Object) null)
              ResourceManager.UnloadAsset((object) clipResource);
          }
        }
      }
      if (this._exClipResources != null)
      {
        lock (this._exClipResources)
        {
          foreach (AnimationClip exClipResource in this._exClipResources)
          {
            if ((UnityEngine.Object) exClipResource != (UnityEngine.Object) null)
              ResourceManager.UnloadAsset((object) exClipResource);
          }
        }
      }
    }
    this._clipResources = (AnimationClip[]) null;
    this._exClipResources = (List<AnimationClip>) null;
    this._clipPaths = (string[]) null;
    this._exClipPaths = (List<string>) null;
  }

  private void UnloadAnimState()
  {
    if (!this._needCopy)
    {
      if ((UnityEngine.Object) this._animStateDefinition != (UnityEngine.Object) null)
        ResourceManager.UnloadAsset((object) this._animStateDefinition);
    }
    else if ((UnityEngine.Object) this._baseanimStateDefinition != (UnityEngine.Object) null)
      ResourceManager.UnloadAsset((object) this._baseanimStateDefinition);
    this._animStateDefinition = (AnimGraph_StackRoot) null;
    this._baseanimStateDefinition = (AnimGraph_StackRoot) null;
  }

  public void OnDestroy()
  {
    this.Exit();
    this.skillIKIndexMapping?.Clear();
  }

  public void Pause()
  {
    if (this._pause)
      return;
    this._pause = true;
    this._mAnimGraph?.Pause();
  }

  public void Resume()
  {
    if (!this._pause)
      return;
    this._pause = false;
    this._mAnimGraph?.Resume();
  }

  public void ForceUpdate()
  {
    this._updateCounter = this.UpdateIntervalFrame;
    this._Update(Time.deltaTime);
  }

  public void Update()
  {
    if ((UnityEngine.Object) this._handler == (UnityEngine.Object) null)
      return;
    using (AnimStateController.s_PreparePerfMarker.Auto())
      this._Update(Time.deltaTime);
  }

  public void UpdateAnim(float time)
  {
    using (AnimStateController.s_PreparePerfMarker2.Auto())
      this._Update(Time.deltaTime);
  }

  private void UpdateIntervalCounter(float deltaTime)
  {
    ++this._updateCounter;
    if (this._updateCounter < this.UpdateIntervalFrame)
      return;
    this._updateCounter = 0;
  }

  private void _Update(float timer)
  {
    if (!this._init || (UnityEngine.Object) this == (UnityEngine.Object) null || this._pause)
      return;
    this.UpdateIntervalCounter(timer);
    if (this._updateCounter != 0 || !((UnityEngine.Object) this.gameObject != (UnityEngine.Object) null) || this._mAnimGraph == null)
      return;
    this._mAnimGraph.Update(timer);
  }

  public GameObject GunPoint
  {
    get => this.gunPoint;
    set => this.gunPoint = value;
  }

  public GameObject GunTail
  {
    get => this.gunTail;
    set => this.gunTail = value;
  }

  public void CalculateAnimDirection()
  {
    if (!((UnityEngine.Object) this.gunPoint != (UnityEngine.Object) null))
      return;
    this.animatedDirection = this.transform.InverseTransformDirection(this.gunPoint.transform.position - this.gunTail.transform.position).WithY(0.0f).normalized;
  }

  public void ReloadRuntime()
  {
    if ((UnityEngine.Object) this._mMonitor != (UnityEngine.Object) null)
      this._mMonitor.ReloadRuntime();
    this.UnloadClips();
    this._init = false;
    this.Initialize(this.GetOwnerId());
    this._init = true;
  }

  public void ManualUpdate(float deltaTime)
  {
    if (this._mAnimGraph == null)
      return;
    this._mAnimGraph.Update(deltaTime);
  }

  private void OnEnable()
  {
    if (!((UnityEngine.Object) this._mAnimator != (UnityEngine.Object) null))
      return;
    this._mAnimator.enabled = true;
  }

  private void OnDisable()
  {
    if (!((UnityEngine.Object) this._mAnimator != (UnityEngine.Object) null))
      return;
    this._mAnimator.enabled = false;
  }
}
