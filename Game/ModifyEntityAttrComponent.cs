// Decompiled with JetBrains decompiler
// Type: ModifyEntityAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;

#nullable disable
public class ModifyEntityAttrComponent : EntityComponentBase
{
  public SharedPBeUnit target;
  public EntityAttrEnum attrType;
  public SharedPInt dmgMult;

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.dmgMult?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ModifyEntityAttrComponent entityAttrComponent = ReferencePool.Acquire<ModifyEntityAttrComponent>();
    entityAttrComponent.target = this.target?.Copy();
    entityAttrComponent.attrType = this.attrType;
    entityAttrComponent.dmgMult = this.dmgMult?.Copy();
    return (IComponent) entityAttrComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPInt dmgMult = this.dmgMult;
    if (dmgMult == null)
      return;
    ((IReference) dmgMult).Release();
  }

  public override bool OnEnter()
  {
    this.ModifyEntityAttrComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ModifyEntityAttrComponent>("ModifyEntityAttrComponent_OnExit", this);
    return base.OnExit();
  }

  private void ModifyEntityAttrComponentOnEnter(ModifyEntityAttrComponent com)
  {
    if (com.target == null)
      LogManager.ECLogError((EntityComponentBase) com, "[修改实体数值] ---> ModifyEntityAttrComponentOnEnter <--- /n com.target = null");
    else
      ((EntityUnit) com.target.Value).ComMult *= (float) com.dmgMult.Value;
  }
}
