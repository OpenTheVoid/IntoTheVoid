// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions.PhysicsCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;

[Serializable]
public class PhysicsCast : CastAction
{
  [Tooltip("Specifies the type of cast to perform.")]
  [SerializeField]
  protected PhysicsCast.CastMode m_Mode;
  [Tooltip("Should the look source be used when determining the cast position? If false the origin will be used.")]
  [SerializeField]
  protected bool m_UseLookSourcePosition;
  [Tooltip("The offset to add to the physics cast position.")]
  [SerializeField]
  protected Vector3 m_PositionOffset;
  [Tooltip("The distance of the cast.")]
  [SerializeField]
  protected float m_Distance = 5f;
  [Tooltip("The radius of the cast.")]
  [SerializeField]
  protected float m_Radius = 5f;
  [Tooltip("The layers that the cast can detect.")]
  [SerializeField]
  protected LayerMask m_Layers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.UI | 1 << LayerManager.SubCharacter | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect);
  [Tooltip("Specifies if the cast intersect with triggers.")]
  [SerializeField]
  protected QueryTriggerInteraction m_TriggerInteraction = QueryTriggerInteraction.Ignore;
  [Tooltip("The maximum number of collisions that the cast can detect.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 50;
  private Transform m_CharacterTransform;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private RaycastHit[] m_HitRaycasts;
  private Collider[] m_HitColliders;

  public PhysicsCast.CastMode Mode
  {
    get => this.m_Mode;
    set => this.m_Mode = value;
  }

  public bool UseLookSourcePosition
  {
    get => this.m_UseLookSourcePosition;
    set => this.m_UseLookSourcePosition = value;
  }

  public Vector3 PositionOffset
  {
    get => this.m_PositionOffset;
    set => this.m_PositionOffset = value;
  }

  public float Distance
  {
    get => this.m_Distance;
    set => this.m_Distance = value;
  }

  public float Radius
  {
    get => this.m_Radius;
    set => this.m_Radius = value;
  }

  public LayerMask Layers
  {
    get => this.m_Layers;
    set => this.m_Layers = value;
  }

  public QueryTriggerInteraction TriggerInteraction
  {
    get => this.m_TriggerInteraction;
    set => this.m_TriggerInteraction = value;
  }

  public override void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    base.Initialize(character, magicItem, index);
    this.m_CharacterTransform = character.transform;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
  }

  public override void Cast(Transform origin, Vector3 direction, Vector3 targetPosition)
  {
    Vector3 vector3 = MathUtility.TransformPoint(this.m_UseLookSourcePosition ? this.m_CharacterLocomotion.LookSource.LookPosition() : origin.position, this.m_CharacterTransform.rotation, this.m_PositionOffset);
    if (this.m_Mode == PhysicsCast.CastMode.Raycast || this.m_Mode == PhysicsCast.CastMode.SphereCast)
    {
      if (this.m_HitRaycasts == null)
        this.m_HitRaycasts = new RaycastHit[this.m_MaxCollisionCount];
      int num = this.m_Mode != PhysicsCast.CastMode.Raycast ? Physics.SphereCastNonAlloc(vector3 - direction * this.m_Radius, this.m_Radius, direction, this.m_HitRaycasts, this.m_Distance, (int) this.m_Layers, this.m_TriggerInteraction) : Physics.RaycastNonAlloc(vector3, direction, this.m_HitRaycasts, this.m_Distance, (int) this.m_Layers, this.m_TriggerInteraction);
      for (int index = 0; index < num; ++index)
        this.m_MagicItem.PerformImpact(this.m_CastID, this.m_GameObject, this.m_HitRaycasts[index].transform.gameObject, this.m_HitRaycasts[index]);
    }
    else
    {
      if (this.m_HitColliders == null)
        this.m_HitColliders = new Collider[this.m_MaxCollisionCount];
      int num = Physics.OverlapSphereNonAlloc(vector3, this.m_Radius, this.m_HitColliders, (int) this.m_Layers, this.m_TriggerInteraction);
      for (int index = 0; index < num; ++index)
      {
        if (!this.m_HitColliders[index].transform.IsChildOf(this.m_CharacterTransform))
        {
          bool flag = false;
          PivotOffset cachedComponent;
          Vector3 end = !((UnityEngine.Object) (cachedComponent = GameObjectExtensions.GetCachedComponent<PivotOffset>(this.m_HitColliders[index].gameObject)) != (UnityEngine.Object) null) ? this.m_HitColliders[index].transform.position : this.m_HitColliders[index].transform.TransformPoint(cachedComponent.Offset);
          RaycastHit hitInfo;
          if (Physics.Linecast(vector3, end, out hitInfo, (int) this.m_Layers, this.m_TriggerInteraction) && hitInfo.transform.IsChildOf(this.m_HitColliders[index].transform))
            flag = true;
          if (flag)
            this.m_MagicItem.PerformImpact(this.m_CastID, origin.gameObject, this.m_HitColliders[index].gameObject, hitInfo);
        }
      }
    }
  }

  public override void Stop()
  {
    if ((UnityEngine.Object) this.m_MagicItem != (UnityEngine.Object) null && this.m_MagicItem.ImpactActions != null)
    {
      for (int index = 0; index < this.m_MagicItem.ImpactActions.Length; ++index)
        this.m_MagicItem.ImpactActions[index].Reset(this.m_CastID);
    }
    base.Stop();
  }

  public enum CastMode
  {
    Raycast,
    SphereCast,
    OverlapSphere,
  }
}
