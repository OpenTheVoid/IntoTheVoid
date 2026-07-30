// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.DefaultStopType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class DefaultStopType : Attribute
{
  private Ability.AbilityStopType m_StopType;

  public Ability.AbilityStopType StopType => this.m_StopType;

  public DefaultStopType(Ability.AbilityStopType stopType) => this.m_StopType = stopType;
}
