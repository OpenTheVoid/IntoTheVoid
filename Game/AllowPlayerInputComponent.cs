// Decompiled with JetBrains decompiler
// Type: AllowPlayerInputComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class AllowPlayerInputComponent : EntityComponentBase
{
  public SharedPBool m_IsBlockInput;

  public override void EditorInit() => this.m_IsBlockInput = SharedPBool.Acquire();

  public override void OnAwake(int uid) => this.m_IsBlockInput?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    AllowPlayerInputComponent playerInputComponent = ReferencePool.Acquire<AllowPlayerInputComponent>();
    playerInputComponent.m_IsBlockInput = this.m_IsBlockInput?.Copy();
    return (IComponent) playerInputComponent;
  }

  public override void Clear()
  {
    SharedPBool isBlockInput = this.m_IsBlockInput;
    if (isBlockInput == null)
      return;
    ((IReference) isBlockInput).Release();
  }

  public override bool OnEnter()
  {
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if (character == null || character.Invalid())
      return false;
    SharedPBool isBlockInput = this.m_IsBlockInput;
    if ((isBlockInput != null ? (isBlockInput.Value ? 1 : 0) : 0) != 0)
    {
      character.AddState(StateFlag.BlockSkill);
      character.AddState(StateFlag.BlockInputMove);
      character.AddState(StateFlag.BlockInputJump);
      foreach (SkillAbility ability in character.beObject.CharacterLocomotion.GetAbilities<SkillAbility>())
        ability.AddFlag(SkillFlag.BlockSkill);
    }
    else
    {
      character.RemoveState(StateFlag.BlockSkill);
      character.RemoveState(StateFlag.BlockInputMove);
      character.RemoveState(StateFlag.BlockInputJump);
      foreach (SkillAbility ability in character.beObject.CharacterLocomotion.GetAbilities<SkillAbility>())
        ability.RemoveFlag(SkillFlag.BlockSkill);
    }
    return true;
  }

  public override bool OnExit() => true;
}
