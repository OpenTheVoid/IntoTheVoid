// Decompiled with JetBrains decompiler
// Type: TPSData.ItemPoolSht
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
public class ItemPoolSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private PoolType _PoolType;
  [SerializeField]
  private int[] _SubItem;
  [SerializeField]
  private int[] _Weight;
  [SerializeField]
  private int[] _Max;
  [SerializeField]
  private int[] _Min;
  [SerializeField]
  private int[] _Priority;
  [SerializeField]
  private int _Floor;
  [SerializeField]
  private int[] _DefaultCount;
  [SerializeField]
  private RandomType _RandomType;
  [SerializeField]
  private int[] _Amount;

  public int ID => this._ID;

  public string Name => this._Name;

  public PoolType PoolType => this._PoolType;

  public int[] SubItem => this._SubItem;

  public int[] Weight => this._Weight;

  public int[] Max => this._Max;

  public int[] Min => this._Min;

  public int[] Priority => this._Priority;

  public int Floor => this._Floor;

  public int[] DefaultCount => this._DefaultCount;

  public RandomType RandomType => this._RandomType;

  public int[] Amount => this._Amount;

  public override void OnAfterSerialized()
  {
  }
}
