// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.ParticlePooler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

public class ParticlePooler : MonoBehaviour
{
  private GameObject m_GameObject;
  private ParticleSystem m_ParticleSystem;
  private ScheduledEventBase m_PoolEvent;

  private void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_ParticleSystem = this.GetComponent<ParticleSystem>();
  }

  private void OnEnable()
  {
    ParticleSystem.MainModule main = this.m_ParticleSystem.main;
    this.m_PoolEvent = SchedulerBase.Schedule((main).duration, new Action(this.PoolGameObject));
  }

  private void OnDisable() => SchedulerBase.Cancel(this.m_PoolEvent);

  private void PoolGameObject()
  {
    if (this.m_ParticleSystem.IsAlive(true))
    {
      ParticleSystem.MainModule main = this.m_ParticleSystem.main;
      this.m_PoolEvent = SchedulerBase.Schedule((main).duration, new Action(this.PoolGameObject));
    }
    else
      ObjectPoolBase.Destroy(this.m_GameObject);
  }
}
