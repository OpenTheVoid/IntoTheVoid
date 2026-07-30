// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SetCameraRotateRatio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SetCameraRotateRatio : SkillControlComponent
{
  public Vector2 ratio;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (this.IsStartFrame(curFrame))
      Singleton<CameraManager>.instance.ProgramRotateRatio = this.ratio;
    if (!this.IsEndFrame(curFrame))
      return;
    Singleton<CameraManager>.instance.ProgramRotateRatio = Vector2.one;
  }

  public override void Stop(SkillUnitBase skillUnit, int curFrame)
  {
    Singleton<CameraManager>.instance.ProgramRotateRatio = Vector2.one;
  }
}
