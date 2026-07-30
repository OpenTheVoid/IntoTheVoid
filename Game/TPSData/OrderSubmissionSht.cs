// Decompiled with JetBrains decompiler
// Type: TPSData.OrderSubmissionSht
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
public class OrderSubmissionSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _Period;
  [SerializeField]
  private TPSData.AttributeType[] _AttributeType;
  [SerializeField]
  private int[] _Price01;
  [SerializeField]
  private int _OrderNum01;
  [SerializeField]
  private int _NPCHeadIcon01;
  [SerializeField]
  private int _NPCName01;
  [SerializeField]
  private int _NPCDesc01;
  [SerializeField]
  private int[] _Price02;
  [SerializeField]
  private int _OrderNum02;
  [SerializeField]
  private int _NPCHeadIcon02;
  [SerializeField]
  private int _NPCName02;
  [SerializeField]
  private int _NPCDesc02;
  [SerializeField]
  private int[] _Price03;
  [SerializeField]
  private int _OrderNum03;
  [SerializeField]
  private int _NPCHeadIcon03;
  [SerializeField]
  private int _NPCName03;
  [SerializeField]
  private int _NPCDesc03;

  public int ID => this._ID;

  public string Name => this._Name;

  public int Period => this._Period;

  public TPSData.AttributeType[] AttributeType => this._AttributeType;

  public int[] Price01 => this._Price01;

  public int OrderNum01 => this._OrderNum01;

  public int NPCHeadIcon01 => this._NPCHeadIcon01;

  public string NPCName01 => LanguageManager.GetName(this._NPCName01);

  public string NPCDesc01 => LanguageManager.GetText(this._NPCDesc01);

  public int[] Price02 => this._Price02;

  public int OrderNum02 => this._OrderNum02;

  public int NPCHeadIcon02 => this._NPCHeadIcon02;

  public string NPCName02 => LanguageManager.GetName(this._NPCName02);

  public string NPCDesc02 => LanguageManager.GetText(this._NPCDesc02);

  public int[] Price03 => this._Price03;

  public int OrderNum03 => this._OrderNum03;

  public int NPCHeadIcon03 => this._NPCHeadIcon03;

  public string NPCName03 => LanguageManager.GetName(this._NPCName03);

  public string NPCDesc03 => LanguageManager.GetText(this._NPCDesc03);

  public string GetNPCName01Lg(params string[] strs)
  {
    return LanguageManager.GetName(this._NPCName01, strs);
  }

  public string GetNPCDesc01Lg(params string[] strs)
  {
    return LanguageManager.GetText(this._NPCDesc01, strs);
  }

  public string GetNPCName02Lg(params string[] strs)
  {
    return LanguageManager.GetName(this._NPCName02, strs);
  }

  public string GetNPCDesc02Lg(params string[] strs)
  {
    return LanguageManager.GetText(this._NPCDesc02, strs);
  }

  public string GetNPCName03Lg(params string[] strs)
  {
    return LanguageManager.GetName(this._NPCName03, strs);
  }

  public string GetNPCDesc03Lg(params string[] strs)
  {
    return LanguageManager.GetText(this._NPCDesc03, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
