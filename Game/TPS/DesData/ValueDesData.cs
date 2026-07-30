// Decompiled with JetBrains decompiler
// Type: TPS.DesData.ValueDesData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using EasyExcel;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.DesData;

public class ValueDesData
{
  private static readonly Dictionary<string, ValueDesData.IDesCalculate> calDict = new Dictionary<string, ValueDesData.IDesCalculate>()
  {
    {
      "ModValueMult",
      (ValueDesData.IDesCalculate) new ValueDesData.ModValueMultFormulate()
    },
    {
      "ModValueAdd",
      (ValueDesData.IDesCalculate) new ValueDesData.ModValueAddFormulate()
    },
    {
      "ModBaseValueAdd",
      (ValueDesData.IDesCalculate) new ValueDesData.ModBaseValueAddFormulate()
    },
    {
      "ModValueAddMult",
      (ValueDesData.IDesCalculate) new ValueDesData.ModValueAddMultFormulate()
    },
    {
      "SkillValueMult",
      (ValueDesData.IDesCalculate) new ValueDesData.WeaponMultValueFormulate()
    },
    {
      "SkillValueAdd",
      (ValueDesData.IDesCalculate) new ValueDesData.WeaponAddValueFormulate()
    },
    {
      "WeaponSkillValueMult",
      (ValueDesData.IDesCalculate) new ValueDesData.WeaponMultValueFormulate()
    },
    {
      "WeaponSkillValueAdd",
      (ValueDesData.IDesCalculate) new ValueDesData.WeaponAddValueFormulate()
    },
    {
      "WeaponValueAdd",
      (ValueDesData.IDesCalculate) new ValueDesData.ModValueAddFormulate()
    },
    {
      "WeaponValueMult",
      (ValueDesData.IDesCalculate) new ValueDesData.ModValueMultFormulate()
    }
  };
  private static readonly StringBuilder modStringBuild = new StringBuilder();
  private static readonly string Arrow = " → ";
  private static Stack<float> _expStack;
  private static Queue<string> _expQue;
  private static StringBuilder _stringBuilder = new StringBuilder();
  private static StringBuilder _headBuilder = new StringBuilder();
  private static AttributeIconSht firstAttrIconSht;
  private static Regex regex = new Regex("(<[^>]+>|\\[(.*?)\\]|\\((.*?)\\)|[+*]|\\@)");
  private static Regex bracetReget = new Regex("<([^>]+)>");
  private static Dictionary<string, UnitConvert> convertDict;
  private static Dictionary<string, MatchData> matchDict;
  private static readonly Dictionary<AttributeType, (AttributeType aType, AttributeType rType)> _skillAttrMap = new Dictionary<AttributeType, (AttributeType, AttributeType)>()
  {
    {
      AttributeType.SkillRDmg,
      (AttributeType.SkillRDmgA, AttributeType.SkillRDmgR)
    },
    {
      AttributeType.SkillRRange,
      (AttributeType.SkillRRangeA, AttributeType.SkillRRangeR)
    },
    {
      AttributeType.SkillRDuration,
      (AttributeType.SkillRDurationA, AttributeType.SkillRDurationR)
    },
    {
      AttributeType.SkillRCost,
      (AttributeType.SkillRCostA, AttributeType.SkillRCostR)
    }
  };
  private static TimeLRUCache<int, ModCacheData> modCacheData = new TimeLRUCache<int, ModCacheData>(15);

  private static T GetSht<T>(int shtID) where T : EERowData
  {
    if (shtID <= 0)
    {
      LogManager.LogError($"shtID<=0  type={typeof (T)} ");
      return default (T);
    }
    T sht = Singleton<ExcelDataLoader>.instance.Get<T>(shtID);
    if ((object) sht != null)
      return sht;
    LogManager.LogError($"没有发现ID={shtID} type={typeof (T)}的表数据");
    return default (T);
  }

  private static bool GetValueDesByAllValue(
    string[] formulaDes,
    int lv,
    int valShtID,
    ref float[] numArray,
    ref string[] desArray,
    out string[] unitConvertDes)
  {
    unitConvertDes = (string[]) null;
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) formulaDes) || formulaDes[0].StringIsNull())
      return false;
    unitConvertDes = new string[formulaDes.Length];
    numArray = new float[formulaDes.Length];
    desArray = new string[formulaDes.Length + 3];
    string str = "-";
    desArray[0] = str;
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.instance.Get<AllValueSht>(valShtID);
    if (allValueSht == null)
    {
      LogManager.LogError($"没有发现ID={valShtID}的AllValueSht");
      return false;
    }
    int index1 = 0;
    foreach (string formulaDe in formulaDes)
    {
      ValueDesData.modStringBuild.Clear();
      int lv1 = lv;
      AllValueSht valueSht = allValueSht;
      (System.Type, float, string)? allValueData = ValueDesData.CalculateAllValueData(formulaDe, lv1, valueSht);
      if (!allValueData.HasValue)
      {
        LogManager.LogError($"@策划=》id={valShtID} 的表数据（Card or Mod）配置有问题");
        numArray[index1] = -1f;
        desArray[index1 + 1] = str;
        ++index1;
      }
      else
      {
        numArray[index1] = allValueData.Value.Item2;
        unitConvertDes[index1] = allValueData.Value.Item3;
        ValueDesData.modStringBuild.Append("<color=");
        ValueDesData.modStringBuild.Append("#c6fff2");
        ValueDesData.modStringBuild.Append(">");
        ValueDesData.modStringBuild.Append("<b>");
        ValueDesData.modStringBuild.Append(allValueData.Value.Item3);
        ValueDesData.modStringBuild.Append("</b>");
        ValueDesData.modStringBuild.Append("</color>");
        desArray[index1 + 1] = ValueDesData.modStringBuild.ToString();
        ++index1;
      }
    }
    int length = desArray.Length;
    for (int index2 = index1 + 1; index2 < length; ++index2)
      desArray[index2] = str;
    return true;
  }

  private static bool GetValueDesByAllValueWithNoColor(
    string[] formulaDes,
    int lv,
    int valShtID,
    ref float[] numArray,
    ref string[] desArray,
    out string[] unitConvertDes)
  {
    unitConvertDes = (string[]) null;
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) formulaDes) || formulaDes[0].StringIsNull())
      return false;
    unitConvertDes = new string[formulaDes.Length];
    numArray = new float[formulaDes.Length];
    desArray = new string[formulaDes.Length + 3];
    string str = "-";
    desArray[0] = str;
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.instance.Get<AllValueSht>(valShtID);
    if (allValueSht == null)
    {
      LogManager.LogError($"没有发现ID={valShtID}的AllValueSht");
      return false;
    }
    int index1 = 0;
    foreach (string formulaDe in formulaDes)
    {
      ValueDesData.modStringBuild.Clear();
      int lv1 = lv;
      AllValueSht valueSht = allValueSht;
      (System.Type, float, string)? allValueData = ValueDesData.CalculateAllValueData(formulaDe, lv1, valueSht);
      if (!allValueData.HasValue)
      {
        LogManager.LogError($"@策划=》id={valShtID} 的表数据（Card or Mod）配置有问题");
        numArray[index1] = -1f;
        desArray[index1 + 1] = str;
        ++index1;
      }
      else
      {
        numArray[index1] = allValueData.Value.Item2;
        unitConvertDes[index1] = allValueData.Value.Item3;
        ValueDesData.modStringBuild.Append("<b>");
        ValueDesData.modStringBuild.Append(allValueData.Value.Item3);
        ValueDesData.modStringBuild.Append("</b>");
        desArray[index1 + 1] = ValueDesData.modStringBuild.ToString();
        ++index1;
      }
    }
    int length = desArray.Length;
    for (int index2 = index1 + 1; index2 < length; ++index2)
      desArray[index2] = str;
    return true;
  }

  private static string GetValueDesWithDifferentLv(
    ModSht modSht,
    string[] convertArray,
    float[] numArray,
    string[] compConvertArray,
    float[] compNumArray)
  {
    if (modSht == null)
      return "";
    int length1 = convertArray != null ? convertArray.Length : 0;
    int length2 = numArray != null ? numArray.Length : 0;
    int length3 = compConvertArray != null ? compConvertArray.Length : 0;
    int length4 = compNumArray != null ? compNumArray.Length : 0;
    if ((length1 != length2 || length3 != length4 ? 0 : (length1 == length3 ? 1 : 0)) == 0 || length1 == 0)
    {
      LogManager.LogError($"获取ValueDes失败 {length1},{length2},{length3},{length4}");
      return "";
    }
    string[] strArray = new string[numArray.Length + 3];
    string str = "-";
    strArray[0] = str;
    for (int index1 = 0; index1 < convertArray.Length; ++index1)
    {
      int index2 = index1;
      ValueDesData.modStringBuild.Clear();
      string convert = convertArray[index2];
      double num = (double) numArray[index2];
      string compConvert = compConvertArray[index2];
      float compNum = compNumArray[index2];
      ValueDesData.modStringBuild.Append("<color=");
      ValueDesData.modStringBuild.Append("#c6fff2");
      ValueDesData.modStringBuild.Append(">");
      ValueDesData.modStringBuild.Append("<b>");
      if (num >= 0.0)
        ValueDesData.modStringBuild.Append("+");
      ValueDesData.modStringBuild.Append(convert);
      ValueDesData.modStringBuild.Append(">");
      if ((double) compNum >= 0.0)
        ValueDesData.modStringBuild.Append("+");
      ValueDesData.modStringBuild.Append(compConvert);
      ValueDesData.modStringBuild.Append("</b>");
      ValueDesData.modStringBuild.Append("</color>");
      strArray[index2 + 1] = ValueDesData.modStringBuild.ToString();
    }
    return modSht.GetAscendDescribeLg(strArray);
  }

  private static ValueDesData.IDesCalculate DesToCalculateClass(
    string singleDes,
    out int valIndex,
    out int convertType)
  {
    valIndex = 1;
    convertType = 0;
    if (singleDes.StringIsNull())
      return (ValueDesData.IDesCalculate) null;
    string[] splits;
    StringUtility.GetSplits(singleDes, '_', out splits);
    if (splits == null || splits.Length == 0)
    {
      LogManager.LogError($"@{singleDes} 解析失败");
      return (ValueDesData.IDesCalculate) null;
    }
    string className = splits[0];
    int num = ValueDesData.GetValueIndex(splits, out valIndex) ? 1 : 0;
    ValueDesData.GetConvertType(splits, out convertType);
    if (num != 0)
      return ValueDesData.GetCalculateClass(className);
    LogManager.LogError("@策划 配置描述错误 des=" + singleDes);
    return (ValueDesData.IDesCalculate) null;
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

  private static ValueDesData.IDesCalculate GetCalculateClass(string className)
  {
    ValueDesData.IDesCalculate desCalculate;
    if (!ValueDesData.calDict.TryGetValue(className, out desCalculate))
    {
      desCalculate = ValueDesData.GetClass(className);
      if (desCalculate != null)
        ValueDesData.calDict[className] = desCalculate;
    }
    return desCalculate ?? (ValueDesData.IDesCalculate) null;
  }

  private static ValueDesData.IDesCalculate GetClass(string className)
  {
    string typeName = $"TPS.DesData.ValueDesData.{className}Formulate";
    System.Type type = System.Type.GetType(typeName);
    if (type == (System.Type) null)
    {
      LogManager.LogError("Dont Find Class =" + typeName);
      return (ValueDesData.IDesCalculate) null;
    }
    if (type.IsAssignableFrom(typeof (ValueDesData.IDesCalculate)))
      return type.Assembly.CreateInstance(className) as ValueDesData.IDesCalculate;
    LogManager.LogError("类数据 有问题 className=" + className);
    return (ValueDesData.IDesCalculate) null;
  }

  public static string GetEquipDesWithLanguage(
    AllSkillSht skillSht,
    FriendCampUnitType campUnitType,
    ItemData itemData,
    int equipLv,
    bool detailInfo,
    out float[] numArray,
    out string[] desArray)
  {
    numArray = (float[]) null;
    desArray = (string[]) null;
    ValueDesData.GetEquipDes(skillSht, campUnitType, itemData, equipLv, detailInfo, out numArray, out desArray);
    return skillSht.GetDescribeLg(desArray);
  }

  public static string GetEquipDesWithDifferentLv(
    AllSkillSht skillSht,
    FriendCampUnitType campUnitType,
    ItemData itemData,
    int equipLv,
    int compLv,
    bool detailInfo = false)
  {
    float[] numArray1;
    string[] desArray1;
    ValueDesData.GetEquipDes(skillSht, campUnitType, itemData, equipLv, detailInfo, out numArray1, out desArray1);
    float[] numArray2;
    string[] desArray2;
    ValueDesData.GetEquipDes(skillSht, campUnitType, itemData, compLv, detailInfo, out numArray2, out desArray2);
    ValueDesData.MergeDesArray(desArray1, desArray2, numArray1, numArray2);
    return skillSht.GetDescribeLg(desArray1);
  }

  private static void MergeDesArray(string[] des1, string[] des2, float[] num1, float[] num2)
  {
    if (des1 == null || des2 == null || num1 == null || num2 == null)
      return;
    int length = des1.Length;
    for (int index = 1; index < length; ++index)
    {
      if (index < des2.Length && index - 1 < num1.Length && index - 1 < num2.Length && (double) Mathf.Abs(num1[index - 1] - num2[index - 1]) > 0.0099999997764825821)
      {
        string str1 = des1[index];
        string str2 = des2[index];
        string arrow = ValueDesData.Arrow;
        string str3 = str2;
        string str4 = str1 + arrow + str3;
        des1[index] = str4;
      }
    }
  }

  public static bool GetEquipDes(
    AllSkillSht skillSht,
    FriendCampUnitType campUnitType,
    ItemData itemData,
    int equipLv,
    bool detailInfo,
    out float[] numArray,
    out string[] desArray)
  {
    numArray = (float[]) null;
    desArray = (string[]) null;
    SkillAttr.AttrType[] skillTyps = (SkillAttr.AttrType[]) null;
    return ValueDesData.GetEquipValueDes(skillSht.GetSkillValueMultSplits(), itemData, campUnitType, skillSht, equipLv, detailInfo, ref numArray, ref desArray, ref skillTyps);
  }

  private static bool GetEquipValueDes(
    List<string[]> formulaDes,
    ItemData itemData,
    FriendCampUnitType campUnitType,
    AllSkillSht skillSht,
    int lv,
    bool detailInfo,
    ref float[] numArray,
    ref string[] desArray,
    ref SkillAttr.AttrType[] skillTyps)
  {
    if (LinqExtensions.IsNullOrEmpty<string[]>((IList<string[]>) formulaDes))
      return false;
    skillTyps = new SkillAttr.AttrType[formulaDes.Count];
    numArray = new float[formulaDes.Count];
    desArray = new string[formulaDes.Count + 3];
    string str = "-";
    desArray[0] = str;
    int index1 = 0;
    foreach (string[] formulaDe in formulaDes)
    {
      SkillAttr.AttrType attrType;
      (System.Type, float, string)? equipData = ValueDesData.CalculateEquipData(itemData, campUnitType, formulaDe, lv, skillSht, detailInfo, out attrType);
      skillTyps[index1] = attrType;
      if (!equipData.HasValue)
      {
        LogManager.LogError($"@策划=》id={skillSht.ID} des={formulaDe} 的AllSkillSht配置错误");
        numArray[index1] = -1f;
        desArray[index1 + 1] = str;
        ++index1;
      }
      else
      {
        numArray[index1] = equipData.Value.Item2;
        desArray[index1 + 1] = equipData.Value.Item3;
        ++index1;
      }
    }
    int length = desArray.Length;
    for (int index2 = index1 + 1; index2 < length; ++index2)
      desArray[index2] = str;
    return true;
  }

  private static (System.Type, float, string)? CalculateEquipData(
    ItemData itemData,
    FriendCampUnitType campUnitType,
    string[] singleArray,
    int lv,
    AllSkillSht skillSht,
    bool detailInfo,
    out SkillAttr.AttrType attrType)
  {
    attrType = SkillAttr.AttrType.Null;
    string[] desArray = singleArray;
    ValueDesData.IDesCalculate calculateClass = ValueDesData.GetCalculateClass(desArray[0]);
    if (calculateClass == null)
      return new (System.Type, float, string)?();
    float valNum = 0.0f;
    float multNum = 0.0f;
    int convertType = 0;
    float result1 = 1f;
    float result2 = 0.0f;
    if (!ValueDesData.CalculateSkillShtValue(desArray[1], skillSht, lv, ref valNum, ref multNum, ref attrType))
      return new (System.Type, float, string)?();
    ValueDesData.GetConvertType(desArray, out convertType);
    string empty1 = string.Empty;
    string empty2 = string.Empty;
    string empty3 = string.Empty;
    if (desArray.Length >= 4)
    {
      ValueDesData.ExpressionCalculate(itemData, skillSht, campUnitType, desArray[3], detailInfo, ref result1);
      if (ValueDesData._stringBuilder.Length > 0)
        empty1 = ValueDesData._stringBuilder.ToString();
    }
    if (desArray.Length >= 5)
    {
      ValueDesData.ExpressionCalculate(itemData, skillSht, campUnitType, desArray[4], detailInfo, ref result2);
      if (ValueDesData._stringBuilder.Length > 0)
        empty2 = ValueDesData._stringBuilder.ToString();
    }
    if (desArray.Length >= 6)
    {
      float result3 = 1f;
      ValueDesData.ExpressionCalculateForSixth(itemData, campUnitType, desArray[5], ref result3);
      result1 *= result3;
      if (ValueDesData._stringBuilder.Length > 0)
        empty3 = ValueDesData._stringBuilder.ToString();
    }
    float multSuffixNum = (double) result1 < 0.0 ? 0.0f : result1;
    calculateClass.ResetData(lv, (UnitConvert) convertType, valNum, multNum);
    float result4;
    string des1;
    calculateClass.GetFinalData(out result4, out des1, multSuffixNum, result2);
    if (desArray.Length >= 4)
    {
      ValueDesData._headBuilder.Clear();
      if (!detailInfo)
      {
        if (ValueDesData.firstAttrIconSht != null)
        {
          ValueDesData._headBuilder.Append("<color=");
          ValueDesData._headBuilder.Append(ValueDesData.firstAttrIconSht.TextColor);
          ValueDesData._headBuilder.Append(">");
          ValueDesData._headBuilder.Append(des1);
          if (!string.IsNullOrEmpty(empty1))
          {
            ValueDesData._headBuilder.Append("(");
            ValueDesData._headBuilder.Append(empty1);
            if (!string.IsNullOrEmpty(empty2))
              ValueDesData._headBuilder.Append(empty2);
            if (!string.IsNullOrEmpty(empty3))
              ValueDesData._headBuilder.Append(empty3);
            ValueDesData._headBuilder.Append(")");
          }
          ValueDesData._headBuilder.Append("</color>");
          des1 = ValueDesData._headBuilder.ToString();
        }
      }
      else
      {
        string des2;
        calculateClass.GetFinalData(out float _, out des2);
        ValueDesData._headBuilder.Append(des1);
        ValueDesData._headBuilder.Append("=(");
        ValueDesData._headBuilder.Append(des2);
        if (!string.IsNullOrEmpty(empty1))
        {
          ValueDesData._headBuilder.Append("×");
          ValueDesData._headBuilder.Append(empty1);
        }
        ValueDesData._headBuilder.Append(")");
        if (desArray.Length >= 5 && !string.IsNullOrEmpty(empty2))
        {
          ValueDesData._headBuilder.Append("+");
          ValueDesData._headBuilder.Append(empty2);
        }
        ValueDesData._headBuilder.Append(")");
        des1 = ValueDesData._headBuilder.ToString();
      }
    }
    return new (System.Type, float, string)?((calculateClass.GetType(), result4, des1));
  }

  private static bool CalculateSkillShtValue(
    string des,
    AllSkillSht skillSht,
    int skillLv,
    ref float valNum,
    ref float multNum,
    ref SkillAttr.AttrType attrType)
  {
    return skillSht.GetSkillValByLv(des, skillLv, ref valNum, ref attrType);
  }

  public static bool ExpressionCalculate(
    ItemData itemData,
    AllSkillSht skillSht,
    FriendCampUnitType unitType,
    string expDes,
    bool detailInfo,
    ref float result,
    bool inFighting = false)
  {
    if (string.IsNullOrEmpty(expDes))
      return false;
    ValueDesData._stringBuilder.Clear();
    int result1;
    if (int.TryParse(expDes, out result1) && result1 == 0)
      return false;
    if (!inFighting & detailInfo)
      ValueDesData._stringBuilder.Append("(");
    ValueDesData.firstAttrIconSht = (AttributeIconSht) null;
    if (ValueDesData._expQue == null)
      ValueDesData._expQue = new Queue<string>();
    ValueDesData._expQue.Clear();
    if (ValueDesData.convertDict == null)
      ValueDesData.convertDict = new Dictionary<string, UnitConvert>();
    ValueDesData.convertDict.Clear();
    MatchData matchValues = ValueDesData.GetMatchValues(expDes);
    matchValues.ValToQueue(ValueDesData._expQue);
    matchValues.SetConvertToDict(ValueDesData.convertDict);
    if (ValueDesData._expQue.Count < 1)
    {
      LogManager.LogError($"@徐王浩 战甲字符解析失败 str={expDes} ");
      if (!inFighting & detailInfo)
        ValueDesData._stringBuilder.Append("100%)");
      return false;
    }
    if (ValueDesData._expStack == null)
      ValueDesData._expStack = new Stack<float>();
    ValueDesData._expStack.Clear();
    while (ValueDesData._expQue.Count > 0)
    {
      string single = ValueDesData._expQue.Dequeue();
      float num1;
      bool isNum1;
      AttributeType attrType1;
      if (!ValueDesData.GetSingleNum(itemData, skillSht, unitType, single, inFighting, out num1, out isNum1, out attrType1))
      {
        if (!inFighting & detailInfo)
          ValueDesData._stringBuilder.Append("100%)");
        return false;
      }
      if (!isNum1)
      {
        if (ValueDesData._expStack.Count <= 0 || ValueDesData._expQue.Count <= 0)
        {
          LogManager.LogError("@徐王浩 战甲描述配置有问题 描述=" + expDes);
          if (!inFighting & detailInfo)
            ValueDesData._stringBuilder.Append("100%)");
          return false;
        }
        string str = ValueDesData._expQue.Dequeue();
        float num2;
        bool isNum2;
        AttributeType attrType2;
        if (!ValueDesData.GetSingleNum(itemData, skillSht, unitType, str, inFighting, out num2, out isNum2, out attrType2))
        {
          if (!inFighting & detailInfo)
            ValueDesData._stringBuilder.Append("100%)");
          return false;
        }
        if (!isNum2)
        {
          if (!inFighting & detailInfo)
            ValueDesData._stringBuilder.Append("100%)");
          LogManager.LogError("@徐王浩 战甲描述配置有问题 描述=" + expDes);
          return false;
        }
        switch (single)
        {
          case "+":
            if (!inFighting & detailInfo)
              ValueDesData._stringBuilder.Append(single);
            float num3 = ValueDesData._expStack.Pop() + num2;
            ValueDesData._expStack.Push(num3);
            break;
          case "-":
            if (!inFighting & detailInfo)
              ValueDesData._stringBuilder.Append(single);
            float num4 = ValueDesData._expStack.Pop() - num2;
            ValueDesData._expStack.Push(num4);
            break;
          case "*":
            if (!inFighting & detailInfo)
              ValueDesData._stringBuilder.Append("×");
            float num5 = ValueDesData._expStack.Pop() * num2;
            ValueDesData._expStack.Push(num5);
            break;
          case "@":
            if (!inFighting & detailInfo)
              ValueDesData._stringBuilder.Append("/");
            float num6 = (float) Math.Round((double) ValueDesData._expStack.Pop() / (double) num2, 2);
            ValueDesData._expStack.Push(num6);
            break;
        }
        if (!inFighting)
          ValueDesData.AttriTypeStingBuilder(attrType2, num2, detailInfo, str);
      }
      else
      {
        if (ValueDesData._expStack.Count > 0)
        {
          LogManager.LogError("@徐王浩 展架描述配置有问题 描述=" + expDes);
          return false;
        }
        if (!inFighting)
          ValueDesData.AttriTypeStingBuilder(attrType1, num1, detailInfo);
        ValueDesData._expStack.Push(num1);
      }
    }
    result = ValueDesData._expStack.Pop();
    return true;
  }

  public static bool ExpressionCalculateForSixth(
    ItemData itemData,
    FriendCampUnitType unitType,
    string expDes,
    ref float result,
    bool inFighting = false)
  {
    ValueDesData._stringBuilder.Clear();
    float result1;
    if (!float.TryParse(expDes, out result1))
      return false;
    if (inFighting)
    {
      if (ValueDesData.GetUnit(itemData, unitType) is CharacterUnit unit)
      {
        if (!(unit.Attr is CharacterAttr attr))
          return false;
        float num1 = unit.GetAttrValue(AttributeType.WeaponElementFlagDmgFix, AttributeStateType.Final, false) - 1f;
        float num2 = 0.0f;
        attr.AffectsSkillMultDict?.TryGetValue(13, out num2);
        List<(AttributeType, float)> elementMultDict = attr.elementMultDict;
        float num3 = elementMultDict != null ? elementMultDict.Sum<(AttributeType, float)>((Func<(AttributeType, float), float>) (x => x.Item2)) : 0.0f;
        List<(AttributeType, float)> dynamicelementMultDict = attr.dynamicelementMultDict;
        float num4 = dynamicelementMultDict != null ? dynamicelementMultDict.Sum<(AttributeType, float)>((Func<(AttributeType, float), float>) (x => x.Item2)) : 0.0f;
        if (Mathf.Approximately(result1, 0.0f))
        {
          result = 1f;
        }
        else
        {
          float num5 = result1;
          float num6 = num3 + num4;
          result = Mathf.Max((float) (1.0 + (double) num2 * (double) num5), 0.0f) * Mathf.Max((float) (1.0 + (double) num1 * (double) num5), 0.0f) * Mathf.Max((float) (1.0 + (double) num6 * (double) num5), 0.0f);
        }
      }
      else
      {
        LogManager.LogError($"Dont Find Unit ID={itemData.ItemID} ,camp={unitType}");
        result = 1f;
      }
    }
    else
    {
      ItemData bagItemData = GameEntry.Lua.GetBagItemData(itemData.WeaponSeqID, ItemType.Weapon);
      if (bagItemData == null)
      {
        float num = Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(itemData, AttributeType.WeaponElementFlagDmgFix, unitType) - 1f;
        result = (float) (1.0 + (double) num * (double) result1);
      }
      else
      {
        float num7 = Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(itemData, AttributeType.WeaponElementFlagDmgFix, unitType) - 1f;
        List<(AttributeType, float)> weaponElementAttr = AttributeCalculateUtility.GetWeaponElementAttr(bagItemData);
        float num8 = weaponElementAttr != null ? weaponElementAttr.Sum<(AttributeType, float)>((Func<(AttributeType, float), float>) (x => x.Item2)) : 0.0f;
        result = (float) ((1.0 + (double) num7 * (double) result1) * (1.0 + (double) num8 * (double) result1));
      }
      ValueDesData.AttriTypeStingBuilder(AttributeType.WeaponElementFlagDmgFix, 0.0f, false);
    }
    return true;
  }

  private static MatchData GetMatchValues(string expDes)
  {
    if (ValueDesData.matchDict == null)
      ValueDesData.matchDict = new Dictionary<string, MatchData>();
    MatchData matchValues1;
    if (ValueDesData.matchDict.TryGetValue(expDes, out matchValues1))
      return matchValues1;
    MatchData matchValues2 = new MatchData();
    ValueDesData.matchDict[expDes] = matchValues2;
    MatchCollection matchCollection = ValueDesData.regex.Matches(expDes);
    UnitConvert unitConvert = UnitConvert.Multiply100Percent;
    foreach (Match match in matchCollection)
    {
      for (int groupnum = match.Groups.Count - 1; groupnum >= 0; --groupnum)
      {
        if (match.Groups[groupnum].Success)
        {
          bool flag = false;
          string des = match.Groups[groupnum].Value;
          if (des.Contains(">"))
          {
            int length = des.Length;
            for (int index = des.Length - 1; index >= 0; --index)
            {
              if (des[index] == '>' && index < length - 1)
              {
                flag = true;
                int result;
                if (int.TryParse(des[index + 1].ToString(), out result))
                  unitConvert = (UnitConvert) result;
                des = des.Remove(index, 2);
                break;
              }
            }
          }
          if (flag)
            matchValues2.SetConvertType(des, unitConvert);
          matchValues2.SetValueToList(des);
          break;
        }
      }
    }
    return matchValues2;
  }

  private static bool AttriTypeStingBuilder(
    AttributeType attriType,
    float num,
    bool detailInfo,
    string numDes = "")
  {
    if (attriType != AttributeType.Null)
    {
      AttributeIconSht attriIconByType = attriType.GetAttriIconByType();
      if (attriIconByType != null)
      {
        if (ValueDesData.firstAttrIconSht == null)
          ValueDesData.firstAttrIconSht = attriIconByType;
        if (!detailInfo)
        {
          ValueDesData._stringBuilder.Append("<sprite=");
          ValueDesData._stringBuilder.Append(attriIconByType.index);
          ValueDesData._stringBuilder.Append(">");
          return true;
        }
        UnitConvert convertEnum;
        if (!ValueDesData.convertDict.TryGetValue(attriType.EnumToString(), out convertEnum))
          convertEnum = UnitConvert.Multiply100Percent;
        ValueDesData._stringBuilder.Append("<color=");
        ValueDesData._stringBuilder.Append(attriIconByType.TextColor);
        ValueDesData._stringBuilder.Append(">");
        ValueDesData._stringBuilder.Append(convertEnum.GetUnitConvertDes(num, false));
        ValueDesData._stringBuilder.Append("</color>");
        ValueDesData._stringBuilder.Append("<sprite=");
        ValueDesData._stringBuilder.Append(attriIconByType.index);
        ValueDesData._stringBuilder.Append(">");
        return true;
      }
      LogManager.LogError($"@徐王浩 没有找到AttributeIconSht:{attriType}");
      return false;
    }
    if (detailInfo)
    {
      UnitConvert convertEnum;
      if (!string.IsNullOrEmpty(numDes) && ValueDesData.convertDict.TryGetValue(numDes, out convertEnum))
      {
        ValueDesData._stringBuilder.Append(convertEnum.GetUnitConvertDes(num, false));
        return true;
      }
      ValueDesData._stringBuilder.Append(num);
    }
    return true;
  }

  private static bool GetSingleNum(
    ItemData itemData,
    AllSkillSht allSkillSht,
    FriendCampUnitType campUnitType,
    string single,
    bool inFighting,
    out float num,
    out bool isNum,
    out AttributeType attrType)
  {
    num = 0.0f;
    attrType = AttributeType.Null;
    if (single == "+" || single == "-" || single == "*" || single == "@")
    {
      isNum = false;
      return true;
    }
    isNum = true;
    if (float.TryParse(single, out num) || allSkillSht != null && ValueDesData.MatchBracetData(single, allSkillSht, out num))
      return true;
    if (!ValueDesData.AttributeTypeParser.TryParseAttributeType(single, out attrType))
    {
      LogManager.LogError($"@徐王浩 {single}不能解析为属性类型");
      attrType = AttributeType.Null;
      return false;
    }
    if (itemData == null)
      return false;
    num = ValueDesData.GetAttributeValue(itemData, attrType, campUnitType, inFighting);
    (AttributeType aType, AttributeType rType) tuple;
    if (allSkillSht != null && ValueDesData._skillAttrMap.TryGetValue(attrType, out tuple))
    {
      AttributeType attributeType;
      switch (allSkillSht.SkillTag)
      {
        case SkillTag.SkillA:
          attributeType = tuple.aType;
          break;
        case SkillTag.SkillR:
          attributeType = tuple.rType;
          break;
        default:
          attributeType = AttributeType.Null;
          break;
      }
      AttributeType type = attributeType;
      if (type != AttributeType.Null)
      {
        float attributeValue = ValueDesData.GetAttributeValue(itemData, type, campUnitType, inFighting);
        num += attributeValue;
      }
    }
    num = AttributeCalculateUtility.ConstraintAttributeNum(attrType, num);
    return true;
  }

  private static float GetAttributeValue(
    ItemData itemData,
    AttributeType type,
    FriendCampUnitType campType,
    bool inFight)
  {
    if (!inFight)
      return Singleton<FriendlyUnitAttributeService>.instance.GetUnitFinalOutAttr(itemData, type, campType);
    BeUnit unit = ValueDesData.GetUnit(itemData, campType);
    if (unit != null)
      return unit.GetAttrValue(type, AttributeStateType.Final, false);
    LogManager.LogError($"Dont Find Unit ID={itemData.ItemID}, camp={campType}");
    return 1f;
  }

  private static BeUnit GetUnit(ItemData itemData, FriendCampUnitType campUnitType)
  {
    if (campUnitType == FriendCampUnitType.Pet)
      return (BeUnit) Singleton<AlliedManager>.instance.GetValidPetUnit();
    if (campUnitType == FriendCampUnitType.Allied || campUnitType == FriendCampUnitType.Pet)
    {
      AlliedLevelSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<AlliedLevelSht>(itemData.ItemID);
      return shtByItemLinkId == null ? (BeUnit) null : (BeUnit) Singleton<AlliedManager>.instance.GetUnitByExcelID(shtByItemLinkId.AlliedID);
    }
    if (Singleton<LevelManager>.instance.battleModeType != BattleModeType.InTestBattle)
    {
      FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(itemData.ItemID);
      if (shtByItemLinkId == null)
        return (BeUnit) null;
      CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(shtByItemLinkId.Character);
      if (characterSht == null)
        return (BeUnit) null;
      return RoomManagerDemo.IsInRoom ? Singleton<RoomManagerDemo>.GetInstance().GetUnit(itemData.NetworkedId) : (BeUnit) Singleton<CharacterManager>.instance.GetUnitByExcelID(characterSht.ID, true);
    }
    CharacterSht characterSht1 = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(itemData.ItemID);
    if (characterSht1 == null)
      return (BeUnit) null;
    return RoomManagerDemo.IsInRoom ? Singleton<RoomManagerDemo>.GetInstance().GetUnit(itemData.NetworkedId) : (BeUnit) Singleton<CharacterManager>.instance.GetUnitByExcelID(characterSht1.ID, true);
  }

  private static bool MatchBracetData(string des, AllSkillSht skillSht, out float num)
  {
    float valNum = 0.0f;
    float multNum = 0.0f;
    num = 0.0f;
    SkillAttr.AttrType attrType = SkillAttr.AttrType.Null;
    foreach (Match match in ValueDesData.bracetReget.Matches(des))
    {
      for (int groupnum = match.Groups.Count - 1; groupnum >= 0; --groupnum)
      {
        if (match.Groups[groupnum].Success)
        {
          bool skillShtValue = ValueDesData.CalculateSkillShtValue(match.Groups[groupnum].Value, skillSht, 1, ref valNum, ref multNum, ref attrType);
          num = skillShtValue ? valNum : 0.0f;
          return true;
        }
      }
    }
    return false;
  }

  public static Dictionary<int, (System.Type, float, string)> GetModTypeValue(
    int modID,
    int modLv,
    float modval1 = 0.0f)
  {
    ModSht sht = ValueDesData.GetSht<ModSht>(modID);
    if (sht == null || LinqExtensions.IsNullOrEmpty<string>((IList<string>) sht.ModValueMultApply))
      return (Dictionary<int, (System.Type, float, string)>) null;
    AllValueSht valueSht = Singleton<ExcelDataLoader>.instance.Get<AllValueSht>(modID);
    if (valueSht == null)
    {
      LogManager.LogError($"没有发现ID={modID}的AllValueSht");
      return (Dictionary<int, (System.Type, float, string)>) null;
    }
    AttributeType[] attributeType = sht.AttributeType;
    if (LinqExtensions.IsNullOrEmpty<AttributeType>((IList<AttributeType>) attributeType))
      return (Dictionary<int, (System.Type, float, string)>) null;
    Dictionary<int, (System.Type, float, string)> dict = IDictionaryPool<int, (System.Type, float, string)>.Get();
    for (int index = 0; index < sht.ModValueMultApply.Length && index < attributeType.Length; ++index)
    {
      if (attributeType[index] > AttributeType.Null && attributeType[index] < AttributeType.MaxCount)
      {
        (System.Type, float, string)? allValueData = ValueDesData.CalculateAllValueData(sht.ModValueMultApply[index], modLv, valueSht);
        if (allValueData.HasValue)
        {
          dict[(int) attributeType[index]] = (allValueData.Value.Item1, allValueData.Value.Item2, allValueData.Value.Item3);
          if ((double) modval1 != 0.0 && index == 0)
            dict[(int) attributeType[index]] = (allValueData.Value.Item1, modval1, allValueData.Value.Item3);
          if (attributeType[index] == AttributeType.DmgRange)
            dict[94] = (allValueData.Value.Item1, allValueData.Value.Item2 * 0.5f, allValueData.Value.Item3);
          if (attributeType[index] == AttributeType.AttackDistance)
          {
            dict[277] = (allValueData.Value.Item1, allValueData.Value.Item2, allValueData.Value.Item3);
            dict[280] = (allValueData.Value.Item1, allValueData.Value.Item2, allValueData.Value.Item3);
            dict[286] = (allValueData.Value.Item1, allValueData.Value.Item2, allValueData.Value.Item3);
            dict[157] = (allValueData.Value.Item1, 0.0f, allValueData.Value.Item3);
          }
        }
      }
    }
    if (dict.Count > 0)
      return dict;
    IDictionaryPool<int, (System.Type, float, string)>.Release(dict);
    return (Dictionary<int, (System.Type, float, string)>) null;
  }

  private static (System.Type, float, string)? CalculateAllValueData(
    string singleDes,
    int lv,
    AllValueSht valueSht)
  {
    if (singleDes.StringIsNull())
      return new (System.Type, float, string)?();
    int valIndex;
    int convertType;
    ValueDesData.IDesCalculate calculateClass = ValueDesData.DesToCalculateClass(singleDes, out valIndex, out convertType);
    if (calculateClass == null)
    {
      LogManager.LogError($"没有发现 {singleDes} 的对应数据类型");
      return new (System.Type, float, string)?();
    }
    float val;
    float[] mult1;
    if (!valueSht.GetValAndMultByAllValueSht(valIndex, out val, out mult1))
      return new (System.Type, float, string)?();
    float mult2 = LinqExtensions.IsNullOrEmpty<float>((IList<float>) mult1) ? 0.0f : mult1[0];
    calculateClass.ResetData(lv, (UnitConvert) convertType, val, mult2);
    float result;
    string des;
    calculateClass.GetFinalData(out result, out des);
    return new (System.Type, float, string)?((calculateClass.GetType(), result, des));
  }

  public static bool ModValueToDict(
    ItemData itemData,
    FriendCampUnitType campType,
    int modID,
    int modLv,
    out Dictionary<int, float> calDict)
  {
    calDict = (Dictionary<int, float>) null;
    ModSht sht = ValueDesData.GetSht<ModSht>(modID);
    if (sht == null)
      return false;
    calDict = !sht.ModAttributeIsStatic() ? ValueDesData.GetValNumByAllValue(itemData, campType, sht.GetModValueMultSplits(), modLv, modID) : ValueDesData.GetValNumByAllValue(sht.ModValueMultApply, modLv, modID);
    Dictionary<int, float> dictionary = calDict;
    // ISSUE: explicit non-virtual call
    return dictionary is { Count: > 0 };
  }

  private static Dictionary<int, float> GetValNumByAllValue(
    string[] formulaDes,
    int lv,
    int valShtID)
  {
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) formulaDes) || formulaDes[0].StringIsNull())
      return (Dictionary<int, float>) null;
    AllValueSht valueSht = Singleton<ExcelDataLoader>.instance.Get<AllValueSht>(valShtID);
    if (valueSht == null)
    {
      LogManager.LogError($"没有发现ID={valShtID}的AllValueSht");
      return (Dictionary<int, float>) null;
    }
    Dictionary<int, float> valNumByAllValue = new Dictionary<int, float>();
    foreach (string formulaDe in formulaDes)
    {
      if (!formulaDe.StringIsNull())
      {
        int valIndex;
        int convertType;
        ValueDesData.IDesCalculate calculateClass = ValueDesData.DesToCalculateClass(formulaDe, out valIndex, out convertType);
        if (calculateClass == null)
        {
          LogManager.LogError($"没有发现 {formulaDe} 对应的数据类型");
        }
        else
        {
          float val;
          float[] mult1;
          if (valueSht.GetValAndMultByAllValueSht(valIndex, out val, out mult1))
          {
            float mult2 = LinqExtensions.IsNullOrEmpty<float>((IList<float>) mult1) ? 0.0f : mult1[0];
            calculateClass.ResetData(lv, (UnitConvert) convertType, val, mult2);
            float num = calculateClass.CalculateNum();
            valNumByAllValue[valIndex] = num;
          }
        }
      }
    }
    return valNumByAllValue;
  }

  private static Dictionary<int, float> GetValNumByAllValue(
    ItemData itemData,
    FriendCampUnitType campUnitType,
    List<string[]> formulaDes,
    int lv,
    int valShtID)
  {
    if (LinqExtensions.IsNullOrEmpty<string[]>((IList<string[]>) formulaDes))
      return (Dictionary<int, float>) null;
    AllValueSht valueSht = Singleton<ExcelDataLoader>.instance.Get<AllValueSht>(valShtID);
    if (valueSht == null)
    {
      LogManager.LogError($"没有发现ID={valShtID}的AllValueSht");
      return (Dictionary<int, float>) null;
    }
    Dictionary<int, float> valNumByAllValue = new Dictionary<int, float>();
    foreach (string[] formulaDe in formulaDes)
    {
      ValueDesData.IDesCalculate calculateClass = ValueDesData.GetCalculateClass(formulaDe[0]);
      if (calculateClass == null)
        return (Dictionary<int, float>) null;
      float val = 0.0f;
      int convertType = 0;
      float result1 = 1f;
      float result2 = 0.0f;
      int valIndex;
      float[] mult1;
      if (ValueDesData.GetValueIndex(formulaDe, out valIndex) && valueSht.GetValAndMultByAllValueSht(valIndex, out val, out mult1))
      {
        float mult2 = LinqExtensions.IsNullOrEmpty<float>((IList<float>) mult1) ? 0.0f : mult1[0];
        ValueDesData.GetConvertType(formulaDe, out convertType);
        if (formulaDe.Length >= 4)
          ValueDesData.ExpressionCalculate(itemData, (AllSkillSht) null, campUnitType, formulaDe[3], true, ref result1, true);
        if (formulaDe.Length >= 5)
          ValueDesData.ExpressionCalculate(itemData, (AllSkillSht) null, campUnitType, formulaDe[4], true, ref result2, true);
        if (formulaDe.Length >= 6)
        {
          float result3 = 1f;
          ValueDesData.ExpressionCalculateForSixth(itemData, campUnitType, formulaDe[5], ref result3);
          result1 *= result3;
        }
        float multSuffixNum = (double) result1 <= 0.0 ? 1f : result1;
        calculateClass.ResetData(lv, (UnitConvert) convertType, val, mult2);
        float result4;
        calculateClass.GetFinalData(out result4, out string _, multSuffixNum, result2);
        valNumByAllValue[valIndex] = result4;
      }
    }
    return valNumByAllValue;
  }

  public static string GetModDesWithLanguage(
    ModSht modSht,
    int modLv,
    out float[] numArray,
    out string[] desArray)
  {
    numArray = (float[]) null;
    desArray = (string[]) null;
    if (modSht == null)
      return "";
    ModCacheData modCacheData = ValueDesData.modCacheData.Get(modSht.ID);
    string finalDes;
    if (modCacheData != null && modCacheData.GetModCacheData(modLv, out numArray, out desArray, out string[] _, out finalDes))
      return finalDes;
    string[] unitConvertDes;
    if (!ValueDesData.GetValueDesByAllValue(modSht.ModValueMultApply, modLv, modSht.ID, ref numArray, ref desArray, out unitConvertDes))
      return modSht.Describe;
    string describeLg = modSht.GetDescribeLg(desArray);
    if (modCacheData == null)
    {
      modCacheData = ModCacheData.Create();
      ValueDesData.modCacheData.Add(modSht.ID, modCacheData);
      ValueDesData.modCacheData.RmvTimeOutItem();
    }
    modCacheData.AddModCacheData(modLv, numArray, desArray, unitConvertDes, describeLg);
    return describeLg;
  }

  public static string GetBPModDesWithLanguage(
    ModSht modSht,
    int modLv,
    out float[] numArray,
    out string[] desArray)
  {
    numArray = (float[]) null;
    desArray = (string[]) null;
    if (modSht == null)
      return "";
    return ValueDesData.GetValueDesByAllValueWithNoColor(modSht.ModValueMultApply, modLv, modSht.ID, ref numArray, ref desArray, out string[] _) ? modSht.GetBPColorTypeDescLg(desArray) : modSht.Describe;
  }

  public static string GetWeaponDesWithLanguage(
    WeaponSht weaponSht,
    int weaponLv,
    out float[] numArray,
    out string[] desArray)
  {
    numArray = (float[]) null;
    desArray = (string[]) null;
    if (weaponSht == null)
      return "";
    ModCacheData modCacheData = ValueDesData.modCacheData.Get(weaponSht.ID);
    string finalDes;
    if (modCacheData != null && modCacheData.GetModCacheData(weaponLv, out numArray, out desArray, out string[] _, out finalDes))
      return finalDes;
    string[] unitConvertDes;
    if (!ValueDesData.GetValueDesByAllValue(weaponSht.WeaponValueApply, weaponLv, weaponSht.ID, ref numArray, ref desArray, out unitConvertDes))
      return weaponSht.Describe;
    string describeLg = weaponSht.GetDescribeLg(desArray);
    if (modCacheData == null)
    {
      modCacheData = ModCacheData.Create();
      ValueDesData.modCacheData.Add(weaponSht.ID, modCacheData);
      ValueDesData.modCacheData.RmvTimeOutItem();
    }
    modCacheData.AddModCacheData(weaponLv, numArray, desArray, unitConvertDes, describeLg);
    return describeLg;
  }

  public static string GetBPWeaponDesWithLanguage(
    WeaponSht weaponSht,
    int weaponLv,
    out float[] numArray,
    out string[] desArray)
  {
    numArray = (float[]) null;
    desArray = (string[]) null;
    if (weaponSht == null)
      return "";
    return ValueDesData.GetValueDesByAllValueWithNoColor(weaponSht.WeaponValueApply, weaponLv, weaponSht.ID, ref numArray, ref desArray, out string[] _) ? weaponSht.GetBPColorTypeDescLg(desArray) : weaponSht.Describe;
  }

  public static string GetModDesWithLanguageByItemData(
    ModSht modSht,
    FriendCampUnitType campUnitType,
    ItemData itemData,
    int modLv,
    out float[] numArray,
    out string[] desArray)
  {
    numArray = (float[]) null;
    desArray = (string[]) null;
    if (modSht == null)
      return "";
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.instance.Get<AllValueSht>(modSht.ID);
    ValueDesData.GetModDesByItemData(modSht.GetModValueMultSplits(), itemData, campUnitType, allValueSht, modLv, ref numArray, ref desArray);
    return modSht.GetDescribeLg(desArray);
  }

  private static bool GetModDesByItemData(
    List<string[]> formulaDes,
    ItemData itemData,
    FriendCampUnitType campUnitType,
    AllValueSht allValueSht,
    int lv,
    ref float[] numArray,
    ref string[] desArray)
  {
    if (LinqExtensions.IsNullOrEmpty<string[]>((IList<string[]>) formulaDes))
      return false;
    numArray = new float[formulaDes.Count];
    desArray = new string[formulaDes.Count + 3];
    string str = "-";
    desArray[0] = str;
    int index1 = 0;
    foreach (string[] formulaDe in formulaDes)
    {
      ValueDesData.modStringBuild.Clear();
      (System.Type, float, string)? modData = ValueDesData.CalculateModData(itemData, campUnitType, formulaDe, lv, allValueSht);
      if (!modData.HasValue)
      {
        LogManager.LogError($"@策划=》id={allValueSht.ID} 的表数据（Card or Mod）配置有问题");
        numArray[index1] = -1f;
        desArray[index1 + 1] = str;
        ++index1;
      }
      else
      {
        numArray[index1] = modData.Value.Item2;
        ValueDesData.modStringBuild.Append("<color=");
        ValueDesData.modStringBuild.Append("#c6fff2");
        ValueDesData.modStringBuild.Append(">");
        ValueDesData.modStringBuild.Append("<b>");
        ValueDesData.modStringBuild.Append(modData.Value.Item3);
        ValueDesData.modStringBuild.Append("</b>");
        ValueDesData.modStringBuild.Append("</color>");
        desArray[index1 + 1] = ValueDesData.modStringBuild.ToString();
        ++index1;
      }
    }
    int length = desArray.Length;
    for (int index2 = index1 + 1; index2 < length; ++index2)
      desArray[index2] = str;
    return true;
  }

  private static (System.Type, float, string)? CalculateModData(
    ItemData itemData,
    FriendCampUnitType campUnitType,
    string[] singleArray,
    int lv,
    AllValueSht allValueSht)
  {
    string[] desArray = singleArray;
    ValueDesData.IDesCalculate calculateClass = ValueDesData.GetCalculateClass(desArray[0]);
    if (calculateClass == null)
      return new (System.Type, float, string)?();
    float val = 0.0f;
    int convertType = 0;
    float result1 = 1f;
    float result2 = 0.0f;
    int valIndex;
    if (!ValueDesData.GetValueIndex(singleArray, out valIndex))
      return new (System.Type, float, string)?();
    float[] mult1;
    allValueSht.GetValAndMultByAllValueSht(valIndex, out val, out mult1);
    float mult2 = LinqExtensions.IsNullOrEmpty<float>((IList<float>) mult1) ? 0.0f : mult1[0];
    ValueDesData.GetConvertType(desArray, out convertType);
    string empty1 = string.Empty;
    string empty2 = string.Empty;
    string empty3 = string.Empty;
    if (desArray.Length >= 4)
    {
      ValueDesData.ExpressionCalculate(itemData, (AllSkillSht) null, campUnitType, desArray[3], false, ref result1);
      if (ValueDesData._stringBuilder.Length > 0)
        empty1 = ValueDesData._stringBuilder.ToString();
    }
    if (desArray.Length >= 5)
    {
      ValueDesData.ExpressionCalculate(itemData, (AllSkillSht) null, campUnitType, desArray[4], false, ref result2);
      if (ValueDesData._stringBuilder.Length > 0)
        empty2 = ValueDesData._stringBuilder.ToString();
    }
    if (desArray.Length >= 6)
    {
      float result3 = 1f;
      ValueDesData.ExpressionCalculateForSixth(itemData, campUnitType, desArray[5], ref result3);
      result1 *= result3;
      if (ValueDesData._stringBuilder.Length > 0)
        empty3 = ValueDesData._stringBuilder.ToString();
    }
    float multSuffixNum = (double) result1 <= 0.0 ? 1f : result1;
    calculateClass.ResetData(lv, (UnitConvert) convertType, val, mult2);
    float result4;
    string des;
    calculateClass.GetFinalData(out result4, out des, multSuffixNum, result2);
    if (desArray.Length >= 4)
    {
      ValueDesData._headBuilder.Clear();
      ValueDesData._headBuilder.Append("<color=");
      ValueDesData._headBuilder.Append(ValueDesData.firstAttrIconSht?.TextColor);
      ValueDesData._headBuilder.Append(">");
      ValueDesData._headBuilder.Append(des);
      if (!string.IsNullOrEmpty(empty1))
      {
        ValueDesData._headBuilder.Append("(");
        ValueDesData._headBuilder.Append(empty1);
        if (!string.IsNullOrEmpty(empty2))
          ValueDesData._headBuilder.Append(empty2);
        if (!string.IsNullOrEmpty(empty3))
          ValueDesData._headBuilder.Append(empty3);
        ValueDesData._headBuilder.Append(")");
      }
      ValueDesData._headBuilder.Append("</color>");
      des = ValueDesData._headBuilder.ToString();
    }
    return new (System.Type, float, string)?((calculateClass.GetType(), result4, des));
  }

  public static string GetModAscendDes(ModSht modSht, int modLv, int compareLv)
  {
    if (modSht == null)
      return "";
    ModCacheData modCacheData = ValueDesData.modCacheData.Get(modSht.ID);
    if (modCacheData == null)
    {
      modCacheData = ModCacheData.Create();
      ValueDesData.modCacheData.Add(modSht.ID, modCacheData);
      ValueDesData.modCacheData.RmvTimeOutItem();
    }
    float[] numArray1;
    string[] desArray1;
    string[] strArray;
    if (!modCacheData.GetModCacheData(compareLv, out numArray1, out desArray1, out strArray, out string _))
    {
      if (!ValueDesData.GetValueDesByAllValue(modSht.ModValueMultApply, compareLv, modSht.ID, ref numArray1, ref desArray1, out strArray))
        return "";
      string describeLg = modSht.GetDescribeLg(desArray1);
      modCacheData.AddModCacheData(compareLv, numArray1, desArray1, strArray, describeLg);
    }
    float[] numArray2;
    string[] desArray2;
    string[] convertArray;
    if (!modCacheData.GetModCacheData(modLv, out numArray2, out desArray2, out convertArray, out string _))
    {
      if (!ValueDesData.GetValueDesByAllValue(modSht.ModValueMultApply, modLv, modSht.ID, ref numArray2, ref desArray2, out convertArray))
        return "";
      string describeLg = modSht.GetDescribeLg(desArray2);
      modCacheData.AddModCacheData(modLv, numArray2, desArray2, convertArray, describeLg);
    }
    return ValueDesData.GetValueDesWithDifferentLv(modSht, convertArray, numArray2, strArray, numArray1);
  }

  public void ReleaseCache() => ValueDesData.modCacheData?.Clear();

  public static bool SkillAttrCalculate(
    ItemData itemData,
    FriendCampUnitType unitType,
    int skillID,
    int skillLv,
    out Dictionary<SkillAttr.AttrType, float> finalValue)
  {
    finalValue = (Dictionary<SkillAttr.AttrType, float>) null;
    AllSkillSht sht = ValueDesData.GetSht<AllSkillSht>(skillID);
    if (sht == null)
      return false;
    float[] numArray = (float[]) null;
    string[] desArray = (string[]) null;
    SkillAttr.AttrType[] skillTyps = (SkillAttr.AttrType[]) null;
    if (!ValueDesData.GetSkillValueDes(itemData, unitType, sht, skillLv, ref numArray, ref desArray, ref skillTyps))
      return false;
    finalValue = new Dictionary<SkillAttr.AttrType, float>();
    for (int index = 0; index < numArray.Length; ++index)
    {
      if ((double) numArray[index] >= 0.0)
        finalValue[skillTyps[index]] = numArray[index];
    }
    return true;
  }

  private static bool GetSkillValueDes(
    ItemData itemData,
    FriendCampUnitType unitType,
    AllSkillSht skillSht,
    int skillLv,
    ref float[] numArray,
    ref string[] desArray,
    ref SkillAttr.AttrType[] skillTyps)
  {
    string[] skillValueMultApply = skillSht.SkillValueMultApply;
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) skillValueMultApply) || skillValueMultApply[0].StringIsNull())
      return false;
    skillTyps = new SkillAttr.AttrType[skillValueMultApply.Length];
    numArray = new float[skillValueMultApply.Length];
    desArray = new string[skillValueMultApply.Length + 3];
    string str = "-";
    desArray[0] = str;
    int index1 = 0;
    foreach (string singleDes in skillValueMultApply)
    {
      SkillAttr.AttrType attrType;
      (System.Type, float, string)? skillAttrData = ValueDesData.CalculateSkillAttrData(itemData, unitType, singleDes, skillLv, skillSht, out attrType);
      skillTyps[index1] = attrType;
      if (!skillAttrData.HasValue)
      {
        LogManager.LogError($"@策划=》id={skillSht.ID} des={singleDes} 的AllSkillSht配置错误");
        numArray[index1] = -1f;
        desArray[index1 + 1] = str;
        ++index1;
      }
      else
      {
        numArray[index1] = skillAttrData.Value.Item2;
        desArray[index1 + 1] = skillAttrData.Value.Item3;
        ++index1;
      }
    }
    int length = desArray.Length;
    for (int index2 = index1 + 1; index2 < length; ++index2)
      desArray[index2] = str;
    return true;
  }

  private static (System.Type, float, string)? CalculateSkillAttrData(
    ItemData itemData,
    FriendCampUnitType unitType,
    string singleDes,
    int lv,
    AllSkillSht skillSht,
    out SkillAttr.AttrType attrType)
  {
    attrType = SkillAttr.AttrType.Null;
    if (singleDes.StringIsNull())
      return new (System.Type, float, string)?();
    string[] desArray = singleDes.Split('_', StringSplitOptions.None);
    ValueDesData.IDesCalculate calculateClass = ValueDesData.GetCalculateClass(desArray[0]);
    if (calculateClass == null)
      return new (System.Type, float, string)?();
    float valNum = 0.0f;
    float mult = 0.0f;
    int convertType = 0;
    float num = 1f;
    skillSht.GetSkillValByLv(desArray[1], lv, ref valNum, ref attrType);
    ValueDesData.GetConvertType(desArray, out convertType);
    float multSuffixNum = (double) num <= 0.0 ? 1f : num;
    calculateClass.ResetData(lv, (UnitConvert) convertType, valNum, mult);
    float result;
    string des;
    calculateClass.GetFinalData(out result, out des, multSuffixNum);
    return new (System.Type, float, string)?((calculateClass.GetType(), result, des));
  }

  public static ValueDesData.IDesCalculate CalculateWeaponBrandPontData(
    ModValueMultApply modValueMultApply,
    float value)
  {
    ValueDesData.IDesCalculate calculateClass = ValueDesData.GetCalculateClass(modValueMultApply.ToString());
    calculateClass.ResetData(1, UnitConvert.Null, value, 1f);
    return calculateClass;
  }

  public interface IDesCalculate
  {
    void ResetData(int lv, UnitConvert conType, float val, float mult);

    void GetFinalData(out float result, out string des, float multSuffixNum = 1f, float addSuffixNum = 0.0f);

    float CalculateNum();
  }

  private struct DesBaseData
  {
    public int lv;
    public float valNum;
    public float multNum;
    public UnitConvert unitConvertType;

    public void ResetData(int level, UnitConvert conType, float val, float mult)
    {
      this.lv = level;
      this.valNum = val;
      this.multNum = mult;
      this.unitConvertType = conType;
    }
  }

  public static class AttributeTypeParser
  {
    private static readonly Dictionary<string, AttributeType> _attributeTypeCache = new Dictionary<string, AttributeType>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase);

    static AttributeTypeParser()
    {
      foreach (AttributeType attributeType in Enum.GetValues(typeof (AttributeType)))
        ValueDesData.AttributeTypeParser._attributeTypeCache[attributeType.ToString()] = attributeType;
    }

    public static bool TryParseAttributeType(string value, out AttributeType attrType)
    {
      return ValueDesData.AttributeTypeParser._attributeTypeCache.TryGetValue(value, out attrType);
    }
  }

  public enum ValueCalculateType
  {
    Skill,
    Mod,
    Weapon,
  }

  public struct ModValueAddFormulate : ValueDesData.IDesCalculate
  {
    private ValueDesData.DesBaseData modBase;
    private FormulaUtilities.ModValueAdd modValue;

    public void ResetData(int lv, UnitConvert conType, float val, float mult)
    {
      this.modBase.ResetData(lv, conType, val, mult);
    }

    public float CalculateNum()
    {
      if (this.modValue == null)
        this.modValue = new FormulaUtilities.ModValueAdd();
      this.modValue.ModVal = (double) this.modBase.valNum;
      this.modValue.ModLevel = (double) this.modBase.lv;
      this.modValue.LevelMult = (double) this.modBase.multNum;
      return (float) this.modValue.GetValue();
    }

    public void GetFinalData(
      out float result,
      out string des,
      float multSuffixNum = 1f,
      float addSuffixNum = 0.0f)
    {
      result = this.CalculateNum() * multSuffixNum + addSuffixNum;
      des = this.modBase.unitConvertType.GetUnitConvertDes(Mathf.Abs(result), true);
    }
  }

  public struct ModValueMultFormulate : ValueDesData.IDesCalculate
  {
    private ValueDesData.DesBaseData modBase;
    private FormulaUtilities.ModValueMult modValue;

    public void ResetData(int lv, UnitConvert conType, float val, float mult)
    {
      this.modBase.ResetData(lv, conType, val, mult);
    }

    public float CalculateNum()
    {
      if (this.modValue == null)
        this.modValue = new FormulaUtilities.ModValueMult();
      this.modValue.ModVal = (double) this.modBase.valNum;
      this.modValue.ModLevel = (double) this.modBase.lv;
      this.modValue.LevelMult = (double) this.modBase.multNum;
      return (float) this.modValue.GetValue();
    }

    public void GetFinalData(
      out float result,
      out string des,
      float multSuffixNum = 1f,
      float addSuffixNum = 0.0f)
    {
      result = this.CalculateNum() * multSuffixNum + addSuffixNum;
      des = this.modBase.unitConvertType.GetUnitConvertDes(Mathf.Abs(result), true);
    }
  }

  public struct ModBaseValueAddFormulate : ValueDesData.IDesCalculate
  {
    private ValueDesData.DesBaseData modBase;
    private FormulaUtilities.ModBseValueAdd modValue;

    public void ResetData(int lv, UnitConvert conType, float val, float mult)
    {
      this.modBase.ResetData(lv, conType, val, mult);
    }

    public float CalculateNum()
    {
      if (this.modValue == null)
        this.modValue = new FormulaUtilities.ModBseValueAdd();
      this.modValue.ModVal = (double) this.modBase.valNum;
      this.modValue.ModLevel = 1.0;
      this.modValue.LevelMult = 1.0;
      return (float) this.modValue.GetValue();
    }

    public void GetFinalData(
      out float result,
      out string des,
      float multSuffixNum = 1f,
      float addSuffixNum = 0.0f)
    {
      result = this.CalculateNum() * multSuffixNum + addSuffixNum;
      des = this.modBase.unitConvertType.GetUnitConvertDes(Mathf.Abs(result), true);
    }
  }

  public struct ModValueAddMultFormulate : ValueDesData.IDesCalculate
  {
    private ValueDesData.DesBaseData modBase;
    private FormulaUtilities.ModValueAddMult modValue;

    public void ResetData(int lv, UnitConvert conType, float val, float mult)
    {
      this.modBase.ResetData(lv, conType, val, mult);
    }

    public float CalculateNum()
    {
      if (this.modValue == null)
        this.modValue = new FormulaUtilities.ModValueAddMult();
      this.modValue.ModVal = (double) this.modBase.valNum;
      this.modValue.ModLevel = (double) this.modBase.lv;
      this.modValue.LevelMult = (double) this.modBase.multNum;
      return (float) this.modValue.GetValue();
    }

    public void GetFinalData(
      out float result,
      out string des,
      float multSuffixNum = 1f,
      float addSuffixNum = 0.0f)
    {
      result = this.CalculateNum() * multSuffixNum + addSuffixNum;
      des = this.modBase.unitConvertType.GetUnitConvertDes(Mathf.Abs(result), true);
    }
  }

  public struct WeaponMultValueFormulate : ValueDesData.IDesCalculate
  {
    private ValueDesData.DesBaseData equipBase;
    private FormulaUtilities.SkillValueMult equipValue;

    public void ResetData(int lv, UnitConvert conType, float val, float mult)
    {
      this.equipBase.ResetData(lv, conType, val, mult);
    }

    public float CalculateNum()
    {
      if (this.equipValue == null)
        this.equipValue = new FormulaUtilities.SkillValueMult();
      this.equipValue.SkillVal = (double) this.equipBase.valNum;
      this.equipValue.EquipmentRank = (double) this.equipBase.lv;
      this.equipValue.RankMult = (double) this.equipBase.multNum;
      return (float) this.equipValue.GetValue();
    }

    public void GetFinalData(
      out float result,
      out string des,
      float multSuffixNum = 1f,
      float addSuffixNum = 0.0f)
    {
      result = this.CalculateNum() * multSuffixNum + addSuffixNum;
      des = this.equipBase.unitConvertType.GetUnitConvertDes(result, false);
    }
  }

  public struct WeaponAddValueFormulate : ValueDesData.IDesCalculate
  {
    private ValueDesData.DesBaseData equipBase;
    private FormulaUtilities.SkillValueAdd equipValue;

    public void ResetData(int lv, UnitConvert conType, float val, float mult)
    {
      this.equipBase.ResetData(lv, conType, val, mult);
    }

    public float CalculateNum()
    {
      if (this.equipValue == null)
        this.equipValue = new FormulaUtilities.SkillValueAdd();
      this.equipValue.SkillVal = (double) this.equipBase.valNum;
      return (float) this.equipValue.GetValue();
    }

    public void GetFinalData(
      out float result,
      out string des,
      float multSuffixNum = 1f,
      float addSuffixNum = 0.0f)
    {
      result = this.CalculateNum() * multSuffixNum + addSuffixNum;
      des = this.equipBase.unitConvertType.GetUnitConvertDes(result, false);
    }
  }
}
