// Decompiled with JetBrains decompiler
// Type: AndContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class AndContext : IShortcutContext
{
  private List<IShortcutContext> _contexts;

  public int Priority { get; set; }

  public AndContext(IEnumerable<IShortcutContext> contexts, int priority = 0)
  {
    this._contexts = new List<IShortcutContext>(contexts);
    this.Priority = priority;
  }

  public bool IsContextActive()
  {
    foreach (IShortcutContext context in this._contexts)
    {
      if (!context.IsContextActive())
        return false;
    }
    return true;
  }
}
