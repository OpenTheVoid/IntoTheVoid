// Decompiled with JetBrains decompiler
// Type: CommonGetUnitTag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetUnitTag : CommonComponentBase
{
  public SharedPString Tag;
  public SharedPString R_TagValue;

  public override void OnAwake(int uid)
  {
    this.Tag?.SafeSetReferenceID(uid);
    this.R_TagValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetUnitTag commonGetUnitTag = ReferencePool.Acquire<CommonGetUnitTag>();
    commonGetUnitTag.Tag = this.Tag?.Copy();
    commonGetUnitTag.R_TagValue = this.R_TagValue?.Copy();
    return (IComponent) commonGetUnitTag;
  }

  public override void Clear()
  {
    SharedPString tag = this.Tag;
    if (tag != null)
      ((IReference) tag).Release();
    SharedPString rTagValue = this.R_TagValue;
    if (rTagValue == null)
      return;
    ((IReference) rTagValue).Release();
  }

  public override bool OnEnter()
  {
    this.R_TagValue?.SetValue(GameTagManager.GetUnitTag(this.Self as BeUnit, this.Tag?.Value));
    return base.OnEnter();
  }
}
