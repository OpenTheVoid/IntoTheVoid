// Decompiled with JetBrains decompiler
// Type: BattleStateContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
public class BattleStateContext : IShortcutContext
{
  private Func<bool> _isInBattleFunc;

  public int Priority { get; set; }

  public BattleStateContext(Func<bool> isInBattleFunc, int priority = 0)
  {
    this._isInBattleFunc = isInBattleFunc;
    this.Priority = priority;
  }

  public bool IsContextActive()
  {
    Func<bool> isInBattleFunc = this._isInBattleFunc;
    return isInBattleFunc != null && isInBattleFunc();
  }
}
