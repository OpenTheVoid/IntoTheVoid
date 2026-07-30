// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrainingIndex1ChangeCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSFramework;

#nullable disable
namespace TPS.RunTime;

public class TrainingIndex1ChangeCharacter : TrainingIndex0ChangeCharacter
{
  public override void OnBeforeChangeCharacterEvent(
    CacheCharacterData Context,
    CharacterUnit curCharacter)
  {
  }

  public override void ShowPrefabAfter(CharacterUnit nextCharacter)
  {
    EntityExtension.HideEntityWithLoading(nextCharacter.UID);
  }
}
