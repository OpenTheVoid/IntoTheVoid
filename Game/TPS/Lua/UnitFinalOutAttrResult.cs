// Decompiled with JetBrains decompiler
// Type: TPS.Lua.UnitFinalOutAttrResult
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPS.Lua;

[LuaCallCSharp(GenFlag.No)]
[CSharpCallLua]
[GCOptimize(OptimizeFlag.Default)]
public struct UnitFinalOutAttrResult
{
  public float charaBase;
  public float weaponBase;
  public float frameBase;
  public float modAdd;
  public float modMult;
  public float finalNum;
  public int attributeKey;
  public float finalNumExceptOther;
  public float otherModAdd;
  public float otherModMult;
}
