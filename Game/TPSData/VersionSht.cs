// Decompiled with JetBrains decompiler
// Type: TPSData.VersionSht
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
public class VersionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _CharacterList;
  [SerializeField]
  private int[] _QuestList;
  [SerializeField]
  private int[] _WeaponList;
  [SerializeField]
  private int[] _FrameList;
  [SerializeField]
  private int[] _ModList;
  [SerializeField]
  private int[] _BoxList;
  [SerializeField]
  private int _ShowName;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] CharacterList => this._CharacterList;

  public int[] QuestList => this._QuestList;

  public int[] WeaponList => this._WeaponList;

  public int[] FrameList => this._FrameList;

  public int[] ModList => this._ModList;

  public int[] BoxList => this._BoxList;

  public int ShowName => this._ShowName;

  public override void OnAfterSerialized()
  {
  }
}
