// Decompiled with JetBrains decompiler
// Type: TPSData.FrameUISht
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
public class FrameUISht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private int _NewShopDisplay;
  [SerializeField]
  private int _ShopVideoDisplay;
  [SerializeField]
  private int _ShopDisplay;
  [SerializeField]
  private int _UnlockRes;
  [SerializeField]
  private int _NewAccessory;
  [SerializeField]
  private int[] _DefaultAccessory;
  [SerializeField]
  private int[] _Accessory1;
  [SerializeField]
  private int[] _Accessory2;
  [SerializeField]
  private int[] _Accessory3;
  [SerializeField]
  private int[] _Accessory4;
  [SerializeField]
  private int[] _Accessory5;
  [SerializeField]
  private int[] _Accessory6;
  [SerializeField]
  private int[] _Accessory7;
  [SerializeField]
  private int[] _Accessory8;
  [SerializeField]
  private int _Position1Name;
  [SerializeField]
  private int _Position2Name;
  [SerializeField]
  private int _Position3Name;
  [SerializeField]
  private int _Position4Name;
  [SerializeField]
  private int _Position5Name;
  [SerializeField]
  private int _Position6Name;
  [SerializeField]
  private int _Position7Name;
  [SerializeField]
  private int _Position8Name;
  [SerializeField]
  private int[] _FrameSuitID;

  public int ID => this._ID;

  public string Name => this._Name;

  public int NewShopDisplay => this._NewShopDisplay;

  public int ShopVideoDisplay => this._ShopVideoDisplay;

  public int ShopDisplay => this._ShopDisplay;

  public int UnlockRes => this._UnlockRes;

  public int NewAccessory => this._NewAccessory;

  public int[] DefaultAccessory => this._DefaultAccessory;

  public int[] Accessory1 => this._Accessory1;

  public int[] Accessory2 => this._Accessory2;

  public int[] Accessory3 => this._Accessory3;

  public int[] Accessory4 => this._Accessory4;

  public int[] Accessory5 => this._Accessory5;

  public int[] Accessory6 => this._Accessory6;

  public int[] Accessory7 => this._Accessory7;

  public int[] Accessory8 => this._Accessory8;

  public string Position1Name => LanguageManager.GetName(this._Position1Name);

  public string Position2Name => LanguageManager.GetName(this._Position2Name);

  public string Position3Name => LanguageManager.GetName(this._Position3Name);

  public string Position4Name => LanguageManager.GetName(this._Position4Name);

  public string Position5Name => LanguageManager.GetName(this._Position5Name);

  public string Position6Name => LanguageManager.GetName(this._Position6Name);

  public string Position7Name => LanguageManager.GetName(this._Position7Name);

  public string Position8Name => LanguageManager.GetName(this._Position8Name);

  public int[] FrameSuitID => this._FrameSuitID;

  public string GetPosition1NameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._Position1Name, strs);
  }

  public string GetPosition2NameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._Position2Name, strs);
  }

  public string GetPosition3NameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._Position3Name, strs);
  }

  public string GetPosition4NameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._Position4Name, strs);
  }

  public string GetPosition5NameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._Position5Name, strs);
  }

  public string GetPosition6NameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._Position6Name, strs);
  }

  public string GetPosition7NameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._Position7Name, strs);
  }

  public string GetPosition8NameLg(params string[] strs)
  {
    return LanguageManager.GetName(this._Position8Name, strs);
  }

  public override void OnAfterSerialized()
  {
  }
}
