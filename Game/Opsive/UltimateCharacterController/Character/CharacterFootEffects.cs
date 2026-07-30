// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.CharacterFootEffects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.SurfaceSystem;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class CharacterFootEffects : StateBehavior
{
  [Tooltip("The Surface Impact triggered when there is a footstep.")]
  [SerializeField]
  protected SurfaceImpact m_SurfaceImpact;
  [Tooltip("Specifies how the footsteps are placed.")]
  [SerializeField]
  protected CharacterFootEffects.FootstepPlacementMode m_FootstepMode;
  [Tooltip("The character's feet. Only used with the BodyStep and Trigger placement modes.")]
  [SerializeField]
  protected CharacterFootEffects.Foot[] m_Feet;
  [Tooltip("If using the BodyStep mode, specifies the number of frames that the foot must be moving in order for it to be checked if it is down.")]
  [SerializeField]
  protected int m_MoveDirectionFrameCount = 7;
  [Tooltip("Specifies an offset for when a raycast is cast to determine if the character's foot is considered down.")]
  [SerializeField]
  protected float m_FootOffset = 0.07f;
  [Tooltip("If using the FixedInterval mode, specifies how often the footsteps occur when the character is moving.")]
  [SerializeField]
  protected float m_Interval = 0.3f;
  [Tooltip("If using the CameraBob mode, specifies the minimum time that must elapse before another footstep occurs.")]
  [SerializeField]
  protected float m_MinBobInterval = 0.2f;
  private GameObject m_GameObject;
  private Transform m_Transform;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private CharacterLayerManager m_CharacterLayerManager;
  private ILookSource m_LookSource;
  private List<List<Transform>> m_FeetGrouping = new List<List<Transform>>();
  private HashSet<Transform> m_FlippedFootprints = new HashSet<Transform>();
  private float[] m_VerticalOffset;
  private float[] m_LastVerticalOffset;
  private int[] m_UpCount;
  private int[] m_DownCount;
  private Transform m_LastFootDown;
  private float m_LastFootstepTime;
  private int m_FootstepGroupIndex;
  private BeObject _beObject;

  public CharacterFootEffects.FootstepPlacementMode FootstepMode
  {
    get => this.m_FootstepMode;
    set
    {
      if (this.m_FootstepMode == value)
        return;
      this.m_FootstepMode = value;
      if (!Application.isPlaying)
        return;
      this.PrepareVerticalOffsetLists();
    }
  }

  public SurfaceImpact SurfaceImpact
  {
    get => this.m_SurfaceImpact;
    set => this.m_SurfaceImpact = value;
  }

  [@NonSerialized]
  public CharacterFootEffects.Foot[] Feet
  {
    get => this.m_Feet;
    set => this.m_Feet = value;
  }

  public int MoveDirectionFrameCount
  {
    get => this.m_MoveDirectionFrameCount;
    set => this.m_MoveDirectionFrameCount = value;
  }

  public float FootOffset
  {
    get => this.m_FootOffset;
    set => this.m_FootOffset = value;
  }

  public float Interval
  {
    get => this.m_Interval;
    set => this.m_Interval = value;
  }

  public float MinBobInterval
  {
    get => this.m_MinBobInterval;
    set => this.m_MinBobInterval = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_GameObject);
    this.m_CharacterLayerManager = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(this.m_GameObject);
    this._beObject = this.m_GameObject.GetComponent<BeObject>();
    if (this.m_Feet == null || this.m_Feet.Length == 0)
      this.InitializeHumanoidFeet();
    if (this.m_Feet != null && this.m_Feet.Length != 0)
    {
      for (int index = 0; index < this.m_Feet.Length; ++index)
      {
        if (!((UnityEngine.Object) this.m_Feet[index].Object == (UnityEngine.Object) null))
        {
          while (this.m_Feet[index].Group >= this.m_FeetGrouping.Count)
            this.m_FeetGrouping.Add(new List<Transform>());
          this.m_FeetGrouping[this.m_Feet[index].Group].Add(this.m_Feet[index].Object);
          if (this.m_Feet[index].FlippedFootprint)
            this.m_FlippedFootprints.Add(this.m_Feet[index].Object);
          Opsive.UltimateCharacterController.Audio.AudioManager.Register(this.m_Feet[index].Object.gameObject, 0.05f);
        }
      }
    }
    else
    {
      this.m_FeetGrouping.Add(new List<Transform>());
      this.m_FeetGrouping[0].Add(this.m_Transform);
    }
    if (this.m_FootstepMode == CharacterFootEffects.FootstepPlacementMode.Trigger || this.m_FootstepMode == CharacterFootEffects.FootstepPlacementMode.CameraBob || this.m_FootstepMode == CharacterFootEffects.FootstepPlacementMode.None)
      this.enabled = false;
    else if (this.m_Feet != null)
      this.PrepareVerticalOffsetLists();
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterMoving", new Action<bool>(this.OnMoving));
  }

  public void InitializeHumanoidFeet()
  {
    if (this.m_Feet != null && this.m_Feet.Length != 0)
      return;
    Animator component = this.gameObject.GetComponent<Animator>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null) || !((UnityEngine.Object) component.GetBoneTransform(HumanBodyBones.Head) != (UnityEngine.Object) null))
      return;
    this.m_Feet = new CharacterFootEffects.Foot[2];
    Transform boneTransform1 = component.GetBoneTransform(HumanBodyBones.LeftToes);
    this.m_Feet[0].Object = !((UnityEngine.Object) boneTransform1 != (UnityEngine.Object) null) ? component.GetBoneTransform(HumanBodyBones.LeftFoot) : boneTransform1;
    if ((UnityEngine.Object) this.m_Feet[0].Object != (UnityEngine.Object) null && (UnityEngine.Object) this.m_Feet[0].Object.gameObject.GetComponent<AudioSource>() == (UnityEngine.Object) null)
    {
      AudioSource audioSource = this.m_Feet[0].Object.gameObject.AddComponent<AudioSource>();
      audioSource.volume = 0.4f;
      audioSource.playOnAwake = false;
      audioSource.spatialBlend = 1f;
      audioSource.maxDistance = 20f;
    }
    Transform boneTransform2 = component.GetBoneTransform(HumanBodyBones.RightToes);
    this.m_Feet[1].Object = !((UnityEngine.Object) boneTransform2 != (UnityEngine.Object) null) ? component.GetBoneTransform(HumanBodyBones.RightFoot) : boneTransform2;
    if ((UnityEngine.Object) this.m_Feet[1].Object != (UnityEngine.Object) null && (UnityEngine.Object) this.m_Feet[1].Object.gameObject.GetComponent<AudioSource>() == (UnityEngine.Object) null)
    {
      AudioSource audioSource = this.m_Feet[1].Object.gameObject.AddComponent<AudioSource>();
      audioSource.volume = 0.4f;
      audioSource.playOnAwake = false;
      audioSource.spatialBlend = 1f;
      audioSource.maxDistance = 20f;
    }
    this.m_Feet[1].FlippedFootprint = true;
  }

  private void OnAttachLookSource(ILookSource lookSource)
  {
    if (this.m_LookSource == null)
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    this.m_LookSource = lookSource;
    if (this.m_LookSource == null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
    this.PrepareVerticalOffsetLists();
  }

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    this.PrepareVerticalOffsetLists();
  }

  private void PrepareVerticalOffsetLists()
  {
    if (this.m_FootstepMode == CharacterFootEffects.FootstepPlacementMode.Trigger || this.m_FootstepMode == CharacterFootEffects.FootstepPlacementMode.FixedInterval || this.m_FootstepMode == CharacterFootEffects.FootstepPlacementMode.None)
      return;
    int newSize = this.m_FootstepMode == CharacterFootEffects.FootstepPlacementMode.CameraBob ? 1 : this.m_Feet.Length;
    if (this.m_VerticalOffset == null)
    {
      this.m_VerticalOffset = new float[newSize];
      this.m_LastVerticalOffset = new float[newSize];
    }
    else
    {
      if (this.m_VerticalOffset.Length == newSize)
        return;
      Array.Resize<float>(ref this.m_VerticalOffset, newSize);
      Array.Resize<float>(ref this.m_LastVerticalOffset, newSize);
    }
    if (this.m_FootstepMode == CharacterFootEffects.FootstepPlacementMode.CameraBob)
    {
      this.m_LastVerticalOffset[0] = this.m_VerticalOffset[0] = this.m_Transform.InverseTransformPoint(this.m_LookSource.LookPosition()).y;
    }
    else
    {
      if (this.m_UpCount == null)
      {
        this.m_UpCount = new int[newSize];
        this.m_DownCount = new int[newSize];
      }
      else if (this.m_UpCount.Length != newSize)
      {
        Array.Resize<int>(ref this.m_UpCount, newSize);
        Array.Resize<int>(ref this.m_DownCount, newSize);
      }
      for (int index = 0; index < this.m_Feet.Length; ++index)
      {
        this.m_LastVerticalOffset[index] = this.m_VerticalOffset[index] = this.m_Transform.InverseTransformPoint(this.m_Feet[index].Object.position).y;
        this.m_UpCount[index] = 0;
      }
    }
    this.enabled = true;
  }

  private void FixedUpdate()
  {
    Vector3 locomotionVelocity = this.m_CharacterLocomotion.LocomotionVelocity;
    if (!this.m_CharacterLocomotion.Grounded || !this.m_CharacterLocomotion.Moving || this.m_FootstepMode == CharacterFootEffects.FootstepPlacementMode.None)
      return;
    switch (this.m_FootstepMode)
    {
      case CharacterFootEffects.FootstepPlacementMode.BodyStep:
        this.DetectBodyStep();
        break;
      case CharacterFootEffects.FootstepPlacementMode.FixedInterval:
        this.UpdateFixedInterval();
        break;
      case CharacterFootEffects.FootstepPlacementMode.CameraBob:
        this.DetectCameraBob();
        break;
    }
  }

  private void DetectBodyStep()
  {
    for (int index1 = 0; index1 < this.m_Feet.Length; ++index1)
    {
      float y = this.m_Transform.InverseTransformPoint(this.m_Feet[index1].Object.position).y;
      if ((double) y < (double) this.m_LastVerticalOffset[index1])
      {
        if (((double) this.m_UpCount[index1] > (double) this.m_MoveDirectionFrameCount / ((double) this.m_CharacterLocomotion.TimeScale * (double) Time.timeScale) || (double) this.m_DownCount[index1] > (double) this.m_MoveDirectionFrameCount / ((double) this.m_CharacterLocomotion.TimeScale * (double) Time.timeScale)) && (UnityEngine.Object) this.m_Feet[index1].Object != (UnityEngine.Object) this.m_LastFootDown && this.FootStep(this.m_Feet[index1].Object, this.m_Feet[index1].FlippedFootprint))
        {
          this.m_LastFootDown = this.m_Feet[index1].Object;
          this.m_LastFootstepTime = Time.time;
          for (int index2 = 0; index2 < this.m_UpCount.Length; ++index2)
          {
            this.m_UpCount[index2] = 0;
            this.m_DownCount[index2] = 0;
          }
        }
        else
          ++this.m_DownCount[index1];
      }
      else if ((double) y > (double) this.m_LastVerticalOffset[index1])
        ++this.m_UpCount[index1];
      this.m_LastVerticalOffset[index1] = y;
    }
  }

  private void UpdateFixedInterval()
  {
    if ((double) this.m_LastFootstepTime + (double) this.m_Interval * (double) this.m_CharacterLocomotion.TimeScale > (double) Time.time)
      return;
    this.GroupFootStep();
    this.m_LastFootstepTime = Time.time;
  }

  private void DetectCameraBob()
  {
    float y = this.m_Transform.InverseTransformPoint(this.m_LookSource.LookPosition()).y;
    if ((double) this.m_LastVerticalOffset[0] > (double) this.m_VerticalOffset[0] && (double) y > (double) this.m_VerticalOffset[0] && (double) this.m_LastFootstepTime + (double) this.m_MinBobInterval * (double) this.m_CharacterLocomotion.TimeScale < (double) Time.time)
    {
      this.GroupFootStep();
      this.m_LastFootstepTime = Time.time;
    }
    this.m_LastVerticalOffset[0] = this.m_VerticalOffset[0];
    this.m_VerticalOffset[0] = y;
  }

  private void GroupFootStep()
  {
    List<Transform> transformList = this.m_FeetGrouping[this.m_FootstepGroupIndex];
    for (int index = 0; index < transformList.Count; ++index)
      this.FootStep(transformList[index], this.m_FlippedFootprints.Contains(transformList[index]));
    this.m_FootstepGroupIndex = (this.m_FootstepGroupIndex + 1) % this.m_FeetGrouping.Count;
  }

  public virtual bool FootStep(Transform foot, bool flipFootprint)
  {
    RaycastHit hitInfo;
    if (!Physics.Raycast(foot.position + this.m_CharacterLocomotion.Up * 0.1f, -this.m_CharacterLocomotion.Up, out hitInfo, 0.11f + this.m_FootOffset, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore))
      return false;
    this.PlayFootStep(hitInfo.collider.gameObject);
    return true;
  }

  private void PlayFootStep(GameObject collider)
  {
    if (this._beObject == null)
      this._beObject = this.m_GameObject.GetComponent<BeObject>();
    if ((UnityEngine.Object) this._beObject == (UnityEngine.Object) null || this._beObject.beUnit.HasSkillFlag(StateFlag.BlockFootStepAudio))
      return;
    int charaID = this._beObject.beUnit.ExcelID;
    string path = this.GetAssetPath(charaID);
    CharacterAsset data1 = Singleton<CharacterManager>.GetInstance().GetData(path);
    if ((UnityEngine.Object) data1 != (UnityEngine.Object) null)
      CharacterFootEffects._PlayAudio(collider, data1, charaID, this.gameObject);
    else
      ResourceManager.LoadAsset<CharacterAsset>(path, (CallBack<CharacterAsset>) (data =>
      {
        Singleton<CharacterManager>.GetInstance().AddData(path, data);
        CharacterFootEffects._PlayAudio(collider, data, charaID, this.gameObject);
      }));
  }

  private static void _PlayAudio(
    GameObject collider,
    CharacterAsset data,
    int charaID,
    GameObject gameObject)
  {
    int num = data.playStepSE ? 61250002 : 61250119;
    Singleton<TPS.RunTime.AudioManager>.instance.PlayStepVoiceSwitchSurface(!LevelManager.InCity ? num : (data.playCitySE ? 61250443 : num), collider, charaID, gameObject);
  }

  private string GetAssetPath(int charaID) => AssetPathUtility.GetFootEffectFullPath(charaID);

  private void OnMoving(bool moving)
  {
    if (!moving)
      return;
    this.m_LastFootstepTime = Time.time;
  }

  public override void StateChange()
  {
    base.StateChange();
    this.enabled = this.m_FootstepMode != CharacterFootEffects.FootstepPlacementMode.Trigger;
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterMoving", new Action<bool>(this.OnMoving));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
  }

  [Serializable]
  public struct Foot
  {
    [Tooltip("A reference to the foot Transform. This reference should be pointing in the character's forward direction so the foot is placed correctly.")]
    [SerializeField]
    private Transform m_Object;
    [Tooltip("The grouping of the foot. If for example the character is a dog, the two left feet will be in the first group while the right feet are in the second group.")]
    [SerializeField]
    private int m_Group;
    [Tooltip("Should the footprint be flipped for this foot?")]
    [SerializeField]
    private bool m_FlippedFootprint;

    public Transform Object
    {
      get => this.m_Object;
      set => this.m_Object = value;
    }

    public int Group => this.m_Group;

    public bool FlippedFootprint
    {
      get => this.m_FlippedFootprint;
      set => this.m_FlippedFootprint = value;
    }
  }

  public enum FootstepPlacementMode
  {
    BodyStep,
    Trigger,
    FixedInterval,
    CameraBob,
    None,
  }
}
