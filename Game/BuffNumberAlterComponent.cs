// Decompiled with JetBrains decompiler
// Type: BuffNumberAlterComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class BuffNumberAlterComponent : BuffComponentBase
{
  public SharedPBeUnit DynamicTarget;
  public AttributeType eType;
  public SharedPFloat number;
  public SharedPFloat Mult;
  private int m_AddCount;

  public override void EditorInit()
  {
    this.number = ReferencePool.Acquire<SharedPFloat>();
    this.Mult = ReferencePool.Acquire<SharedPFloat>();
  }

  public override void OnAwake(int uid)
  {
    this.DynamicTarget?.SafeSetReferenceID(uid);
    this.number?.SafeSetReferenceID(uid);
    this.Mult?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffNumberAlterComponent numberAlterComponent = ReferencePool.Acquire<BuffNumberAlterComponent>();
    numberAlterComponent.DynamicTarget = this.DynamicTarget?.Copy();
    numberAlterComponent.eType = this.eType;
    numberAlterComponent.number = this.number?.Copy();
    numberAlterComponent.Mult = this.Mult?.Copy();
    return (IComponent) numberAlterComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit dynamicTarget = this.DynamicTarget;
    if (dynamicTarget != null)
      ((IReference) dynamicTarget).Release();
    SharedPFloat number = this.number;
    if (number != null)
      ((IReference) number).Release();
    SharedPFloat mult = this.Mult;
    if (mult == null)
      return;
    ((IReference) mult).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Buff == null || this.m_Buff.Target == null)
      return false;
    BeUnit beUnit = this.m_Buff.Target.GetBeUnit();
    SharedPBeUnit dynamicTarget = this.DynamicTarget;
    if (dynamicTarget != null && dynamicTarget.Value != null)
      beUnit = this.DynamicTarget.Value;
    if (beUnit == null)
      return false;
    SharedPFloat number = this.number;
    double num1 = number != null ? (double) number.Value : 0.0;
    SharedPFloat mult = this.Mult;
    float num2 = mult != null ? mult.Value : 1f;
    double num3 = (double) beUnit.GetAttrValue(this.eType, AttributeStateType.Const, false) * (double) num2;
    float num4 = (float) (num1 + num3);
    beUnit.Attr?.BuffAddValue((int) this.eType, num4, false);
    ++this.m_AddCount;
    return true;
  }

  public override bool OnExit()
  {
    if (this.m_Buff == null || this.m_Buff.Target == null)
      return false;
    BeUnit beUnit = this.m_Buff.Target.GetBeUnit();
    if (beUnit == null)
      return false;
    SharedPFloat number = this.number;
    double num1 = number != null ? (double) number.Value : 0.0;
    SharedPFloat mult = this.Mult;
    float num2 = mult != null ? mult.Value : 1f;
    double num3 = (double) beUnit.GetAttrValue(this.eType, AttributeStateType.Const, false) * (double) num2;
    float num4 = (float) (num1 + num3) * (float) this.m_AddCount;
    beUnit.Attr?.BuffAddValue((int) this.eType, -num4, true);
    this.m_AddCount = 0;
    return true;
  }
}
