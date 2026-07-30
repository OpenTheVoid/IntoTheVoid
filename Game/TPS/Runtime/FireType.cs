// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FireType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPS.RunTime;

[LuaCallCSharp(GenFlag.No)]
public enum FireType
{
  AutoFire = 1,
  FixedFire = 2,
  BothFire = 3,
  Fire4 = 4,
  Fire6 = 5,
  Count = 6,
}
