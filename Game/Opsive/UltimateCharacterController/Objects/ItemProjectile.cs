// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ItemProjectile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using RootMotion;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class ItemProjectile : TrajectoryObject
{
  protected override void Awake()
  {
  }

  public void OnTriggerEnter(Collider other)
  {
    if ((Object) this == (Object) null || (Object) this.gameObject == (Object) null || (Object) other == (Object) null || (Object) other.gameObject == (Object) null || (Object) other.transform == (Object) null || !LayerMaskExtensions.Contains(this.m_ImpactLayers, other.gameObject.layer))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SelfObject>((object) this.gameObject, "OnCharacterEnter", TPS.RunTime.Singleton<CharacterManager>.instance.CharacterObj);
  }

  public void OnTriggerExit(Collider other)
  {
    if (!LayerMaskExtensions.Contains(this.m_ImpactLayers, other.gameObject.layer))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<SelfObject>((object) this.gameObject, "OnCharacterExit", TPS.RunTime.Singleton<CharacterManager>.instance.CharacterObj);
  }

  protected override void OnCollision(RaycastHit? hit)
  {
  }
}
