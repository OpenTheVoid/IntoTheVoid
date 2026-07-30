// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LogicVFXComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class LogicVFXComponent : SkillControlComponent
{
  public EffectComponent[] VFXGroup;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapshot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (!this.CanTrigger(skillUnit, curFrame, snapshot, reEnter))
      return;
    if (this.IsStartFrame(curFrame))
    {
      foreach (EffectComponent effectComponent in this.VFXGroup)
      {
        GameObject gameObject = skillUnit.OriginCreate.beObject.gameObject;
        if (effectComponent.CanStart(gameObject))
        {
          effectComponent.SkillID = skillUnit.ExcelID;
          effectComponent.Enter(gameObject);
        }
      }
    }
    foreach (EffectComponent effectComponent in this.VFXGroup)
    {
      GameObject gameObject = skillUnit.OriginCreate.beObject.gameObject;
      if (effectComponent.CanStart(gameObject))
        effectComponent.TakeEffect(gameObject, skillUnit.SkillSpeed);
    }
  }
}
