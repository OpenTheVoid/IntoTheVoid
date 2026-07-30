// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Tools.SkillTools
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Tools;

public static class SkillTools
{
  public static Dictionary<int, SkillDrawTrajectory> SkillDrawTrajectories = new Dictionary<int, SkillDrawTrajectory>();
  public static SkillIndex[] SIMPLESKILLINDEX = new SkillIndex[1]
  {
    SkillIndex.Skill_Jump
  };
  public static SkillIndex[] SKILLINDEX = new SkillIndex[12]
  {
    SkillIndex.Skill_N,
    SkillIndex.Skill_N2,
    SkillIndex.Skill_AC,
    SkillIndex.Skill_A1,
    SkillIndex.Skill_A4,
    SkillIndex.Skill_A5,
    SkillIndex.Skill_R,
    SkillIndex.Skill_Jump,
    SkillIndex.Skill_P1,
    SkillIndex.Skill_P2,
    SkillIndex.Skill_QTE,
    SkillIndex.Skill_ExitTransform
  };
  public static Dictionary<int, ElementFlag> ElementFlagReverse = new Dictionary<int, ElementFlag>()
  {
    {
      0,
      ElementFlag.Null
    },
    {
      1,
      ElementFlag.ELMT0
    },
    {
      2,
      ElementFlag.ELMT1
    },
    {
      4,
      ElementFlag.ELMT2
    },
    {
      8,
      ElementFlag.ELMT3
    },
    {
      16 /*0x10*/,
      ElementFlag.ELMT4
    },
    {
      32 /*0x20*/,
      ElementFlag.ELMT5
    },
    {
      64 /*0x40*/,
      ElementFlag.ELMT6
    },
    {
      128 /*0x80*/,
      ElementFlag.ELMT7
    },
    {
      256 /*0x0100*/,
      ElementFlag.ELMT8
    },
    {
      512 /*0x0200*/,
      ElementFlag.ELMT9
    },
    {
      1024 /*0x0400*/,
      ElementFlag.ELMT10
    }
  };

  public static void UpdateDomeInfo(
    this SkillUnitBase skillUnit,
    Vector3 startPos,
    Vector3 targetPos,
    float scale)
  {
    SkillTools.GetTrajectory(skillUnit).UpdateDomeInfo(startPos, targetPos, scale);
  }

  public static void UpdateParabolaInfo(
    this SkillUnitBase skillUnit,
    Vector3 startPos,
    Vector3 targetPos,
    float angle,
    float gravity,
    float parabolaWidth)
  {
    SkillTools.GetTrajectory(skillUnit).UpdateParabolaInfo(startPos, targetPos, angle, gravity, parabolaWidth);
  }

  public static void UpdateParabolaInfo(
    this SkillUnitBase skillUnit,
    Vector3 startPos,
    Vector3 targetPos,
    float angle,
    float gravity,
    float parabolaWidth,
    int materialID)
  {
    SkillTools.GetTrajectory(skillUnit).UpdateParabolaInfo(startPos, targetPos, angle, gravity, parabolaWidth, materialID);
  }

  public static void UpdateTrajectoryInfo(
    this SkillUnitBase skillUnit,
    int splineId,
    Vector3 startPos,
    Vector3 targetPos,
    float anchor,
    float rotZ,
    float xyScale,
    float trajWidth)
  {
    SkillTools.GetTrajectory(skillUnit).UpdateTrajectoryInfo(splineId, startPos, targetPos, anchor, rotZ, xyScale, trajWidth);
  }

  public static void UpdateTrajectoryInfo(
    this SkillUnitBase skillUnit,
    int splineId,
    Vector3 startPos,
    Vector3 targetPos,
    float anchor,
    float rotZ,
    float xyScale,
    float trajWidth,
    int materialID)
  {
    SkillTools.GetTrajectory(skillUnit).UpdateTrajectoryInfo(splineId, startPos, targetPos, anchor, rotZ, xyScale, trajWidth, materialID);
  }

  public static void DrawTrajectory(this SkillUnitBase skillUnit)
  {
    SkillDrawTrajectory skillDrawTrajectory;
    if (!SkillTools.SkillDrawTrajectories.TryGetValue(skillUnit.ExcelID, out skillDrawTrajectory))
      return;
    skillDrawTrajectory.DrawTrajectory();
  }

  public static void Reset(this SkillUnitBase skillUnit)
  {
    SkillTools.GetTrajectory(skillUnit).Reset();
  }

  private static SkillDrawTrajectory GetTrajectory(SkillUnitBase skillUnit)
  {
    SkillDrawTrajectory trajectory;
    if (!SkillTools.SkillDrawTrajectories.TryGetValue(skillUnit.ExcelID, out trajectory))
    {
      trajectory = new SkillDrawTrajectory();
      SkillTools.SkillDrawTrajectories.Add(skillUnit.ExcelID, trajectory);
    }
    return trajectory;
  }

  public static AttributeType GetCostAttr(SkillCost costType)
  {
    switch (costType)
    {
      case SkillCost.Hp:
        return AttributeType.CurHp;
      case SkillCost.Energy:
        return AttributeType.CurEnergy;
      case SkillCost.Gold:
        return AttributeType.Gold;
      case SkillCost.Ammo:
        return AttributeType.CurAmmo;
      default:
        return AttributeType.Null;
    }
  }

  public static ElementFlag CalElementFlag(this SkillUnitBase skillUnit)
  {
    if (skillUnit != null)
    {
      int skillAttrValue = (int) skillUnit.GetSkillAttrValue(SkillAttr.AttrType.ElementFlag);
      ElementFlag elementFlag;
      if (SkillTools.ElementFlagReverse.TryGetValue(skillAttrValue, out elementFlag))
        return elementFlag;
    }
    return ElementFlag.Null;
  }
}
