// Decompiled with JetBrains decompiler
// Type: TPSData.ItemCollectionSht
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
public class ItemCollectionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private CollectionType _CollectionType;
  [SerializeField]
  private string _Condition;
  [SerializeField]
  private int _Max;
  [SerializeField]
  private int _ItemID;
  [SerializeField]
  private int _Rare;
  [SerializeField]
  private int _Prefab1;
  [SerializeField]
  private int _Prefab2;
  [SerializeField]
  private int _EntityID;
  [SerializeField]
  private int[] _Map;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _ShowName;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public CollectionType CollectionType => this._CollectionType;

  public string Condition => this._Condition;

  public int Max => this._Max;

  public int ItemID => this._ItemID;

  public int Rare => this._Rare;

  public int Prefab1 => this._Prefab1;

  public int Prefab2 => this._Prefab2;

  public int EntityID => this._EntityID;

  public int[] Map => this._Map;

  public int Icon => this._Icon;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
