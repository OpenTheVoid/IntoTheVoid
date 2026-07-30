// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.DefaultObjectDetection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class DefaultObjectDetection : Attribute
{
  private DetectObjectAbilityBase.ObjectDetectionMode m_Value;

  public DetectObjectAbilityBase.ObjectDetectionMode Value => this.m_Value;

  public DefaultObjectDetection(DetectObjectAbilityBase.ObjectDetectionMode value)
  {
    this.m_Value = value;
  }
}
