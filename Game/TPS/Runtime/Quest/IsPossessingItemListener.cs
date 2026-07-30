// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.IsPossessingItemListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public class IsPossessingItemListener : InitialCheckListener
{
  protected override bool CheckInitialCondition(out (int, int, int, int, int) pars)
  {
    pars= default;
    int num = GameEntry.Lua.GetBagItemCount(this._data.Val2) >= 1 ? 1 : 0;
    if (this._data.Val1 != num)
      return false;
    pars = (num, this._data.Val2, 0, 0, 0);
    return true;
  }
}
