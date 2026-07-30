// Decompiled with JetBrains decompiler
// Type: AddShieldBuffComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Shield;
using TPSData;

#nullable disable
public class AddShieldBuffComponent : BuffComponentBase
{
  public MaterialType MaterialType;
  public SharedPFloat ShieldValue;

  public override void OnAwake(int uid) => this.ShieldValue?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    AddShieldBuffComponent shieldBuffComponent = ReferencePool.Acquire<AddShieldBuffComponent>();
    shieldBuffComponent.MaterialType = this.MaterialType;
    shieldBuffComponent.ShieldValue = this.ShieldValue?.Copy();
    return (IComponent) shieldBuffComponent;
  }

  public override void Clear()
  {
    SharedPFloat shieldValue = this.ShieldValue;
    if (shieldValue == null)
      return;
    ((IReference) shieldValue).Release();
  }

  public override bool OnEnter()
  {
    NormalShield shdData = new NormalShield();
    shdData.owner = this.m_Buff.Target as BeUnit;
    shdData.materialType = this.MaterialType;
    SharedPFloat shieldValue1 = this.ShieldValue;
    shdData.curShield = shieldValue1 != null ? shieldValue1.GetValue() : 0.0f;
    SharedPFloat shieldValue2 = this.ShieldValue;
    shdData.maxShield = shieldValue2 != null ? shieldValue2.GetValue() : 0.0f;
    Singleton<ShieldManager>.instance.AddBuffShield(this.m_Buff, (ShieldBase) shdData);
    return true;
  }

  public override bool OnExit()
  {
    Singleton<ShieldManager>.instance.RemoveBuffShield(this.m_Buff);
    return true;
  }
}
