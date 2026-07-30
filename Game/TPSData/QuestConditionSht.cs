// Decompiled with JetBrains decompiler
// Type: TPSData.QuestConditionSht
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
public class QuestConditionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ConditionTag _ConditionTag;
  [SerializeField]
  private int _QuestTagID;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Val1;
  [SerializeField]
  private int _Val2;
  [SerializeField]
  private int _Val3;
  [SerializeField]
  private int _Val4;
  [SerializeField]
  private int _Val5;
  [SerializeField]
  private int _Val6;
  [SerializeField]
  private int _Val7;
  [SerializeField]
  private int _Val8;

  public int ID => this._ID;

  public string Name => this._Name;

  public ConditionTag ConditionTag => this._ConditionTag;

  public int QuestTagID => this._QuestTagID;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public int Val1 => this._Val1;

  public int Val2 => this._Val2;

  public int Val3 => this._Val3;

  public int Val4 => this._Val4;

  public int Val5 => this._Val5;

  public int Val6 => this._Val6;

  public int Val7 => this._Val7;

  public int Val8 => this._Val8;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
