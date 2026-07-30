// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillChangeCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class SkillChangeCharacter : NormalChangeCharacter
{
  public override void BeforeChangeCharacter(CacheCharacterData Context)
  {
    Context.CacheCharacterRelicBuffs((CharacterUnit) Singleton<CharacterManager>.instance.Character);
    this.PlayAudio();
  }

  protected void PlayAudio()
  {
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250128, gameObject: Singleton<CharacterManager>.instance.Character.beObject.gameObject);
  }
}
