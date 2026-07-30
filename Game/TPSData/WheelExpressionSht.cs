// Decompiled with JetBrains decompiler
// Type: TPSData.WheelExpressionSht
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
public class WheelExpressionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Describe;
  [SerializeField]
  private int _LinkID;
  [SerializeField]
  private int _AudioID;
  [SerializeField]
  private int _IsAni;
  [SerializeField]
  private ExpressionType _ExpressionType;
  [SerializeField]
  private int _DefaultOwn;
  [SerializeField]
  private string _EscapeCharacter;

  public int ID => this._ID;

  public string Describe => this._Describe;

  public int LinkID => this._LinkID;

  public int AudioID => this._AudioID;

  public int IsAni => this._IsAni;

  public ExpressionType ExpressionType => this._ExpressionType;

  public int DefaultOwn => this._DefaultOwn;

  public string EscapeCharacter => this._EscapeCharacter;

  public override void OnAfterSerialized()
  {
  }
}
