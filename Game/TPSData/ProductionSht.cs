// Decompiled with JetBrains decompiler
// Type: TPSData.ProductionSht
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
public class ProductionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _MemoName;
  [SerializeField]
  private ProductionTag _ProductionTag;
  [SerializeField]
  private string _SubTag;
  [SerializeField]
  private int[] _ProductGroup;
  [SerializeField]
  private int _LinkItemID;
  [SerializeField]
  private int _OriginalItemID;
  [SerializeField]
  private int _Amount;
  [SerializeField]
  private int _UnlockCondition;
  [SerializeField]
  private float _ProductivityLv;
  [SerializeField]
  private int[] _LimitCountLv;
  [SerializeField]
  private int[] _ExitLimit;
  [SerializeField]
  private int[] _LvLimit;
  [SerializeField]
  private int _VolumeNum;
  [SerializeField]
  private int _WindowAniResource;
  [SerializeField]
  private string _VFXIdle;
  [SerializeField]
  private string _VFXWork;

  public int ID => this._ID;

  public string MemoName => this._MemoName;

  public ProductionTag ProductionTag => this._ProductionTag;

  public string SubTag => this._SubTag;

  public int[] ProductGroup => this._ProductGroup;

  public int LinkItemID => this._LinkItemID;

  public int OriginalItemID => this._OriginalItemID;

  public int Amount => this._Amount;

  public int UnlockCondition => this._UnlockCondition;

  public float ProductivityLv => this._ProductivityLv;

  public int[] LimitCountLv => this._LimitCountLv;

  public int[] ExitLimit => this._ExitLimit;

  public int[] LvLimit => this._LvLimit;

  public int VolumeNum => this._VolumeNum;

  public int WindowAniResource => this._WindowAniResource;

  public string VFXIdle => this._VFXIdle;

  public string VFXWork => this._VFXWork;

  public override void OnAfterSerialized()
  {
  }
}
