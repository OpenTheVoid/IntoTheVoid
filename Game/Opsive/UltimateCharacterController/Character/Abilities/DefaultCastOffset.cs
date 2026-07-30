// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.DefaultCastOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class DefaultCastOffset : Attribute
{
  private Vector3 m_Value;

  public Vector3 Value => this.m_Value;

  public DefaultCastOffset(float x, float y, float z) => this.m_Value = new Vector3(x, y, z);
}
