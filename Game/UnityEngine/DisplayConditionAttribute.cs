// Decompiled with JetBrains decompiler
// Type: UnityEngine.DisplayConditionAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngineInternal;

#nullable disable
namespace UnityEngine;

public class DisplayConditionAttribute : DisplayConditionBaseAttribute
{
  public object conditionalValue;
  public ConditionType conditionType = ConditionType.Equal;

  public DisplayConditionAttribute(
    string conditionalField,
    object conditionalValue,
    ConditionType conditiontype = ConditionType.Equal,
    DisplayType displayType = DisplayType.Hidden,
    System.Type alternateDrawerType = null)
    : base(conditionalField, displayType, alternateDrawerType)
  {
    this.conditionalValue = conditionalValue;
    this.conditionType = conditiontype;
  }
}
