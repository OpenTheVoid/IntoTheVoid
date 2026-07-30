// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SupportSkillChangeCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class SupportSkillChangeCharacter : SkillChangeCharacter
{
  public override void OnBeforeChangeCharacterEvent(
    CacheCharacterData Context,
    CharacterUnit curCharacter)
  {
    Context.StorePosAndRot(curCharacter);
    Context.StoreAnimatorState(curCharacter);
    Context.StoreState(curCharacter);
    Context.StoreAirState(curCharacter);
    Context.StoreLocomotionState(curCharacter);
    Context.StoreFocus(curCharacter);
  }

  public override void BeforeChangeCharacter(CacheCharacterData Context) => this.PlayAudio();
}
