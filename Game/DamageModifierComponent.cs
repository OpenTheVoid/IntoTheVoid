// Decompiled with JetBrains decompiler
// Type: DamageModifierComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class DamageModifierComponent : BuffComponentBase
{
  public SharedPFloat m_FixedDmgNum;
  public SharedPBool m_IsAttacker;

  public override void EditorInit()
  {
    this.m_FixedDmgNum = SharedPFloat.Acquire();
    this.m_IsAttacker = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_FixedDmgNum?.SafeSetReferenceID(uid);
    this.m_IsAttacker?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DamageModifierComponent modifierComponent = ReferencePool.Acquire<DamageModifierComponent>();
    modifierComponent.m_FixedDmgNum = this.m_FixedDmgNum?.Copy();
    modifierComponent.m_IsAttacker = this.m_IsAttacker?.Copy();
    return (IComponent) modifierComponent;
  }

  public override void Clear()
  {
    SharedPFloat fixedDmgNum = this.m_FixedDmgNum;
    if (fixedDmgNum != null)
      ((IReference) fixedDmgNum).Release();
    SharedPBool isAttacker = this.m_IsAttacker;
    if (isAttacker == null)
      return;
    ((IReference) isAttacker).Release();
  }

  public override bool OnEnter()
  {
    this.OnBeforeCalDmg();
    return base.OnEnter();
  }

  private void OnBeforeCalDmg()
  {
    if (this.m_IsAttacker == null)
      LogManager.BCLogError((BuffComponentBase) this, "m_IsAttacker数据有问题！！");
    else if (this.m_IsAttacker.Value)
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!this.m_Buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.CalculateGiveDamageAfter, out damageInfoCache))
        return;
      this.SetFixedDmg(damageInfoCache.DamageProcessInfo);
    }
    else
    {
      EventParams.DamageInfoCache damageInfoCache;
      if (!this.m_Buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.CalculateBeGiveDamageAfter, out damageInfoCache))
        return;
      this.SetFixedDmg(damageInfoCache.DamageProcessInfo);
    }
  }

  private void SetFixedDmg(DamageProcessInfo dmgProcessInfo)
  {
    if (dmgProcessInfo == null)
    {
      LogManager.BCLogError((BuffComponentBase) this, "CalculateGiveDamageAfter！！");
    }
    else
    {
      if (this.m_FixedDmgNum == null)
        return;
      dmgProcessInfo.AddFlag(DamageFlag.FixedDmg);
      float fixedDamage = this.m_FixedDmgNum.Value;
      dmgProcessInfo.ReCalculateByFixedDamage(fixedDamage);
    }
  }
}
