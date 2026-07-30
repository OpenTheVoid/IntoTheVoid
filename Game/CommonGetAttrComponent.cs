// Decompiled with JetBrains decompiler
// Type: CommonGetAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
public class CommonGetAttrComponent : CommonComponentBase
{
  public SharedPBeUnit BeUnit;
  public AttributeType m_Attr;
  public SharedPFloat R_AttrValue;

  public override void EditorInit() => this.R_AttrValue = SharedPFloat.Acquire();

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    ComponentType contextType = CommonComponentBase.GetContextType(context);
    bool flag = false;
    if (this.BeUnit != null)
    {
      TPS.RunTime.BeUnit target = this.BeUnit.GetValue(uid);
      if (target != null)
      {
        flag = true;
        this.GetAttr(target, uid);
      }
    }
    if (flag)
      return;
    switch (contextType)
    {
      case ComponentType.Entity:
        if (!(context is EntityUnit entityUnit))
          break;
        this.GetAttr(entityUnit.OriginalCreator, uid);
        break;
      case ComponentType.SKill:
        if (!(context is SkillUnitBase skillUnitBase))
          break;
        this.GetAttr(skillUnitBase.OriginalCreator, uid);
        break;
      case ComponentType.Buff:
        if (!(context is BuffUnit buffUnit))
          break;
        this.GetAttr(buffUnit.Target?.GetBeUnit(), uid);
        break;
    }
  }

  public override bool OnEnter() => true;

  private bool GetAttr(TPS.RunTime.BeUnit target, int uid)
  {
    if (target == null)
      return false;
    float attrValue = target.GetAttrValue(this.m_Attr, AttributeStateType.Final, false);
    this.R_AttrValue?.SetValue(uid, attrValue);
    return true;
  }
}
