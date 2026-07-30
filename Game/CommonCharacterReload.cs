// Decompiled with JetBrains decompiler
// Type: CommonCharacterReload
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonCharacterReload : CommonComponentBase
{
  public SharedPFloat precent;
  public SharedPFloat ReloadValue;

  public override void OnAwake(int uid)
  {
    this.precent?.SafeSetReferenceID(uid);
    this.ReloadValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCharacterReload commonCharacterReload = ReferencePool.Acquire<CommonCharacterReload>();
    commonCharacterReload.precent = this.precent?.Copy();
    commonCharacterReload.ReloadValue = this.ReloadValue?.Copy();
    return (IComponent) commonCharacterReload;
  }

  public override void Clear()
  {
    SharedPFloat precent = this.precent;
    if (precent != null)
      ((IReference) precent).Release();
    SharedPFloat reloadValue = this.ReloadValue;
    if (reloadValue == null)
      return;
    ((IReference) reloadValue).Release();
  }

  public override bool OnEnter()
  {
    this.ReloadMagazineUpdate();
    return true;
  }

  public override bool OnExit() => true;

  private void ReloadMagazineUpdate()
  {
    BeUnit target = this.Type == ComponentType.Buff ? this.Owner : this.Caster;
    if (target == null || target.Invalid() || GlobalConfig.instance.InfiniteBullet | Singleton<BuffManager>.instance.UnitExistBuffFlag((IBuffTarget) target, BuffFlag.InfiniteBullet))
      return;
    if (this.precent != null)
    {
      SharedPFloat precent = this.precent;
      float num1 = precent != null ? precent.Value : 1f;
      float num2 = target.GetAttrValue(AttributeType.MaxAmmo, AttributeStateType.Final, false) * num1;
      target.AddAttrValue(AttributeType.CurAmmo, num2);
    }
    if (this.ReloadValue == null)
      return;
    target.AddAttrValue(AttributeType.CurAmmo, this.ReloadValue.Value);
  }
}
