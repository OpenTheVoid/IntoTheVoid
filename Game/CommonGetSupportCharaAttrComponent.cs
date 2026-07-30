// Decompiled with JetBrains decompiler
// Type: CommonGetSupportCharaAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonGetSupportCharaAttrComponent : CommonComponentBase
{
  public AttributeType m_Attr;
  public SharedPFloat R_AttrValue;
  public SharedPFloat R_AtkCdValue;
  public CommonGetSupportCharaAttrComponent.SupportType supportType = CommonGetSupportCharaAttrComponent.SupportType.Support1;

  public override void OnAwake(int uid)
  {
    this.R_AttrValue?.SafeSetReferenceID(uid);
    this.R_AtkCdValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetSupportCharaAttrComponent charaAttrComponent = ReferencePool.Acquire<CommonGetSupportCharaAttrComponent>();
    charaAttrComponent.m_Attr = this.m_Attr;
    charaAttrComponent.R_AttrValue = this.R_AttrValue?.Copy();
    charaAttrComponent.R_AtkCdValue = this.R_AtkCdValue?.Copy();
    charaAttrComponent.supportType = this.supportType;
    return (IComponent) charaAttrComponent;
  }

  public override void Clear()
  {
    SharedPFloat rAttrValue = this.R_AttrValue;
    if (rAttrValue != null)
      ((IReference) rAttrValue).Release();
    SharedPFloat rAtkCdValue = this.R_AtkCdValue;
    if (rAtkCdValue == null)
      return;
    ((IReference) rAtkCdValue).Release();
  }

  public override bool OnEnter()
  {
    this.R_AttrValue?.SetValue(0.0f);
    this.R_AtkCdValue?.SetValue(0.0f);
    List<int> allCharacterId = Singleton<TeamManager>.instance.GetAllCharacterID();
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) allCharacterId))
      return false;
    int excelID = this.supportType == CommonGetSupportCharaAttrComponent.SupportType.Support1 ? allCharacterId[0] : allCharacterId[1];
    if (excelID <= 0)
      return false;
    CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(excelID, true);
    if (unitByExcelId != null)
      this.GetAttr(unitByExcelId);
    return base.OnEnter();
  }

  private void GetAttr(CharacterUnit chara)
  {
    float attrValue = chara.GetAttrValue(this.m_Attr, AttributeStateType.Final, false);
    this.R_AttrValue?.SetValue(attrValue);
    if (this.m_Attr != AttributeType.AtkSpd && this.m_Attr != AttributeType.WpAtkSpd && this.m_Attr != AttributeType.AtkSpdFix && this.m_Attr != AttributeType.AttackSpd)
      return;
    this.R_AtkCdValue?.SetValue(attrValue);
  }

  public enum SupportType : byte
  {
    Support1 = 2,
    Support2 = 3,
  }
}
