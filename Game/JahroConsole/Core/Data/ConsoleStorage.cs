// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.ConsoleStorage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Data;

[Serializable]
internal class ConsoleStorage
{
  [SerializeField]
  internal GeneralSettingsData GeneralSettings;
  [SerializeField]
  internal List<GroupData> Groups;
  [SerializeField]
  internal CommandsQueue CommandsQueue;
  [NonSerialized]
  public ProjectSettings ProjectSettings;

  internal ConsoleStorage()
  {
    this.GeneralSettings = new GeneralSettingsData();
    this.CommandsQueue = new CommandsQueue();
  }
}
