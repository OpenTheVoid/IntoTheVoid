// Decompiled with JetBrains decompiler
// Type: TPSData.BaseFurniturePropSht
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
public class BaseFurniturePropSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _FurName;
  [SerializeField]
  private int _LinkFurBaseID;
  [SerializeField]
  private string _FurPath;

  public int ID => this._ID;

  public string FurName => this._FurName;

  public int LinkFurBaseID => this._LinkFurBaseID;

  public string FurPath => this._FurPath;

  public override void OnAfterSerialized()
  {
  }
}
