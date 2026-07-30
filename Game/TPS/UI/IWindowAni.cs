// Decompiled with JetBrains decompiler
// Type: TPS.UI.IWindowAni
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
public interface IWindowAni
{
  void PlayOpenAnim(Action cbFun, Action openLogicEndFun = null);

  void PlayCloseAnim(Action endFun, Action closeLogicEndFun = null);

  void StopAnim();
}
