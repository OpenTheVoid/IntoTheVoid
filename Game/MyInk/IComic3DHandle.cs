// Decompiled with JetBrains decompiler
// Type: MyInk.IComic3DHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;

#nullable disable
namespace MyInk;

internal interface IComic3DHandle : IReference
{
  void Load(FungusSht fungusSht, Action CallBack);

  void UnLoad(Action CallBack);

  void Show();

  void SetComicCamera(bool enable);
}
