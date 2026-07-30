// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitAttrExFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public static class BeUnitAttrExFunc
{
  public static readonly Dictionary<AttributeType, AttributeValueType> AttributeTypeMapping = new Dictionary<AttributeType, AttributeValueType>()
  {
    {
      AttributeType.CurHp,
      AttributeValueType.Precision1
    },
    {
      AttributeType.MaxHp,
      AttributeValueType.Precision1
    },
    {
      AttributeType.MoveSpd,
      AttributeValueType.Precision5
    },
    {
      AttributeType.Crit,
      AttributeValueType.Precision5
    },
    {
      AttributeType.SkillRDmg,
      AttributeValueType.Precision5
    },
    {
      AttributeType.FrameCirt,
      AttributeValueType.Precision5
    },
    {
      AttributeType.SkillRDuration,
      AttributeValueType.Precision5
    },
    {
      AttributeType.SkillRRange,
      AttributeValueType.Precision5
    },
    {
      AttributeType.AtkFix,
      AttributeValueType.Precision5
    },
    {
      AttributeType.DefFix,
      AttributeValueType.Precision5
    }
  };

  public static int GetPrecisionFactor(AttributeValueType type)
  {
    switch (type & (AttributeValueType) 15)
    {
      case AttributeValueType.Precision0:
        return 1;
      case AttributeValueType.Precision1:
        return 10;
      case AttributeValueType.Precision2:
        return 100;
      case AttributeValueType.Precision3:
        return 1000;
      case AttributeValueType.Precision4:
        return 10000;
      case AttributeValueType.Precision5:
        return 100000;
      default:
        return 100;
    }
  }

  public static int GetPrecisionLevel(AttributeValueType type)
  {
    return (int) (type & (AttributeValueType) 15);
  }

  public static AttributeValueType GetAttributeValueType(int attr)
  {
    AttributeValueType attributeValueType;
    return BeUnitAttrExFunc.AttributeTypeMapping.TryGetValue((AttributeType) attr, out attributeValueType) ? attributeValueType : AttributeValueType.Precision2;
  }

  public static AttributeType GetRelatedMaxAttr(int attr)
  {
    switch ((AttributeType) attr)
    {
      case AttributeType.CurHp:
        return AttributeType.MaxHp;
      case AttributeType.CurShd:
        return AttributeType.MaxShd;
      case AttributeType.CurEnergy:
        return AttributeType.MaxEnergy;
      case AttributeType.Heat:
        return AttributeType.MaxHeat;
      case AttributeType.CurAmmo:
        return AttributeType.MaxAmmo;
      case AttributeType.MaxAmmo:
        return AttributeType.AmmoLimit;
      case AttributeType.CurFalter:
        return AttributeType.MaxFalter;
      case AttributeType.CurTmpShd:
        return AttributeType.MaxTmpShd;
      default:
        return AttributeType.Null;
    }
  }

  public static AttributeType GetCurAttrByMaxAttr(int attr)
  {
    switch ((AttributeType) attr)
    {
      case AttributeType.MaxHp:
        return AttributeType.CurHp;
      case AttributeType.MaxShd:
        return AttributeType.CurShd;
      case AttributeType.MaxEnergy:
        return AttributeType.CurEnergy;
      case AttributeType.MaxAmmo:
        return AttributeType.CurAmmo;
      default:
        return AttributeType.Null;
    }
  }

  public static AttributeType GetRelatedMinAttr(int attr)
  {
    return attr == 153 ? AttributeType.MinAmmo : AttributeType.Null;
  }
}
