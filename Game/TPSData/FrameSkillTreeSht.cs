// Decompiled with JetBrains decompiler
// Type: TPSData.FrameSkillTreeSht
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
public class FrameSkillTreeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private SkillType _SkillType;
  [SerializeField]
  private int _LinkSkillID;
  [SerializeField]
  private bool _IsFather;
  [SerializeField]
  private int[] _Skill_P4;
  [SerializeField]
  private int _InitialLevel;
  [SerializeField]
  private int[] _NeedAmount;
  [SerializeField]
  private int[] _NeedAmountItemID;
  [SerializeField]
  private int[] _NeedAmountItemDefault;
  [SerializeField]
  private int _LevelMax;
  [SerializeField]
  private int[] _UnlockAmount;
  [SerializeField]
  private int[] _UnlockAmountItemID;
  [SerializeField]
  private TechTreeBuffType[] _TechTreeBuffTypeList;
  [SerializeField]
  private float[] _TechTreeBuffTypeValue;

  public int ID => this._ID;

  public string Name => this._Name;

  public SkillType SkillType => this._SkillType;

  public int LinkSkillID => this._LinkSkillID;

  public bool IsFather => this._IsFather;

  public int[] Skill_P4 => this._Skill_P4;

  public int InitialLevel => this._InitialLevel;

  public int[] NeedAmount => this._NeedAmount;

  public int[] NeedAmountItemID => this._NeedAmountItemID;

  public int[] NeedAmountItemDefault => this._NeedAmountItemDefault;

  public int LevelMax => this._LevelMax;

  public int[] UnlockAmount => this._UnlockAmount;

  public int[] UnlockAmountItemID => this._UnlockAmountItemID;

  public TechTreeBuffType[] TechTreeBuffTypeList => this._TechTreeBuffTypeList;

  public float[] TechTreeBuffTypeValue => this._TechTreeBuffTypeValue;

  public override void OnAfterSerialized()
  {
  }
}
