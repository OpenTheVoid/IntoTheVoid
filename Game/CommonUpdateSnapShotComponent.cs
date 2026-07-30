// Decompiled with JetBrains decompiler
// Type: CommonUpdateSnapShotComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class CommonUpdateSnapShotComponent : CommonComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<CommonUpdateSnapShotComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    switch (this.Self)
    {
      case EntityUnit entityUnit:
        entityUnit.SnapShot = BeUnitSnapShot.SnapShotUpDate(entityUnit.OriginalCreator);
        break;
      case BuffUnit buffUnit:
        buffUnit.SnapShot = BeUnitSnapShot.SnapShotUpDate(buffUnit.OriginalCreator);
        break;
      case SkillUnitBase skillUnitBase:
        skillUnitBase.SnapShot = BeUnitSnapShot.SnapShotUpDate(skillUnitBase.OriginalCreator);
        break;
    }
    return true;
  }

  public override bool OnExit() => true;
}
