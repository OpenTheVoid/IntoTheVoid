// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.HealthPickup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Traits;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public class HealthPickup : ObjectPickup
{
  [Tooltip("The amount of health to replenish.")]
  [SerializeField]
  private float m_HealthAmount = 40f;
  [Tooltip("Should the object be picked up even if the object has full health?")]
  [SerializeField]
  private bool m_AlwaysPickup;

  public float HealthAmount
  {
    get => this.m_HealthAmount;
    set => this.m_HealthAmount = value;
  }

  public bool AlwaysPickup
  {
    get => this.m_AlwaysPickup;
    set => this.m_AlwaysPickup = value;
  }

  public override void TriggerEnter(GameObject other)
  {
    Health cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<Health>(other);
    if (!((Object) cachedParentComponent != (Object) null) || !cachedParentComponent.IsAlive() || !cachedParentComponent.Heal(this.m_HealthAmount) && !this.m_AlwaysPickup)
      return;
    this.ObjectPickedUp(cachedParentComponent.gameObject);
  }
}
