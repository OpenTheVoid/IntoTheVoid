// Decompiled with JetBrains decompiler
// Type: BattleModeData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
public class BattleModeData
{
  public static BattleModeData BattleModeFac(LevelSht levelSht)
  {
    switch (levelSht.LevelType)
    {
      case LevelType.Survive:
        return (BattleModeData) new SurvivalMode(levelSht);
      case LevelType.Rogue:
        return (BattleModeData) new RogueMode(levelSht);
      case LevelType.TimeLimit:
        return (BattleModeData) new TimeLimitMode(levelSht);
      case LevelType.Assassinate:
        return (BattleModeData) new AssassinateMode(levelSht);
      default:
        return (BattleModeData) new NormalMode(levelSht);
    }
  }

  public LevelSht levelSht { get; protected set; }

  public BattleModeData(LevelSht levelSht) => this.levelSht = levelSht;

  public virtual void Dispose() => this.levelSht = (LevelSht) null;
}
