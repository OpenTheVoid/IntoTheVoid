// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.MagicItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Items.Actions.Magic.BeginEndActions;
using Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;
using Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using Opsive.UltimateCharacterController.SurfaceSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public class MagicItem : UsableItem
{
  [Tooltip("Is the character required to be on the ground?")]
  [SerializeField]
  protected bool m_RequireGrounded = true;
  [Tooltip("The direction of the cast.")]
  [SerializeField]
  protected MagicItem.CastDirection m_Direction = MagicItem.CastDirection.Forward;
  [Tooltip("Should the look source be used when determining the cast direction?")]
  [SerializeField]
  protected bool m_UseLookSource = true;
  [Tooltip("The maximum distance of the movement cast direction.")]
  [SerializeField]
  protected float m_MaxDistance = 100f;
  [Tooltip("The radius of the movement cast direction.")]
  [SerializeField]
  protected float m_Radius = 0.1f;
  [Tooltip("The layers that the movement directions can collide with.")]
  [SerializeField]
  protected LayerMask m_DetectLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.UI | 1 << LayerManager.SubCharacter | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect);
  [Tooltip("The maximum angle that the target object can be compared to the character's forward direction.")]
  [SerializeField]
  protected float m_MaxAngle = 30f;
  [Tooltip("The maximum number of colliders that can be detected by the target cast.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 100;
  [Tooltip("The number of objects that a single cast should cast.")]
  [SerializeField]
  protected int m_TargetCount = 1;
  [Tooltip("The transform used to indicate the surface. Can be null.")]
  [SerializeField]
  protected Transform m_SurfaceIndicator;
  [Tooltip("The offset when positioning the surface indicator.")]
  [SerializeField]
  protected Vector3 m_SurfaceIndicatorOffset = new Vector3(0.0f, 0.1f, 0.0f);
  [Tooltip("Specifies how often the cast is used.")]
  [SerializeField]
  protected MagicItem.CastUseType m_UseType;
  [Tooltip("The minimum duration of the continuous use type. If a value of -1 is set then the item will be stopped when the stop is requested.")]
  [SerializeField]
  protected float m_MinContinuousUseDuration = 1f;
  [Tooltip("Should the continuous use type cast every update?")]
  [SerializeField]
  protected bool m_ContinuousCast;
  [Tooltip("The amount of the ItemIdentifier that should be used each cast.")]
  [SerializeField]
  protected int m_UseAmount;
  [Tooltip("Specifies when the cast should be interrupted.")]
  [SerializeField]
  protected MagicItem.CastInterruptSource m_InterruptSource;
  [Tooltip("The SurfaceImpact of the cast.")]
  [SerializeField]
  protected SurfaceImpact m_SurfaceImpact;
  [Tooltip("The value to add to the Item Substate Index when the item can stop.")]
  [SerializeField]
  protected int m_CanStopSubstateIndexAddition = 10;
  [Tooltip("The serialization data for the BeginActions.")]
  [SerializeField]
  [ForceSerialized]
  protected Serialization[] m_BeginActionData;
  [Tooltip("The serialization data for the CastActions.")]
  [SerializeField]
  [ForceSerialized]
  protected Serialization[] m_CastActionData;
  [Tooltip("The serialization data for the MagicImpactActions.")]
  [SerializeField]
  [ForceSerialized]
  protected Serialization[] m_ImpactActionData;
  [Tooltip("The serialization data for the EndActions.")]
  [SerializeField]
  [ForceSerialized]
  protected Serialization[] m_EndActionData;
  private Transform m_CharacterTransform;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private CharacterLayerManager m_CharacterLayerManager;
  private IMagicItemPerspectiveProperties m_MagicItemPerspectiveProperties;
  private BeginEndAction[] m_BeginActions;
  private CastAction[] m_CastActions;
  private ImpactAction[] m_ImpactActions;
  private BeginEndAction[] m_EndActions;
  private ItemAbility m_StartAbility;
  private Collider[] m_TargetColliders;
  private float[] m_TargetAngles;
  private float m_StartUseTime;
  private float m_StartCastTime;
  private Vector3 m_CastDirection;
  private Vector3 m_CastPosition;
  private Vector3 m_CastNormal;
  private bool m_Used;
  private uint m_CastID;
  private bool[] m_CastActionUsed;
  private bool[] m_CastActionCasted;
  private bool m_InterruptImpact;
  private bool m_StopRequested;
  private bool m_Stopping;
  private bool m_ForceStop;

  public bool RequireGrounded
  {
    get => this.m_RequireGrounded;
    set => this.m_RequireGrounded = value;
  }

  public MagicItem.CastDirection Direction
  {
    get => this.m_Direction;
    set => this.m_Direction = value;
  }

  public bool UseLookSource
  {
    get => this.m_UseLookSource;
    set => this.m_UseLookSource = value;
  }

  public float MaxDistance
  {
    get => this.m_MaxDistance;
    set => this.m_MaxDistance = value;
  }

  public float Radius
  {
    get => this.m_Radius;
    set => this.m_Radius = value;
  }

  public LayerMask DetectLayers
  {
    get => this.m_DetectLayers;
    set => this.m_DetectLayers = value;
  }

  public float MaxAngle
  {
    get => this.m_MaxAngle;
    set => this.m_MaxAngle = value;
  }

  public int TargetCount
  {
    get => this.m_TargetCount;
    set => this.m_TargetCount = value;
  }

  public Transform SurfaceIndicator => this.m_SurfaceIndicator;

  public Vector3 SurfaceIndicatorOffset
  {
    get => this.m_SurfaceIndicatorOffset;
    set => this.m_SurfaceIndicatorOffset = value;
  }

  public MagicItem.CastUseType UseType
  {
    get => this.m_UseType;
    set => this.m_UseType = value;
  }

  public float MinContinuousUseDuration
  {
    get => this.m_MinContinuousUseDuration;
    set => this.m_MinContinuousUseDuration = value;
  }

  public bool ContinuousCast
  {
    get => this.m_ContinuousCast;
    set => this.m_ContinuousCast = value;
  }

  public int UseAmount
  {
    get => this.m_UseAmount;
    set => this.m_UseAmount = value;
  }

  public MagicItem.CastInterruptSource InterruptSource
  {
    get => this.m_InterruptSource;
    set => this.m_InterruptSource = value;
  }

  public SurfaceImpact SurfaceImpact
  {
    get => this.m_SurfaceImpact;
    set => this.m_SurfaceImpact = value;
  }

  public int CanStopSubstateIndexAddition
  {
    get => this.m_CanStopSubstateIndexAddition;
    set => this.m_CanStopSubstateIndexAddition = value;
  }

  public Serialization[] BeginActionData
  {
    get => this.m_BeginActionData;
    set
    {
      this.m_BeginActionData = value;
      if (Application.isPlaying)
        return;
      this.DeserializeBeginActions(false);
    }
  }

  public Serialization[] CastActionData
  {
    get => this.m_CastActionData;
    set
    {
      this.m_CastActionData = value;
      if (Application.isPlaying)
        return;
      this.DeserializeCastActions(false);
    }
  }

  public Serialization[] ImpactActionData
  {
    get => this.m_ImpactActionData;
    set
    {
      this.m_ImpactActionData = value;
      if (Application.isPlaying)
        return;
      this.DeserializeImpactActions(false);
    }
  }

  public Serialization[] EndActionData
  {
    get => this.m_EndActionData;
    set
    {
      this.m_EndActionData = value;
      if (Application.isPlaying)
        return;
      this.DeserializeEndActions(false);
    }
  }

  public GameObject Character => this.m_Character;

  public IMagicItemPerspectiveProperties MagicItemPerspectiveProperties
  {
    get => this.m_MagicItemPerspectiveProperties;
  }

  public BeginEndAction[] BeginActions
  {
    get
    {
      if (!Application.isPlaying && this.m_BeginActions == null)
        this.DeserializeBeginActions(false);
      return this.m_BeginActions;
    }
    set => this.m_BeginActions = value;
  }

  public CastAction[] CastActions
  {
    get
    {
      if (!Application.isPlaying && this.m_CastActions == null)
        this.DeserializeCastActions(false);
      return this.m_CastActions;
    }
    set => this.m_CastActions = value;
  }

  public ImpactAction[] ImpactActions
  {
    get
    {
      if (!Application.isPlaying && this.m_ImpactActions == null)
        this.DeserializeImpactActions(false);
      return this.m_ImpactActions;
    }
    set => this.m_ImpactActions = value;
  }

  public BeginEndAction[] EndActions
  {
    get
    {
      if (!Application.isPlaying && this.m_EndActions == null)
        this.DeserializeEndActions(false);
      return this.m_EndActions;
    }
    set => this.m_EndActions = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_CharacterTransform = this.m_Character.transform;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
    this.m_CharacterLayerManager = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(this.m_Character);
    this.m_MagicItemPerspectiveProperties = this.m_ActivePerspectiveProperties as IMagicItemPerspectiveProperties;
    this.DeserializeBeginActions(false);
    this.DeserializeCastActions(false);
    this.DeserializeImpactActions(false);
    this.DeserializeEndActions(false);
    if (this.m_CastActions != null)
    {
      this.m_CastActionUsed = new bool[this.m_CastActions.Length];
      this.m_CastActionCasted = new bool[this.m_CastActions.Length];
    }
    if (!((UnityEngine.Object) this.m_SurfaceIndicator != (UnityEngine.Object) null))
      return;
    this.m_SurfaceIndicator.gameObject.SetActive(false);
  }

  public void DeserializeBeginActions(bool forceDeserialization)
  {
    if (this.m_BeginActions != null && !forceDeserialization || this.m_BeginActionData == null)
      return;
    this.m_BeginActions = new BeginEndAction[this.m_BeginActionData.Length];
    for (int index = 0; index < this.m_BeginActions.Length; ++index)
    {
      this.m_BeginActions[index] = this.m_BeginActionData[index].DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as BeginEndAction;
      if (Application.isPlaying)
        this.m_BeginActions[index].Initialize(this.m_Character, this, true, index);
    }
  }

  public void DeserializeCastActions(bool forceDeserialization)
  {
    if (this.m_CastActions != null && !forceDeserialization || this.m_CastActionData == null)
      return;
    this.m_CastActions = new CastAction[this.m_CastActionData.Length];
    for (int index = 0; index < this.m_CastActions.Length; ++index)
    {
      this.m_CastActions[index] = this.m_CastActionData[index].DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as CastAction;
      if (Application.isPlaying)
        this.m_CastActions[index].Initialize(this.m_Character, this, index);
    }
  }

  public void DeserializeImpactActions(bool forceDeserialization)
  {
    if (this.m_ImpactActions != null && !forceDeserialization || this.m_ImpactActionData == null)
      return;
    this.m_ImpactActions = new ImpactAction[this.m_ImpactActionData.Length];
    for (int index = 0; index < this.m_ImpactActions.Length; ++index)
    {
      this.m_ImpactActions[index] = this.m_ImpactActionData[index].DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as ImpactAction;
      if (Application.isPlaying)
        this.m_ImpactActions[index].Initialize(this.m_Character, this, index);
    }
  }

  public void DeserializeEndActions(bool forceDeserialization)
  {
    if (this.m_EndActions != null && !forceDeserialization || this.m_EndActionData == null)
      return;
    this.m_EndActions = new BeginEndAction[this.m_EndActionData.Length];
    for (int index = 0; index < this.m_EndActions.Length; ++index)
    {
      this.m_EndActions[index] = this.m_EndActionData[index].DeserializeFields((MemberVisibility) 1, (Func<System.Type, object, object>) null) as BeginEndAction;
      if (Application.isPlaying)
        this.m_EndActions[index].Initialize(this.m_Character, this, false, index);
    }
  }

  protected override void Start()
  {
    base.Start();
    if (this.m_CastActions != null)
    {
      for (int index = 0; index < this.m_CastActions.Length; ++index)
        this.m_CastActions[index].Awake();
    }
    if (this.m_MagicItemPerspectiveProperties != null)
      return;
    this.m_MagicItemPerspectiveProperties = this.m_ActivePerspectiveProperties as IMagicItemPerspectiveProperties;
    if (this.m_MagicItemPerspectiveProperties != null)
      return;
    Debug.LogError((object) $"Error: The First/Third Person Magic Item Properties component cannot be found for the Item {this.name}.{$"Ensure the component exists and the component's Action ID matches the Action ID of the Item ({this.m_ID})."}");
  }

  public override void Equip()
  {
    base.Equip();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCharacterMoving", new Action<bool>(this.OnMoving));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Ability, bool>((object) this.m_Character, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<float, Vector3, Vector3, GameObject, Collider>((object) this.m_Character, "OnHealthDamage", new Shared.Events.Action<float, Vector3, Vector3, GameObject, Collider>(this.OnDamage));
  }

  public override bool CanUseItem(ItemAbility itemAbility, UsableItem.UseAbilityState abilityState)
  {
    if (!base.CanUseItem(itemAbility, abilityState))
      return false;
    switch (abilityState)
    {
      case UsableItem.UseAbilityState.Start:
        if (this.m_RequireGrounded && !this.m_CharacterLocomotion.Grounded || this.m_Stopping)
          return false;
        if (this.m_Direction == MagicItem.CastDirection.Target)
          this.DetermineTargetColliders();
        if (!this.DetermineCastValues(0, ref this.m_CastDirection, ref this.m_CastPosition, ref this.m_CastNormal))
          return false;
        break;
      case UsableItem.UseAbilityState.Update:
        if (this.m_Used && this.CanStopItemUse())
          return false;
        break;
    }
    return true;
  }

  public override bool CanStartAbility(Ability ability)
  {
    if (!this.m_StartAbility.AllowPositionalInput && ability is StoredInputAbilityBase)
      return false;
    return !(ability is Jump) || !this.m_RequireGrounded;
  }

  public override void StartItemUse(ItemAbility itemAbility)
  {
    base.StartItemUse(itemAbility);
    this.m_StartUseTime = Time.time;
    this.m_StartCastTime = 0.0f;
    this.m_StartAbility = itemAbility;
    this.StartStopBeginEndActions(true, true, false);
    if (this.m_CastActionUsed == null)
      return;
    for (int index = 0; index < this.m_CastActionUsed.Length; ++index)
      this.m_CastActionUsed[index] = this.m_CastActionCasted[index] = false;
  }

  public void StartStopBeginEndActions(bool beginActions, bool start, bool networkEvent)
  {
    BeginEndAction[] beginEndActionArray = beginActions ? this.m_BeginActions : this.m_EndActions;
    if (beginEndActionArray == null)
      return;
    for (int index = 0; index < beginEndActionArray.Length; ++index)
    {
      if (start)
        beginEndActionArray[index].Start(this.m_MagicItemPerspectiveProperties.OriginLocation);
      else
        beginEndActionArray[index].Stop();
    }
  }

  public override void UseItem()
  {
    base.UseItem();
    if ((double) this.m_StartCastTime == 0.0)
    {
      this.m_StartCastTime = Time.time;
      this.StartStopBeginEndActions(true, false, true);
    }
    if (this.m_CastActions != null)
    {
      bool flag = !this.m_ContinuousCast;
      if (!this.m_ContinuousCast)
      {
        for (int index = 0; index < this.m_CastActionUsed.Length; ++index)
        {
          if (!this.m_CastActionUsed[index])
          {
            flag = false;
            break;
          }
        }
      }
      if (!flag)
      {
        int num = this.m_Direction == MagicItem.CastDirection.Target ? this.m_TargetCount : 1;
        for (int index1 = 0; index1 < num; ++index1)
        {
          if (!this.m_Used && index1 <= 0 || this.DetermineCastValues(index1, ref this.m_CastDirection, ref this.m_CastPosition, ref this.m_CastNormal))
          {
            for (int index2 = 0; index2 < this.m_CastActions.Length; ++index2)
            {
              if ((this.m_ContinuousCast || !this.m_CastActionUsed[index2]) && (double) this.m_StartCastTime + (double) this.m_CastActions[index2].Delay <= (double) Time.time)
              {
                if (this.m_CastActions[index2].CastID == 0U)
                  this.m_CastActions[index2].CastID = ++this.m_CastID;
                this.m_CastActions[index2].Cast(this.m_MagicItemPerspectiveProperties.OriginLocation, this.m_CastDirection, this.m_CastPosition);
                this.m_CastActionCasted[index2] = !this.m_ContinuousCast;
              }
            }
          }
        }
        if (!this.m_ContinuousCast)
        {
          for (int index = 0; index < this.m_CastActionUsed.Length; ++index)
            this.m_CastActionUsed[index] = this.m_CastActionCasted[index];
        }
      }
    }
    if (this.m_Used)
      return;
    if (!this.m_ContinuousCast)
    {
      for (int index = 0; index < this.m_CastActionUsed.Length; ++index)
      {
        if (!this.m_CastActionUsed[index])
          return;
      }
    }
    if (this.m_UseType == MagicItem.CastUseType.Single)
      this.StartStopBeginEndActions(false, true, true);
    this.m_Inventory.AdjustItemIdentifierAmount(this.m_Item.ItemIdentifier, this.m_UseAmount);
    this.m_Used = true;
  }

  private void DetermineTargetColliders()
  {
    if (this.m_TargetColliders == null)
    {
      this.m_TargetColliders = new Collider[this.m_MaxCollisionCount];
      this.m_TargetAngles = new float[this.m_MaxCollisionCount];
      for (int index = 0; index < this.m_TargetAngles.Length; ++index)
        this.m_TargetAngles[index] = (float) int.MaxValue;
    }
    int num1 = Physics.OverlapSphereNonAlloc(this.m_CharacterTransform.position, this.m_MaxDistance, this.m_TargetColliders, (int) this.m_DetectLayers, QueryTriggerInteraction.Ignore);
    if (num1 == 0)
      return;
    for (int index = 0; index < num1; ++index)
    {
      if (this.m_TargetColliders[index].transform.IsChildOf(this.m_CharacterTransform))
      {
        this.m_TargetAngles[index] = (float) int.MaxValue;
      }
      else
      {
        float num2 = Vector3.Angle(this.m_TargetColliders[index].transform.position - this.m_CharacterTransform.position, this.transform.forward);
        if ((double) num2 < (double) this.m_MaxAngle * 0.5)
        {
          bool flag = false;
          RaycastHit hitInfo;
          if (Physics.Linecast(this.m_CharacterTransform.position, this.m_TargetColliders[index].transform.position, out hitInfo, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore) && (hitInfo.transform.IsChildOf(this.m_TargetColliders[index].transform) || hitInfo.transform.IsChildOf(this.m_CharacterTransform)))
            flag = true;
          this.m_TargetAngles[index] = flag ? num2 : (float) int.MaxValue;
        }
        else
          this.m_TargetAngles[index] = (float) int.MaxValue;
      }
    }
    Array.Sort<float, Collider>(this.m_TargetAngles, this.m_TargetColliders);
  }

  private bool DetermineCastValues(
    int index,
    ref Vector3 direction,
    ref Vector3 position,
    ref Vector3 normal)
  {
    if (this.m_Direction == MagicItem.CastDirection.Forward || this.m_Direction == MagicItem.CastDirection.Indicate)
    {
      Vector3 vector3;
      if (this.m_Direction == MagicItem.CastDirection.Forward)
      {
        direction = this.m_UseLookSource ? this.m_LookSource.LookDirection(false) : this.m_CharacterTransform.forward;
        vector3 = this.m_UseLookSource ? this.m_LookSource.LookPosition() : this.m_CharacterTransform.position;
      }
      else
      {
        direction = this.m_LookSource.LookDirection(false);
        vector3 = this.m_LookSource.LookPosition();
      }
      this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
      RaycastHit hitInfo;
      bool castValues = Physics.SphereCast(vector3 - direction * this.m_Radius, this.m_Radius, direction, out hitInfo, this.m_MaxDistance, (int) this.m_DetectLayers, QueryTriggerInteraction.Ignore);
      if (castValues)
      {
        if (this.m_CastActions != null)
        {
          for (int index1 = 0; index1 < this.m_CastActions.Length; ++index1)
          {
            if (!this.m_CastActions[index1].IsValidTargetPosition(hitInfo.point, hitInfo.normal))
              return false;
          }
        }
        position = hitInfo.point;
        normal = hitInfo.normal;
      }
      this.m_CharacterLocomotion.EnableColliderCollisionLayer(true);
      return castValues;
    }
    if (this.m_Direction == MagicItem.CastDirection.Target)
    {
      if (index >= this.m_TargetAngles.Length || (double) this.m_TargetAngles[index] == 2147483648.0)
        return false;
      Transform transform = this.m_TargetColliders[index].transform;
      PivotOffset cachedComponent;
      position = !((UnityEngine.Object) (cachedComponent = GameObjectExtensions.GetCachedComponent<PivotOffset>(transform.gameObject)) != (UnityEngine.Object) null) ? transform.position : transform.TransformPoint(cachedComponent.Offset);
      direction = (position - this.m_MagicItemPerspectiveProperties.OriginLocation.position).normalized;
      normal = transform.up;
      return true;
    }
    direction = this.m_CharacterTransform.forward;
    position = this.m_CharacterTransform.position;
    normal = this.m_CharacterTransform.up;
    return true;
  }

  public override void UseItemUpdate()
  {
    base.UseItemUpdate();
    BeginEndAction[] beginEndActionArray = this.m_Used ? this.m_EndActions : this.m_BeginActions;
    if (beginEndActionArray == null)
      return;
    for (int index = 0; index < beginEndActionArray.Length; ++index)
      beginEndActionArray[index].Update();
  }

  public override bool IsItemUsePending() => !this.CanStopItemUse();

  public override int GetItemSubstateIndex()
  {
    return base.GetItemSubstateIndex() + (this.CanStopItemUse() ? this.m_CanStopSubstateIndexAddition : 0);
  }

  public override void ItemUseComplete()
  {
    base.ItemUseComplete();
    for (int index = 0; index < this.m_CastActions.Length; ++index)
      this.m_CastActions[index].Stop();
  }

  public void LateUpdate()
  {
    Vector3 zero1 = Vector3.zero;
    Vector3 zero2 = Vector3.zero;
    Vector3 zero3 = Vector3.zero;
    if (this.m_Direction != MagicItem.CastDirection.Indicate || !this.DetermineCastValues(-1, ref zero1, ref zero2, ref zero3))
    {
      if (!((UnityEngine.Object) this.m_SurfaceIndicator != (UnityEngine.Object) null) || !this.m_SurfaceIndicator.gameObject.activeSelf)
        return;
      this.m_SurfaceIndicator.gameObject.SetActive(false);
    }
    else
    {
      if (!((UnityEngine.Object) this.m_SurfaceIndicator != (UnityEngine.Object) null))
        return;
      this.m_SurfaceIndicator.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(zero1, zero3));
      this.m_SurfaceIndicator.position = zero2 + this.m_SurfaceIndicator.TransformDirection(this.m_SurfaceIndicatorOffset);
      if (this.m_SurfaceIndicator.gameObject.activeSelf)
        return;
      this.m_SurfaceIndicator.gameObject.SetActive(true);
    }
  }

  public void PerformImpact(uint castID, GameObject source, GameObject target, RaycastHit hit)
  {
    if (!this.IsValidCollisionObject(target))
      return;
    this.m_InterruptImpact = false;
    if (this.m_ImpactActions != null)
    {
      for (int index = 0; index < this.m_ImpactActions.Length && !this.m_InterruptImpact; ++index)
        this.m_ImpactActions[index].Impact(castID, source, target, hit);
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RaycastHit, SurfaceImpact>((object) target, "OnMagicCastCollision", hit, this.m_SurfaceImpact);
  }

  private bool IsValidCollisionObject(GameObject other)
  {
    return this.m_Direction != MagicItem.CastDirection.Target || MathUtility.InLayerMask(other.layer, (int) this.m_DetectLayers);
  }

  public void InterruptImpact() => this.m_InterruptImpact = true;

  public override void TryStopItemUse()
  {
    base.TryStopItemUse();
    this.m_StopRequested = true;
    if (this.m_Stopping || !this.CanStopItemUse())
      return;
    this.m_Stopping = true;
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    if (this.m_CastActions != null)
    {
      for (int index = 0; index < this.m_CastActions.Length; ++index)
        this.m_CastActions[index].WillStop();
    }
    if (this.m_UseType != MagicItem.CastUseType.Continuous)
      return;
    this.StartStopBeginEndActions(false, true, true);
  }

  public override bool CanStopItemUse()
  {
    if (this.m_UseAttribute != null && !this.m_UseAttribute.IsValid(-this.m_UseAttributeAmount) || this.m_CharacterUseAttribute != null && !this.m_CharacterUseAttribute.IsValid(-this.m_CharacterUseAttributeAmount) || this.m_UseType == MagicItem.CastUseType.Single)
      return true;
    if (!this.m_StopRequested)
      return false;
    if ((double) this.m_MinContinuousUseDuration == -1.0)
      return true;
    return (double) this.m_MinContinuousUseDuration > 0.0 && (double) this.m_StartUseTime + (double) this.m_MinContinuousUseDuration < (double) Time.time;
  }

  public override void StopItemUse()
  {
    base.StopItemUse();
    if (this.m_ForceStop)
    {
      this.ItemUseComplete();
      this.StartStopBeginEndActions(true, false, false);
    }
    this.m_Used = false;
    this.m_Stopping = this.m_StopRequested = false;
    this.m_ForceStop = false;
    this.StartStopBeginEndActions(false, false, false);
  }

  public override void StartUnequip()
  {
    base.StartUnequip();
    if (!((UnityEngine.Object) this.m_SurfaceIndicator != (UnityEngine.Object) null) || !this.m_SurfaceIndicator.gameObject.activeSelf)
      return;
    this.m_SurfaceIndicator.gameObject.SetActive(false);
  }

  public override void Unequip()
  {
    base.Unequip();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterMoving", new Action<bool>(this.OnMoving));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Ability, bool>((object) this.m_Character, "OnCharacterAbilityActive", new Action<Ability, bool>(this.OnAbilityActive));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float, Vector3, Vector3, GameObject, Collider>((object) this.m_Character, "OnHealthDamage", new Shared.Events.Action<float, Vector3, Vector3, GameObject, Collider>(this.OnDamage));
  }

  private void OnMoving(bool moving)
  {
    if (!moving || (this.m_InterruptSource & MagicItem.CastInterruptSource.Movement) == (MagicItem.CastInterruptSource) 0 || !this.IsItemInUse())
      return;
    this.m_ForceStop = true;
    this.m_StartAbility.StopAbility(true);
  }

  private void OnAbilityActive(Ability ability, bool active)
  {
    if (!active)
      return;
    switch (ability)
    {
      case Jump _:
      case Fall _:
        if ((this.m_InterruptSource & MagicItem.CastInterruptSource.Movement) == (MagicItem.CastInterruptSource) 0 || !this.IsItemInUse())
          break;
        this.m_ForceStop = true;
        this.m_StartAbility.StopAbility(true);
        break;
    }
  }

  private void OnDamage(
    float amount,
    Vector3 position,
    Vector3 force,
    GameObject attacker,
    Collider hitCollider)
  {
    if ((this.m_InterruptSource & MagicItem.CastInterruptSource.Damage) == (MagicItem.CastInterruptSource) 0 || !this.IsItemInUse())
      return;
    this.m_ForceStop = true;
    this.m_StartAbility.StopAbility(true);
  }

  protected override void OnChangePerspectives(bool firstPersonPerspective)
  {
    base.OnChangePerspectives(firstPersonPerspective);
    IMagicItemPerspectiveProperties perspectiveProperties = this.m_ActivePerspectiveProperties as IMagicItemPerspectiveProperties;
    if ((UnityEngine.Object) perspectiveProperties.OriginLocation == (UnityEngine.Object) null)
    {
      Debug.LogError((object) $"Error: The OriginLocation is null on the {this.name} MagicItemPerspectiveProperties.");
    }
    else
    {
      this.m_MagicItemPerspectiveProperties = perspectiveProperties;
      if (this.m_BeginActions != null)
      {
        for (int index = 0; index < this.m_BeginActions.Length; ++index)
          this.m_BeginActions[index].OnChangePerspectives(this.m_MagicItemPerspectiveProperties.OriginLocation);
      }
      if (this.m_CastActions != null)
      {
        for (int index = 0; index < this.m_CastActions.Length; ++index)
          this.m_CastActions[index].OnChangePerspectives(this.m_MagicItemPerspectiveProperties.OriginLocation);
      }
      if (this.m_EndActions == null)
        return;
      for (int index = 0; index < this.m_EndActions.Length; ++index)
        this.m_EndActions[index].OnChangePerspectives(this.m_MagicItemPerspectiveProperties.OriginLocation);
    }
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    if (this.m_BeginActions != null)
    {
      for (int index = 0; index < this.m_BeginActions.Length; ++index)
        this.m_BeginActions[index].OnDestroy();
    }
    if (this.m_CastActions != null)
    {
      for (int index = 0; index < this.m_CastActions.Length; ++index)
        this.m_CastActions[index].OnDestroy();
    }
    if (this.m_ImpactActions != null)
    {
      for (int index = 0; index < this.m_ImpactActions.Length; ++index)
        this.m_ImpactActions[index].OnDestroy();
    }
    if (this.m_EndActions == null)
      return;
    for (int index = 0; index < this.m_EndActions.Length; ++index)
      this.m_EndActions[index].OnDestroy();
  }

  public enum CastDirection
  {
    None,
    Forward,
    Target,
    Indicate,
  }

  public enum CastUseType
  {
    Single,
    Continuous,
  }

  public enum CastInterruptSource
  {
    Movement = 1,
    Damage = 2,
  }
}
