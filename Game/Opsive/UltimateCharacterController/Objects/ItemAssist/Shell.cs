// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemAssist.Shell
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.ItemAssist;

[RequireComponent(typeof (Rigidbody))]
public class Shell : TrajectoryObject
{
  [Tooltip("Time to live in seconds before the shell is removed.")]
  [SerializeField]
  protected float m_Lifespan = 10f;
  [Tooltip("Chance of shell not being removed after settling on the ground.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_Persistence = 1f;
  private float m_RemoveTime;
  private Vector3 m_StartScale;

  protected override void Awake()
  {
    base.Awake();
    this.m_StartScale = this.transform.localScale;
    Rigidbody component = this.GetComponent<Rigidbody>();
    component.mass = this.m_Mass;
    component.isKinematic = true;
    component.constraints = RigidbodyConstraints.FreezeAll;
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.m_RemoveTime = Time.time + this.m_Lifespan;
    this.m_Transform.localScale = this.m_StartScale;
    if (!((Object) this.m_Collider != (Object) null))
      return;
    this.m_Collider.enabled = true;
  }

  protected override void FixedUpdate()
  {
    base.FixedUpdate();
    if ((double) Time.time <= (double) this.m_RemoveTime)
      return;
    this.m_Transform.localScale = Vector3.Lerp(this.m_Transform.localScale, Vector3.zero, TimeUtility.FramerateDeltaTime * 0.2f);
    if ((double) Time.time <= (double) this.m_RemoveTime + 0.5)
      return;
    ObjectPoolBase.Destroy(this.m_GameObject);
  }

  protected override void OnCollision(RaycastHit? hit)
  {
    base.OnCollision(hit);
    if ((double) this.m_Velocity.sqrMagnitude > 4.0)
    {
      this.AddTorque(Random.rotation.eulerAngles * 0.15f * ((double) Random.value > 0.5 ? 1f : -1f));
    }
    else
    {
      if ((double) Random.value <= (double) this.m_Persistence)
        return;
      this.m_RemoveTime = Time.time + 0.5f;
    }
  }
}
