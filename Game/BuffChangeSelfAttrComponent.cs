// Decompiled with JetBrains decompiler
// Type: BuffChangeSelfAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class BuffChangeSelfAttrComponent : BuffComponentBase
{
  public AttributeType m_BuffAddAttr;
  public BuffUnit.BuffAddAttrType m_BuffAddType;
  public SharedPFloat m_Value;
  public SharedPBool Negative;
  public SharedPBool AffectsSkill;

  public override bool IsStateless => true;

  public override void EditorInit()
  {
    this.m_Value = SharedPFloat.Acquire();
    this.Negative = SharedPBool.Acquire();
    this.AffectsSkill = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
    SharedPFloat reference = this.m_Value;
    if (reference != null)
      ((IReference) reference).Release();
    SharedPBool negative = this.Negative;
    if (negative != null)
      ((IReference) negative).Release();
    SharedPBool affectsSkill = this.AffectsSkill;
    if (affectsSkill == null)
      return;
    ((IReference) affectsSkill).Release();
  }

  public override void OnEnter(BaseUnit context)
  {
    if (!(context is BuffUnit buffUnit))
      return;
    int uid = buffUnit.UID;
    float num1 = this.m_Value.GetValue(uid);
    SharedPBool affectsSkill = this.AffectsSkill;
    int num2 = affectsSkill != null ? (affectsSkill.GetValue(uid) ? 1 : 0) : 0;
    SharedPBool negative = this.Negative;
    if ((negative != null ? (negative.GetValue(uid) ? 1 : 0) : 0) != 0)
      num1 *= -1f;
    if (buffUnit.Target is CharacterUnit target1 && target1.WeaponAudioType == ModType.Bow && this.m_BuffAddAttr == AttributeType.AtkSpd)
      num1 *= 2f;
    BeUnit beUnit1 = buffUnit.Target.GetBeUnit();
    if (num2 != 0 && beUnit1.Attr is CharacterAttr attr)
    {
      int ownerExcelId = this.OwnerExcelID;
      int buffAddAttr = (int) this.m_BuffAddAttr;
      float newValue = num1;
      if (buffUnit.buffLayer != 0)
        newValue *= (float) buffUnit.buffLayer;
      attr.UpdateBuffEffect(ownerExcelId, buffAddAttr, newValue);
    }
    buffUnit.ChangeBuffAttrConfig(this.m_BuffAddAttr, this.m_BuffAddType, num1);
    if (this.m_BuffAddAttr == AttributeType.DmgRange)
      buffUnit.ChangeBuffAttrConfig(AttributeType.SwordWaveRange, this.m_BuffAddType, num1 * 0.5f);
    if (this.m_BuffAddAttr == AttributeType.AttackDistance)
    {
      buffUnit.ChangeBuffAttrConfig(AttributeType.OptimalRange, this.m_BuffAddType, num1);
      buffUnit.ChangeBuffAttrConfig(AttributeType.MaxAttenuationRange, this.m_BuffAddType, num1);
      buffUnit.ChangeBuffAttrConfig(AttributeType.OutOfDistance, this.m_BuffAddType, num1);
      if (buffUnit.Target is CharacterUnit target2 && target2.WeaponAudioType == ModType.LaserGun)
        buffUnit.ChangeBuffAttrConfig(AttributeType.AutoFireDistance, this.m_BuffAddType, num1);
    }
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return;
    switch (this.m_BuffAddAttr)
    {
      case AttributeType.MaxHp:
      case AttributeType.CurHp:
      case AttributeType.ExpRate:
        BeUnit beUnit2 = buffUnit.Target.GetBeUnit();
        if (!RoomManagerDemo.IsAiOnThisMachine(beUnit2) && !beUnit2.IsLocalPlayer())
          break;
        Singleton<RoomManagerDemo>.instance.TrySendReportAttr(beUnit2, this.m_BuffAddAttr);
        break;
    }
  }

  public override void OnRuntimeExit(int uid)
  {
    BuffUnit unit = Singleton<BuffManager>.GetInstance().GetUnit(uid);
    if (unit == null)
      return;
    SharedPBool affectsSkill = this.AffectsSkill;
    if ((affectsSkill != null ? (affectsSkill.GetValue(uid) ? 1 : 0) : 0) == 0 || !(unit.Target.GetBeUnit().Attr is CharacterAttr attr))
      return;
    attr.RemoveBuffEffect(this.OwnerExcelID);
  }
}
