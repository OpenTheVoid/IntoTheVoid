// Decompiled with JetBrains decompiler
// Type: ExcelExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using TPS.DesData;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;

#nullable disable
public static class ExcelExtension
{
  private static readonly Dictionary<int, List<string[]>> alllSkillShtDict = new Dictionary<int, List<string[]>>();
  private static readonly Dictionary<int, List<string[]>> allMocShtDict = new Dictionary<int, List<string[]>>();
  private static readonly float[] multValArray = new float[20]
  {
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f,
    1f
  };
  private static readonly float[] addValArray = new float[20];
  private static readonly string[] svalArray = new string[20]
  {
    "1",
    "2",
    "3",
    "4",
    "5",
    "6",
    "7",
    "8",
    "9",
    "10",
    "11",
    "12",
    "13",
    "14",
    "15",
    "16",
    "17",
    "18",
    "19",
    "20"
  };
  private static readonly string WavePrefix = "Wave";
  private static readonly string WaveCountPrefix = "Count";
  private static readonly Dictionary<int, Dictionary<int, List<int[]>>> BattleDropRareDict = new Dictionary<int, Dictionary<int, List<int[]>>>()
  {
    {
      1,
      new Dictionary<int, List<int[]>>()
      {
        {
          9,
          new List<int[]>()
          {
            new int[5]
            {
              61232279,
              61232295,
              61232281,
              61289014,
              61289035
            },
            new int[5]
            {
              61232280,
              61232295,
              61232282,
              61289015,
              61289036
            },
            new int[5]
            {
              61232280,
              61232295,
              61232282,
              61289015,
              61289036
            },
            new int[5]
            {
              61232280,
              61232295,
              61232282,
              61289015,
              61289036
            }
          }
        }
      }
    },
    {
      27,
      new Dictionary<int, List<int[]>>()
      {
        {
          9,
          new List<int[]>()
          {
            new int[5]
            {
              61232283,
              61232295,
              61232285,
              61289026,
              61289047
            },
            new int[5]
            {
              61232284,
              61232295,
              61232286,
              61289027,
              61289048
            },
            new int[5]
            {
              61232284,
              61232295,
              61232286,
              61289027,
              61289048
            },
            new int[5]
            {
              61232284,
              61232295,
              61232286,
              61289027,
              61289048
            }
          }
        }
      }
    },
    {
      105,
      new Dictionary<int, List<int[]>>()
      {
        {
          9,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232296,
              61232276,
              61289022,
              61289114
            },
            new int[5]
            {
              61234908,
              61232297,
              61232276,
              61289023,
              61289114
            },
            new int[5]
            {
              61234909,
              61232298,
              61232276,
              61289024,
              61289114
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289025,
              61289114
            }
          }
        }
      }
    },
    {
      11,
      new Dictionary<int, List<int[]>>()
      {
        {
          12,
          new List<int[]>()
          {
            new int[5]
            {
              61232291,
              61232296,
              61232292,
              61289010,
              61289031
            },
            new int[5]
            {
              61234907,
              61232297,
              61232292,
              61289011,
              61289032
            },
            new int[5]
            {
              61232293,
              61232298,
              61232292,
              61289012,
              61289033
            },
            new int[5]
            {
              61232294,
              61232299,
              61232292,
              61289013,
              61289034
            }
          }
        }
      }
    },
    {
      38,
      new Dictionary<int, List<int[]>>()
      {
        {
          12,
          new List<int[]>()
          {
            new int[5]
            {
              61232291,
              61232296,
              61232292,
              61289010,
              61289031
            },
            new int[5]
            {
              61234907,
              61232297,
              61232292,
              61289011,
              61289032
            },
            new int[5]
            {
              61232293,
              61232298,
              61232292,
              61289012,
              61289033
            },
            new int[5]
            {
              61232294,
              61232299,
              61232292,
              61289013,
              61289034
            }
          }
        }
      }
    },
    {
      78,
      new Dictionary<int, List<int[]>>()
      {
        {
          16 /*0x10*/,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232296,
              61232276,
              61289022,
              61289043
            },
            new int[5]
            {
              61234908,
              61232297,
              61232276,
              61289023,
              61289044
            },
            new int[5]
            {
              61234909,
              61232298,
              61232276,
              61289024,
              61289045
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289025,
              61289046
            }
          }
        }
      }
    },
    {
      22,
      new Dictionary<int, List<int[]>>()
      {
        {
          10,
          new List<int[]>()
          {
            new int[5]
            {
              61234905,
              61232296,
              61232277,
              61289018,
              61289039
            },
            new int[5]
            {
              61232272,
              61232297,
              61232277,
              61289019,
              61289040
            },
            new int[5]
            {
              61232273,
              61232298,
              61232277,
              61289020,
              61289041
            },
            new int[5]
            {
              61232274,
              61232299,
              61232277,
              61289021,
              61289042
            }
          }
        }
      }
    },
    {
      49,
      new Dictionary<int, List<int[]>>()
      {
        {
          15,
          new List<int[]>()
          {
            new int[5]
            {
              61232003,
              61232022,
              61232288,
              61289030,
              61289051
            },
            new int[5]
            {
              61232004,
              61232023,
              61232288,
              61289030,
              61289051
            },
            new int[5]
            {
              61232287,
              61232298,
              61232288,
              61289030,
              61289051
            },
            new int[5]
            {
              61232287,
              61232299,
              61232288,
              61289030,
              61289051
            }
          }
        }
      }
    },
    {
      3,
      new Dictionary<int, List<int[]>>()
      {
        {
          16 /*0x10*/,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232296,
              61232276,
              61289022,
              61289043
            },
            new int[5]
            {
              61234908,
              61232297,
              61232276,
              61289023,
              61289044
            },
            new int[5]
            {
              61234909,
              61232298,
              61232276,
              61289024,
              61289045
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289025,
              61289046
            }
          }
        },
        {
          15,
          new List<int[]>()
          {
            new int[5]
            {
              61232279,
              61232295,
              61232281,
              61289030,
              61289051
            },
            new int[5]
            {
              61232280,
              61232295,
              61232282,
              61289030,
              61289051
            },
            new int[5]
            {
              61232280,
              61232295,
              61232282,
              61289030,
              61289051
            },
            new int[5]
            {
              61232280,
              61232295,
              61232282,
              61289030,
              61289051
            }
          }
        },
        {
          17,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232296,
              61232276,
              61289022,
              61289043
            },
            new int[5]
            {
              61234908,
              61232297,
              61232276,
              61289023,
              61289044
            },
            new int[5]
            {
              61234909,
              61232298,
              61232276,
              61289024,
              61289045
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289025,
              61289046
            }
          }
        },
        {
          5,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232296,
              61232276,
              61289022,
              61289043
            },
            new int[5]
            {
              61234908,
              61232297,
              61232276,
              61289023,
              61289044
            },
            new int[5]
            {
              61234909,
              61232298,
              61232276,
              61289024,
              61289045
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289025,
              61289046
            }
          }
        }
      }
    },
    {
      41,
      new Dictionary<int, List<int[]>>()
      {
        {
          9,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232299,
              61232276,
              61289014,
              61289035
            },
            new int[5]
            {
              61234908,
              61232299,
              61232276,
              61289015,
              61289036
            },
            new int[5]
            {
              61234909,
              61232299,
              61232276,
              61289016,
              61289037
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289017,
              61289038
            }
          }
        }
      }
    },
    {
      81,
      new Dictionary<int, List<int[]>>()
      {
        {
          11,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232299,
              61232276,
              61289014,
              61289035
            },
            new int[5]
            {
              61234908,
              61232299,
              61232276,
              61289015,
              61289036
            },
            new int[5]
            {
              61234909,
              61232299,
              61232276,
              61289016,
              61289037
            },
            new int[5]
            {
              61232275,
              61232299,
              61232276,
              61289017,
              61289038
            }
          }
        }
      }
    },
    {
      82,
      new Dictionary<int, List<int[]>>()
      {
        {
          11,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232299,
              61232276,
              61289014,
              61289035
            },
            new int[5]
            {
              61234908,
              61232299,
              61232276,
              61289015,
              61289036
            },
            new int[5]
            {
              61234909,
              61232299,
              61232276,
              61289016,
              61289037
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289017,
              61289038
            }
          }
        }
      }
    },
    {
      80 /*0x50*/,
      new Dictionary<int, List<int[]>>()
      {
        {
          11,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232299,
              61232276,
              61289014,
              61289035
            },
            new int[5]
            {
              61234908,
              61232299,
              61232276,
              61289015,
              61289036
            },
            new int[5]
            {
              61234909,
              61232299,
              61232276,
              61289016,
              61289037
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289017,
              61289038
            }
          }
        }
      }
    },
    {
      58,
      new Dictionary<int, List<int[]>>()
      {
        {
          5,
          new List<int[]>()
          {
            new int[5]
            {
              61232279,
              61232295,
              61232281,
              61289030,
              61289051
            },
            new int[5]
            {
              61232279,
              61232295,
              61232281,
              61289030,
              61289051
            },
            new int[5]
            {
              61232279,
              61232295,
              61232281,
              61289030,
              61289051
            },
            new int[5]
            {
              61232279,
              61232295,
              61232281,
              61289030,
              61289051
            }
          }
        },
        {
          17,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232296,
              61232276,
              61289022,
              61289043
            },
            new int[5]
            {
              61234908,
              61232297,
              61232276,
              61289023,
              61289044
            },
            new int[5]
            {
              61234909,
              61232298,
              61232276,
              61289024,
              61289045
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289025,
              61289046
            }
          }
        }
      }
    },
    {
      21,
      new Dictionary<int, List<int[]>>()
      {
        {
          2,
          new List<int[]>()
          {
            new int[5]
            {
              61232271,
              61232296,
              61232277,
              61289018,
              61289039
            },
            new int[5]
            {
              61232272,
              61232297,
              61232277,
              61289019,
              61289040
            },
            new int[5]
            {
              61232273,
              61232298,
              61232277,
              61289020,
              61289041
            },
            new int[5]
            {
              61232274,
              61232299,
              61232277,
              61289021,
              61289042
            }
          }
        }
      }
    },
    {
      5,
      new Dictionary<int, List<int[]>>()
      {
        {
          3,
          new List<int[]>()
          {
            new int[5]
            {
              61232271,
              61232296,
              61232277,
              61289018,
              61289039
            },
            new int[5]
            {
              61232272,
              61232297,
              61232277,
              61289019,
              61289040
            },
            new int[5]
            {
              61232273,
              61232298,
              61232277,
              61289020,
              61289041
            },
            new int[5]
            {
              61232274,
              61232299,
              61232277,
              61289021,
              61289042
            }
          }
        }
      }
    },
    {
      68,
      new Dictionary<int, List<int[]>>()
      {
        {
          17,
          new List<int[]>()
          {
            new int[5]
            {
              61232279,
              61232295,
              61232281,
              61289030,
              61289051
            },
            new int[5]
            {
              61232280,
              61232295,
              61232282,
              61289030,
              61289051
            },
            new int[5]
            {
              61232280,
              61232295,
              61232282,
              61289030,
              61289051
            },
            new int[5]
            {
              61232280,
              61232295,
              61232282,
              61289030,
              61289051
            }
          }
        }
      }
    },
    {
      99,
      new Dictionary<int, List<int[]>>()
      {
        {
          29,
          new List<int[]>()
          {
            new int[5]
            {
              61233714,
              61232299,
              61233714,
              61289021,
              61289042
            },
            new int[5]
            {
              61233714,
              61232299,
              61233714,
              61289021,
              61289042
            },
            new int[5]
            {
              61233714,
              61232299,
              61233714,
              61289021,
              61289042
            },
            new int[5]
            {
              61233714,
              61232299,
              61233714,
              61289021,
              61289042
            }
          }
        }
      }
    },
    {
      122,
      new Dictionary<int, List<int[]>>()
      {
        {
          17,
          new List<int[]>()
          {
            new int[5]
            {
              61232275,
              61232296,
              61232276,
              61289022,
              61289043
            },
            new int[5]
            {
              61234908,
              61232297,
              61232276,
              61289023,
              61289044
            },
            new int[5]
            {
              61234909,
              61232298,
              61232276,
              61289024,
              61289045
            },
            new int[5]
            {
              61234910,
              61232299,
              61232276,
              61289025,
              61289046
            }
          }
        }
      }
    }
  };

  public static string GetAttributeDescribeBySkill() => "";

  public static bool GetValueMultFourDes(
    this AllSkillSht skillSht,
    string sign,
    out string multDes,
    out string addDes,
    out string sixthDes)
  {
    multDes = string.Empty;
    addDes = string.Empty;
    sixthDes = string.Empty;
    if (skillSht == null)
      return false;
    List<string[]> skillValueMultSplits = skillSht.GetSkillValueMultSplits();
    if (LinqExtensions.IsNullOrEmpty<string[]>((IList<string[]>) skillValueMultSplits))
      return false;
    foreach (string[] strArray in skillValueMultSplits)
    {
      if (strArray.Length >= 4 && !(strArray[1] != sign))
      {
        multDes = strArray[3];
        if (strArray.Length >= 5)
          addDes = strArray[4];
        if (strArray.Length >= 6)
          sixthDes = strArray[5];
        return true;
      }
    }
    return false;
  }

  public static void GetSkillValNum(
    this AllSkillSht skillSht,
    ItemData itemData,
    FriendCampUnitType unitType,
    out float[] multVals,
    out float[] addVals,
    out float rangeMult,
    out float rangeAdd,
    out float durMult,
    out float durAdd,
    out float dmgMult,
    out float dmgAdd,
    out float interTimeMult,
    out float interTimeAdd)
  {
    rangeMult = durMult = dmgMult = interTimeMult = 1f;
    rangeAdd = durAdd = dmgAdd = interTimeAdd = 0.0f;
    string multDes = string.Empty;
    string addDes = string.Empty;
    string sixthDes = string.Empty;
    float calMultNum = 1f;
    float calAddNum = 0.0f;
    for (int index = 0; index < ExcelExtension.svalArray.Length; ++index)
    {
      if (!skillSht.GetValueMultFourDes(ExcelExtension.svalArray[index], out multDes, out addDes, out sixthDes))
      {
        ExcelExtension.multValArray[index] = 1f;
        ExcelExtension.addValArray[index] = 0.0f;
      }
      else
      {
        ExcelExtension.ExpressionCal(itemData, skillSht, unitType, ref multDes, ref addDes, ref sixthDes, out calMultNum, out calAddNum);
        ExcelExtension.multValArray[index] = calMultNum;
        ExcelExtension.addValArray[index] = calAddNum;
      }
    }
    if (skillSht.GetValueMultFourDes("R", out multDes, out addDes, out sixthDes))
      ExcelExtension.ExpressionCal(itemData, skillSht, unitType, ref multDes, ref addDes, ref sixthDes, out rangeMult, out rangeAdd);
    if (skillSht.GetValueMultFourDes("D", out multDes, out addDes, out sixthDes))
      ExcelExtension.ExpressionCal(itemData, skillSht, unitType, ref multDes, ref addDes, ref sixthDes, out durMult, out durAdd);
    if (skillSht.GetValueMultFourDes("Dmg", out multDes, out addDes, out sixthDes))
      ExcelExtension.ExpressionCal(itemData, skillSht, unitType, ref multDes, ref addDes, ref sixthDes, out dmgMult, out dmgAdd);
    if (skillSht.GetValueMultFourDes("I", out multDes, out addDes, out sixthDes))
      ExcelExtension.ExpressionCal(itemData, skillSht, unitType, ref multDes, ref addDes, ref sixthDes, out interTimeMult, out interTimeAdd);
    multVals = ExcelExtension.multValArray;
    addVals = ExcelExtension.addValArray;
  }

  private static void ExpressionCal(
    ItemData itemData,
    AllSkillSht skillSht,
    FriendCampUnitType unitType,
    ref string multDes,
    ref string addDes,
    ref string sixthDes,
    out float calMultNum,
    out float calAddNum)
  {
    calMultNum = 1f;
    calAddNum = 0.0f;
    ValueDesData.ExpressionCalculate(itemData, skillSht, unitType, multDes, false, ref calMultNum, true);
    if (!string.IsNullOrEmpty(addDes))
      ValueDesData.ExpressionCalculate(itemData, skillSht, unitType, addDes, false, ref calAddNum, true);
    if ((double) calMultNum > 0.0 && !string.IsNullOrEmpty(sixthDes))
    {
      float result = 1f;
      ValueDesData.ExpressionCalculateForSixth(itemData, unitType, sixthDes, ref result, true);
      calMultNum *= result;
    }
    calMultNum = (double) calMultNum < 0.0 ? 0.0f : calMultNum;
  }

  public static List<string[]> GetSkillValueMultSplits(this AllSkillSht skillSht)
  {
    List<string[]> skillValueMultSplits;
    if (ExcelExtension.alllSkillShtDict.TryGetValue(skillSht.ID, out skillValueMultSplits))
      return skillValueMultSplits;
    string[] skillValueMultApply = skillSht.SkillValueMultApply;
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) skillValueMultApply) || skillValueMultApply[0].StringIsNull())
    {
      ExcelExtension.alllSkillShtDict[skillSht.ID] = (List<string[]>) null;
    }
    else
    {
      List<string[]> strArrayList = new List<string[]>();
      ExcelExtension.alllSkillShtDict[skillSht.ID] = strArrayList;
      foreach (string str in skillValueMultApply)
      {
        if (!str.StringIsNull())
        {
          string[] strArray = str.Split('_', StringSplitOptions.None);
          if (strArray.Length >= 2)
            strArrayList.Add(strArray);
        }
      }
    }
    return ExcelExtension.alllSkillShtDict[skillSht.ID];
  }

  public static List<string[]> GetModValueMultSplits(this ModSht modSht)
  {
    List<string[]> modValueMultSplits;
    if (ExcelExtension.allMocShtDict.TryGetValue(modSht.ID, out modValueMultSplits))
      return modValueMultSplits;
    string[] modValueMultApply = modSht.ModValueMultApply;
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) modValueMultApply) || modValueMultApply[0].StringIsNull())
    {
      ExcelExtension.allMocShtDict[modSht.ID] = (List<string[]>) null;
    }
    else
    {
      List<string[]> strArrayList = new List<string[]>();
      ExcelExtension.allMocShtDict[modSht.ID] = strArrayList;
      foreach (string str in modValueMultApply)
      {
        if (!str.StringIsNull())
        {
          string[] strArray = str.Split('_', StringSplitOptions.None);
          if (strArray.Length >= 2)
            strArrayList.Add(strArray);
        }
      }
    }
    return ExcelExtension.allMocShtDict[modSht.ID];
  }

  public static bool GetSkillValByLv(
    this AllSkillSht skillSht,
    string des,
    int skillLv,
    ref float valNum,
    ref SkillAttr.AttrType attrType)
  {
    if (Regex.IsMatch(des, "^R$"))
    {
      valNum = GetValue(skillLv, skillSht.Range, skillSht.StackMult_R);
      attrType = SkillAttr.AttrType.Range;
    }
    else if (Regex.IsMatch(des, "^D$"))
    {
      valNum = GetValue(skillLv, skillSht.Duration, skillSht.StackMult_D);
      attrType = SkillAttr.AttrType.Duration;
    }
    else if (Regex.IsMatch(des, "^Dmg$"))
    {
      valNum = GetValue(skillLv, skillSht.Dmg, skillSht.StackMult_Dmg);
      attrType = SkillAttr.AttrType.Dmg;
    }
    else if (Regex.IsMatch(des, "^I$"))
    {
      valNum = GetValue(skillLv, skillSht.IntervalTime, skillSht.StackMult_IntervalTime);
      attrType = SkillAttr.AttrType.IntervalTime;
    }
    else
    {
      AllValueSht valueSht = Singleton<ExcelDataLoader>.instance.Get<AllValueSht>(skillSht.ID);
      if (valueSht == null)
      {
        LogManager.LogError($"AllValueSht Cant Find By SkillSht.ID={skillSht.ID}");
        return false;
      }
      int result;
      if (!int.TryParse(des, out result))
        return false;
      float[] mult;
      int num = valueSht.GetValAndMultByAllValueSht(result, out valNum, out mult) ? 1 : 0;
      valNum = GetValue(skillLv, valNum, mult);
      attrType = ExcelExtension.Index3AttrType(result);
      if (num == 0)
        return false;
    }
    return true;

    float GetValue(int lv, float lv1Num, float[] valArray)
    {
      if (lv <= 1)
        return lv1Num;
      int index = skillLv - 2;
      return !LinqExtensions.IsNullOrEmpty<float>((IList<float>) valArray) && valArray.Length != 1 && valArray.Length > index ? valArray[index] : lv1Num;
    }
  }

  private static bool GetValueIndex(string[] desArray, out int valIndex)
  {
    return int.TryParse(desArray[1], out valIndex);
  }

  private static bool GetConvertType(string[] desArray, out int convertType)
  {
    convertType = 0;
    return desArray.Length < 3 || int.TryParse(desArray[2], out convertType);
  }

  private static SkillAttr.AttrType Index3AttrType(int index)
  {
    if (index < 1 || index > 20)
      return SkillAttr.AttrType.Null;
    return (SkillAttr.AttrType) Enum.Parse(typeof (SkillAttr.AttrType), StringUtility.UnsafeStringConcat("Val", index.ToString()));
  }

  public static bool GetValAndMultByAllValueSht(
    this AllValueSht valueSht,
    int index,
    out float value,
    out float[] mult)
  {
    value = 0.0f;
    mult = (float[]) null;
    if (valueSht == null)
      return false;
    string valKey = StringUtility.UnsafeStringConcat("Val_", index.ToString());
    string multKey = StringUtility.UnsafeStringConcat("StackMult_", index.ToString());
    return ExcelUtility.GetValMult(valueSht.ID, valKey, multKey, out value, out mult);
  }

  public static bool IntArrayIsEmpty(this int[] array)
  {
    return LinqExtensions.IsNullOrEmpty<int>((IList<int>) array) || array.Length == 1 && array[0] == 0;
  }

  public static List<int> GetEmySetShtAllEmys(this EnemySetSht emySet)
  {
    List<int> emyIDs = new List<int>();
    for (int wave = 1; wave <= 9; ++wave)
    {
      int[] all = Array.FindAll<int>(emySet.GetEmyWave(wave), (Predicate<int>) (x => x > 0 && !emyIDs.Contains(x)));
      if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) all))
        emyIDs.AddRange((IEnumerable<int>) all);
    }
    return emyIDs;
  }

  public static void GetEmySetShtAllEmyAndNum(
    this EnemySetSht emySet,
    ref Dictionary<int, int> emySetDic)
  {
    emySetDic = emySetDic ?? new Dictionary<int, int>();
    for (int wave = 1; wave <= 30; ++wave)
    {
      int[] emyWave = emySet.GetEmyWave(wave);
      int[] emyWaveCount = emySet.GetEmyWaveCount(wave);
      if (emyWave.Length != emyWaveCount.Length)
      {
        LogManager.LogError($"@策划 EnemySet ID={emySet.ID} wave={wave} 的Wave 和Count数量不一致 数据配置错误");
      }
      else
      {
        for (int index = 0; index < emyWaveCount.Length; ++index)
        {
          if (emyWave[index] > 0 && emyWaveCount[index] > 0)
          {
            int key;
            if (!emySetDic.TryGetValue(emyWave[index], out key))
              emySetDic[emyWave[index]] = 0;
            Dictionary<int, int> dictionary = emySetDic;
            key = emyWave[index];
            dictionary[key] += emyWaveCount[index];
          }
        }
      }
    }
  }

  public static int[] GetEmyWave(this EnemySetSht emySet, int wave)
  {
    PropertyInfo[] properties = emySet.GetType().GetProperties();
    string str = StringUtility.UnsafeStringConcat(ExcelExtension.WavePrefix, wave.ToString());
    if (properties.Length != 0)
    {
      for (int index = 0; index < properties.Length; ++index)
      {
        if (properties[index].Name == str && properties[index].GetValue((object) emySet) is int[] emyWave)
          return emyWave;
      }
    }
    return (int[]) null;
  }

  public static int[] GetEmyWaveCount(this EnemySetSht emySet, int wave)
  {
    PropertyInfo[] properties = emySet.GetType().GetProperties();
    string str = StringUtility.UnsafeStringConcat(ExcelExtension.WaveCountPrefix, wave.ToString());
    if (properties.Length != 0)
    {
      for (int index = 0; index < properties.Length; ++index)
      {
        if (properties[index].Name == str && properties[index].GetValue((object) emySet) is int[] emyWaveCount)
          return emyWaveCount;
      }
    }
    return (int[]) null;
  }

  public static int GetCharaPosByLootType(this LevelLootType lootType)
  {
    switch (lootType)
    {
      case LevelLootType.Ccard:
        return LevelManager.MainPosition;
      case LevelLootType.Tcard1:
        return LevelManager.Support1Position;
      case LevelLootType.Tcard2:
        return LevelManager.Support2Position;
      default:
        return -1;
    }
  }

  public static int GetEmyDropRelic(this EnemyLevelSht enemyLevelSht)
  {
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    if (levelSht == null)
      return 0;
    if (levelSht.RelicPool.Length < 2)
    {
      LogManager.LogError($"LevelID={levelSht.ID} 的 RelicPool 长度小于2,为非法配置");
      return 0;
    }
    int key = enemyLevelSht.EnmType == EnmType.Elite ? levelSht.RelicPool[1] : levelSht.RelicPool[0];
    PoolSht poolSht = Singleton<ExcelDataLoader>.GetInstance().Get<PoolSht>(key);
    Dictionary<int, int> source = new Dictionary<int, int>();
    ref Dictionary<int, int> local = ref source;
    RandomPool.PoolToItems<PoolSht>(poolSht, ref local);
    return source != null && source.Count > 0 ? source.First<KeyValuePair<int, int>>().Key : 0;
  }

  public static int GetEmyCommonDrop(this EnemyLevelSht emySht)
  {
    if (emySht.EnergyDropAmount.IntArrayIsEmpty())
      return 0;
    List<Tuple<int, double>> items = new List<Tuple<int, double>>();
    for (int index1 = 0; index1 < emySht.EnergyDropAmount.Length; ++index1)
    {
      int num1 = emySht.EnergyDropAmount[index1];
      int index2 = Util.ClamArrayIndex(index1, emySht.EnergyDropRate.Length);
      double num2 = (double) emySht.EnergyDropRate[index2];
      if (num2 != 0.0)
        items.Add(Tuple.Create<int, double>(num1, num2));
    }
    if (!LinqExtensions.IsNullOrEmpty<Tuple<int, double>>((IList<Tuple<int, double>>) items))
      return new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) items, 10, 10).GetRandom();
    LogManager.LogError($"@策划 EnemySht id={emySht.ID} 掉落物品数量配置有问题");
    return 0;
  }

  public static int GetEmyLifeBallDrop(this EnemyLevelSht emySht)
  {
    if (emySht.HealthDropAmount.IntArrayIsEmpty())
      return 0;
    List<Tuple<int, double>> items = new List<Tuple<int, double>>();
    for (int index1 = 0; index1 < emySht.HealthDropAmount.Length; ++index1)
    {
      int num1 = emySht.HealthDropAmount[index1];
      int index2 = Util.ClamArrayIndex(index1, emySht.HealthDropRate.Length);
      double num2 = (double) emySht.HealthDropRate[index2];
      if (num2 != 0.0)
        items.Add(Tuple.Create<int, double>(num1, num2));
    }
    if (!LinqExtensions.IsNullOrEmpty<Tuple<int, double>>((IList<Tuple<int, double>>) items))
      return new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) items, 10, 10).GetRandom();
    LogManager.LogError($"@策划 EnemySht id={emySht.ID} 生命球数量配置有问题");
    return 0;
  }

  public static int GetSummonedCommonDrop(this SummonedSht summonedSht)
  {
    if (summonedSht.EnergyDropAmount.IntArrayIsEmpty())
      return 0;
    List<Tuple<int, double>> items = new List<Tuple<int, double>>();
    for (int index1 = 0; index1 < summonedSht.EnergyDropAmount.Length; ++index1)
    {
      int num1 = summonedSht.EnergyDropAmount[index1];
      int index2 = Util.ClamArrayIndex(index1, summonedSht.EnergyDropRate.Length);
      double num2 = (double) summonedSht.EnergyDropRate[index2];
      if (num2 != 0.0)
        items.Add(Tuple.Create<int, double>(num1, num2));
    }
    if (!LinqExtensions.IsNullOrEmpty<Tuple<int, double>>((IList<Tuple<int, double>>) items))
      return new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) items, 10, 10).GetRandom();
    LogManager.LogError($"@策划 SummonedSht id={summonedSht.ID} 掉落物品数量配置有问题");
    return 0;
  }

  public static int GetEmyConsumablesDrop(this EnemyLevelSht emySht, bool isSeckill)
  {
    if (emySht.ConsumableDropAmount.IntArrayIsEmpty())
      return 0;
    float[] numArray = isSeckill ? emySht.ConsumableExecuteRate : emySht.ConsumableDropRate;
    List<Tuple<int, double>> items = new List<Tuple<int, double>>();
    for (int index = 0; index < emySht.ConsumableDropAmount.Length; ++index)
    {
      int num1 = emySht.ConsumableDropAmount[index];
      if (numArray.Length > index)
      {
        double num2 = (double) numArray[index];
        if (num2 != 0.0)
          items.Add(Tuple.Create<int, double>(num1, num2));
      }
    }
    return new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) items, 10, 10).GetRandom();
  }

  public static bool GetEmyDropConsumables(
    this EnemyLevelSht emySht,
    bool isSeckill,
    ref Dictionary<int, int> itemDict)
  {
    if (emySht.ConsumableDropPool <= 0 || Singleton<LevelManager>.GetInstance().levelSht == null)
      return false;
    PoolSht poolSht = Singleton<ExcelDataLoader>.GetInstance().Get<PoolSht>(emySht.ConsumableDropPool);
    if (poolSht == null)
      return false;
    int emyConsumablesDrop = emySht.GetEmyConsumablesDrop(isSeckill);
    if (emyConsumablesDrop <= 0)
      return false;
    itemDict = itemDict ?? new Dictionary<int, int>();
    RandomPool.PoolToItems<PoolSht>(poolSht, ref itemDict, emyConsumablesDrop);
    return itemDict != null && itemDict.Count > 0;
  }

  private static float GetWorldDropRate(this EnemyDropSht emyDropSht, EnmType enmType)
  {
    switch (enmType)
    {
      case EnmType.Elite:
        return emyDropSht.WorldPoolRate2;
      case EnmType.Epic:
        return emyDropSht.WorldPoolRate3;
      case EnmType.Puny:
        return emyDropSht.WorldPoolRate4;
      default:
        return emyDropSht.WorldPoolRate1;
    }
  }

  public static bool GetEmyLevelDropItems(
    this EnemyLevelSht enemyLevelSht,
    ref Dictionary<int, int> itemDict)
  {
    if (Singleton<LevelManager>.GetInstance().levelSht == null)
      return false;
    int[] levelDrop = Singleton<LevelManager>.instance.levelSht.LevelDrop;
    if (levelDrop.IntArrayIsEmpty())
      return false;
    int levelDropIndex = Singleton<LevelManager>.instance.levelDropIndex;
    if (levelDropIndex >= levelDrop.Length)
    {
      LogManager.LogError($"LevelDropIndex 越界,index={levelDropIndex}");
      return false;
    }
    LevelDropSht levelDropSht = Singleton<ExcelDataLoader>.GetInstance().Get<LevelDropSht>(levelDrop[levelDropIndex]);
    if (levelDropSht == null)
      return false;
    int itemPoolID1;
    int itemsLevelDropNum = levelDropSht.GetEmyItemsLevelDropNum(enemyLevelSht.EnmType, out itemPoolID1);
    if (itemsLevelDropNum > 0)
    {
      PoolSht poolSht = Singleton<ExcelDataLoader>.GetInstance().Get<PoolSht>(itemPoolID1);
      for (int index = 0; index < itemsLevelDropNum; ++index)
        RandomPool.PoolToItems<PoolSht>(poolSht, ref itemDict);
    }
    int itemPoolID2;
    int levelDropSpecialNum = levelDropSht.GetEmyItemsLevelDropSpecialNum(enemyLevelSht, out itemPoolID2);
    if (levelDropSpecialNum > 0)
    {
      PoolSht poolSht = Singleton<ExcelDataLoader>.GetInstance().Get<PoolSht>(itemPoolID2);
      for (int index = 0; index < levelDropSpecialNum; ++index)
        RandomPool.PoolToItems<PoolSht>(poolSht, ref itemDict);
    }
    return true;
  }

  public static bool GetEmyDropItems(
    this EnemyLevelSht enemyLevelSht,
    ref Dictionary<int, int> itemDict,
    int addCount = 0)
  {
    if (Singleton<LevelManager>.GetInstance().levelSht == null)
      return false;
    int enemyDrop = Singleton<LevelManager>.instance.levelSht.EnemyDrop;
    EnemyDropSht emyDropSht = Singleton<ExcelDataLoader>.GetInstance().Get<EnemyDropSht>(enemyDrop);
    if (emyDropSht == null)
      return false;
    int itemPoolID;
    int emyItemsDropNum = emyDropSht.GetEmyItemsDropNum(enemyLevelSht.EnmType, out itemPoolID);
    ItemPoolSht levelDropSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemPoolSht>(itemPoolID);
    ItemPoolSht worldDropPoolSht = Singleton<LevelManager>.instance.GetEmyWorldDropPoolSht(enemyLevelSht.EnmType);
    if (levelDropSht == null && worldDropPoolSht == null)
      return false;
    int num = emyItemsDropNum + addCount;
    if (num <= 0)
      return false;
    if (itemDict == null)
      itemDict = new Dictionary<int, int>();
    for (int index = 0; index < num; ++index)
    {
      ItemPoolSht itemPoolSht = ExcelExtension.SelectWorldOrLevelDropPoolSht(emyDropSht.GetWorldDropRate(enemyLevelSht.EnmType), worldDropPoolSht, levelDropSht);
      int singleCount = itemPoolSht.RandomType == RandomType.Fixed ? itemPoolSht.GetItemPoolCount() : itemPoolSht.GetItemPoolShtDefaultCount();
      RandomPool.PoolToItems<ItemPoolSht>(itemPoolSht, ref itemDict, singleCount: singleCount);
    }
    return itemDict != null && itemDict.Count > 0;
  }

  public static int GetEmyItemsDropNum(
    this EnemyDropSht emyDropSht,
    EnmType enmType,
    out int itemPoolID)
  {
    itemPoolID = 0;
    int enemyDrop = Singleton<LevelManager>.instance.levelSht.EnemyDrop;
    if (Singleton<ExcelDataLoader>.GetInstance().Get<EnemyDropSht>(enemyDrop) == null)
      return 0;
    (int[], float[], int) dropData = ExcelExtension.GetDropData(emyDropSht, enmType);
    if (dropData.Item1.IntArrayIsEmpty())
      return 0;
    itemPoolID = dropData.Item3;
    float[] numArray = dropData.Item2;
    List<Tuple<int, double>> items = new List<Tuple<int, double>>();
    for (int index = 0; index < dropData.Item1.Length; ++index)
    {
      int num1 = dropData.Item1[index];
      if (numArray.Length > index)
      {
        double num2 = (double) numArray[index];
        if (num2 != 0.0)
          items.Add(Tuple.Create<int, double>(num1, num2));
      }
    }
    return new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) items, 10, 10).GetRandom();
  }

  private static (int[], float[], int) GetDropData(EnemyDropSht emyDropSht, EnmType enmType)
  {
    bool hasBoostCard = Singleton<LevelManager>.instance.hasBoostCard;
    switch (enmType)
    {
      case EnmType.Elite:
        return (emyDropSht.ItemDropAmount2, emyDropSht.ItemDropRate2, hasBoostCard ? emyDropSht.ModBuffItemDropPool2 : emyDropSht.ItemDropPool2);
      case EnmType.Epic:
        return (emyDropSht.ItemDropAmount3, emyDropSht.ItemDropRate3, hasBoostCard ? emyDropSht.ModBuffItemDropPool3 : emyDropSht.ItemDropPool3);
      case EnmType.Puny:
        return (emyDropSht.ItemDropAmount4, emyDropSht.ItemDropRate4, hasBoostCard ? emyDropSht.ModBuffItemDropPool4 : emyDropSht.ItemDropPool4);
      default:
        return (emyDropSht.ItemDropAmount1, emyDropSht.ItemDropRate1, hasBoostCard ? emyDropSht.ModBuffItemDropPool1 : emyDropSht.ItemDropPool1);
    }
  }

  public static int GetEmyItemsLevelDropNum(
    this LevelDropSht levelDropSht,
    EnmType enmType,
    out int itemPoolID)
  {
    itemPoolID = 0;
    (int[], float[], int)? levelDropData = ExcelExtension.GetLevelDropData(levelDropSht, enmType);
    if (!levelDropData.HasValue || levelDropData.Value.Item1.IntArrayIsEmpty())
      return 0;
    itemPoolID = levelDropData.Value.Item3;
    float[] numArray = levelDropData.Value.Item2;
    List<Tuple<int, double>> items = new List<Tuple<int, double>>();
    for (int index = 0; index < levelDropData.Value.Item1.Length; ++index)
    {
      int num1 = levelDropData.Value.Item1[index];
      if (numArray.Length > index)
      {
        double num2 = (double) numArray[index];
        if (num2 != 0.0)
          items.Add(Tuple.Create<int, double>(num1, num2));
      }
    }
    return new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) items, 10, 10).GetRandom();
  }

  public static int GetEmyItemsLevelDropSpecialNum(
    this LevelDropSht levelDropSht,
    EnemyLevelSht levelSht,
    out int itemPoolID)
  {
    itemPoolID = 0;
    (int[], float[], int)? levelDropSpecialData = ExcelExtension.GetLevelDropSpecialData(levelDropSht, levelSht);
    if (!levelDropSpecialData.HasValue || levelDropSpecialData.Value.Item1.IntArrayIsEmpty())
      return 0;
    itemPoolID = levelDropSpecialData.Value.Item3;
    float[] numArray = levelDropSpecialData.Value.Item2;
    List<Tuple<int, double>> items = new List<Tuple<int, double>>();
    for (int index = 0; index < levelDropSpecialData.Value.Item1.Length; ++index)
    {
      int num1 = levelDropSpecialData.Value.Item1[index];
      if (numArray.Length > index)
      {
        double num2 = (double) numArray[index];
        if (num2 != 0.0)
          items.Add(Tuple.Create<int, double>(num1, num2));
      }
    }
    return new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) items, 10, 10).GetRandom();
  }

  private static (int[], float[], int)? GetLevelDropData(LevelDropSht levelDropSht, EnmType enmType)
  {
    switch (enmType)
    {
      case EnmType.Ordinary:
        return new (int[], float[], int)?((levelDropSht.OrdinaryAmount, levelDropSht.OrdinaryRate, levelDropSht.OrdinaryPool));
      case EnmType.Elite:
        return new (int[], float[], int)?((levelDropSht.EliteAmount, levelDropSht.EliteRate, levelDropSht.ElitePool));
      case EnmType.Epic:
        return new (int[], float[], int)?((levelDropSht.EpicAmount, levelDropSht.EpicRate, levelDropSht.EpicPool));
      case EnmType.Puny:
        return new (int[], float[], int)?((levelDropSht.PunyAmount, levelDropSht.PunyRate, levelDropSht.PunyPool));
      default:
        return new (int[], float[], int)?();
    }
  }

  private static (int[], float[], int)? GetLevelDropSpecialData(
    LevelDropSht levelDropSht,
    EnemyLevelSht levelSht)
  {
    if (levelDropSht.SpecialEnm1 == levelSht.ID)
      return new (int[], float[], int)?((levelDropSht.Enm1Amount, levelDropSht.Enm1Rate, levelDropSht.Enm1Pool));
    if (levelDropSht.SpecialEnm2 == levelSht.ID)
      return new (int[], float[], int)?((levelDropSht.Enm2Amount, levelDropSht.Enm2Rate, levelDropSht.Enm2Pool));
    if (levelDropSht.SpecialEnm3 == levelSht.ID)
      return new (int[], float[], int)?((levelDropSht.Enm3Amount, levelDropSht.Enm3Rate, levelDropSht.Enm3Pool));
    if (levelDropSht.SpecialEnm4 == levelSht.ID)
      return new (int[], float[], int)?((levelDropSht.Enm4Amount, levelDropSht.Enm4Rate, levelDropSht.Enm4Pool));
    return levelDropSht.SpecialEnm5 == levelSht.ID ? new (int[], float[], int)?((levelDropSht.Enm5Amount, levelDropSht.Enm5Rate, levelDropSht.Enm5Pool)) : new (int[], float[], int)?();
  }

  public static int GetItemPoolShtDefaultCount(this ItemPoolSht itemPoolSht)
  {
    int[] defaultCount = itemPoolSht.DefaultCount;
    return defaultCount.Length >= 2 ? GameFramework.Utility.Random.GetRandom(defaultCount[0], defaultCount[1]) : defaultCount[0];
  }

  private static ItemPoolSht SelectWorldOrLevelDropPoolSht(
    float worldRate,
    ItemPoolSht worldDropSht,
    ItemPoolSht levelDropSht)
  {
    return worldDropSht == null || levelDropSht != null && GameFramework.Utility.Random.GetRandomDouble() > (double) worldRate ? levelDropSht : worldDropSht;
  }

  public static bool GetInteractiveDropItems(
    this InteractionLevelSht interactionLevelSht,
    bool getFromLevelDrop,
    ref Dictionary<int, int> itemDict)
  {
    int key = interactionLevelSht.DropItemPool;
    float[] numArray = interactionLevelSht.DropRate;
    int[] array = interactionLevelSht.DropAmount;
    bool hasBoostCard = Singleton<LevelManager>.instance.hasBoostCard;
    float worldRate = -1f;
    ItemPoolSht worldDropSht = (ItemPoolSht) null;
    if (getFromLevelDrop)
    {
      LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
      int enemyDrop = levelSht != null ? levelSht.EnemyDrop : 0;
      if (enemyDrop <= 0)
      {
        LogManager.LogError($"dont find EnemyDrop levelSht ID={Singleton<LevelManager>.instance.levelSht?.ID}");
        return false;
      }
      EnemyDropSht enemyDropSht = Singleton<ExcelDataLoader>.instance.Get<EnemyDropSht>(enemyDrop);
      if (enemyDropSht == null)
      {
        LogManager.LogError($"dont find EnemyDrop levelSht ID={Singleton<LevelManager>.instance.levelSht?.ID},id={enemyDrop}");
        return false;
      }
      array = enemyDropSht.RewardChestDropAmount;
      numArray = enemyDropSht.RewardChestDropRate;
      key = hasBoostCard ? enemyDropSht.ModBuffRewardChestDropPool : enemyDropSht.RewardChestDropPool;
      worldDropSht = Singleton<LevelManager>.instance.GetInteractionWorldDropPoolSht();
      worldRate = enemyDropSht.RewardChestWorldPoolRate;
    }
    if (array.IntArrayIsEmpty())
      return false;
    if (numArray.Length != array.Length)
    {
      LogManager.LogError($"@正康 InteractionLevelSht={interactionLevelSht.ID}掉落数据配置錯誤");
      return false;
    }
    List<Tuple<int, double>> items = new List<Tuple<int, double>>();
    for (int index = 0; index < array.Length; ++index)
    {
      int num1 = array[index];
      if (numArray.Length > index)
      {
        double num2 = (double) numArray[index];
        if (num2 != 0.0)
          items.Add(Tuple.Create<int, double>(num1, num2));
      }
    }
    int random = new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) items, 10, 10).GetRandom();
    ItemPoolSht worldDropPoolSht = Singleton<LevelManager>.instance.GetInteractionWorldDropPoolSht();
    if (random <= 0)
      return false;
    ItemPoolSht itemPoolSht = Singleton<ExcelDataLoader>.GetInstance().Get<ItemPoolSht>(key);
    if (itemPoolSht == null && worldDropPoolSht == null)
      return false;
    for (int index = 0; index < random; ++index)
    {
      ItemPoolSht poolSht = itemPoolSht;
      if (worldDropSht != null)
        poolSht = ExcelExtension.SelectWorldOrLevelDropPoolSht(worldRate, worldDropSht, itemPoolSht);
      int singleCount = itemPoolSht.RandomType == RandomType.Fixed ? itemPoolSht.GetItemPoolCount() : itemPoolSht.GetItemPoolShtDefaultCount();
      RandomPool.PoolToItems<ItemPoolSht>(poolSht, ref itemDict, singleCount: singleCount);
    }
    return itemDict != null && itemDict.Count > 0;
  }

  public static bool GetInteractiveDropEntityItems(
    this InteractionLevelSht interactionLevelSht,
    ref Dictionary<int, int> itemDict)
  {
    int amount;
    int itemPoolID;
    interactionLevelSht.GetInteractiveDropEntityAmountWithPool(out amount, out itemPoolID);
    if (amount <= 0 || itemPoolID <= 0)
      return false;
    PoolSht poolSht = Singleton<ExcelDataLoader>.GetInstance().Get<PoolSht>(itemPoolID);
    if (poolSht == null)
    {
      LogManager.LogError($"Dont Find ItemPoolSht id={itemPoolID}");
      return false;
    }
    RandomPool.PoolToItems<PoolSht>(poolSht, ref itemDict, amount);
    return itemDict != null && itemDict.Count > 0;
  }

  private static void GetInteractiveDropEntityAmountWithPool(
    this InteractionLevelSht interactionLevelSht,
    out int amount,
    out int itemPoolID)
  {
    amount = 0;
    itemPoolID = 0;
    int[] dropEntityAmount = interactionLevelSht.DropEntityAmount;
    float[] entityAmountRate = interactionLevelSht.DropEntityAmountRate;
    int[] dropEntityPool = interactionLevelSht.DropEntityPool;
    float[] dropEntityPoolRate = interactionLevelSht.DropEntityPoolRate;
    if (dropEntityAmount.IntArrayIsEmpty() || dropEntityPool.IntArrayIsEmpty())
      return;
    if (dropEntityAmount.Length != entityAmountRate.Length || dropEntityPool.Length != dropEntityPoolRate.Length)
    {
      LogManager.LogError($"@策划 InteractionLevelSht ID={interactionLevelSht.ID} DropEntity数据配置有问题");
    }
    else
    {
      List<Tuple<int, double>> tupleList = IPool<Tuple<int, double>>.Get();
      for (int index = 0; index < dropEntityAmount.Length; ++index)
      {
        int num1 = dropEntityAmount[index];
        double num2 = (double) entityAmountRate[index];
        if (num2 != 0.0)
          tupleList.Add(Tuple.Create<int, double>(num1, num2));
      }
      WeightedRandomizer<int> weightedRandomizer1 = new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) tupleList, 10, 10);
      amount = weightedRandomizer1.GetRandom();
      tupleList.Clear();
      for (int index = 0; index < dropEntityPool.Length; ++index)
      {
        int num3 = dropEntityPool[index];
        double num4 = (double) dropEntityPoolRate[index];
        if (num4 != 0.0)
          tupleList.Add(Tuple.Create<int, double>(num3, num4));
      }
      WeightedRandomizer<int> weightedRandomizer2 = new WeightedRandomizer<int>((IEnumerable<Tuple<int, double>>) tupleList, 10, 10);
      itemPoolID = weightedRandomizer2.GetRandom();
      IPool<Tuple<int, double>>.Release(tupleList);
    }
  }

  public static List<int> GetAwardRelic(this LevelLootType lootType, LevelLootSht lootSht)
  {
    if (lootSht == null || LinqExtensions.IsNullOrEmpty<int>((IList<int>) lootSht.RelicPool))
      return (List<int>) null;
    int num = lootSht.LootCount[0];
    if (num <= 0)
    {
      LogManager.LogError($"@策划 在nLevelLootSht id={lootSht.ID}中,lootCount[0]<=0");
      return (List<int>) null;
    }
    List<int> awardRelic = new List<int>();
    if (lootType == LevelLootType.RelicChest)
    {
      int randomArrayIndex = Util.GetRandomArrayIndex(lootSht.RelicPool.Length);
      PoolSht poolSht = Singleton<ExcelDataLoader>.GetInstance().Get<PoolSht>(lootSht.RelicPool[randomArrayIndex]);
      if (poolSht == null)
      {
        LogManager.LogError($"@策划 没有在nLevelLootSht ID={lootSht}中index={randomArrayIndex},poolID={lootSht.RelicPool[randomArrayIndex]} 中找到nPoolSht");
      }
      else
      {
        Dictionary<int, int> outDic = new Dictionary<int, int>();
        RandomPool.PoolToItems<PoolSht>(poolSht, ref outDic, singleCount: num);
        awardRelic = ((IEnumerable<int>) outDic.Keys.ToArray<int>()).Skip<int>(0).Take<int>(num).ToList<int>();
      }
    }
    return awardRelic;
  }

  public static int GetLevelLootIcon(this LevelLootSht lootSht)
  {
    if (lootSht == null)
      return 0;
    if (lootSht.LevelLootType != LevelLootType.Ccard && lootSht.LevelLootType != LevelLootType.Tcard1 && lootSht.LevelLootType != LevelLootType.Tcard2 && lootSht.LevelLootType != LevelLootType.ExCard)
      return lootSht.Icon;
    int key = lootSht.LevelLootType == LevelLootType.Ccard || lootSht.LevelLootType == LevelLootType.ExCard ? Singleton<LevelManager>.instance.GetBattleMainCharacterID() : (lootSht.LevelLootType == LevelLootType.Tcard1 ? Singleton<LevelManager>.instance.GetBattleSupport1CharacterID() : Singleton<LevelManager>.instance.GetBattleSupport2CharacterID());
    if (key <= 0)
      return lootSht.Icon;
    CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(key);
    int num = lootSht.LevelLootType == LevelLootType.ExCard ? (characterSht != null ? characterSht.DoorIcon2 : 0) : (characterSht != null ? characterSht.DoorIcon : 0);
    return num > 0 ? num : lootSht.Icon;
  }

  public static void GetRoomEmySpawnerData(
    this RoomSht roomSht,
    ref List<EnemySetSht> emySetShts,
    ref List<SpawnerSht> spawnerShts)
  {
    if ((roomSht != null ? (roomSht.EnemySpawner.IntArrayIsEmpty() ? 1 : 0) : 1) != 0)
      return;
    int[] fixedMapEmyset = Singleton<MapManager>.instance.GetFixedMapEmyset(Singleton<MapManager>.instance.curRoomIndex);
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) fixedMapEmyset))
      return;
    if (roomSht.EnemySpawner.Length != fixedMapEmyset.Length)
      LogManager.LogError($"@策划 [正康] EnemySpawner的长度不等于emySetArray,layer={Singleton<MapManager>.instance.curRoomIndex},levelID={Singleton<LevelManager>.instance.levelSht.ID}");
    for (int index = 0; index < roomSht.EnemySpawner.Length; ++index)
    {
      if (index < fixedMapEmyset.Length)
      {
        SpawnerSht spawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(roomSht.EnemySpawner[index]);
        EnemySetSht enemySetSht = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(fixedMapEmyset[index]);
        if (spawnerSht != null && enemySetSht != null)
        {
          emySetShts.Add(enemySetSht);
          spawnerShts.Add(spawnerSht);
        }
      }
    }
  }

  public static Dictionary<int, int> GetRoomEmyWithCount(
    this RoomSht roomSht,
    ref List<EnemySetSht> emySetShts,
    ref List<SpawnerSht> spawnerShts)
  {
    if ((roomSht != null ? (roomSht.EnemySpawner.IntArrayIsEmpty() ? 1 : 0) : 1) != 0)
      return (Dictionary<int, int>) null;
    emySetShts = emySetShts ?? new List<EnemySetSht>();
    spawnerShts = spawnerShts ?? new List<SpawnerSht>();
    roomSht.GetRoomEmySpawnerData(ref emySetShts, ref spawnerShts);
    if (emySetShts.Count <= 0)
      return (Dictionary<int, int>) null;
    Dictionary<int, int> emySetDic = new Dictionary<int, int>();
    foreach (EnemySetSht emySet in emySetShts)
      emySet.GetEmySetShtAllEmyAndNum(ref emySetDic);
    return emySetDic;
  }

  public static int GetItemPoolCount(this ItemPoolSht poolSht)
  {
    if (poolSht.RandomType != RandomType.Fixed)
      return poolSht.GetItemPoolShtDefaultCount();
    int itemPoolCount = 0;
    for (int index = 0; index < poolSht.Amount.Length; ++index)
    {
      int num = poolSht.Amount[index];
      itemPoolCount += num;
    }
    return itemPoolCount;
  }

  public static bool IsDropEntity(this ItemSht itemSht)
  {
    Dictionary<int, List<int[]>> dictionary;
    return ExcelExtension.BattleDropRareDict.TryGetValue((int) itemSht.ItemType, out dictionary) && dictionary.TryGetValue((int) itemSht.ItemCategory, out List<int[]> _);
  }

  public static int[] GetDropRareEffect(this ItemSht itemSht)
  {
    Dictionary<int, List<int[]>> dictionary;
    if (!ExcelExtension.BattleDropRareDict.TryGetValue((int) itemSht.ItemType, out dictionary))
      return (int[]) null;
    List<int[]> numArrayList;
    if (!dictionary.TryGetValue((int) itemSht.ItemCategory, out numArrayList))
      return (int[]) null;
    return itemSht.Rare <= numArrayList.Count ? numArrayList[itemSht.Rare - 1] : (int[]) null;
  }
}
