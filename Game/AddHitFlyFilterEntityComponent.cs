// Decompiled with JetBrains decompiler
// Type: AddHitFlyFilterEntityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class AddHitFlyFilterEntityComponent : BuffComponentBase
{
  public SharedPBeUnit Target;
  public SharedPInt EntityID;

  public override void OnAwake(int uid)
  {
    this.EntityID?.SafeSetReferenceID(uid);
    this.Target?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    AddHitFlyFilterEntityComponent filterEntityComponent = ReferencePool.Acquire<AddHitFlyFilterEntityComponent>();
    filterEntityComponent.EntityID = this.EntityID?.Copy();
    filterEntityComponent.Target = this.Target?.Copy();
    return (IComponent) filterEntityComponent;
  }

  public override void Clear()
  {
    SharedPInt entityId = this.EntityID;
    if (entityId != null)
      ((IReference) entityId).Release();
    SharedPBeUnit target = this.Target;
    if (target == null)
      return;
    ((IReference) target).Release();
  }

  public override bool OnEnter()
  {
    if ((this.Target != null ? this.Target.Value : this.m_BuffTarget) is BeAIUnit beAiUnit)
      beAiUnit.beObject.AddHitFlyFilterEntity(this.EntityID.Value);
    return true;
  }

  public override bool OnExit() => true;
}
