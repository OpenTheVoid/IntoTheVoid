// Decompiled with JetBrains decompiler
// Type: CommonBlockInputMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class CommonBlockInputMoveComponent : CommonComponentBase
{
  public SharedPBool isEnable;
  public SharedPBool Team;

  public override void EditorInit() => this.isEnable = (SharedPBool) null;

  public override void OnAwake(int uid)
  {
    this.isEnable?.SafeSetReferenceID(uid);
    this.Team?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonBlockInputMoveComponent inputMoveComponent = ReferencePool.Acquire<CommonBlockInputMoveComponent>();
    inputMoveComponent.isEnable = this.isEnable?.Copy();
    inputMoveComponent.Team = this.Team?.Copy();
    return (IComponent) inputMoveComponent;
  }

  public override void Clear()
  {
    SharedPBool isEnable = this.isEnable;
    if (isEnable != null)
      ((IReference) isEnable).Release();
    SharedPBool team = this.Team;
    if (team == null)
      return;
    ((IReference) team).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool team = this.Team;
    if ((team != null ? (team.Value ? 1 : 0) : 0) != 0)
    {
      foreach (CharacterUnit self in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
      {
        if (self != null && !self.IsDead)
        {
          if (this.isEnable != null && this.isEnable.Value)
            self.AddState(StateFlag.BlockInputMove);
          else
            self.RemoveState(StateFlag.BlockInputMove);
        }
      }
    }
    else
    {
      SelfUnit character = Singleton<CharacterManager>.instance.Character;
      if (this.isEnable != null && this.isEnable.Value)
        character.AddState(StateFlag.BlockInputMove);
      else
        character.RemoveState(StateFlag.BlockInputMove);
    }
    return true;
  }

  public override bool OnExit() => true;
}
