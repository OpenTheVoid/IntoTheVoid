// Decompiled with JetBrains decompiler
// Type: TPSData.LanguageSht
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
public class LanguageSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Key;
  [SerializeField]
  private string _Zone;
  [SerializeField]
  private string _Zh_Name;
  [SerializeField]
  private string _Zh_Text;
  [SerializeField]
  private string _Zh_SubName;
  [SerializeField]
  private string _Zh_SubText;
  [SerializeField]
  private string _Zh_BPText;
  [SerializeField]
  private string _En_Name;
  [SerializeField]
  private string _En_Text;

  public int ID => this._ID;

  public string Key => this._Key;

  public string Zone => this._Zone;

  public string Zh_Name => this._Zh_Name;

  public string Zh_Text => this._Zh_Text;

  public string Zh_SubName => this._Zh_SubName;

  public string Zh_SubText => this._Zh_SubText;

  public string Zh_BPText => this._Zh_BPText;

  public string En_Name => this._En_Name;

  public string En_Text => this._En_Text;

  public override void OnAfterSerialized() => this.OptimizeStringFields();
}
