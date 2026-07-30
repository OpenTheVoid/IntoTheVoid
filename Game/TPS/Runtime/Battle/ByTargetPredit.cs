// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ByTargetPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class ByTargetPredit : IBeUnitPredict
{
  public TargetType m_TargetType;
  public SharedPBeUnit m_casterTarget;
  public SharedPBeUnit m_entityTarget;

  protected override bool _invoke(BeUnit unit)
  {
    BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(this.m_casterTarget?.Value, (BaseUnit) this.m_entityTarget?.Value, this.m_TargetType);
    return unitByType != null && unitByType == unit;
  }

  public override IBeUnitPredict Copy()
  {
    ByTargetPredit byTargetPredit = ReferencePool.Acquire<ByTargetPredit>();
    byTargetPredit.m_Reverse = this.m_Reverse;
    byTargetPredit.m_TargetType = this.m_TargetType;
    byTargetPredit.m_casterTarget = this.m_casterTarget?.Copy();
    byTargetPredit.m_entityTarget = this.m_entityTarget?.Copy();
    return (IBeUnitPredict) byTargetPredit;
  }

  public override void Clear()
  {
    SharedPBeUnit casterTarget = this.m_casterTarget;
    if (casterTarget != null)
      ((IReference) casterTarget).Release();
    SharedPBeUnit entityTarget = this.m_entityTarget;
    if (entityTarget == null)
      return;
    ((IReference) entityTarget).Release();
  }

  public override void SafeSetReferenceID(int UID)
  {
    this.m_casterTarget?.SafeSetReferenceID(UID);
    this.m_entityTarget?.SafeSetReferenceID(UID);
  }
}
