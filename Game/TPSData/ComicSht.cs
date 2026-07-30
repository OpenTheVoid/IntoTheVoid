// Decompiled with JetBrains decompiler
// Type: TPSData.ComicSht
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
public class ComicSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ShowImage;
  [SerializeField]
  private int _ShowTextFrame;
  [SerializeField]
  private int[] _FramePos;
  [SerializeField]
  private int _RotateZ;
  [SerializeField]
  private int _Height;
  [SerializeField]
  private int _ShowText;
  [SerializeField]
  private int[] _AudioRes;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ShowImage => this._ShowImage;

  public int ShowTextFrame => this._ShowTextFrame;

  public int[] FramePos => this._FramePos;

  public int RotateZ => this._RotateZ;

  public int Height => this._Height;

  public int ShowText => this._ShowText;

  public int[] AudioRes => this._AudioRes;

  public override void OnAfterSerialized()
  {
  }
}
