// Decompiled with JetBrains decompiler
// Type: NotContext
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class NotContext : IShortcutContext
{
  private IShortcutContext _context;

  public int Priority { get; set; }

  public NotContext(IShortcutContext context, int priority = 0)
  {
    this._context = context;
    this.Priority = priority;
  }

  public bool IsContextActive()
  {
    IShortcutContext context = this._context;
    return (context != null ? (context.IsContextActive() ? 1 : 0) : 0) == 0;
  }
}
