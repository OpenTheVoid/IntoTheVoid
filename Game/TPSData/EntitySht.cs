// Decompiled with JetBrains decompiler
// Type: TPSData.EntitySht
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
public class EntitySht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private string _EditorPath;
  [SerializeField]
  private EntityType _EntityType;
  [SerializeField]
  private float _EntityMult;
  [SerializeField]
  private TPSData.ElementFlag[] _ElementFlag;
  [SerializeField]
  private TPSData.EntityFlag[] _EntityFlag;
  [SerializeField]
  private TPSData.EntityTag[] _EntityTag;
  [SerializeField]
  private int _IntervalTimer;
  [SerializeField]
  private int _DelayDead;
  [SerializeField]
  private int _BasePrice;
  [SerializeField]
  private int _ValueID;
  [SerializeField]
  private int _ImmuneState;
  [SerializeField]
  private int _SpawnIgnorePath;
  [SerializeField]
  private int _MiniMapIcon;
  [SerializeField]
  private bool _IsCustomButton;
  [SerializeField]
  private int _InteractIconResID;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Describe;
  [SerializeField]
  private int _Fungus;
  [SerializeField]
  private int _Mapping;
  [SerializeField]
  private int _Prefab;
  [SerializeField]
  private int _PushpinIconResID;

  public int ID => this._ID;

  public string Name => this._Name;

  public string EditorPath => this._EditorPath;

  public EntityType EntityType => this._EntityType;

  public float EntityMult => this._EntityMult;

  public TPSData.ElementFlag[] ElementFlag => this._ElementFlag;

  public TPSData.EntityFlag[] EntityFlag => this._EntityFlag;

  public TPSData.EntityTag[] EntityTag => this._EntityTag;

  public int IntervalTimer => this._IntervalTimer;

  public int DelayDead => this._DelayDead;

  public int BasePrice => this._BasePrice;

  public int ValueID => this._ValueID;

  public int ImmuneState => this._ImmuneState;

  public int SpawnIgnorePath => this._SpawnIgnorePath;

  public int MiniMapIcon => this._MiniMapIcon;

  public bool IsCustomButton => this._IsCustomButton;

  public int InteractIconResID => this._InteractIconResID;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string Describe => LanguageManager.GetText(this._Describe);

  public int Fungus => this._Fungus;

  public int Mapping => this._Mapping;

  public int Prefab => this._Prefab;

  public int PushpinIconResID => this._PushpinIconResID;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public string GetDescribeLg(params string[] strs)
  {
    return LanguageManager.GetText(this._Describe, strs);
  }

  public override void OnAfterSerialized() => this.OptimizeStringFields();
}
