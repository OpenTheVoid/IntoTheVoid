// Decompiled with JetBrains decompiler
// Type: TPSData.TutorialSht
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
public class TutorialSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _ShowImage;
  [SerializeField]
  private int[] _ShowImage_PC;
  [SerializeField]
  private int[] _ShowText;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] ShowImage => this._ShowImage;

  public int[] ShowImage_PC => this._ShowImage_PC;

  public int[] ShowText => this._ShowText;

  public override void OnAfterSerialized()
  {
  }
}
