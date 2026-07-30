// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelParameterData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelParameterData
{
  private static LevelSht levelSht => Singleton<LevelManager>.instance.levelSht;

  public static int GetStartFungID(int index)
  {
    return LevelParameterData.levelSht == null || LevelParameterData.levelSht.StartFunGus.Length <= index ? 0 : LevelParameterData.levelSht.StartFunGus[index];
  }

  public static int GetStartCutScene()
  {
    if (LevelParameterData.levelSht == null)
      return 0;
    int[] startCutscene = LevelParameterData.levelSht.StartCutscene;
    return startCutscene == null ? 0 : startCutscene[0];
  }

  public static int GetInitialCutScene()
  {
    if (LevelParameterData.levelSht == null)
      return 0;
    int[] initialCutscene = LevelParameterData.levelSht.InitialCutscene;
    return initialCutscene == null ? 0 : initialCutscene[0];
  }

  public static int GetLinkTimeline(int index)
  {
    return LevelParameterData.levelSht == null || LevelParameterData.levelSht.LinkTimeline == null || index >= LevelParameterData.levelSht.LinkTimeline.Length ? 0 : LevelParameterData.levelSht.LinkTimeline[index];
  }

  public static int GetBattleCutscenes(int index)
  {
    return LevelParameterData.levelSht == null || LevelParameterData.levelSht.BattleCutscenes == null || index >= LevelParameterData.levelSht.BattleCutscenes.Length ? 0 : LevelParameterData.levelSht.BattleCutscenes[index];
  }

  public static int GetEndCutScene()
  {
    if (LevelParameterData.levelSht == null)
      return 0;
    int[] endCutscene = LevelParameterData.levelSht.EndCutscene;
    return endCutscene == null ? 0 : endCutscene[0];
  }
}
