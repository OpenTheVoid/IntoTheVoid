// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondBeUnitisBattleCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondBeUnitisBattleCharacter : ConditionBase
{
  public SharedPBeUnit CheckTarget;
  public SharedPBool Trigger;

  public override void EditorInit()
  {
    this.CheckTarget = SharedPBeUnit.Acquire();
    this.Trigger = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.CheckTarget?.SafeSetReferenceID(uid);
    this.Trigger?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPBeUnit checkTarget = this.CheckTarget;
    if (checkTarget != null)
      ((IReference) checkTarget).Release();
    SharedPBool trigger = this.Trigger;
    if (trigger == null)
      return;
    ((IReference) trigger).Release();
  }

  public override IConditionComponent Copy()
  {
    CondBeUnitisBattleCharacter unitisBattleCharacter = ReferencePool.Acquire<CondBeUnitisBattleCharacter>();
    unitisBattleCharacter.CheckTarget = this.CheckTarget?.Copy();
    unitisBattleCharacter.Trigger = this.Trigger?.Copy();
    return (IConditionComponent) unitisBattleCharacter;
  }

  public override bool OnCondition()
  {
    BeUnit beUnit = this.CheckTarget?.Value ?? this.GetOwnerFromUnit();
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      bool flag = false;
      if (beUnit == Singleton<CharacterManager>.instance.Character)
      {
        flag = true;
      }
      else
      {
        foreach (KeyValuePair<int, PlayerTeam> playerTeam1 in Singleton<RoomManagerDemo>.instance.playerTeams)
        {
          int num;
          PlayerTeam playerTeam2;
          playerTeam1.Deconstruct(out num, out playerTeam2);
          if (playerTeam2.CurPlayer == beUnit)
          {
            flag = true;
            break;
          }
        }
      }
      return flag == !this.Trigger.Value;
    }
    return beUnit == Singleton<CharacterManager>.instance.Character == !this.Trigger.Value;
  }
}
