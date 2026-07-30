// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.ItemLevelCheckListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public class ItemLevelCheckListener : InitialCheckListener
{
  protected override bool CheckInitialCondition(out (int, int, int, int, int) pars)
  {
    pars= default;
    if (GameEntry.Lua.GetItemMaxReachLevel(this._data.Val1) < this._data.Val2)
      return false;
    pars = (this._data.Val1, this._data.Val2, 0, 0, 0);
    return true;
  }
}
