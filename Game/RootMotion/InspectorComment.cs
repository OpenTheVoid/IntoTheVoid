// Decompiled with JetBrains decompiler
// Type: RootMotion.InspectorComment
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion;

public class InspectorComment : PropertyAttribute
{
  public string name;
  public string color = "white";

  public InspectorComment(string name)
  {
    this.name = name;
    this.color = "white";
  }

  public InspectorComment(string name, string color)
  {
    this.name = name;
    this.color = color;
  }
}
