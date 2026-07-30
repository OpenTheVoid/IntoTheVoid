// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.StateSystem.AddState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Opsive.UltimateCharacterController.StateSystem;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class AddState : Attribute
{
  private string m_Name;
  private string m_PresetGUID;

  public string Name => this.m_Name;

  public string PresetGUID => this.m_PresetGUID;

  public AddState(string name, string presetGUID)
  {
    this.m_Name = name;
    this.m_PresetGUID = presetGUID;
  }
}
