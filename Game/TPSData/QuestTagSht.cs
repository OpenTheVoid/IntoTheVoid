// Decompiled with JetBrains decompiler
// Type: TPSData.QuestTagSht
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
public class QuestTagSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private string _QuestTag;
  [SerializeField]
  private int _InnerFlag;

  public int ID => this._ID;

  public string Name => this._Name;

  public string QuestTag => this._QuestTag;

  public int InnerFlag => this._InnerFlag;

  public override void OnAfterSerialized()
  {
  }
}
