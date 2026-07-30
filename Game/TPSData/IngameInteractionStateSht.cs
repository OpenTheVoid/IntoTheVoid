// Decompiled with JetBrains decompiler
// Type: TPSData.IngameInteractionStateSht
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
public class IngameInteractionStateSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private CollectableType _CollectableType;
  [SerializeField]
  private int _DefaultStateLinkEntityIndex;
  [SerializeField]
  private int _CloseStateLinkEntityIndex;
  [SerializeField]
  private int _Reward;
  [SerializeField]
  private int _LinkNode;
  [SerializeField]
  private int _LinkExplorationTask;

  public int ID => this._ID;

  public string Name => this._Name;

  public CollectableType CollectableType => this._CollectableType;

  public int DefaultStateLinkEntityIndex => this._DefaultStateLinkEntityIndex;

  public int CloseStateLinkEntityIndex => this._CloseStateLinkEntityIndex;

  public int Reward => this._Reward;

  public int LinkNode => this._LinkNode;

  public int LinkExplorationTask => this._LinkExplorationTask;

  public override void OnAfterSerialized()
  {
  }
}
