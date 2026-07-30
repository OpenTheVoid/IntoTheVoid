// Decompiled with JetBrains decompiler
// Type: UnityEngineInternal.DisplayConditionBaseAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace UnityEngineInternal;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public abstract class DisplayConditionBaseAttribute : PropertyAttribute
{
  public string conditionalMember = string.Empty;
  public DisplayType displayType = DisplayType.Hidden;

  protected DisplayConditionBaseAttribute(
    string conditionalMember,
    DisplayType displayType,
    System.Type alternateDrawerType = null)
  {
    this.conditionalMember = conditionalMember;
    this.displayType = displayType;
  }
}
