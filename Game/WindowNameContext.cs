// Decompiled with JetBrains decompiler
// Type: WindowNameContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class WindowNameContext : IShortcutContext
{
  private int _winID;

  public int Priority { get; set; }

  public WindowNameContext(int winID, int priority = 0)
  {
    this._winID = winID;
    this.Priority = priority;
  }

  public bool IsContextActive()
  {
    if (this._winID == LuaWindowConfig.SoftTutorialWindow)
      return GameEntry.Lua.WindowIsOpen(this._winID);
    int currentTopWindowId = MonoSingleton<ShortcutManager>.Instance.currentTopWindowID;
    return currentTopWindowId != 0 && currentTopWindowId == this._winID;
  }
}
