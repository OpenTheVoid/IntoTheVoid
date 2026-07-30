// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemAssist.MagicProjectile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Items.Actions;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.ItemAssist;

public class MagicProjectile : TrajectoryObject
{
  [Tooltip("Should the projectile be destroyed when there's a collision?")]
  [SerializeField]
  protected bool m_DestroyOnCollision;
  [Tooltip("Should the projectile be destroyed after the particle has stopped emitting?")]
  [SerializeField]
  protected bool m_WaitForParticleStop;
  protected MagicItem m_MagicItem;
  protected uint m_CastID;
  protected bool isTrigger;

  public bool DestroyOnCollision
  {
    get => this.m_DestroyOnCollision;
    set => this.m_DestroyOnCollision = value;
  }

  public bool WaitForParticleStop
  {
    get => this.m_WaitForParticleStop;
    set => this.m_WaitForParticleStop = value;
  }

  public void Initialize(
    Vector3 velocity,
    Vector3 torque,
    GameObject originator,
    MagicItem magicItem,
    uint castID)
  {
    this.isTrigger = false;
    this.Initialize(velocity, torque, originator);
  }

  protected override void OnCollision(RaycastHit? hit)
  {
    base.OnCollision(hit);
    if (!hit.HasValue || !this.m_DestroyOnCollision)
      return;
    bool flag = !this.m_WaitForParticleStop;
    if (!flag)
    {
      ParticleSystem cachedComponent = GameObjectExtensions.GetCachedComponent<ParticleSystem>(this.m_GameObject);
      if ((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null)
      {
        cachedComponent.Stop(true, (ParticleSystemStopBehavior) 1);
        ParticleSystem.MainModule main = cachedComponent.main;
        SchedulerBase.Schedule((main).duration, new Action(this.ReturnToObjectPool));
        flag = false;
      }
    }
    if (flag)
      this.ReturnToObjectPool();
    else
      this.Stop();
  }

  private void ReturnToObjectPool() => ObjectPoolBase.Destroy(this.m_GameObject);
}
