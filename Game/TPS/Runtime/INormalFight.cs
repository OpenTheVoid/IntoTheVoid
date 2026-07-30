// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.INormalFight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Level;

#nullable disable
namespace TPS.RunTime;

public interface INormalFight : 
  ILevelFight,
  ILevelMechaInter,
  ILevelServantInter,
  ILevelPetInter,
  ISubLevel,
  ILevelInterface,
  ILevelStalkerInter
{
  List<int> wallaceBuffData { get; }

  LevelTowerData levelTowerData { get; }

  LevelAlertInfoData levelAlertInfoData { get; }

  LevelEntityRelicDecorate levelEntityRelicData { get; }

  LevelEmyBuffDecorate levelEmyBuffData { get; }

  void SetLevelTower(Dictionary<int, ItemData> characterIDs);

  void SetAlertInfo();

  ItemData GetTowerItemData(int alliedLevelShtID);

  bool GetTowerModBuff(int alliedLevelID, out Dictionary<int, int> modData);
}
