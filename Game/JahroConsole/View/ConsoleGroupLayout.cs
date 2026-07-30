// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ConsoleGroupLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Registry;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class ConsoleGroupLayout : MonoBehaviour
{
  public RectTransform ContentTransform;
  public Image FoldoutImageOn;
  public Image FoldoutImageOff;
  private Toggle _foldoutToggle;
  private Text _groupName;
  private Dictionary<ConsoleCommandEntry, ConsoleVisualCommand> _visualCommands;
  private GameObject _visualEntryPrefab;
  private ConsoleVisualView _visualView;

  internal SimpleGroup Group { get; private set; }

  internal void Init(SimpleGroup group, GameObject visualEntryPrefab, ConsoleVisualView visualView)
  {
    this.Group = group;
    this._visualView = visualView;
    this._visualEntryPrefab = visualEntryPrefab;
    this._groupName = this.GetComponentInChildren<Text>();
    this._groupName.text = this.Group.Name;
    this._foldoutToggle = this.GetComponentInChildren<Toggle>();
    this._foldoutToggle.SetIsOnWithoutNotify(group.Foldout);
    this._foldoutToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnFoldoutStateChanged));
    this.OnFoldoutStateChanged(group.Foldout);
    this.Group.OnEntriesChanged += new Action(this.OnEntriesChanged);
    this._visualCommands = new Dictionary<ConsoleCommandEntry, ConsoleVisualCommand>();
    foreach (ConsoleCommandEntry entry in group.Entries)
    {
      if (!this._visualCommands.ContainsKey(entry))
        this._visualCommands.Add(entry, this.CreateVisualEntry(entry, visualEntryPrefab));
    }
  }

  private void OnFoldoutStateChanged(bool state)
  {
    this.Group.Foldout = state;
    this.FoldoutImageOn.gameObject.CustomActive(state);
    this.FoldoutImageOff.gameObject.CustomActive(!state);
    this.ContentTransform.gameObject.CustomActive(state);
  }

  private void OnEntriesChanged()
  {
    foreach (ConsoleCommandEntry entry in this.Group.Entries)
    {
      if (!this._visualCommands.ContainsKey(entry))
        this._visualCommands.Add(entry, this.CreateVisualEntry(entry, this._visualEntryPrefab));
    }
    List<ConsoleCommandEntry> consoleCommandEntryList = new List<ConsoleCommandEntry>();
    foreach (ConsoleCommandEntry key in this._visualCommands.Keys)
    {
      if (!this.Group.Entries.Contains(key))
      {
        this.RemoveEntry(key);
        consoleCommandEntryList.Add(key);
      }
    }
    if (this._visualView.ParamsModalView.IsOpen() && consoleCommandEntryList.Contains(this._visualView.ParamsModalView.CurrentCommandEntry) && (UnityEngine.Object) this._visualCommands[this._visualView.ParamsModalView.CurrentCommandEntry] == (UnityEngine.Object) this._visualView.ParamsModalView.CurrentVisualCommand)
      this._visualView.CloseModalView();
    foreach (ConsoleCommandEntry key in consoleCommandEntryList)
      this._visualCommands.Remove(key);
    consoleCommandEntryList.Clear();
    this.Reorder();
  }

  private void Reorder()
  {
    if (!this.Group.LIFO)
      return;
    int index = this._visualCommands.Count - 1;
    foreach (ConsoleCommandEntry entry in this.Group.Entries)
    {
      this._visualCommands[entry].GetComponent<RectTransform>().SetSiblingIndex(index);
      --index;
    }
  }

  private ConsoleVisualCommand CreateVisualEntry(
    ConsoleCommandEntry entry,
    GameObject visualEntryPrefab)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(visualEntryPrefab);
    RectTransform component = gameObject.GetComponent<RectTransform>();
    component.SetParent((Transform) this.ContentTransform);
    component.localScale = Vector3.one;
    ConsoleVisualCommand visualEntry = gameObject.GetComponent<ConsoleVisualCommand>();
    visualEntry.Init(entry);
    visualEntry.OnClickedAction += (Action) (() => this._visualView.CommandClicked(visualEntry));
    return visualEntry;
  }

  private void RemoveEntry(ConsoleCommandEntry entry)
  {
    UnityEngine.Object.Destroy((UnityEngine.Object) this._visualCommands[entry].gameObject);
  }
}
