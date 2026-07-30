// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemAssist.MagicParticle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Items.Actions;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.ItemAssist;

public class MagicParticle : MonoBehaviour
{
  [Tooltip("Can the particle collide with the originator?")]
  [SerializeField]
  protected bool m_CanCollideWithOriginator;
  private GameObject m_GameObject;
  private Transform m_Transform;
  private MagicItem m_MagicItem;
  private uint m_CastID;

  private void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    ParticleSystem component = this.GetComponent<ParticleSystem>();
    if ((Object) component == (Object) null)
    {
      Debug.LogError((object) $"Error: The MagicProjectile {this.m_GameObject.name} does not have a ParticleSystem attached.");
    }
    else
    {
      ParticleSystem.CollisionModule collision = component.collision;
      if (!(collision).enabled)
      {
        Debug.LogError((object) $"Error: The collision module on the MagicProjectile {this.m_GameObject.name} is disabled. This should be enabled in order to receive collision events.");
      }
      else
      {
        collision = component.collision;
        if ((collision).sendCollisionMessages)
          return;
        Debug.LogError((object) $"Error: Send Collision Messages on the the MagicProjectile {this.m_GameObject.name} is disabled. This should be enabled in order to receive collision events.");
      }
    }
  }

  public void Initialize(MagicItem magicItem, uint castID)
  {
    this.m_MagicItem = magicItem;
    this.m_CastID = castID;
  }

  public void OnParticleCollision(GameObject other)
  {
    if ((Object) this.m_Transform == (Object) null)
      return;
    if (!this.m_CanCollideWithOriginator)
    {
      UltimateCharacterLocomotion cachedComponent = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(other);
      if ((Object) cachedComponent != (Object) null && (Object) this.m_MagicItem.Character == (Object) cachedComponent.gameObject)
        return;
    }
    Collider[] cachedComponents = GameObjectExtensions.GetCachedComponents<Collider>(other);
    if (cachedComponents == null)
      return;
    for (int index = 0; index < cachedComponents.Length; ++index)
    {
      if (!cachedComponents[index].isTrigger)
      {
        Vector3 vector3_1 = cachedComponents[index] is BoxCollider || cachedComponents[index] is SphereCollider || cachedComponents[index] is CapsuleCollider || cachedComponents[index] is MeshCollider && (cachedComponents[index] as MeshCollider).convex ? cachedComponents[index].ClosestPoint(this.m_Transform.position) : this.m_Transform.position;
        Vector3 vector3_2 = other.transform.position - vector3_1;
        RaycastHit hitInfo;
        if (Physics.Raycast(vector3_1 - vector3_2.normalized * 0.1f, vector3_2.normalized, out hitInfo, vector3_2.magnitude + 0.1f, 1 << other.layer))
        {
          this.m_MagicItem.PerformImpact(this.m_CastID, this.m_GameObject, other, hitInfo);
          break;
        }
      }
    }
  }

  private void OnDisable()
  {
    if (!((Object) this.m_MagicItem != (Object) null) || this.m_MagicItem.ImpactActions == null)
      return;
    for (int index = 0; index < this.m_MagicItem.ImpactActions.Length; ++index)
      this.m_MagicItem.ImpactActions[index].Reset(this.m_CastID);
  }
}
