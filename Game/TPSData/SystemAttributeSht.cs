// Decompiled with JetBrains decompiler
// Type: TPSData.SystemAttributeSht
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
public class SystemAttributeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private SystemAttributeType _SystemAttributeType;
  [SerializeField]
  private string _SystemAttributeFixType;
  [SerializeField]
  private SystemAttributeType _RSystemAttributeType;
  [SerializeField]
  private string _RSystemAttributeFixType;
  [SerializeField]
  private AttributeType _MapAttribute;

  public int ID => this._ID;

  public SystemAttributeType SystemAttributeType => this._SystemAttributeType;

  public string SystemAttributeFixType => this._SystemAttributeFixType;

  public SystemAttributeType RSystemAttributeType => this._RSystemAttributeType;

  public string RSystemAttributeFixType => this._RSystemAttributeFixType;

  public AttributeType MapAttribute => this._MapAttribute;

  public override void OnAfterSerialized()
  {
  }
}
