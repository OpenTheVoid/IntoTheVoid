// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.GroupData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Registry;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Data;

[Serializable]
internal struct GroupData
{
  [SerializeField]
  internal string Name;
  [SerializeField]
  internal bool Foldout;
  [SerializeField]
  internal List<CommandEntryData> CommandEntries;

  internal static GroupData Extract(SimpleGroup group)
  {
    GroupData groupData = new GroupData();
    groupData.Name = group.Name;
    groupData.Foldout = group.Foldout;
    List<CommandEntryData> commandEntryDataList = new List<CommandEntryData>();
    foreach (ConsoleCommandEntry entry in group.Entries)
    {
      CommandEntryData data = CommandEntryData.ExtractData(entry);
      commandEntryDataList.Add(data);
    }
    groupData.CommandEntries = commandEntryDataList;
    return groupData;
  }

  internal static GroupData ExtractFavoritesGroup(FavoritesGroup group)
  {
    return new GroupData()
    {
      Name = group.Name,
      Foldout = group.Foldout
    };
  }

  internal static void ApplyData(GroupData data, SimpleGroup group)
  {
    if (group == null)
      return;
    group.Foldout = data.Foldout;
    foreach (CommandEntryData commandEntry in data.CommandEntries)
    {
      CommandEntryData entryData = commandEntry;
      ConsoleCommandEntry entry = group.Entries.Where<ConsoleCommandEntry>((Func<ConsoleCommandEntry, bool>) (e => e.SimpleName == entryData.SimpleName)).FirstOrDefault<ConsoleCommandEntry>();
      if (entry != null)
        CommandEntryData.ApplyData(entryData, entry);
    }
  }
}
