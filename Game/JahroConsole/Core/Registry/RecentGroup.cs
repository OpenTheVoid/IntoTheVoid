// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Registry.RecentGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace JahroConsole.Core.Registry;

internal class RecentGroup : SimpleGroup
{
  internal const int RECENT_LIMIT = 10;

  internal RecentGroup()
    : base("Recent")
  {
    this.Foldout = true;
    this.LIFO = true;
  }

  internal void CommandExecuted(ConsoleCommandEntry entry)
  {
    if (this.Entries.Contains(entry))
      this.Entries.Remove(entry);
    this.AddCommandEntry(entry);
    if (this._entries.Count <= 10)
      return;
    this._entries.RemoveAt(0);
  }
}
