// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PreloadCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSFramework;

#nullable disable
namespace TPS.RunTime;

public class PreloadCharacter : OnlyChangeCharacter
{
  public override void ShowPrefab(int charaID, SkillIndex skillIndex, CharacterUnit charaUnit)
  {
    switch (charaUnit)
    {
      case SelfUnit beUnit1:
        if (LevelManager.InCity)
        {
          EntityExtension.ShowCityCharacter(charaID, beUnit1);
          break;
        }
        EntityExtension.ShowCharacter(charaID, beUnit1);
        break;
      case PlayerUnit beUnit2:
        if (LevelManager.InCity)
        {
          EntityExtension.ShowCityPlayer(charaID, beUnit2);
          break;
        }
        EntityExtension.ShowBattlePlayer(charaID, beUnit2);
        break;
    }
  }

  public override void ShowPrefabAfter(CharacterUnit nextCharacter)
  {
    Singleton<TeamManager>.GetInstance().AddCharacter(nextCharacter);
  }
}
