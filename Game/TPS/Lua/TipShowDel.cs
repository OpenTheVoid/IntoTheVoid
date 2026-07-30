// Decompiled with JetBrains decompiler
// Type: TPS.Lua.TipShowDel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLua;

#nullable disable
namespace TPS.Lua;

[CSharpCallLua]
public delegate void TipShowDel(
  TipType tipType,
  int titleID,
  string des,
  Action confirmAct,
  Action cancleAct,
  bool awakePos,
  params string[] args);
