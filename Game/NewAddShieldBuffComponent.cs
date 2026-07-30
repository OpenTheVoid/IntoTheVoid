// Decompiled with JetBrains decompiler
// Type: NewAddShieldBuffComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Shield;
using TPSData;

#nullable disable
public class NewAddShieldBuffComponent : BuffComponentBase
{
  public NewAddShieldBuffComponent.ShieldSettingBase Shield = (NewAddShieldBuffComponent.ShieldSettingBase) new NewAddShieldBuffComponent.NormalShieldSetting();

  public override void EditorInit() => this.Shield.EditorInit();

  public override void OnAwake(int uid) => this.Shield?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    NewAddShieldBuffComponent shieldBuffComponent = ReferencePool.Acquire<NewAddShieldBuffComponent>();
    shieldBuffComponent.Shield = this.Shield?.Copy();
    return (IComponent) shieldBuffComponent;
  }

  public override void Clear()
  {
    NewAddShieldBuffComponent.ShieldSettingBase shield = this.Shield;
    if (shield == null)
      return;
    ((IReference) shield).Release();
  }

  public override bool OnEnter()
  {
    ShieldBase shield = this.Shield?.CreateShield();
    if (shield == null)
      return false;
    shield.owner = this.m_Buff.Target as BeUnit;
    Singleton<ShieldManager>.instance.AddBuffShield(this.m_Buff, shield);
    return true;
  }

  public override bool OnExit()
  {
    Singleton<ShieldManager>.instance.RemoveBuffShield(this.m_Buff);
    return true;
  }

  public abstract class ShieldSettingBase : 
    IDynamicReference,
    IDynamicCopy<NewAddShieldBuffComponent.ShieldSettingBase>,
    IReference
  {
    public MaterialType MaterialType;
    public SharedPFloat ShieldValue;
    public SharedPFloat Reg;
    public SharedPFloat DelayTime;
    public SharedPBool CanStack;
    public SharedPBool NotStackMax;

    public void EditorInit()
    {
      this.ShieldValue = SharedPFloat.Acquire();
      this.Reg = SharedPFloat.Acquire();
      this.DelayTime = SharedPFloat.Acquire();
      this.CanStack = SharedPBool.Acquire();
      this.NotStackMax = SharedPBool.Acquire();
    }

    public virtual void SafeSetReferenceID(int uid)
    {
      this.ShieldValue?.SafeSetReferenceID(uid);
      this.Reg?.SafeSetReferenceID(uid);
      this.DelayTime?.SafeSetReferenceID(uid);
      this.CanStack?.SafeSetReferenceID(uid);
      this.NotStackMax?.SafeSetReferenceID(uid);
    }

    public abstract NewAddShieldBuffComponent.ShieldSettingBase Copy();

    public virtual void Clear()
    {
      SharedPFloat shieldValue = this.ShieldValue;
      if (shieldValue != null)
        ((IReference) shieldValue).Release();
      SharedPFloat reg = this.Reg;
      if (reg != null)
        ((IReference) reg).Release();
      SharedPFloat delayTime = this.DelayTime;
      if (delayTime != null)
        ((IReference) delayTime).Release();
      SharedPBool canStack = this.CanStack;
      if (canStack != null)
        ((IReference) canStack).Release();
      SharedPBool notStackMax = this.NotStackMax;
      if (notStackMax == null)
        return;
      ((IReference) notStackMax).Release();
    }

    public abstract ShieldBase CreateShield();
  }

  public class NormalShieldSetting : NewAddShieldBuffComponent.ShieldSettingBase
  {
    public override NewAddShieldBuffComponent.ShieldSettingBase Copy()
    {
      NewAddShieldBuffComponent.NormalShieldSetting normalShieldSetting = ReferencePool.Acquire<NewAddShieldBuffComponent.NormalShieldSetting>();
      normalShieldSetting.MaterialType = this.MaterialType;
      normalShieldSetting.ShieldValue = this.ShieldValue?.Copy();
      normalShieldSetting.Reg = this.Reg?.Copy();
      normalShieldSetting.DelayTime = this.DelayTime?.Copy();
      normalShieldSetting.CanStack = this.CanStack?.Copy();
      normalShieldSetting.NotStackMax = this.NotStackMax?.Copy();
      return (NewAddShieldBuffComponent.ShieldSettingBase) normalShieldSetting;
    }

    public override ShieldBase CreateShield()
    {
      SharedPFloat shieldValue = this.ShieldValue;
      float num = shieldValue != null ? shieldValue.GetValue() : 0.0f;
      NormalShield shield = new NormalShield();
      shield.materialType = this.MaterialType;
      shield.curShield = num;
      shield.maxShield = num;
      SharedPFloat reg = this.Reg;
      shield.reg = reg != null ? reg.GetValue() : 0.0f;
      SharedPFloat delayTime = this.DelayTime;
      shield.delayTime = delayTime != null ? delayTime.GetValue() : 0.0f;
      SharedPBool canStack = this.CanStack;
      shield.canStack = canStack != null && canStack.GetValue();
      SharedPBool notStackMax = this.NotStackMax;
      shield.notStackMax = notStackMax != null && notStackMax.GetValue();
      return (ShieldBase) shield;
    }
  }

  public class LimitShieldSetting : NewAddShieldBuffComponent.ShieldSettingBase
  {
    public override void SafeSetReferenceID(int uid) => this.ShieldValue?.SafeSetReferenceID(uid);

    public override NewAddShieldBuffComponent.ShieldSettingBase Copy()
    {
      NewAddShieldBuffComponent.LimitShieldSetting limitShieldSetting = ReferencePool.Acquire<NewAddShieldBuffComponent.LimitShieldSetting>();
      limitShieldSetting.MaterialType = this.MaterialType;
      limitShieldSetting.ShieldValue = this.ShieldValue?.Copy();
      limitShieldSetting.Reg = this.Reg?.Copy();
      limitShieldSetting.DelayTime = this.DelayTime?.Copy();
      limitShieldSetting.CanStack = this.CanStack?.Copy();
      limitShieldSetting.NotStackMax = this.NotStackMax?.Copy();
      return (NewAddShieldBuffComponent.ShieldSettingBase) limitShieldSetting;
    }

    public override void Clear()
    {
      SharedPFloat shieldValue = this.ShieldValue;
      if (shieldValue == null)
        return;
      ((IReference) shieldValue).Release();
    }

    public override ShieldBase CreateShield()
    {
      LimitShield shield = new LimitShield();
      shield.materialType = this.MaterialType;
      SharedPFloat shieldValue1 = this.ShieldValue;
      shield.curShield = shieldValue1 != null ? shieldValue1.GetValue() : 0.0f;
      SharedPFloat shieldValue2 = this.ShieldValue;
      shield.maxShield = shieldValue2 != null ? shieldValue2.GetValue() : 0.0f;
      SharedPFloat reg = this.Reg;
      shield.reg = reg != null ? reg.GetValue() : 0.0f;
      SharedPFloat delayTime = this.DelayTime;
      shield.delayTime = delayTime != null ? delayTime.GetValue() : 0.0f;
      SharedPBool canStack = this.CanStack;
      shield.canStack = canStack != null && canStack.GetValue();
      SharedPBool notStackMax = this.NotStackMax;
      shield.notStackMax = notStackMax != null && notStackMax.GetValue();
      return (ShieldBase) shield;
    }
  }

  public class SafetyShieldSetting : NewAddShieldBuffComponent.ShieldSettingBase
  {
    public override void SafeSetReferenceID(int uid) => this.ShieldValue?.SafeSetReferenceID(uid);

    public override NewAddShieldBuffComponent.ShieldSettingBase Copy()
    {
      NewAddShieldBuffComponent.SafetyShieldSetting safetyShieldSetting = ReferencePool.Acquire<NewAddShieldBuffComponent.SafetyShieldSetting>();
      safetyShieldSetting.MaterialType = this.MaterialType;
      safetyShieldSetting.ShieldValue = this.ShieldValue?.Copy();
      safetyShieldSetting.Reg = this.Reg?.Copy();
      safetyShieldSetting.DelayTime = this.DelayTime?.Copy();
      safetyShieldSetting.CanStack = this.CanStack?.Copy();
      safetyShieldSetting.NotStackMax = this.NotStackMax?.Copy();
      return (NewAddShieldBuffComponent.ShieldSettingBase) safetyShieldSetting;
    }

    public override void Clear()
    {
      SharedPFloat shieldValue = this.ShieldValue;
      if (shieldValue == null)
        return;
      ((IReference) shieldValue).Release();
    }

    public override ShieldBase CreateShield()
    {
      SafetyShield shield = new SafetyShield();
      shield.materialType = this.MaterialType;
      SharedPFloat shieldValue1 = this.ShieldValue;
      shield.curShield = shieldValue1 != null ? shieldValue1.GetValue() : 0.0f;
      SharedPFloat shieldValue2 = this.ShieldValue;
      shield.maxShield = shieldValue2 != null ? shieldValue2.GetValue() : 0.0f;
      SharedPFloat reg = this.Reg;
      shield.reg = reg != null ? reg.GetValue() : 0.0f;
      SharedPFloat delayTime = this.DelayTime;
      shield.delayTime = delayTime != null ? delayTime.GetValue() : 0.0f;
      SharedPBool canStack = this.CanStack;
      shield.canStack = canStack != null && canStack.GetValue();
      SharedPBool notStackMax = this.NotStackMax;
      shield.notStackMax = notStackMax != null && notStackMax.GetValue();
      return (ShieldBase) shield;
    }
  }

  public class LimitOverShieldSetting : NewAddShieldBuffComponent.ShieldSettingBase
  {
    public override NewAddShieldBuffComponent.ShieldSettingBase Copy()
    {
      NewAddShieldBuffComponent.LimitOverShieldSetting overShieldSetting = ReferencePool.Acquire<NewAddShieldBuffComponent.LimitOverShieldSetting>();
      overShieldSetting.MaterialType = this.MaterialType;
      overShieldSetting.ShieldValue = this.ShieldValue?.Copy();
      overShieldSetting.Reg = this.Reg?.Copy();
      overShieldSetting.DelayTime = this.DelayTime?.Copy();
      overShieldSetting.CanStack = this.CanStack?.Copy();
      overShieldSetting.NotStackMax = this.NotStackMax?.Copy();
      return (NewAddShieldBuffComponent.ShieldSettingBase) overShieldSetting;
    }

    public override ShieldBase CreateShield()
    {
      SharedPFloat shieldValue = this.ShieldValue;
      float num = shieldValue != null ? shieldValue.GetValue() : 0.0f;
      LimitOverShield shield = new LimitOverShield();
      shield.materialType = this.MaterialType;
      shield.curShield = num;
      shield.maxShield = num;
      SharedPFloat reg = this.Reg;
      shield.reg = reg != null ? reg.GetValue() : 0.0f;
      SharedPFloat delayTime = this.DelayTime;
      shield.delayTime = delayTime != null ? delayTime.GetValue() : 0.0f;
      SharedPBool canStack = this.CanStack;
      shield.canStack = canStack != null && canStack.GetValue();
      SharedPBool notStackMax = this.NotStackMax;
      shield.notStackMax = notStackMax != null && notStackMax.GetValue();
      return (ShieldBase) shield;
    }
  }
}
