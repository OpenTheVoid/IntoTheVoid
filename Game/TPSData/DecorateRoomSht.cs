// Decompiled with JetBrains decompiler
// Type: TPSData.DecorateRoomSht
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
public class DecorateRoomSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _LevelID;
  [SerializeField]
  private float[] _Pos;
  [SerializeField]
  private float[] _FirstRot;
  [SerializeField]
  private float[] _FinalRot;

  public int ID => this._ID;

  public string Name => this._Name;

  public int LevelID => this._LevelID;

  public float[] Pos => this._Pos;

  public float[] FirstRot => this._FirstRot;

  public float[] FinalRot => this._FinalRot;

  public override void OnAfterSerialized()
  {
  }
}
