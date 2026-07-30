// Decompiled with JetBrains decompiler
// Type: EasyExcel.EnumLabelAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace EasyExcel;

[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
public class EnumLabelAttribute : Attribute
{
  private int[] order = new int[0];
  public readonly string label;

  public EnumLabelAttribute(string label) => this.label = label;

  public EnumLabelAttribute(string label, params int[] order)
  {
    this.label = label;
    this.order = order;
  }
}
