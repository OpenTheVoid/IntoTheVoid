// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.DetectGroundAbilityBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

public abstract class DetectGroundAbilityBase : Ability
{
  [Tooltip("The unique ID value of the Object Identifier component. A value of -1 indicates that this ID should not be used.")]
  [SerializeField]
  protected int m_ObjectID = -1;
  [Tooltip("The layer mask of the ground object.")]
  [SerializeField]
  protected LayerMask m_LayerMask = -1;
  [Tooltip("The character is no longer over the ground if the dot product between the character's up direction and the ground normal is less than the sensitivity.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_GroundNormalSensitivity = 0.5f;
  [Tooltip("The maximum angle that the character can be relative to the forward direction of the object.")]
  [Range(0.0f, 180f)]
  [SerializeField]
  protected float m_AngleThreshold = 180f;
  protected Collider m_GroundCollider;
  protected Transform m_GroundTransform;

  public int ObjectID
  {
    get => this.m_ObjectID;
    set => this.m_ObjectID = value;
  }

  public LayerMask LayerMask
  {
    get => this.m_LayerMask;
    set => this.m_LayerMask = value;
  }

  public float NormalSensitivity
  {
    get => this.m_GroundNormalSensitivity;
    set => this.m_GroundNormalSensitivity = value;
  }

  public float AngleThreshold
  {
    get => this.m_AngleThreshold;
    set => this.m_AngleThreshold = value;
  }

  public override bool CanStartAbility() => base.CanStartAbility() && this.IsOverValidObject();

  protected bool IsOverValidObject()
  {
    if (!this.m_CharacterLocomotion.Grounded)
      return false;
    Vector3 up = this.m_CharacterLocomotion.Up;
    RaycastHit groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
    Vector3 normal = groundRaycastHit.normal;
    if ((double) Vector3.Dot(up, normal) < (double) this.m_GroundNormalSensitivity)
      return false;
    Quaternion a = Quaternion.LookRotation(this.m_Transform.forward, this.m_CharacterLocomotion.Up);
    groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
    Quaternion b = Quaternion.LookRotation(groundRaycastHit.transform.forward, this.m_CharacterLocomotion.Up);
    float num1 = Quaternion.Angle(a, b);
    groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
    ObjectForwardFaces cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<ObjectForwardFaces>(groundRaycastHit.transform.gameObject);
    if ((Object) cachedParentComponent != (Object) null)
    {
      int num2 = 180 / cachedParentComponent.ForwardFaceCount;
      num1 = Mathf.Abs(MathUtility.ClampInnerAngle(num1 - (float) (num2 * Mathf.RoundToInt(num1 / (float) num2))));
    }
    if ((double) num1 > (double) this.m_AngleThreshold)
      return false;
    Collider groundCollider = this.m_GroundCollider;
    groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
    Collider collider = groundRaycastHit.collider;
    if ((Object) groundCollider != (Object) collider)
    {
      if (this.m_ObjectID != -1)
      {
        groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
        ObjectIdentifier[] cachedComponents = GameObjectExtensions.GetCachedComponents<ObjectIdentifier>(groundRaycastHit.collider.gameObject);
        if (cachedComponents == null || cachedComponents.Length == 0)
          return false;
        bool flag = false;
        for (int index = 0; index < cachedComponents.Length; ++index)
        {
          if ((long) cachedComponents[index].ID == (long) this.m_ObjectID)
          {
            flag = true;
            break;
          }
        }
        if (!flag)
          return false;
      }
      groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
      if (!MathUtility.InLayerMask(groundRaycastHit.collider.gameObject.layer, (int) this.m_LayerMask))
        return false;
      groundRaycastHit = this.m_CharacterLocomotion.GroundRaycastHit;
      this.m_GroundCollider = groundRaycastHit.collider;
      this.m_GroundTransform = this.m_GroundCollider.transform;
    }
    return true;
  }

  public override void Update()
  {
    base.Update();
    if (this.IsOverValidObject())
      return;
    this.StopAbility();
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_GroundCollider = (Collider) null;
    this.m_GroundTransform = (Transform) null;
  }
}
