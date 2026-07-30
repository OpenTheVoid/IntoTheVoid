// Decompiled with JetBrains decompiler
// Type: CommonSetUnitGameEventTagComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetUnitGameEventTagComponent : CommonComponentBase
{
  public SharedPBeUnit target;
  public string tag;
  public SharedPString tagValue;
  public SharedPBool dontRemove;

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.tagValue?.SafeSetReferenceID(uid);
    this.dontRemove?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetUnitGameEventTagComponent eventTagComponent = ReferencePool.Acquire<CommonSetUnitGameEventTagComponent>();
    eventTagComponent.tag = this.tag;
    eventTagComponent.target = this.target?.Copy();
    eventTagComponent.tagValue = this.tagValue?.Copy();
    eventTagComponent.dontRemove = this.dontRemove?.Copy();
    return (IComponent) eventTagComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPString tagValue = this.tagValue;
    if (tagValue != null)
      ((IReference) tagValue).Release();
    SharedPBool dontRemove = this.dontRemove;
    if (dontRemove == null)
      return;
    ((IReference) dontRemove).Release();
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = this.target?.Value ?? (BeUnit) null;
    if (beUnit == null)
      return false;
    GameTagManager.SetUnitTag(beUnit, this.tag, this.tagValue?.Value ?? "");
    return true;
  }

  public override bool OnExit()
  {
    SharedPBool dontRemove = this.dontRemove;
    if ((dontRemove != null ? (dontRemove.Value ? 1 : 0) : 0) == 0)
    {
      BeUnit beUnit = this.target?.Value ?? (BeUnit) null;
      if (beUnit == null)
        return false;
      GameTagManager.SetUnitTag(beUnit, this.tag, (string) null);
    }
    return true;
  }
}
