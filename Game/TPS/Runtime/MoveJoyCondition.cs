// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MoveJoyCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class MoveJoyCondition : ISkillControlCondition
{
  public MoveJoyCondition.EJoyType JoyType;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    if (!(skillUnit.OriginalCreator is CharacterUnit originalCreator))
      return false;
    switch (this.JoyType)
    {
      case MoveJoyCondition.EJoyType.None:
        return (double) originalCreator.beObject.CharacterLocomotionHandler.HorizontalMovement == 0.0 && (double) originalCreator.beObject.CharacterLocomotionHandler.ForwardMovement == 0.0;
      case MoveJoyCondition.EJoyType.MoveX:
        return (double) originalCreator.beObject.CharacterLocomotionHandler.HorizontalMovement != 0.0;
      case MoveJoyCondition.EJoyType.MoveY:
        return (double) originalCreator.beObject.CharacterLocomotionHandler.ForwardMovement != 0.0;
      case MoveJoyCondition.EJoyType.MoveXAndY:
        return (double) originalCreator.beObject.CharacterLocomotionHandler.HorizontalMovement > 0.0 && (double) originalCreator.beObject.CharacterLocomotionHandler.ForwardMovement > 0.0;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public enum EJoyType
  {
    None,
    MoveX,
    MoveY,
    MoveXAndY,
  }
}
