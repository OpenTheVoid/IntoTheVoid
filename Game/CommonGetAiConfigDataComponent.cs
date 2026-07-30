// Decompiled with JetBrains decompiler
// Type: CommonGetAiConfigDataComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetAiConfigDataComponent : CommonComponentBase
{
  public SharedPVector3 m_SkillTargetPos;

  public override void OnAwake(int uid) => this.m_SkillTargetPos?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonGetAiConfigDataComponent configDataComponent = ReferencePool.Acquire<CommonGetAiConfigDataComponent>();
    configDataComponent.m_SkillTargetPos = this.m_SkillTargetPos?.Copy();
    return (IComponent) configDataComponent;
  }

  public override void Clear()
  {
    SharedPVector3 skillTargetPos = this.m_SkillTargetPos;
    if (skillTargetPos == null)
      return;
    ((IReference) skillTargetPos).Release();
  }

  public override bool OnEnter()
  {
    if (this.Caster is BeAIUnit caster && this.m_SkillTargetPos != null)
      this.m_SkillTargetPos.SetValue(caster.aiData?.aiConfig?.GetSkillTargetPos() ?? Vector3.zero);
    return true;
  }

  public override bool OnExit() => true;
}
