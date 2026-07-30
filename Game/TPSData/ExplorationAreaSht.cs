// Decompiled with JetBrains decompiler
// Type: TPSData.ExplorationAreaSht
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
public class ExplorationAreaSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _AreaLinkNodes;
  [SerializeField]
  private int[] _AreaQuest;
  [SerializeField]
  private int _UnlockAreaCondition;
  [SerializeField]
  private int _AreaReward;
  [SerializeField]
  private int _AreaName;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] AreaLinkNodes => this._AreaLinkNodes;

  public int[] AreaQuest => this._AreaQuest;

  public int UnlockAreaCondition => this._UnlockAreaCondition;

  public int AreaReward => this._AreaReward;

  public string AreaName => LanguageManager.GetName(this._AreaName);

  public string GetAreaNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._AreaName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
