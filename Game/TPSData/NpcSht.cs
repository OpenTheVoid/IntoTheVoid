// Decompiled with JetBrains decompiler
// Type: TPSData.NpcSht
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
public class NpcSht : EERowData
{
  [SerializeField]
  private int _me;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _PrefabShow;
  [SerializeField]
  private int _ShowName;
  [SerializeField]
  private int _Icon;
  [SerializeField]
  private int _ModelScale;
  [SerializeField]
  private int _LinkCharID;
  [SerializeField]
  private int _LinkInteractiveLevelID;

  public int me => this._me;

  public string Name => this._Name;

  public int PrefabShow => this._PrefabShow;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public int Icon => this._Icon;

  public int ModelScale => this._ModelScale;

  public int LinkCharID => this._LinkCharID;

  public int LinkInteractiveLevelID => this._LinkInteractiveLevelID;

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
