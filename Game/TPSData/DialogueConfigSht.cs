// Decompiled with JetBrains decompiler
// Type: TPSData.DialogueConfigSht
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using UnityEngine;
using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
[Serializable]
public class DialogueConfigSht : EERowData
{
  [SerializeField]
  private int _Index;
  [SerializeField]
  private DialogueType _DialogueType;
  [SerializeField]
  private int _DialoguePrefab;
  [SerializeField]
  private bool _AutoContinue;
  [SerializeField]
  private int _sort;
  [SerializeField]
  private DialogueType[] _BreakDialogueTypes;
  [SerializeField]
  private DialogueType[] _FearDialogueTypes;

  public int Index => this._Index;

  public DialogueType DialogueType => this._DialogueType;

  public int DialoguePrefab => this._DialoguePrefab;

  public bool AutoContinue => this._AutoContinue;

  public int sort => this._sort;

  public DialogueType[] BreakDialogueTypes => this._BreakDialogueTypes;

  public DialogueType[] FearDialogueTypes => this._FearDialogueTypes;

  public override void OnAfterSerialized()
  {
  }
}
