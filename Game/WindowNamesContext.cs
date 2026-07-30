// Decompiled with JetBrains decompiler
// Type: WindowNamesContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class WindowNamesContext : IShortcutContext
{
  private HashSet<int> _windowNames;

  public int Priority { get; set; }

  public WindowNamesContext(List<int> windowNames, int priority = 0)
  {
    this._windowNames = new HashSet<int>((IEnumerable<int>) windowNames);
    this.Priority = priority;
  }

  public bool IsContextActive()
  {
    int currentTopWindowId = MonoSingleton<ShortcutManager>.Instance.currentTopWindowID;
    return currentTopWindowId != 0 && this._windowNames.Contains(currentTopWindowId);
  }
}
