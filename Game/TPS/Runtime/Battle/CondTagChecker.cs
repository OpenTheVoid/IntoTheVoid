// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondTagChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondTagChecker : ConditionBase
{
  public SharedPString Tag;
  public SharedPString TagValue;

  public override void OnAwake(int uid)
  {
    this.Tag?.SafeSetReferenceID(uid);
    this.TagValue?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPString tag = this.Tag;
    if (tag != null)
      ((IReference) tag).Release();
    SharedPString tagValue = this.TagValue;
    if (tagValue == null)
      return;
    ((IReference) tagValue).Release();
  }

  public override bool OnCondition()
  {
    string unitTag = GameTagManager.GetUnitTag(this.GetOwnerFromUnit(), this.Tag?.Value);
    return unitTag != null && unitTag == this.TagValue?.Value;
  }

  public override IConditionComponent Copy()
  {
    CondTagChecker condTagChecker = ReferencePool.Acquire<CondTagChecker>();
    condTagChecker.Tag = this.Tag?.Copy();
    condTagChecker.TagValue = this.TagValue?.Copy();
    return (IConditionComponent) condTagChecker;
  }
}
