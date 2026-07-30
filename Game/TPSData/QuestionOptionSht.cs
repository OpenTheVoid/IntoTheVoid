// Decompiled with JetBrains decompiler
// Type: TPSData.QuestionOptionSht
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
public class QuestionOptionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _QuestionID;
  [SerializeField]
  private string _Option_ID;
  [SerializeField]
  private string _QID;
  [SerializeField]
  private string _Text;
  [SerializeField]
  private string _Next_QID;
  [SerializeField]
  private bool _SingleInput;

  public int ID => this._ID;

  public int QuestionID => this._QuestionID;

  public string Option_ID => this._Option_ID;

  public string QID => this._QID;

  public string Text => this._Text;

  public string Next_QID => this._Next_QID;

  public bool SingleInput => this._SingleInput;

  public override void OnAfterSerialized()
  {
  }
}
