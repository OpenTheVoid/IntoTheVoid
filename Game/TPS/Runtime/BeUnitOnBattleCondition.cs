// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitOnBattleCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class BeUnitOnBattleCondition : ISkillControlCondition
{
  public bool OnBattle;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    return Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle ? (this.OnBattle ? !skillUnit.OriginCreate.Invalid() : skillUnit.OriginCreate.Invalid()) : (this.OnBattle ? skillUnit.OriginalCreator == Singleton<CharacterManager>.GetInstance().Character : skillUnit.OriginalCreator != Singleton<CharacterManager>.GetInstance().Character);
  }
}
