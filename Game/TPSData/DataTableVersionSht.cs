// Decompiled with JetBrains decompiler
// Type: TPSData.DataTableVersionSht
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
public class DataTableVersionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private float _Version;
  [SerializeField]
  private string _Explain;
  [SerializeField]
  private bool _TestState;

  public int ID => this._ID;

  public float Version => this._Version;

  public string Explain => this._Explain;

  public bool TestState => this._TestState;

  public override void OnAfterSerialized()
  {
  }
}
