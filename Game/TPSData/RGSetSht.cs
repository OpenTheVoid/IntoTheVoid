// Decompiled with JetBrains decompiler
// Type: TPSData.RGSetSht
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
public class RGSetSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _SubItem;
  [SerializeField]
  private int[] _Buff;
  [SerializeField]
  private int[] _WeaponBuff;
  [SerializeField]
  private int[] _Weapon;
  [SerializeField]
  private int[] _Level;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int[] _SetDescribe;
  [SerializeField]
  private int _WeaponDescribe;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] SubItem => this._SubItem;

  public int[] Buff => this._Buff;

  public int[] WeaponBuff => this._WeaponBuff;

  public int[] Weapon => this._Weapon;

  public int[] Level => this._Level;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public int[] SetDescribe => this._SetDescribe;

  public int WeaponDescribe => this._WeaponDescribe;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
