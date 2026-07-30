// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.Remover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

public class Remover : MonoBehaviour
{
  [Tooltip("The number of seconds until the object should be placed back in the pool.")]
  [SerializeField]
  protected float m_Lifetime = 5f;
  private GameObject m_GameObject;
  private ScheduledEventBase m_RemoveEvent;

  private void Awake() => this.m_GameObject = this.gameObject;

  private void OnEnable()
  {
    this.m_RemoveEvent = SchedulerBase.Schedule(this.m_Lifetime, new Action(this.Remove));
  }

  public void CancelRemoveEvent()
  {
    if (this.m_RemoveEvent == null)
      return;
    SchedulerBase.Cancel(this.m_RemoveEvent);
    this.m_RemoveEvent = (ScheduledEventBase) null;
  }

  private void OnDisable() => this.CancelRemoveEvent();

  private void Remove()
  {
    ObjectPoolBase.Destroy(this.m_GameObject);
    this.m_RemoveEvent = (ScheduledEventBase) null;
  }
}
