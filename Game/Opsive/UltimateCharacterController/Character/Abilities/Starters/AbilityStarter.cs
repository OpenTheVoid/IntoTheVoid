// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Starters.AbilityStarter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Input;
using System;
using UnityEngine.Scripting;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Starters;

[Preserve]
[Serializable]
public abstract class AbilityStarter
{
  protected Ability m_Ability;

  public virtual void Initialize(Ability ability) => this.m_Ability = ability;

  public abstract bool CanInputStartAbility(PlayerInput playerInput);

  public virtual void AbilityStarted()
  {
  }

  public virtual void AbilityStopped()
  {
  }

  public virtual void OnDestroy()
  {
  }
}
