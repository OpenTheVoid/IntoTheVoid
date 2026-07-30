// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Registry.SimpleGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace JahroConsole.Core.Registry;

internal class SimpleGroup
{
  protected List<ConsoleCommandEntry> _entries;
  internal Action OnEntriesChanged = (Action) (() => { });

  internal string Name { get; private set; }

  internal bool Foldout { get; set; }

  internal bool LIFO { get; set; }

  internal List<ConsoleCommandEntry> Entries => this._entries;

  internal SimpleGroup(string name)
  {
    this.Name = name;
    this._entries = new List<ConsoleCommandEntry>();
    this.Foldout = true;
  }

  internal IEnumerable<ConsoleCommandEntry> GetCommandEntries(string name, string[] args)
  {
    return this._entries.Where<ConsoleCommandEntry>((Func<ConsoleCommandEntry, bool>) (e => e.Name == name));
  }

  internal string[] GetCommandsNames()
  {
    return this._entries.Select<ConsoleCommandEntry, string>((Func<ConsoleCommandEntry, string>) (e => e.Name)).ToArray<string>();
  }

  internal void AddCommandEntry(ConsoleCommandEntry entry)
  {
    this._entries.Add(entry);
    this.OnEntriesChanged();
  }

  internal void RemoveCommandEntry(ConsoleCommandEntry entry)
  {
    this._entries.Remove(entry);
    this.OnEntriesChanged();
  }

  internal bool HasDublicate(ConsoleCommandEntry entry)
  {
    return this._entries.Where<ConsoleCommandEntry>((Func<ConsoleCommandEntry, bool>) (e => e.Name == entry.Name && e.MethodInfo.Name != entry.MethodInfo.Name)).Count<ConsoleCommandEntry>() > 0;
  }
}
