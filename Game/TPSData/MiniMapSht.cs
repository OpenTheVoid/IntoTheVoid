// Decompiled with JetBrains decompiler
// Type: TPSData.MiniMapSht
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
public class MiniMapSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _MiniMapRes;
  [SerializeField]
  private float _MapScale;
  [SerializeField]
  private float _MapSize;
  [SerializeField]
  private Vector2 _MapOffset;
  [SerializeField]
  private Vector2 _MapLevel;
  [SerializeField]
  private int _PushpinScript;
  [SerializeField]
  private int _FloorNumber;
  [SerializeField]
  private int _CityMapRes;
  [SerializeField]
  private float _CityMaxMapScale;
  [SerializeField]
  private Vector2 _CityMaxMapOffset;

  public int ID => this._ID;

  public string Name => this._Name;

  public int MiniMapRes => this._MiniMapRes;

  public float MapScale => this._MapScale;

  public float MapSize => this._MapSize;

  public Vector2 MapOffset => this._MapOffset;

  public Vector2 MapLevel => this._MapLevel;

  public string PushpinScript => LanguageManager.GetName(this._PushpinScript);

  public int FloorNumber => this._FloorNumber;

  public int CityMapRes => this._CityMapRes;

  public float CityMaxMapScale => this._CityMaxMapScale;

  public Vector2 CityMaxMapOffset => this._CityMaxMapOffset;

  public string GetPushpinScriptLg(params string[] strs)
  {
    return LanguageManager.GetName(this._PushpinScript, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
