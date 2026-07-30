// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Camera.ViewTypes.RecommendedMovementType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Opsive.UltimateCharacterController.Camera.ViewTypes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class RecommendedMovementType : Attribute
{
  private Type m_Type;

  public Type Type => this.m_Type;

  public RecommendedMovementType(Type type) => this.m_Type = type;
}
