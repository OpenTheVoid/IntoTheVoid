// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.DefaultStartType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class DefaultStartType : Attribute
{
  private Ability.AbilityStartType m_StartType;

  public Ability.AbilityStartType StartType => this.m_StartType;

  public DefaultStartType(Ability.AbilityStartType startType) => this.m_StartType = startType;
}
