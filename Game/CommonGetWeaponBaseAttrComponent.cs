// Decompiled with JetBrains decompiler
// Type: CommonGetWeaponBaseAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonGetWeaponBaseAttrComponent : CommonComponentBase
{
  public SharedPBeUnit BeUnit;
  public SharedPFloat M_Value1;
  public SharedPFloat R_AttrValue;

  public override void EditorInit()
  {
    this.R_AttrValue = SharedPFloat.Acquire();
    this.M_Value1 = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.M_Value1?.SafeSetReferenceID(uid);
    this.R_AttrValue?.SafeSetReferenceID(uid);
    this.BeUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetWeaponBaseAttrComponent baseAttrComponent = ReferencePool.Acquire<CommonGetWeaponBaseAttrComponent>();
    baseAttrComponent.M_Value1 = this.M_Value1?.Copy();
    baseAttrComponent.R_AttrValue = this.R_AttrValue?.Copy();
    baseAttrComponent.BeUnit = this.BeUnit?.Copy();
    return (IComponent) baseAttrComponent;
  }

  public override void Clear()
  {
    SharedPFloat reference = this.M_Value1;
    if (reference != null)
      ((IReference) reference).Release();
    SharedPFloat rAttrValue = this.R_AttrValue;
    if (rAttrValue != null)
      ((IReference) rAttrValue).Release();
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit == null)
      return;
    ((IReference) beUnit).Release();
  }

  public override bool OnEnter()
  {
    if (this.BeUnit == null)
    {
      switch (this.Type)
      {
        case ComponentType.Entity:
          this.GetAttr(this.Self.OriginalCreator);
          break;
        case ComponentType.SKill:
          this.GetAttr(this.Self.OriginalCreator);
          break;
        case ComponentType.Buff:
          this.GetAttr(((BuffUnit) this.Self).Target?.GetBeUnit());
          break;
      }
    }
    else
    {
      TPS.RunTime.BeUnit caster = this.BeUnit?.GetValue();
      if (caster == null)
        LogManager.LogError("@策划 【获取角色武器基础元素和计算元素值】指定目标值为null,请查看配置!" + this.Self.ExcelID.ToString());
      else
        this.GetAttr(caster);
    }
    return base.OnEnter();
  }

  private bool GetAttr(TPS.RunTime.BeUnit caster)
  {
    if (caster is CharacterUnit characterUnit)
    {
      float num1 = 0.0f;
      foreach (float num2 in characterUnit.weaponSht.WeaponElementFlagDmg)
        num1 += num2;
      float num3 = num1 * characterUnit.GetAttrValue(AttributeType.WeaponElementFlagDmgFix, AttributeStateType.Final, false);
      SharedPFloat sharedPfloat = this.M_Value1;
      float num4 = sharedPfloat != null ? sharedPfloat.GetValue() : 1f;
      this.R_AttrValue?.SetValue(num3 * num4);
    }
    else
      LogManager.LogError("@策划 【获取角色武器基础元素和计算元素值】目标不是角色！,请查看配置!" + this.Self.ExcelID.ToString());
    return true;
  }
}
