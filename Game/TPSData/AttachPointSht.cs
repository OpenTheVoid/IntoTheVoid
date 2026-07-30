// Decompiled with JetBrains decompiler
// Type: TPSData.AttachPointSht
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
public class AttachPointSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private string _AttachPointName;
  [SerializeField]
  private float _HPRatio;
  [SerializeField]
  private AttachPointType _AttachPointType;
  [SerializeField]
  private bool _ShowUIBlood;
  [SerializeField]
  private int[] _SkillPs;
  [SerializeField]
  private float[] _APResistFix;
  [SerializeField]
  private float _AttachFix;
  [SerializeField]
  private float _HpUIHigh;
  [SerializeField]
  private int _OverDMg;
  [SerializeField]
  private float _PointFocusScale;
  [SerializeField]
  private MaterialType _MaterialType;
  [SerializeField]
  private MaterialType _MaterialTypeShow;
  [SerializeField]
  private bool _GenSoundBool;
  [SerializeField]
  private bool _GlossBool;
  [SerializeField]
  private string[] _GlossPrefabName;
  [SerializeField]
  private int _AOEDistancePriority;
  [SerializeField]
  private int _AOEDmgPriority;
  [SerializeField]
  private bool _DmgShowBool;
  [SerializeField]
  private float _FalterFloat;
  [SerializeField]
  private float[] _ElementExtraRate;
  [SerializeField]
  private int _DropItem;
  [SerializeField]
  private float _DropRate;

  public int ID => this._ID;

  public string Name => this._Name;

  public string AttachPointName => this._AttachPointName;

  public float HPRatio => this._HPRatio;

  public AttachPointType AttachPointType => this._AttachPointType;

  public bool ShowUIBlood => this._ShowUIBlood;

  public int[] SkillPs => this._SkillPs;

  public float[] APResistFix => this._APResistFix;

  public float AttachFix => this._AttachFix;

  public float HpUIHigh => this._HpUIHigh;

  public int OverDMg => this._OverDMg;

  public float PointFocusScale => this._PointFocusScale;

  public MaterialType MaterialType => this._MaterialType;

  public MaterialType MaterialTypeShow => this._MaterialTypeShow;

  public bool GenSoundBool => this._GenSoundBool;

  public bool GlossBool => this._GlossBool;

  public string[] GlossPrefabName => this._GlossPrefabName;

  public int AOEDistancePriority => this._AOEDistancePriority;

  public int AOEDmgPriority => this._AOEDmgPriority;

  public bool DmgShowBool => this._DmgShowBool;

  public float FalterFloat => this._FalterFloat;

  public float[] ElementExtraRate => this._ElementExtraRate;

  public int DropItem => this._DropItem;

  public float DropRate => this._DropRate;

  public override void OnAfterSerialized()
  {
  }
}
