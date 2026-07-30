// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.BeginEndActions.SpawnParticle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.BeginEndActions;

[Serializable]
public class SpawnParticle : BeginEndAction
{
  [Tooltip("The particle prefab that should be spawned.")]
  [SerializeField]
  protected GameObject m_ParticlePrefab;
  [Tooltip("The positional offset that the particle should be spawned.")]
  [SerializeField]
  protected Vector3 m_PositionOffset;
  [Tooltip("The rotational offset that the particle should be spawned.")]
  [SerializeField]
  protected Vector3 m_RotationOffset;
  [Tooltip("Should the particle be parented to the origin?")]
  [SerializeField]
  protected bool m_ParentToOrigin;
  private Transform m_Transform;
  private Transform m_SpawnedTransform;

  public GameObject ParticlePrefab
  {
    get => this.m_ParticlePrefab;
    set => this.m_ParticlePrefab = value;
  }

  public Vector3 PositionOffset
  {
    get => this.m_PositionOffset;
    set => this.m_PositionOffset = value;
  }

  public Vector3 RotationOffset
  {
    get => this.m_RotationOffset;
    set => this.m_RotationOffset = value;
  }

  public bool ParentToOrigin
  {
    get => this.m_ParentToOrigin;
    set => this.m_ParentToOrigin = value;
  }

  public override void Initialize(
    GameObject character,
    MagicItem magicItem,
    bool beginAction,
    int index)
  {
    base.Initialize(character, magicItem, beginAction, index);
    this.m_Transform = character.transform;
  }

  public override void Start(Transform origin) => this.Spawn(origin);

  public override void Stop() => this.m_SpawnedTransform = (Transform) null;

  private void Spawn(Transform origin)
  {
    if ((UnityEngine.Object) this.m_ParticlePrefab == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Error: A Particle Prefab must be specified.", (UnityEngine.Object) this.m_MagicItem);
    }
    else
    {
      GameObject gameObject = ObjectPoolBase.Instantiate(this.m_ParticlePrefab, MathUtility.TransformPoint(origin.position, this.m_Transform.rotation, this.m_PositionOffset), origin.rotation * Quaternion.Euler(this.m_RotationOffset), this.m_ParentToOrigin ? origin : (Transform) null);
      this.m_SpawnedTransform = gameObject.transform;
      ParticleSystem cachedComponent = GameObjectExtensions.GetCachedComponent<ParticleSystem>(gameObject);
      if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null)
        Debug.LogError((object) $"Error: A Particle System must be specified on the particle {this.m_ParticlePrefab}.", (UnityEngine.Object) this.m_MagicItem);
      else
        cachedComponent.Clear(true);
    }
  }

  public override void OnChangePerspectives(Transform origin)
  {
    if ((UnityEngine.Object) this.m_SpawnedTransform == (UnityEngine.Object) null || (UnityEngine.Object) this.m_SpawnedTransform.parent == (UnityEngine.Object) origin)
      return;
    Quaternion localRotation = this.m_SpawnedTransform.localRotation;
    Vector3 localScale = this.m_SpawnedTransform.localScale;
    this.m_SpawnedTransform.parent = origin;
    this.m_SpawnedTransform.position = MathUtility.TransformPoint(origin.position, this.m_Transform.rotation, this.m_PositionOffset);
    this.m_SpawnedTransform.localRotation = localRotation;
    this.m_SpawnedTransform.localScale = localScale;
  }
}
