// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelChestlingData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelChestlingData
{
  public int chestlingCount { get; private set; }

  public int GetMaxChestling()
  {
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    return (levelSht != null ? (levelSht.Chestling != 1 ? 1 : 0) : 1) != 0 || new Random().NextDouble() > (double) GameConfigUtilities.ChestlingConfig[0] ? 0 : this.chestlingCount;
  }

  public bool GetChestlingItemPool(out int itemPoolID)
  {
    itemPoolID = 0;
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    if (levelSht == null)
      return false;
    PoolSht poolSht = Singleton<ExcelDataLoader>.GetInstance().Get<PoolSht>(levelSht.ChestlingSpawnPool);
    if (poolSht == null)
      return false;
    InteractionLevelSht interactionLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<InteractionLevelSht>(poolSht.SubItem[0]);
    if (interactionLevelSht == null)
      return false;
    itemPoolID = interactionLevelSht.DropItemPool;
    return true;
  }

  public void SetChestlingData(int chestlingCount) => this.chestlingCount = chestlingCount;
}
