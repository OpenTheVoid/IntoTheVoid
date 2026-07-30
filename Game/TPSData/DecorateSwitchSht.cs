// Decompiled with JetBrains decompiler
// Type: TPSData.DecorateSwitchSht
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
public class DecorateSwitchSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int[] _BelongTag;
  [SerializeField]
  private int _LinkItemID;
  [SerializeField]
  private int _LinkResourceID;

  public int ID => this._ID;

  public string Name => this._Name;

  public int[] BelongTag => this._BelongTag;

  public int LinkItemID => this._LinkItemID;

  public int LinkResourceID => this._LinkResourceID;

  public override void OnAfterSerialized()
  {
  }
}
