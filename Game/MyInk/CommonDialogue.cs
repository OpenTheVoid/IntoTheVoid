// Decompiled with JetBrains decompiler
// Type: MyInk.CommonDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;

#nullable disable
namespace MyInk;

public abstract class CommonDialogue : NormalDialogue
{
  public override void EnterDialogue(
    FungusSht fungusSht,
    Action callback = null,
    params object[] userData)
  {
    base.EnterDialogue(fungusSht, callback, Array.Empty<object>());
    this.InternalEnterDialogue();
  }
}
