// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.AtModLevelListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Linq;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class AtModLevelListener : InitialCheckListener
{
  protected override bool CheckInitialCondition(out (int, int, int, int, int) pars)
  {
    pars= default;
    int level = this._data.Val1;
    int modID = this._data.Val2;
    if (!GameEntry.Lua.GetItemsByItemType(ItemType.Mod).Any<ItemData>((Func<ItemData, bool>) (itemData => Singleton<ExcelDataLoader>.GetInstance().Get<ItemSht>(itemData.ItemID).LinkID == modID && itemData.LevelLv >= level)))
      return false;
    pars = (this._data.Val1, this._data.Val2, 0, 0, 0);
    return true;
  }
}
