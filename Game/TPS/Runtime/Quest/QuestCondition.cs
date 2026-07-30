// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class QuestCondition : IReference
{
  private QuestConditionSht _shtData;
  private TagInterface _tag;

  public int ExcelID { get; private set; }

  public QuestConditionSht sht => this._shtData;

  public TagInterface tag => this._tag;

  public void Init(int excelID, TagInterface tag = null)
  {
    this.ExcelID = excelID;
    this._tag = tag;
    this._shtData = Singleton<ExcelDataLoader>.GetInstance().Get<QuestConditionSht>(excelID);
  }

  public void Clear()
  {
    this.ExcelID = 0;
    this._shtData = (QuestConditionSht) null;
    this._tag = (TagInterface) null;
  }

  public int GetCurrentTag()
  {
    QuestTagSht questTagSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(this._shtData.QuestTagID);
    if (questTagSht == null)
      return 0;
    return questTagSht.InnerFlag == 1 ? this._tag.GetTag(questTagSht.QuestTag) : GameTagManager.GetQuestTag(questTagSht.QuestTag);
  }

  private bool CheckCondition(QuestConditionSht sht)
  {
    if (sht.ConditionTag == ConditionTag.Complex)
      return this.ComplexCondition(sht);
    QuestTagSht questTagSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(sht.QuestTagID);
    if (questTagSht == null)
      return true;
    if (questTagSht.InnerFlag == 1)
    {
      if (this._tag == null)
      {
        LogManager.LogError("该条件未绑定 tag :" + sht.ID.ToString());
        return true;
      }
      switch (sht.ConditionTag)
      {
        case ConditionTag.Equal:
          return this._tag.CheckTagValue(GameTagManager.TagCheck.Equal, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.NotEqual:
          return this._tag.CheckTagValue(GameTagManager.TagCheck.NotEqual, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.Greater:
          return this._tag.CheckTagValue(GameTagManager.TagCheck.Greater, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.NotLess:
          return this._tag.CheckTagValue(GameTagManager.TagCheck.NotLess, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.Less:
          return this._tag.CheckTagValue(GameTagManager.TagCheck.Less, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.NotGreater:
          return this._tag.CheckTagValue(GameTagManager.TagCheck.NotGreater, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.Probability:
          return true;
        default:
          return false;
      }
    }
    else
    {
      switch (sht.ConditionTag)
      {
        case ConditionTag.Equal:
          return GameTagManager.CheckQuestTagValue(GameTagManager.TagCheck.Equal, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.NotEqual:
          return GameTagManager.CheckQuestTagValue(GameTagManager.TagCheck.NotEqual, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.Greater:
          return GameTagManager.CheckQuestTagValue(GameTagManager.TagCheck.Greater, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.NotLess:
          return GameTagManager.CheckQuestTagValue(GameTagManager.TagCheck.NotLess, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.Less:
          return GameTagManager.CheckQuestTagValue(GameTagManager.TagCheck.Less, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.NotGreater:
          return GameTagManager.CheckQuestTagValue(GameTagManager.TagCheck.NotGreater, questTagSht.QuestTag, sht.Val1.ToString());
        case ConditionTag.Probability:
          return true;
        default:
          return false;
      }
    }
  }

  public void SetFinishCondition()
  {
    if (this._shtData.ConditionTag != ConditionTag.Equal && this._shtData.ConditionTag != ConditionTag.NotLess)
    {
      LogManager.LogError($"@任务系统, QuestConditionSht:{this._shtData.ID}完成失败, 检查完成条件过于复杂>>>>>>>>>>>>>>>>>>>>>>>");
    }
    else
    {
      QuestTagSht questTagSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(this._shtData.QuestTagID);
      this.tag.SetTag(questTagSht.QuestTag, this._shtData.Val1);
      GameTagManager.QuestSetTag(questTagSht.QuestTag, this._shtData.Val1);
      TagHandle.ChangeTag(questTagSht.QuestTag, this._shtData.Val1, ActionTag.Update);
      TagHandle.LateUpdate();
    }
  }

  public bool CheckCondition() => this.CheckCondition(this._shtData);

  private bool ComplexCondition(QuestConditionSht questConditionSht)
  {
    int val2 = questConditionSht.Val2;
    int val1 = questConditionSht.Val1;
    int[] numArray = new int[5]
    {
      questConditionSht.Val3,
      questConditionSht.Val4,
      questConditionSht.Val5,
      questConditionSht.Val6,
      questConditionSht.Val7
    };
    int num = 0;
    for (int index = 0; index < val2; ++index)
    {
      QuestConditionSht sht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestConditionSht>(numArray[index]);
      if (sht != null)
      {
        if (this.CheckCondition(sht))
          ++num;
        if (num >= val1)
          return true;
      }
    }
    return false;
  }

  public void EndStep()
  {
  }

  public static QuestCondition.ConditionInfo BuildConditionInfo(
    QuestConditionSht sht,
    TagInterface tag)
  {
    QuestCondition.ConditionInfo info = new QuestCondition.ConditionInfo();
    info.ID = sht.ID;
    info.Name = sht.Name;
    info.Type = sht.ConditionTag;
    info.TargetValue = sht.Val1;
    info.SubConditions = (List<QuestCondition.ConditionInfo>) null;
    QuestTagSht questTagSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(sht.QuestTagID);
    if (questTagSht != null)
    {
      info.tagSht = questTagSht;
      info.TagID = questTagSht.ID;
      info.TagName = questTagSht.Name;
      info.TagKey = questTagSht.QuestTag;
      info.TagSource = questTagSht.InnerFlag == 1 ? "局内" : "全局";
      info.GetCurrentValue = (Func<int>) (() =>
      {
        if (info.tagSht.InnerFlag == 1)
        {
          QuestCondition.ConditionInfo conditionInfo = info;
          TagInterface tagInterface = tag;
          int num = tagInterface != null ? tagInterface.GetTag(info.tagSht.QuestTag) : GameTagManager.GetQuestTag(info.tagSht.QuestTag);
          conditionInfo.CurrentValue = num;
        }
        else
          info.CurrentValue = GameTagManager.GetQuestTag(info.tagSht.QuestTag);
        return info.CurrentValue;
      });
      int num1 = info.GetCurrentValue();
    }
    else
    {
      info.TagID = 0;
      info.TagName = "未知Tag";
      info.TagKey = "";
      info.TagSource = "未知";
      info.CurrentValue = 0;
    }
    if (sht.ConditionTag == ConditionTag.Complex)
    {
      info.SubConditions = new List<QuestCondition.ConditionInfo>();
      int val2 = sht.Val2;
      int val1 = sht.Val1;
      int[] numArray = new int[6]
      {
        sht.Val3,
        sht.Val4,
        sht.Val5,
        sht.Val6,
        sht.Val7,
        sht.Val8
      };
      info.Desc = $"竞合条件, 完成以下任意{val1}个。\n";
      int num = 0;
      for (int index = 0; index < val2; ++index)
      {
        if (numArray[index] != 0)
        {
          QuestConditionSht sht1 = Singleton<ExcelDataLoader>.GetInstance().Get<QuestConditionSht>(numArray[index]);
          if (sht1 != null)
          {
            QuestCondition.ConditionInfo conditionInfo1 = QuestCondition.BuildConditionInfo(sht1, tag);
            info.SubConditions.Add(conditionInfo1);
            QuestCondition.ConditionInfo conditionInfo2 = info;
            conditionInfo2.Desc = $"{conditionInfo2.Desc}{conditionInfo1.Desc}\n";
            if (conditionInfo1.IsFinished)
              ++num;
          }
        }
      }
      info.IsFinished = num >= val1;
    }
    else
    {
      string str;
      switch (sht.ConditionTag)
      {
        case ConditionTag.Equal:
          str = $"等于{sht.Val1}";
          info.IsFinished = info.CurrentValue == sht.Val1;
          break;
        case ConditionTag.NotEqual:
          str = $"不等于{sht.Val1}";
          info.IsFinished = info.CurrentValue != sht.Val1;
          break;
        case ConditionTag.Greater:
          str = $"大于{sht.Val1}";
          info.IsFinished = info.CurrentValue > sht.Val1;
          break;
        case ConditionTag.NotLess:
          str = $"不少于{sht.Val1}";
          info.IsFinished = info.CurrentValue >= sht.Val1;
          break;
        case ConditionTag.Less:
          str = $"小于{sht.Val1}";
          info.IsFinished = info.CurrentValue < sht.Val1;
          break;
        case ConditionTag.NotGreater:
          str = $"不大于{sht.Val1}";
          info.IsFinished = info.CurrentValue <= sht.Val1;
          break;
        case ConditionTag.Probability:
          str = "概率判定";
          info.IsFinished = false;
          break;
        default:
          str = "未知条件";
          info.IsFinished = false;
          break;
      }
      info.Desc = $"{sht.Name}:{str}。\nQuestTag信息(tagID:{info.TagID}, Name:{info.TagName}, Tag:{info.TagKey})";
    }
    return info;
  }

  public QuestCondition.ConditionInfo GetConditionInfo()
  {
    return QuestCondition.BuildConditionInfo(this._shtData, this._tag);
  }

  public class ConditionInfo
  {
    public int ID;
    public string Name;
    public ConditionTag Type;
    public string TagName;
    public int TagID;
    public string TagKey;
    public int TargetValue;
    public int CurrentValue;
    public bool IsFinished;
    public string Desc;
    public string TagSource;
    public List<QuestCondition.ConditionInfo> SubConditions;
    public Func<int> GetCurrentValue;
    public QuestTagSht tagSht;
  }
}
