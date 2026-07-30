// Decompiled with JetBrains decompiler
// Type: CommonSetUnitTag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetUnitTag : CommonComponentBase
{
  public SharedPString Tag;
  public SharedPString TagValue;

  public override void OnAwake(int uid)
  {
    this.Tag?.SafeSetReferenceID(uid);
    this.TagValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetUnitTag commonSetUnitTag = ReferencePool.Acquire<CommonSetUnitTag>();
    commonSetUnitTag.Tag = this.Tag?.Copy();
    commonSetUnitTag.TagValue = this.TagValue?.Copy();
    return (IComponent) commonSetUnitTag;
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

  public override bool OnEnter()
  {
    GameTagManager.SetUnitTag(this.Caster, this.Tag?.Value, this.TagValue?.Value);
    return base.OnEnter();
  }
}
