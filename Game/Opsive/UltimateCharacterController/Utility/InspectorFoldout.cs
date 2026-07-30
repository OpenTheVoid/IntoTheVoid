// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.InspectorFoldout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class InspectorFoldout : Attribute
{
  private string m_Title;

  public string Title => this.m_Title;

  public InspectorFoldout(string title) => this.m_Title = title;
}
