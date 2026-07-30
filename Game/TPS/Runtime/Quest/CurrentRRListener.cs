// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.CurrentRRListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public class CurrentRRListener : InitialCheckListener
{
  protected override bool CheckInitialCondition(out (int, int, int, int, int) pars)
  {
    pars= default;
    if (GameEntry.Lua.GetRRRank() < this._data.Val1)
      return false;
    pars = (this._data.Val1, 0, 0, 0, 0);
    return true;
  }

  public override bool CheckParams(int val1, int val2, int val3, int val4, int val5)
  {
    return this._data.Val1 == 0 || this._data.Val1 <= val1;
  }
}
