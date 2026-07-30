// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.SpawnParticle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Utility;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

public class SpawnParticle : ImpactAction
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
  [Tooltip("Should the particle be parented to the object that was hit by the cast?")]
  [SerializeField]
  protected bool m_ParentToImpactedObject;
  private Dictionary<uint, ParticleSystem> m_CastIDParticleMap = new Dictionary<uint, ParticleSystem>();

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

  public bool ParentToImpactedObject
  {
    get => this.m_ParentToImpactedObject;
    set => this.m_ParentToImpactedObject = value;
  }

  protected override void ImpactInternal(
    uint castID,
    GameObject source,
    GameObject target,
    RaycastHit hit)
  {
    if ((Object) this.m_ParticlePrefab == (Object) null)
    {
      Debug.LogError((object) "Error: A Particle Prefab must be specified.", (Object) this.m_MagicItem);
    }
    else
    {
      Quaternion rotation = Quaternion.LookRotation(hit.normal) * Quaternion.Euler(this.m_RotationOffset);
      Vector3 vector3 = MathUtility.TransformPoint(hit.point, rotation, this.m_PositionOffset);
      ParticleSystem particleSystem;
      if (this.m_CastIDParticleMap.TryGetValue(castID, out particleSystem))
      {
        ((Component) particleSystem).transform.position = vector3;
        ((Component) particleSystem).transform.rotation = rotation;
      }
      else
      {
        ParticleSystem cachedComponent = GameObjectExtensions.GetCachedComponent<ParticleSystem>(ObjectPoolBase.Instantiate(this.m_ParticlePrefab, vector3, rotation, this.m_ParentToImpactedObject ? target.transform : (Transform) null));
        if ((Object) cachedComponent == (Object) null)
        {
          Debug.LogError((object) $"Error: A Particle System must be specified on the particle {this.m_ParticlePrefab}.", (Object) this.m_MagicItem);
        }
        else
        {
          cachedComponent.Clear(true);
          this.m_CastIDParticleMap.Add(castID, cachedComponent);
        }
      }
    }
  }

  public override void Reset(uint castID)
  {
    base.Reset(castID);
    ParticleSystem particleSystem;
    if (!this.m_CastIDParticleMap.TryGetValue(castID, out particleSystem))
      return;
    particleSystem.Stop(true, (ParticleSystemStopBehavior) 1);
  }
}
