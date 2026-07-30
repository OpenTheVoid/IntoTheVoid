// Decompiled with JetBrains decompiler
// Type: MyInk.IDialogue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;

#nullable disable
namespace MyInk;

internal interface IDialogue : IReference
{
  void EnterDialogue(FungusSht fungusSht, Action callback = null, params object[] userData);

  void Exit();
}
