// Decompiled with JetBrains decompiler
// Type: GameStateContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
public class GameStateContext : IShortcutContext
{
  private Func<bool> _stateCheckFunc;

  public int Priority { get; set; }

  public GameStateContext(Func<bool> stateCheckFunc, int priority = 0)
  {
    this._stateCheckFunc = stateCheckFunc;
    this.Priority = priority;
  }

  public bool IsContextActive()
  {
    Func<bool> stateCheckFunc = this._stateCheckFunc;
    return stateCheckFunc != null && stateCheckFunc();
  }
}
