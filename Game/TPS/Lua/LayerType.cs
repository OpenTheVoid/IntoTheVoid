// Decompiled with JetBrains decompiler
// Type: TPS.Lua.LayerType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPS.Lua;

[LuaCallCSharp(GenFlag.No)]
public enum LayerType
{
  Fixed = 1,
  Normal = 2,
  TopBar = 3,
  Upper = 4,
  PopUp = 5,
  D3 = 6,
  D3Upper = 7,
}
