// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ConsoleVisualCommand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Registry;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class ConsoleVisualCommand : MonoBehaviour
{
  private Text _nameText;
  public Action OnClickedAction = (Action) (() => { });

  internal ConsoleCommandEntry CommandEntry { get; private set; }

  internal void Init(ConsoleCommandEntry commandEntry)
  {
    this.CommandEntry = commandEntry;
    this._nameText = this.GetComponentInChildren<Text>();
    this.SetName(this.CommandEntry.Name);
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClicked));
  }

  private void OnClicked() => this.OnClickedAction();

  private void SetName(string name) => this._nameText.text = name;
}
