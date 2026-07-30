// Decompiled with JetBrains decompiler
// Type: EasyExcel.EECommentAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace EasyExcel;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class EECommentAttribute : Attribute
{
  private readonly string contentEN;
  private readonly string contentCN;

  public string content => EESettings.Current.Lang != EELang.CN ? this.contentEN : this.contentCN;

  public EECommentAttribute(string textEN, string textCN)
  {
    this.contentEN = textEN;
    this.contentCN = textCN;
  }
}
