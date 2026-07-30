// Decompiled with JetBrains decompiler
// Type: TPSData.RankAttributeSht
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
public class RankAttributeSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private int _AttributeActive;
  [SerializeField]
  private AttributeType[] _Attribute;
  [SerializeField]
  private float[] _Value;
  [SerializeField]
  private int _ShowName;

  public int ID => this._ID;

  public int AttributeActive => this._AttributeActive;

  public AttributeType[] Attribute => this._Attribute;

  public float[] Value => this._Value;

  public string ShowName => LanguageManager.GetName(this._ShowName);

  public string GetShowNameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowName, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
