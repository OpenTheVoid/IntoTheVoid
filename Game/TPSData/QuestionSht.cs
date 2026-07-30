// Decompiled with JetBrains decompiler
// Type: TPSData.QuestionSht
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
public class QuestionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _QuestionID;
  [SerializeField]
  private string _QID;
  [SerializeField]
  private QuestionType _Type;
  [SerializeField]
  private string _Text;
  [SerializeField]
  private bool _Required;
  [SerializeField]
  private string _Default_Next_QID;
  [SerializeField]
  private bool _SingleInput;
  [SerializeField]
  private int _MaxOption;

  public int ID => this._ID;

  public int QuestionID => this._QuestionID;

  public string QID => this._QID;

  public QuestionType Type => this._Type;

  public string Text => this._Text;

  public bool Required => this._Required;

  public string Default_Next_QID => this._Default_Next_QID;

  public bool SingleInput => this._SingleInput;

  public int MaxOption => this._MaxOption;

  public override void OnAfterSerialized()
  {
  }
}
