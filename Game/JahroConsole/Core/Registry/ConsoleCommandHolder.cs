// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Registry.ConsoleCommandHolder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

#nullable disable
namespace JahroConsole.Core.Registry;

internal class ConsoleCommandHolder
{
  private List<SimpleGroup> _groups;
  private RecentGroup _recentGroup;
  private FavoritesGroup _favoritesGroup;

  internal List<SimpleGroup> Groups => this._groups;

  internal ConsoleCommandHolder()
  {
    this._groups = new List<SimpleGroup>();
    this._recentGroup = new RecentGroup();
    this._groups.Add((SimpleGroup) this._recentGroup);
    this._favoritesGroup = new FavoritesGroup();
    this._groups.Add((SimpleGroup) this._favoritesGroup);
    this._groups.Add((SimpleGroup) new DefaultGroup());
  }

  internal void AddCommandMethod(JahroCommandAttribute attribute, MethodInfo methodInfo)
  {
    ConsoleCommandEntry commandEntry = new ConsoleCommandEntry(attribute);
    SimpleGroup simpleGroup = this.GetGroup(attribute.GroupName) ?? this.CreateNewGroup(attribute.GroupName);
    commandEntry.SetMethodInfo(methodInfo);
    commandEntry.FavoritesStateChanged += (Action<bool>) (state => this.OnCommandFavoritesChanged(commandEntry, state));
    commandEntry.OnExecuted += (Action) (() => this.OnCommandExecuted(commandEntry));
    simpleGroup.AddCommandEntry(commandEntry);
    if (simpleGroup.HasDublicate(commandEntry))
      Jahro.LogWarning(string.Format(MessagesResource.LogCommandNameHasDublicate, (object) commandEntry.Name));
    if (!commandEntry.Name.Contains(' '))
      return;
    Jahro.LogWarning(string.Format(MessagesResource.LogCommandNameHasSpacing, (object) commandEntry.Name));
  }

  internal List<ConsoleCommandEntry> GetCommandEntries(string name, string[] args)
  {
    List<ConsoleCommandEntry> commandEntries1 = new List<ConsoleCommandEntry>();
    foreach (SimpleGroup group in this._groups)
    {
      IEnumerable<ConsoleCommandEntry> commandEntries2 = group.GetCommandEntries(name, args);
      if (commandEntries2 != null)
        commandEntries1.AddRange(commandEntries2);
    }
    return commandEntries1;
  }

  internal List<ConsoleCommandEntry> GetPossibleCommandsNames(string name)
  {
    string lower = name.ToLower();
    List<ConsoleCommandEntry> possibleCommandsNames = new List<ConsoleCommandEntry>();
    foreach (SimpleGroup group in this._groups)
    {
      switch (group)
      {
        case RecentGroup _:
        case FavoritesGroup _:
          continue;
        default:
          List<ConsoleCommandEntry> entries = group.Entries;
          if (entries != null)
          {
            using (List<ConsoleCommandEntry>.Enumerator enumerator = entries.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                ConsoleCommandEntry current = enumerator.Current;
                if (current.Name.ToLower().IndexOf(lower) != -1)
                  possibleCommandsNames.Add(current);
              }
              continue;
            }
          }
          continue;
      }
    }
    return possibleCommandsNames;
  }

  internal List<string> GetCommandsNames()
  {
    List<string> commandsNames = new List<string>();
    foreach (SimpleGroup group in this._groups)
    {
      switch (group)
      {
        case RecentGroup _:
        case FavoritesGroup _:
          continue;
        default:
          List<ConsoleCommandEntry> entries = group.Entries;
          if (entries != null)
          {
            using (List<ConsoleCommandEntry>.Enumerator enumerator = entries.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                ConsoleCommandEntry current = enumerator.Current;
                commandsNames.Add(current.Name);
              }
              continue;
            }
          }
          continue;
      }
    }
    return commandsNames;
  }

  internal void Initialize(ConsoleStorage storage)
  {
    ConsoleStorageController.Instance.OnStorageSave += new Action<ConsoleStorage>(this.OnStateSave);
    this.LoadState(storage);
  }

  private SimpleGroup CreateNewGroup(string groupName)
  {
    SimpleGroup newGroup = new SimpleGroup(groupName);
    this._groups.Add(newGroup);
    return newGroup;
  }

  private SimpleGroup GetGroup(string name)
  {
    return string.IsNullOrEmpty(name) ? this._groups.Where<SimpleGroup>((Func<SimpleGroup, bool>) (g => g is DefaultGroup)).First<SimpleGroup>() : this._groups.Where<SimpleGroup>((Func<SimpleGroup, bool>) (g => g.Name == name)).FirstOrDefault<SimpleGroup>();
  }

  private void LoadState(ConsoleStorage storage)
  {
    if (storage.Groups == null)
      return;
    foreach (GroupData group1 in storage.Groups)
    {
      GroupData groupData = group1;
      SimpleGroup group2 = this._groups.Where<SimpleGroup>((Func<SimpleGroup, bool>) (g => g.Name == groupData.Name)).FirstOrDefault<SimpleGroup>();
      switch (group2)
      {
        case RecentGroup _:
          foreach (CommandEntryData commandEntry in groupData.CommandEntries)
          {
            CommandEntryData entryData = commandEntry;
            ConsoleCommandEntry consoleCommandEntry = this._groups.SelectMany<SimpleGroup, ConsoleCommandEntry>((Func<SimpleGroup, IEnumerable<ConsoleCommandEntry>>) (g => (IEnumerable<ConsoleCommandEntry>) g.Entries)).Where<ConsoleCommandEntry>((Func<ConsoleCommandEntry, bool>) (e => e.SimpleName == entryData.SimpleName)).FirstOrDefault<ConsoleCommandEntry>();
            if (consoleCommandEntry != null)
              group2.Entries.Add(consoleCommandEntry);
          }
          GroupData.ApplyData(groupData, group2);
          continue;
        case FavoritesGroup _:
          group2.Foldout = groupData.Foldout;
          continue;
        default:
          GroupData.ApplyData(groupData, group2);
          continue;
      }
    }
  }

  private void OnCommandFavoritesChanged(ConsoleCommandEntry entry, bool favorite)
  {
    this._favoritesGroup.CommandFavoriteChanged(entry, favorite);
  }

  private void OnCommandExecuted(ConsoleCommandEntry entry)
  {
    this._recentGroup.CommandExecuted(entry);
  }

  private void OnStateSave(ConsoleStorage storage)
  {
    storage.Groups = new List<GroupData>();
    foreach (SimpleGroup group in this._groups)
    {
      GroupData groupData = !(group is FavoritesGroup) ? GroupData.Extract(group) : GroupData.ExtractFavoritesGroup(group as FavoritesGroup);
      storage.Groups.Add(groupData);
    }
  }
}
