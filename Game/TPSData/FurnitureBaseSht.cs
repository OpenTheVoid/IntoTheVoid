// Decompiled with JetBrains decompiler
// Type: TPSData.FurnitureBaseSht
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
public class FurnitureBaseSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _FurName;
  [SerializeField]
  private FurBelong _FurBelong;
  [SerializeField]
  private FurCategory _FurCategory;
  [SerializeField]
  private int _LinkItemID;
  [SerializeField]
  private int _LinkResourceID;
  [SerializeField]
  private int _LinkResearchID;
  [SerializeField]
  private int _ShowTextA;
  [SerializeField]
  private FurSubCategory _FurSubCategory;
  [SerializeField]
  private int _ShowTextB;
  [SerializeField]
  private int[] _BuildCostItemID;
  [SerializeField]
  private int[] _BuildCostItemNum;
  [SerializeField]
  private int _LinkInteractorID;
  [SerializeField]
  private int _LinkProductionID;
  [SerializeField]
  private int _LimitArea;
  [SerializeField]
  private float[] _RealTimeChange;
  [SerializeField]
  private string _RealTimeMaterial;
  [SerializeField]
  private string _RealTimeVFX;

  public int ID => this._ID;

  public string FurName => this._FurName;

  public FurBelong FurBelong => this._FurBelong;

  public FurCategory FurCategory => this._FurCategory;

  public int LinkItemID => this._LinkItemID;

  public int LinkResourceID => this._LinkResourceID;

  public int LinkResearchID => this._LinkResearchID;

  public string ShowTextA => LanguageManager.GetName(this._ShowTextA);

  public FurSubCategory FurSubCategory => this._FurSubCategory;

  public string ShowTextB => LanguageManager.GetName(this._ShowTextB);

  public int[] BuildCostItemID => this._BuildCostItemID;

  public int[] BuildCostItemNum => this._BuildCostItemNum;

  public int LinkInteractorID => this._LinkInteractorID;

  public int LinkProductionID => this._LinkProductionID;

  public int LimitArea => this._LimitArea;

  public float[] RealTimeChange => this._RealTimeChange;

  public string RealTimeMaterial => this._RealTimeMaterial;

  public string RealTimeVFX => this._RealTimeVFX;

  public string GetShowTextALg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowTextA, strs);
  }

  public string GetShowTextBLg(params string[] strs)
  {
    return LanguageManager.GetName(this._ShowTextB, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
