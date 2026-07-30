// Decompiled with JetBrains decompiler
// Type: ThreatModifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle.Manager;

#nullable disable
public class ThreatModifier : 
  IUnitModifier,
  IDynamicReference,
  IDynamicCopy<IUnitModifier>,
  IReference
{
  public SharedPInt m_BaseThreat;
  public SharedPInt m_ThreatSwitch;

  public void SafeSetReferenceID(int uid)
  {
    this.m_BaseThreat?.SafeSetReferenceID(uid);
    this.m_ThreatSwitch?.SafeSetReferenceID(uid);
  }

  public IUnitModifier Copy()
  {
    ThreatModifier threatModifier = ReferencePool.Acquire<ThreatModifier>();
    threatModifier.m_BaseThreat = this.m_BaseThreat?.Copy();
    threatModifier.m_ThreatSwitch = this.m_ThreatSwitch?.Copy();
    return (IUnitModifier) threatModifier;
  }

  public void Clear()
  {
    SharedPInt baseThreat = this.m_BaseThreat;
    if (baseThreat != null)
      ((IReference) baseThreat).Release();
    SharedPInt threatSwitch = this.m_ThreatSwitch;
    if (threatSwitch == null)
      return;
    ((IReference) threatSwitch).Release();
  }

  public void Modifier(BeUnit beUnit)
  {
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
      return;
    if (this.m_BaseThreat != null)
      Singleton<ThreatManager>.instance.ChangeUnitThreatBase(beUnit, (float) this.m_BaseThreat.Value);
    if (this.m_ThreatSwitch == null)
      return;
    Singleton<ThreatManager>.instance.ChangeTargetThreatSwitch(beUnit, this.m_ThreatSwitch.Value);
  }
}
