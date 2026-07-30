// Decompiled with JetBrains decompiler
// Type: CommonGetInteractUnittByLevelIDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetInteractUnittByLevelIDComponent : CommonComponentBase
{
  public SharedPInt m_TargetExcelID;
  public SharedPBeUnit R_BeUnit;

  public override void OnAwake(int uid)
  {
    this.m_TargetExcelID?.SafeSetReferenceID(uid);
    this.R_BeUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetInteractUnittByLevelIDComponent levelIdComponent = ReferencePool.Acquire<CommonGetInteractUnittByLevelIDComponent>();
    levelIdComponent.m_TargetExcelID = this.m_TargetExcelID?.Copy();
    levelIdComponent.R_BeUnit = this.R_BeUnit?.Copy();
    return (IComponent) levelIdComponent;
  }

  public override void Clear()
  {
    SharedPInt targetExcelId = this.m_TargetExcelID;
    if (targetExcelId != null)
      ((IReference) targetExcelId).Release();
    SharedPBeUnit rBeUnit = this.R_BeUnit;
    if (rBeUnit == null)
      return;
    ((IReference) rBeUnit).Release();
  }

  public override bool OnExit() => true;

  public override bool OnEnter()
  {
    SharedPInt targetExcelId = this.m_TargetExcelID;
    int levelID = targetExcelId != null ? targetExcelId.GetValue() : 0;
    if (levelID == 0)
      return false;
    this.R_BeUnit?.SetValue((BeUnit) Singleton<InteractiveManager>.instance.GetUnitByLevelID(levelID));
    return true;
  }
}
