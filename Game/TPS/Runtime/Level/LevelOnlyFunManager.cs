// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelOnlyFunManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelOnlyFunManager : ISubLevel, ILevelInterface
{
  private LevelModData m_levelModData;
  private LevelChestlingData m_levelChestlingData;
  private LevelSht m_levelSht;
  private int m_levelID;

  public int mainCharaID { get; set; }

  public int support1CharaID { get; set; }

  public int support2CharaID { get; set; }

  public LevelModData levelModData
  {
    get => this.m_levelModData ?? (this.m_levelModData = new LevelModData());
  }

  public LevelSht levelSht
  {
    get
    {
      if (this.m_levelSht == null)
        this.m_levelSht = Singleton<ExcelDataLoader>.instance.Get<LevelSht>(this.levelID);
      return this.m_levelSht;
    }
  }

  public int levelID
  {
    get
    {
      if (this.m_levelID <= 0)
        this.SetLevelID(0);
      return this.m_levelID;
    }
    set => this.m_levelID = value;
  }

  public int chapterID { get; set; }

  private void SetLevelID(int selectLv)
  {
    this.m_levelID = selectLv;
    this.m_levelSht = (LevelSht) null;
    if (this.m_levelID <= 0 || this.levelSht.LinkNode <= 0)
      return;
    this.SetChapterData(Singleton<ExcelDataLoader>.GetInstance().Get<NodeSht>(this.levelSht.LinkNode).City);
  }

  public void AddOtherPlayerData(BeUnit beUnit, ItemData itemData)
  {
  }

  public void AddOtherPlayerData(int beUnitID, ItemData itemData)
  {
  }

  public void SetCharacterSquad(Dictionary<int, ItemData> characterIDs)
  {
  }

  public void ResetCharaModBuffs()
  {
  }

  public int GetBattleMainCharacterID() => this.mainCharaID;

  public List<int> GetAllFightCharacterID() => (List<int>) null;

  public int GetBattleCharactersAmount() => 0;

  public void SetNextLevelData(int nextLevelID) => this.SetLevelID(nextLevelID);

  public void EnterNewLevel(bool repeat)
  {
    if (this.levelSht == null)
      return;
    Singleton<PlotManager>.instance.EnterPlotLevel(this.levelSht);
  }

  public void SetChapterData(int cityID) => this.chapterID = cityID;

  public ItemData GetPreCharacter(int characterID) => (ItemData) null;

  public ItemData GetCharaItemDataByCharacterID(int characterID) => (ItemData) null;

  public ItemData GetCharaItemDataByCharacter(BeUnit unit) => (ItemData) null;

  public void Clear() => this.m_levelModData?.Dispose();

  public void PreExist()
  {
  }
}
