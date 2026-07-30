// Decompiled with JetBrains decompiler
// Type: TPSData.ResourceSht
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
public class ResourceSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private ResourceClass _ResourceClass;
  [SerializeField]
  private ResourceType _ResourceType;
  [SerializeField]
  private string _Path;
  [SerializeField]
  private int _VersionControl;

  public int ID => this._ID;

  public string Name => this._Name;

  public ResourceClass ResourceClass => this._ResourceClass;

  public ResourceType ResourceType => this._ResourceType;

  public string Path => this._Path;

  public int VersionControl => this._VersionControl;

  public override void OnAfterSerialized()
  {
  }
}
