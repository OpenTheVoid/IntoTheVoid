// Decompiled with JetBrains decompiler
// Type: TPSData.PuzzleLevelSht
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
public class PuzzleLevelSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private PuzzleType _PuzzleType;
  [SerializeField]
  private int _IsIndependent;
  [SerializeField]
  private int[] _LevelID;
  [SerializeField]
  private int[] _LinkTutorialID;

  public int ID => this._ID;

  public string Name => this._Name;

  public PuzzleType PuzzleType => this._PuzzleType;

  public int IsIndependent => this._IsIndependent;

  public int[] LevelID => this._LevelID;

  public int[] LinkTutorialID => this._LinkTutorialID;

  public override void OnAfterSerialized()
  {
  }
}
