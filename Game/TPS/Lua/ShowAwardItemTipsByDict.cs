// Decompiled with JetBrains decompiler
// Type: TPS.Lua.ShowAwardItemTipsByDict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using XLua;

#nullable disable
namespace TPS.Lua;

[CSharpCallLua]
public delegate void ShowAwardItemTipsByDict(Dictionary<int, int> itemDict);
