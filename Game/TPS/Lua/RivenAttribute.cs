// Decompiled with JetBrains decompiler
// Type: TPS.Lua.RivenAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPS.Lua;

[CSharpCallLua]
[GCOptimize(OptimizeFlag.Default)]
public struct RivenAttribute
{
  public int AttrIconID;
  public float AttrValue;
  public int RivenModLv;
}
