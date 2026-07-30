// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.DefaultInputName
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class DefaultInputName : Attribute
{
  private string m_InputName;
  private int m_Index;

  public string InputName => this.m_InputName;

  public int Index => this.m_Index;

  public DefaultInputName(string inputName) => this.m_InputName = inputName;

  public DefaultInputName(string inputName, int index)
  {
    this.m_InputName = inputName;
    this.m_Index = index;
  }
}
