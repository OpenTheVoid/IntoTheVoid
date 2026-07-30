// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.WindowOnStackTopListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Quest;

public class WindowOnStackTopListener : InitialCheckListener
{
  protected override bool CheckInitialCondition(out (int, int, int, int, int) pars)
  {
    pars= default;
    Transform visibleWindowExceptWin = GameEntry.Lua.GetStackVisibleWindowExceptWin();
    WindowPrefabSht windowPrefabSht = Singleton<ExcelDataLoader>.GetInstance().Get<WindowPrefabSht>(this._data.Val1);
    if (!(bool) (Object) visibleWindowExceptWin || !(visibleWindowExceptWin.name == windowPrefabSht.Name))
      return false;
    pars = (windowPrefabSht.ID, 0, 0, 0, 0);
    return true;
  }
}
