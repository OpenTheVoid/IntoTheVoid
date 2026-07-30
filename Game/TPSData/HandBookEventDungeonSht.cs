// Decompiled with JetBrains decompiler
// Type: TPSData.HandBookEventDungeonSht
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
public class HandBookEventDungeonSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _ShowSeq;
  [SerializeField]
  private DungeonAlternateType _DungeonAlternateType;
  [SerializeField]
  private int[] _BaseItemDrop;
  [SerializeField]
  private int _ModeDescribe;

  public int ID => this._ID;

  public string Name => this._Name;

  public int ShowSeq => this._ShowSeq;

  public DungeonAlternateType DungeonAlternateType => this._DungeonAlternateType;

  public int[] BaseItemDrop => this._BaseItemDrop;

  public int ModeDescribe => this._ModeDescribe;

  public override void OnAfterSerialized()
  {
  }
}
