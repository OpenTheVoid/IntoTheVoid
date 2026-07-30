// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BulletTimer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class BulletTimer : SkillControlComponent
{
  public float Speed;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (!this.CanTrigger(skillUnit, curFrame, snapShot, reEnter))
      return;
    if ((double) this.Speed == 0.0)
      LogManager.LogError("子弹时间速度为 0 ！！！！");
    GameGlobalManager.GlobalTimeScale = this.Speed;
  }
}
