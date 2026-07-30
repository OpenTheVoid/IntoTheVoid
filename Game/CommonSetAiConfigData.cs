// Decompiled with JetBrains decompiler
// Type: CommonSetAiConfigData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetAiConfigData : CommonComponentBase
{
  public SharedPVector3 m_SkillTargetPos;
  public SharedPInt FloatVal1;
  public SharedPBool IsBuffTarget;

  public override void OnAwake(int uid)
  {
    this.m_SkillTargetPos?.SafeSetReferenceID(uid);
    this.FloatVal1?.SafeSetReferenceID(uid);
    this.IsBuffTarget?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetAiConfigData commonSetAiConfigData = ReferencePool.Acquire<CommonSetAiConfigData>();
    commonSetAiConfigData.m_SkillTargetPos = this.m_SkillTargetPos?.Copy();
    commonSetAiConfigData.FloatVal1 = this.FloatVal1?.Copy();
    commonSetAiConfigData.IsBuffTarget = this.IsBuffTarget?.Copy();
    return (IComponent) commonSetAiConfigData;
  }

  public override void Clear()
  {
    SharedPVector3 skillTargetPos = this.m_SkillTargetPos;
    if (skillTargetPos != null)
      ((IReference) skillTargetPos).Release();
    SharedPInt floatVal1 = this.FloatVal1;
    if (floatVal1 != null)
      ((IReference) floatVal1).Release();
    SharedPBool isBuffTarget = this.IsBuffTarget;
    if (isBuffTarget == null)
      return;
    ((IReference) isBuffTarget).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool isBuffTarget = this.IsBuffTarget;
    if ((isBuffTarget != null ? (isBuffTarget.Value ? 1 : 0) : 0) != 0)
    {
      if (this.Owner is BeAIUnit owner)
      {
        if (this.m_SkillTargetPos != null)
          owner.aiData?.aiConfig?.SetSkillTargetPos(this.m_SkillTargetPos.Value);
        if (this.FloatVal1 != null)
          owner.aiData?.aiConfig?.SetShared_FloatVal1(this.FloatVal1.Value);
      }
    }
    else if (this.Caster is BeAIUnit caster)
    {
      if (this.m_SkillTargetPos != null)
        caster.aiData?.aiConfig?.SetSkillTargetPos(this.m_SkillTargetPos.Value);
      if (this.FloatVal1 != null)
        caster.aiData?.aiConfig?.SetShared_FloatVal1(this.FloatVal1.Value);
    }
    return true;
  }

  public override bool OnExit() => true;
}
