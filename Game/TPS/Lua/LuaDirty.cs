// Decompiled with JetBrains decompiler
// Type: TPS.Lua.LuaDirty
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPS.Lua;

[Flags]
[LuaCallCSharp(GenFlag.No)]
public enum LuaDirty
{
  None = 0,
  Hp = 1,
  Mp = 4,
  Shield = 8,
  Buff = 16, // 0x00000010
  Falter = 32, // 0x00000020
  Ammo = 64, // 0x00000040
}
