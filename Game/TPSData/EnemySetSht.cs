// Decompiled with JetBrains decompiler
// Type: TPSData.EnemySetSht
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
public class EnemySetSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _NAME;
  [SerializeField]
  private int _Cost;
  [SerializeField]
  private int _MaxBattlePoint;
  [SerializeField]
  private int[] _Level;
  [SerializeField]
  private int[] _Wave1;
  [SerializeField]
  private int[] _Level1;
  [SerializeField]
  private int[] _Count1;
  [SerializeField]
  private EnemyArea[] _AreaName1;
  [SerializeField]
  private int[] _Wave2;
  [SerializeField]
  private int[] _Level2;
  [SerializeField]
  private int[] _Count2;
  [SerializeField]
  private EnemyArea[] _AreaName2;
  [SerializeField]
  private int[] _Wave3;
  [SerializeField]
  private int[] _Level3;
  [SerializeField]
  private int[] _Count3;
  [SerializeField]
  private EnemyArea[] _AreaName3;
  [SerializeField]
  private int[] _Wave4;
  [SerializeField]
  private int[] _Level4;
  [SerializeField]
  private int[] _Count4;
  [SerializeField]
  private EnemyArea[] _AreaName4;
  [SerializeField]
  private int[] _Wave5;
  [SerializeField]
  private int[] _Level5;
  [SerializeField]
  private int[] _Count5;
  [SerializeField]
  private EnemyArea[] _AreaName5;
  [SerializeField]
  private int[] _Wave6;
  [SerializeField]
  private int[] _Level6;
  [SerializeField]
  private int[] _Count6;
  [SerializeField]
  private EnemyArea[] _AreaName6;
  [SerializeField]
  private int[] _Wave7;
  [SerializeField]
  private int[] _Level7;
  [SerializeField]
  private int[] _Count7;
  [SerializeField]
  private EnemyArea[] _AreaName7;
  [SerializeField]
  private int[] _Wave8;
  [SerializeField]
  private int[] _Level8;
  [SerializeField]
  private int[] _Count8;
  [SerializeField]
  private EnemyArea[] _AreaName8;
  [SerializeField]
  private int[] _Wave9;
  [SerializeField]
  private int[] _Level9;
  [SerializeField]
  private int[] _Count9;
  [SerializeField]
  private EnemyArea[] _AreaName9;
  [SerializeField]
  private int[] _Wave10;
  [SerializeField]
  private int[] _Level10;
  [SerializeField]
  private int[] _Count10;
  [SerializeField]
  private EnemyArea[] _AreaName10;
  [SerializeField]
  private int[] _Wave11;
  [SerializeField]
  private int[] _Level11;
  [SerializeField]
  private int[] _Count11;
  [SerializeField]
  private EnemyArea[] _AreaName11;
  [SerializeField]
  private int[] _Wave12;
  [SerializeField]
  private int[] _Level12;
  [SerializeField]
  private int[] _Count12;
  [SerializeField]
  private EnemyArea[] _AreaName12;
  [SerializeField]
  private int[] _Wave13;
  [SerializeField]
  private int[] _Level13;
  [SerializeField]
  private int[] _Count13;
  [SerializeField]
  private EnemyArea[] _AreaName13;
  [SerializeField]
  private int[] _Wave14;
  [SerializeField]
  private int[] _Level14;
  [SerializeField]
  private int[] _Count14;
  [SerializeField]
  private EnemyArea[] _AreaName14;
  [SerializeField]
  private int[] _Wave15;
  [SerializeField]
  private int[] _Level15;
  [SerializeField]
  private int[] _Count15;
  [SerializeField]
  private EnemyArea[] _AreaName15;
  [SerializeField]
  private int[] _Wave16;
  [SerializeField]
  private int[] _Level16;
  [SerializeField]
  private int[] _Count16;
  [SerializeField]
  private EnemyArea[] _AreaName16;
  [SerializeField]
  private int[] _Wave17;
  [SerializeField]
  private int[] _Level17;
  [SerializeField]
  private int[] _Count17;
  [SerializeField]
  private EnemyArea[] _AreaName17;
  [SerializeField]
  private int[] _Wave18;
  [SerializeField]
  private int[] _Level18;
  [SerializeField]
  private int[] _Count18;
  [SerializeField]
  private EnemyArea[] _AreaName18;
  [SerializeField]
  private int[] _Wave19;
  [SerializeField]
  private int[] _Level19;
  [SerializeField]
  private int[] _Count19;
  [SerializeField]
  private EnemyArea[] _AreaName19;
  [SerializeField]
  private int[] _Wave20;
  [SerializeField]
  private int[] _Level20;
  [SerializeField]
  private int[] _Count20;
  [SerializeField]
  private EnemyArea[] _AreaName20;
  [SerializeField]
  private int[] _Wave21;
  [SerializeField]
  private int[] _Level21;
  [SerializeField]
  private int[] _Count21;
  [SerializeField]
  private EnemyArea[] _AreaName21;
  [SerializeField]
  private int[] _Wave22;
  [SerializeField]
  private int[] _Level22;
  [SerializeField]
  private int[] _Count22;
  [SerializeField]
  private EnemyArea[] _AreaName22;
  [SerializeField]
  private int[] _Wave23;
  [SerializeField]
  private int[] _Level23;
  [SerializeField]
  private int[] _Count23;
  [SerializeField]
  private EnemyArea[] _AreaName23;
  [SerializeField]
  private int[] _Wave24;
  [SerializeField]
  private int[] _Level24;
  [SerializeField]
  private int[] _Count24;
  [SerializeField]
  private EnemyArea[] _AreaName24;
  [SerializeField]
  private int[] _Wave25;
  [SerializeField]
  private int[] _Level25;
  [SerializeField]
  private int[] _Count25;
  [SerializeField]
  private EnemyArea[] _AreaName25;
  [SerializeField]
  private int[] _Wave26;
  [SerializeField]
  private int[] _Level26;
  [SerializeField]
  private int[] _Count26;
  [SerializeField]
  private EnemyArea[] _AreaName26;
  [SerializeField]
  private int[] _Wave27;
  [SerializeField]
  private int[] _Level27;
  [SerializeField]
  private int[] _Count27;
  [SerializeField]
  private EnemyArea[] _AreaName27;
  [SerializeField]
  private int[] _Wave28;
  [SerializeField]
  private int[] _Level28;
  [SerializeField]
  private int[] _Count28;
  [SerializeField]
  private EnemyArea[] _AreaName28;
  [SerializeField]
  private int[] _Wave29;
  [SerializeField]
  private int[] _Level29;
  [SerializeField]
  private int[] _Count29;
  [SerializeField]
  private EnemyArea[] _AreaName29;
  [SerializeField]
  private int[] _Wave30;
  [SerializeField]
  private int[] _Level30;
  [SerializeField]
  private int[] _Count30;
  [SerializeField]
  private EnemyArea[] _AreaName30;

  public int ID => this._ID;

  public string NAME => this._NAME;

  public int Cost => this._Cost;

  public int MaxBattlePoint => this._MaxBattlePoint;

  public int[] Level => this._Level;

  public int[] Wave1 => this._Wave1;

  public int[] Level1 => this._Level1;

  public int[] Count1 => this._Count1;

  public EnemyArea[] AreaName1 => this._AreaName1;

  public int[] Wave2 => this._Wave2;

  public int[] Level2 => this._Level2;

  public int[] Count2 => this._Count2;

  public EnemyArea[] AreaName2 => this._AreaName2;

  public int[] Wave3 => this._Wave3;

  public int[] Level3 => this._Level3;

  public int[] Count3 => this._Count3;

  public EnemyArea[] AreaName3 => this._AreaName3;

  public int[] Wave4 => this._Wave4;

  public int[] Level4 => this._Level4;

  public int[] Count4 => this._Count4;

  public EnemyArea[] AreaName4 => this._AreaName4;

  public int[] Wave5 => this._Wave5;

  public int[] Level5 => this._Level5;

  public int[] Count5 => this._Count5;

  public EnemyArea[] AreaName5 => this._AreaName5;

  public int[] Wave6 => this._Wave6;

  public int[] Level6 => this._Level6;

  public int[] Count6 => this._Count6;

  public EnemyArea[] AreaName6 => this._AreaName6;

  public int[] Wave7 => this._Wave7;

  public int[] Level7 => this._Level7;

  public int[] Count7 => this._Count7;

  public EnemyArea[] AreaName7 => this._AreaName7;

  public int[] Wave8 => this._Wave8;

  public int[] Level8 => this._Level8;

  public int[] Count8 => this._Count8;

  public EnemyArea[] AreaName8 => this._AreaName8;

  public int[] Wave9 => this._Wave9;

  public int[] Level9 => this._Level9;

  public int[] Count9 => this._Count9;

  public EnemyArea[] AreaName9 => this._AreaName9;

  public int[] Wave10 => this._Wave10;

  public int[] Level10 => this._Level10;

  public int[] Count10 => this._Count10;

  public EnemyArea[] AreaName10 => this._AreaName10;

  public int[] Wave11 => this._Wave11;

  public int[] Level11 => this._Level11;

  public int[] Count11 => this._Count11;

  public EnemyArea[] AreaName11 => this._AreaName11;

  public int[] Wave12 => this._Wave12;

  public int[] Level12 => this._Level12;

  public int[] Count12 => this._Count12;

  public EnemyArea[] AreaName12 => this._AreaName12;

  public int[] Wave13 => this._Wave13;

  public int[] Level13 => this._Level13;

  public int[] Count13 => this._Count13;

  public EnemyArea[] AreaName13 => this._AreaName13;

  public int[] Wave14 => this._Wave14;

  public int[] Level14 => this._Level14;

  public int[] Count14 => this._Count14;

  public EnemyArea[] AreaName14 => this._AreaName14;

  public int[] Wave15 => this._Wave15;

  public int[] Level15 => this._Level15;

  public int[] Count15 => this._Count15;

  public EnemyArea[] AreaName15 => this._AreaName15;

  public int[] Wave16 => this._Wave16;

  public int[] Level16 => this._Level16;

  public int[] Count16 => this._Count16;

  public EnemyArea[] AreaName16 => this._AreaName16;

  public int[] Wave17 => this._Wave17;

  public int[] Level17 => this._Level17;

  public int[] Count17 => this._Count17;

  public EnemyArea[] AreaName17 => this._AreaName17;

  public int[] Wave18 => this._Wave18;

  public int[] Level18 => this._Level18;

  public int[] Count18 => this._Count18;

  public EnemyArea[] AreaName18 => this._AreaName18;

  public int[] Wave19 => this._Wave19;

  public int[] Level19 => this._Level19;

  public int[] Count19 => this._Count19;

  public EnemyArea[] AreaName19 => this._AreaName19;

  public int[] Wave20 => this._Wave20;

  public int[] Level20 => this._Level20;

  public int[] Count20 => this._Count20;

  public EnemyArea[] AreaName20 => this._AreaName20;

  public int[] Wave21 => this._Wave21;

  public int[] Level21 => this._Level21;

  public int[] Count21 => this._Count21;

  public EnemyArea[] AreaName21 => this._AreaName21;

  public int[] Wave22 => this._Wave22;

  public int[] Level22 => this._Level22;

  public int[] Count22 => this._Count22;

  public EnemyArea[] AreaName22 => this._AreaName22;

  public int[] Wave23 => this._Wave23;

  public int[] Level23 => this._Level23;

  public int[] Count23 => this._Count23;

  public EnemyArea[] AreaName23 => this._AreaName23;

  public int[] Wave24 => this._Wave24;

  public int[] Level24 => this._Level24;

  public int[] Count24 => this._Count24;

  public EnemyArea[] AreaName24 => this._AreaName24;

  public int[] Wave25 => this._Wave25;

  public int[] Level25 => this._Level25;

  public int[] Count25 => this._Count25;

  public EnemyArea[] AreaName25 => this._AreaName25;

  public int[] Wave26 => this._Wave26;

  public int[] Level26 => this._Level26;

  public int[] Count26 => this._Count26;

  public EnemyArea[] AreaName26 => this._AreaName26;

  public int[] Wave27 => this._Wave27;

  public int[] Level27 => this._Level27;

  public int[] Count27 => this._Count27;

  public EnemyArea[] AreaName27 => this._AreaName27;

  public int[] Wave28 => this._Wave28;

  public int[] Level28 => this._Level28;

  public int[] Count28 => this._Count28;

  public EnemyArea[] AreaName28 => this._AreaName28;

  public int[] Wave29 => this._Wave29;

  public int[] Level29 => this._Level29;

  public int[] Count29 => this._Count29;

  public EnemyArea[] AreaName29 => this._AreaName29;

  public int[] Wave30 => this._Wave30;

  public int[] Level30 => this._Level30;

  public int[] Count30 => this._Count30;

  public EnemyArea[] AreaName30 => this._AreaName30;

  public override void OnAfterSerialized()
  {
  }
}
