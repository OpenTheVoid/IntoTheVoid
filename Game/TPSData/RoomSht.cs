// Decompiled with JetBrains decompiler
// Type: TPSData.RoomSht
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
public class RoomSht : EERowData
{
  [SerializeField]
  private int _ID;
  [SerializeField]
  private string _Name;
  [SerializeField]
  private nRoomFlag _nRoomFlag;
  [SerializeField]
  private RoomType _RoomType;
  [SerializeField]
  private int _StateIcon;
  [SerializeField]
  private int _AmbientSounds;
  [SerializeField]
  private int _BattleSounds;
  [SerializeField]
  private int _PeaceSounds;
  [SerializeField]
  private int _GateGroup;
  [SerializeField]
  private int _MinPeaceGate;
  [SerializeField]
  private int _MinBattleGate;
  [SerializeField]
  private nRoomFlag[] _GatetoFlag;
  [SerializeField]
  private PointCost _PointCost;
  [SerializeField]
  private float _RoomNodeFix;
  [SerializeField]
  private int _BaseRTPC;
  [SerializeField]
  private int _MainCameraFar;
  [SerializeField]
  private int _PCLightMap;
  [SerializeField]
  private int _MobileLightMap;
  [SerializeField]
  private int _RoomRes;
  [SerializeField]
  private int _RootPick;
  [SerializeField]
  private int[] _EnemyGroup;
  [SerializeField]
  private int[] _InteractionGroup;
  [SerializeField]
  private int _DefaultAddSpawner;
  [SerializeField]
  private int _AirNavmesh;
  [SerializeField]
  private int _MultipleNavmeshAmount;
  [SerializeField]
  private int _MultipleAirNavmeshCount;
  [SerializeField]
  private int[] _EnemyLevel;
  [SerializeField]
  private int[] _EnemySpawner;
  [SerializeField]
  private int[] _EnemySet;
  [SerializeField]
  private int[] _InteractionSpawner;
  [SerializeField]
  private int[] _InteractionPool;
  [SerializeField]
  private int _TrashSpawner;
  [SerializeField]
  private int _EntitySpawner;
  [SerializeField]
  private int _EntityPool;
  [SerializeField]
  private int[] _TrapPool;
  [SerializeField]
  private int _TrapSpawner;
  [SerializeField]
  private float[] _PosShifting;
  [SerializeField]
  private bool _NotEnemyShowVoc;
  [SerializeField]
  private int[] _MiniMapLink;
  [SerializeField]
  private int[] _PowerUpPool;
  [SerializeField]
  private int[] _PowerUpPoolRate;
  [SerializeField]
  private RogueRoomType _RogueRoomType;
  [SerializeField]
  private float _CityMaxMapScale;
  [SerializeField]
  private float _BattleMinimapScale;
  [SerializeField]
  private float _FrameRadarRangeScaleControl;
  [SerializeField]
  private bool _Backable;

  public int ID => this._ID;

  public string Name => this._Name;

  public nRoomFlag nRoomFlag => this._nRoomFlag;

  public RoomType RoomType => this._RoomType;

  public int StateIcon => this._StateIcon;

  public int AmbientSounds => this._AmbientSounds;

  public int BattleSounds => this._BattleSounds;

  public int PeaceSounds => this._PeaceSounds;

  public int GateGroup => this._GateGroup;

  public int MinPeaceGate => this._MinPeaceGate;

  public int MinBattleGate => this._MinBattleGate;

  public nRoomFlag[] GatetoFlag => this._GatetoFlag;

  public PointCost PointCost => this._PointCost;

  public float RoomNodeFix => this._RoomNodeFix;

  public int BaseRTPC => this._BaseRTPC;

  public int MainCameraFar => this._MainCameraFar;

  public int PCLightMap => this._PCLightMap;

  public int MobileLightMap => this._MobileLightMap;

  public int RoomRes => this._RoomRes;

  public int RootPick => this._RootPick;

  public int[] EnemyGroup => this._EnemyGroup;

  public int[] InteractionGroup => this._InteractionGroup;

  public int DefaultAddSpawner => this._DefaultAddSpawner;

  public int AirNavmesh => this._AirNavmesh;

  public int MultipleNavmeshAmount => this._MultipleNavmeshAmount;

  public int MultipleAirNavmeshCount => this._MultipleAirNavmeshCount;

  public int[] EnemyLevel => this._EnemyLevel;

  public int[] EnemySpawner => this._EnemySpawner;

  public int[] EnemySet => this._EnemySet;

  public int[] InteractionSpawner => this._InteractionSpawner;

  public int[] InteractionPool => this._InteractionPool;

  public int TrashSpawner => this._TrashSpawner;

  public int EntitySpawner => this._EntitySpawner;

  public int EntityPool => this._EntityPool;

  public int[] TrapPool => this._TrapPool;

  public int TrapSpawner => this._TrapSpawner;

  public float[] PosShifting => this._PosShifting;

  public bool NotEnemyShowVoc => this._NotEnemyShowVoc;

  public int[] MiniMapLink => this._MiniMapLink;

  public int[] PowerUpPool => this._PowerUpPool;

  public int[] PowerUpPoolRate => this._PowerUpPoolRate;

  public RogueRoomType RogueRoomType => this._RogueRoomType;

  public float CityMaxMapScale => this._CityMaxMapScale;

  public float BattleMinimapScale => this._BattleMinimapScale;

  public float FrameRadarRangeScaleControl => this._FrameRadarRangeScaleControl;

  public bool Backable => this._Backable;

  public override void OnAfterSerialized()
  {
  }
}
