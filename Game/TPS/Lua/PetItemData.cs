// Decompiled with JetBrains decompiler
// Type: TPS.Lua.PetItemData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using XLua;

#nullable disable
namespace TPS.Lua;

[CSharpCallLua]
[LuaCallCSharp(GenFlag.No)]
public class PetItemData : ItemData
{
  public int PetID;
  public int EggID;
  public bool Light;
  public float Scale;
  public float Figure;
  public List<int> Gene;

  public override void CopyData(ItemData newData)
  {
    base.CopyData(newData);
    if (!(newData is PetItemData petItemData))
      return;
    petItemData.PetID = this.PetID;
    petItemData.EggID = this.EggID;
    petItemData.Light = this.Light;
    petItemData.Scale = this.Scale;
    petItemData.Figure = this.Figure;
    petItemData.Gene = this.Gene;
  }
}
