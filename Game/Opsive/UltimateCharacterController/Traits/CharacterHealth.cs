// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.CharacterHealth
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Effects;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

public class CharacterHealth : Health
{
  [Tooltip("Should fall damage be applied?")]
  [SerializeField]
  protected bool m_ApplyFallDamage;
  [Tooltip("The minimum height that the character has to fall in order for any damage to be applied.")]
  [SerializeField]
  protected float m_MinFallDamageHeight = 3f;
  [Tooltip("The amount of damage to apply when the player falls by the minimum fall damage height.")]
  [SerializeField]
  protected float m_MinFallDamage = 1f;
  [Tooltip("The amount of damage to apply when the player falls just less than the death height.")]
  [SerializeField]
  protected float m_MaxFallDamage = 50f;
  [Tooltip("A fall greater than this value is an instant death.")]
  [SerializeField]
  protected float m_DeathHeight = 20f;
  [Tooltip("A curve specifying the amount of damage to apply if the character falls between the min and max fall damage values.")]
  [SerializeField]
  protected AnimationCurve m_DamageCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  [Tooltip("The effect that should be started when the character takes damage.")]
  [HideInInspector]
  [SerializeField]
  protected string m_DamagedEffectName;
  [Tooltip("The index of the effect that should be started when the character takes damage.")]
  [HideInInspector]
  [SerializeField]
  protected int m_DamagedEffectIndex = -1;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private GameObject[] m_ColliderGameObjects;
  private int[] m_ColliderLayers;
  private Effect m_DamagedEffect;

  public bool ApplyFallDamage
  {
    get => this.m_ApplyFallDamage;
    set => this.m_ApplyFallDamage = value;
  }

  public float MinFallDamageHeight
  {
    get => this.m_MinFallDamageHeight;
    set => this.m_MinFallDamageHeight = value;
  }

  public float MinFallDamage
  {
    get => this.m_MinFallDamage;
    set => this.m_MinFallDamage = value;
  }

  public float MaxFallDamage
  {
    get => this.m_MaxFallDamage;
    set => this.m_MaxFallDamage = value;
  }

  public float DeathHeight
  {
    get => this.m_DeathHeight;
    set => this.m_DeathHeight = value;
  }

  public AnimationCurve DamageCurve
  {
    get => this.m_DamageCurve;
    set => this.m_DamageCurve = value;
  }

  public string StartDamagedName
  {
    get => this.m_DamagedEffectName;
    set => this.m_DamagedEffectName = value;
  }

  public int DamagedEffectIndex
  {
    get => this.m_DamagedEffectIndex;
    set => this.m_DamagedEffectIndex = value;
  }

  public override void Init()
  {
    base.Init();
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_GameObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_GameObject, "OnCharacterLand", new Action<float>(this.OnCharacterLand));
    this.m_ColliderGameObjects = new GameObject[this.m_CharacterLocomotion.ColliderCount];
    for (int index = 0; index < this.m_ColliderGameObjects.Length; ++index)
      this.m_ColliderGameObjects[index] = this.m_CharacterLocomotion.Colliders[index].gameObject;
    this.m_ColliderLayers = new int[this.m_CharacterLocomotion.ColliderCount];
    if (string.IsNullOrEmpty(this.m_DamagedEffectName))
      return;
    this.m_DamagedEffect = this.m_CharacterLocomotion.GetEffect(UnityEngineUtility.GetType(this.m_DamagedEffectName), this.m_DamagedEffectIndex);
  }

  public override void OnDamage(
    float amount,
    Vector3 position,
    Vector3 direction,
    float forceMagnitude,
    int frames,
    float radius,
    GameObject attacker,
    object attackerObject,
    Collider hitCollider,
    bool crit = false)
  {
    base.OnDamage(amount, position, direction, forceMagnitude, frames, radius, attacker, attackerObject, hitCollider);
    if (this.m_DamagedEffect == null)
      return;
    this.m_CharacterLocomotion.TryStartEffect(this.m_DamagedEffect);
  }

  public override void Die(Vector3 position, Vector3 force, GameObject attacker)
  {
    base.Die(position, force, attacker);
    if ((int) this.m_DeathLayer == 0)
      return;
    for (int index = 0; index < this.m_ColliderGameObjects.Length; ++index)
    {
      this.m_ColliderLayers[index] = this.m_ColliderGameObjects[index].layer;
      this.m_ColliderGameObjects[index].layer = (int) this.m_DeathLayer;
    }
  }

  protected override void OnRespawn()
  {
    base.OnRespawn();
    if ((int) this.m_DeathLayer == 0)
      return;
    for (int index = 0; index < this.m_ColliderGameObjects.Length; ++index)
      this.m_ColliderGameObjects[index].layer = this.m_ColliderLayers[index];
  }

  private void OnCharacterLand(float fallHeight)
  {
    if (!this.m_ApplyFallDamage || (double) fallHeight < (double) this.m_MinFallDamageHeight)
      return;
    this.Damage((double) fallHeight < (double) this.m_DeathHeight ? this.m_MinFallDamage + this.m_DamageCurve.Evaluate((float) (((double) fallHeight - (double) this.m_MinFallDamageHeight) / ((double) this.m_DeathHeight - (double) this.m_MinFallDamageHeight))) * (this.m_MaxFallDamage - this.m_MinFallDamage) : float.PositiveInfinity, this.m_Transform.position, Vector3.zero, 0.0f, this.m_GameObject);
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_GameObject, "OnCharacterLand", new Action<float>(this.OnCharacterLand));
  }
}
