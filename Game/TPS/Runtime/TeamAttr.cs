// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TeamAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System.Linq;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class TeamAttr : BeUnitAttr<CharacterUnit>
{
  public static AttributeType[] RevivalTArray = new AttributeType[3]
  {
    AttributeType.RevivalT1,
    AttributeType.RevivalT2,
    AttributeType.RevivalT3
  };

  public override void Initial(BeUnit beUnit)
  {
    base.Initial(beUnit);
    foreach (int attributeType in Enumerable.Range(0, 449))
    {
      int baseAttrValue = this.GetBaseAttrValue(attributeType);
      this.m_BaseAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_ConstAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_BuffAddAttrValue.ValueArray[attributeType] = 0;
      this.m_FinalAttrValue.ValueArray[attributeType] = baseAttrValue;
    }
  }

  public virtual void AddMultValue(int attr, float value)
  {
    float num;
    if (this.AddMultDic.TryGetValue(attr, out num))
      this.AddMultDic[attr] = num + value;
    else
      this.AddMultDic[attr] = value;
  }

  public override void AddValue(int attr, float value)
  {
    AttributeType type = (AttributeType) attr;
    switch (type)
    {
      case AttributeType.RevivalT1:
      case AttributeType.RevivalT2:
      case AttributeType.RevivalT3:
        if (!this.GetCharacterDeadState(type))
          break;
        this.AddRawValue(attr, value.Hundred(), AttributeStateType.Base);
        break;
      default:
        this.AddRawValue(attr, value.Hundred(), AttributeStateType.Base);
        break;
    }
  }

  private bool GetCharacterDeadState(AttributeType type)
  {
    for (int index = 0; index < TeamAttr.RevivalTArray.Length; ++index)
    {
      AttributeType attributeType = TeamAttr.RevivalTArray[index];
      if (type == attributeType)
      {
        int characterId = Singleton<TeamManager>.GetInstance().GetCharacterID(index);
        if (characterId == 0)
          return false;
        CharacterUnit unitByExcelId = Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterId, true);
        if (unitByExcelId == null || unitByExcelId.IsDead)
          return true;
      }
    }
    return false;
  }

  protected override int GetBaseAttrValue(int attr)
  {
    return attr == 440 ? this.LimitMinValue(attr, 1f) : 0;
  }

  public void SetCurAttrHolder(BeUnit attrHolder) => this.m_AttrHolder = (CharacterUnit) attrHolder;

  public override IBeUnitAttr Copy()
  {
    TeamAttr teamAttr = ReferencePool.Acquire<TeamAttr>();
    teamAttr.m_AttrHolder = this.m_AttrHolder;
    teamAttr.BlockAttrDic = this.BlockAttrDic;
    teamAttr.m_ConstAttrValue = this.m_ConstAttrValue?.Copy();
    teamAttr.m_BaseAttrValue = this.m_BaseAttrValue?.Copy();
    teamAttr.m_BuffAddAttrValue = this.m_BuffAddAttrValue?.Copy();
    teamAttr.m_FinalAttrValue = this.m_FinalAttrValue?.Copy();
    return (IBeUnitAttr) teamAttr;
  }

  public override float CalValue(int attr, AttributeStateType type = AttributeStateType.Final, bool ignoreBlock = false)
  {
    return this.GetRawValue(attr, type).DivideHundred();
  }

  protected override void AddRawValue(int attr, int rawValue, AttributeStateType type = AttributeStateType.Base)
  {
    this.InternalAddRawValue(attr, rawValue, type);
  }

  protected override int ReCalculateFinalAttr(int attr)
  {
    return this.m_BaseAttrValue.ValueArray[attr] + this.m_BuffAddAttrValue.ValueArray[attr];
  }

  private bool IncludeType(AttributeType atrType)
  {
    return AttributeType.CurHp == atrType || atrType == AttributeType.MaxHp || atrType == AttributeType.RevivalT1 || atrType == AttributeType.RevivalT2 || atrType == AttributeType.RevivalT3 || atrType == AttributeType.Gold || atrType == AttributeType.ResurrectCount;
  }

  protected override void UpdateFinalAttr(int attr)
  {
    if (!this.IncludeType((AttributeType) attr))
      LogManager.LogError($"属性{attr}不应该在team中做属性操作");
    int rawValue1 = this.GetRawValue(attr, AttributeStateType.Final, true);
    this.m_FinalAttrValue.ValueArray[attr] = this.LimitFinalMinValue(attr, this.ReCalculateFinalAttr(attr));
    int rawValue2 = this.GetRawValue(attr, AttributeStateType.Final, true);
    if (rawValue2 == rawValue1)
      return;
    float num1 = rawValue2.DivideHundred();
    float num2 = (rawValue2 - rawValue1).DivideHundred();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, float, float>((object) Singleton<TeamManager>.instance.TeamUnit, "OnAttrValueChange", attr, num1, num2);
    this.CheckMaxAttr(attr);
  }
}
