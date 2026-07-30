// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.TooltipAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class TooltipAttribute : Attribute
{
  public readonly string mTooltip;

  public string Tooltip => this.mTooltip;

  public TooltipAttribute(string tooltip) => this.mTooltip = tooltip;
}
