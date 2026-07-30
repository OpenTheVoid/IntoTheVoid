// Decompiled with JetBrains decompiler
// Type: TPSData.EventMultiStageSht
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
public class EventMultiStageSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _EventID;
  [SerializeField]
  private int _StartQuestID;
  [SerializeField]
  private int _MainQuestCondition;
  [SerializeField]
  private int _StartPoolID;
  [SerializeField]
  private int[] _QuestID;
  [SerializeField]
  private int[] _LevelID;
  [SerializeField]
  private int[] _NodeID;
  [SerializeField]
  private TPSData.ShopCategoryType[] _ShopCategoryType;
  [SerializeField]
  private int _QuestShowID;
  [SerializeField]
  private int[] _TagID;
  [SerializeField]
  private int[] _StateID;
  [SerializeField]
  private int[] _ServerResLevel;
  [SerializeField]
  private int[] _ServerResRoom;
  [SerializeField]
  private int[] _ServerResID;
  [SerializeField]
  private int _EventBuffID;
  [SerializeField]
  private int[] _EventEnemy;

  public int ID => this._ID;

  public int EventID => this._EventID;

  public int StartQuestID => this._StartQuestID;

  public int MainQuestCondition => this._MainQuestCondition;

  public int StartPoolID => this._StartPoolID;

  public int[] QuestID => this._QuestID;

  public int[] LevelID => this._LevelID;

  public int[] NodeID => this._NodeID;

  public TPSData.ShopCategoryType[] ShopCategoryType => this._ShopCategoryType;

  public int QuestShowID => this._QuestShowID;

  public int[] TagID => this._TagID;

  public int[] StateID => this._StateID;

  public int[] ServerResLevel => this._ServerResLevel;

  public int[] ServerResRoom => this._ServerResRoom;

  public int[] ServerResID => this._ServerResID;

  public int EventBuffID => this._EventBuffID;

  public int[] EventEnemy => this._EventEnemy;

  public override void OnAfterSerialized()
  {
  }
}
