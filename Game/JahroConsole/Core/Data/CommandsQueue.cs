// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.CommandsQueue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Data;

[Serializable]
internal class CommandsQueue
{
  private const int LIMIT = 20;
  [SerializeField]
  private List<string> _commands;
  private int _currentIndex;

  internal int CurrentIndex => this._currentIndex;

  internal CommandsQueue() => this._commands = new List<string>();

  internal void PushCommand(string value)
  {
    if (this._commands.Count > 0)
    {
      string command = this._commands[this._commands.Count - 1];
      if (value == command)
      {
        this._currentIndex = this._commands.Count;
        return;
      }
    }
    this._commands.Add(value);
    if (this._commands.Count > 20)
      this._commands.RemoveAt(0);
    this._currentIndex = this._commands.Count;
  }

  internal string GetUp()
  {
    if (this._commands.Count == 0)
      return "";
    --this._currentIndex;
    if (this._currentIndex < 0)
      this._currentIndex = 0;
    return this._commands[this._currentIndex];
  }

  internal string GetDown()
  {
    if (this._commands.Count == 0)
      return "";
    ++this._currentIndex;
    if (this._currentIndex > this._commands.Count - 1)
      this._currentIndex = this._commands.Count - 1;
    return this._commands[this._currentIndex];
  }

  internal void ResetIndex() => this._currentIndex = this._commands.Count;
}
