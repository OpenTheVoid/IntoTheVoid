// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.FightExpDataRecord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class FightExpDataRecord
{
  public Dictionary<int, FrameExpData> charaExpDict { get; private set; }

  public float curStageAddFinalMonsterExp { get; private set; }

  public Dictionary<ItemType, Dictionary<int, AccompanyExpInfo>> allAccompanyExpDict { get; private set; }

  public Dictionary<ItemType, Dictionary<int, AccompanyExpInfo>> curStageAccompanyExpDict { get; private set; }

  public Dictionary<ItemType, Dictionary<int, int>> allAccompanyBoostExpDict { get; private set; }

  public Dictionary<ItemType, Dictionary<int, int>> curStageAccompanyBoostExpDict { get; private set; }

  public FightExpDataRecord()
  {
    this.curStageAddFinalMonsterExp = 0.0f;
    this.charaExpDict = new Dictionary<int, FrameExpData>();
    this.allAccompanyExpDict = new Dictionary<ItemType, Dictionary<int, AccompanyExpInfo>>();
    this.curStageAccompanyExpDict = new Dictionary<ItemType, Dictionary<int, AccompanyExpInfo>>();
    this.allAccompanyBoostExpDict = new Dictionary<ItemType, Dictionary<int, int>>();
    this.curStageAccompanyBoostExpDict = new Dictionary<ItemType, Dictionary<int, int>>();
  }

  public void AddAndGetCharacterFrameExpData(int charaID, int frameID, out FrameExpData frameData)
  {
    if (this.charaExpDict.TryGetValue(charaID, out frameData))
      return;
    frameData = new FrameExpData(charaID, frameID);
    this.charaExpDict[charaID] = frameData;
  }

  public int AddAccompanyExp(
    ItemType itemType,
    CampType campType,
    int seqID,
    int finalVal,
    int boostFinalVal)
  {
    if (!this.allAccompanyExpDict.TryGetValue(itemType, out Dictionary<int, AccompanyExpInfo> _))
    {
      Dictionary<int, AccompanyExpInfo> dictionary = new Dictionary<int, AccompanyExpInfo>();
      this.allAccompanyExpDict[itemType] = dictionary;
    }
    if (!this.curStageAccompanyExpDict.TryGetValue(itemType, out Dictionary<int, AccompanyExpInfo> _))
    {
      Dictionary<int, AccompanyExpInfo> dictionary = new Dictionary<int, AccompanyExpInfo>();
      this.curStageAccompanyExpDict[itemType] = dictionary;
    }
    if (!this.allAccompanyBoostExpDict.TryGetValue(itemType, out Dictionary<int, int> _))
    {
      Dictionary<int, int> dictionary = new Dictionary<int, int>();
      this.allAccompanyBoostExpDict[itemType] = dictionary;
    }
    if (!this.curStageAccompanyBoostExpDict.TryGetValue(itemType, out Dictionary<int, int> _))
    {
      Dictionary<int, int> dictionary = new Dictionary<int, int>();
      this.curStageAccompanyBoostExpDict[itemType] = dictionary;
    }
    this.AddAccompanyExpInfo(this.allAccompanyExpDict[itemType], campType, seqID, finalVal);
    this.AddAccompanyExpInfo(this.curStageAccompanyExpDict[itemType], campType, seqID, finalVal);
    this.AddAccompanyBoostExpInfo(this.allAccompanyBoostExpDict[itemType], seqID, boostFinalVal);
    this.AddAccompanyBoostExpInfo(this.curStageAccompanyBoostExpDict[itemType], seqID, boostFinalVal);
    return this.curStageAccompanyBoostExpDict[itemType][seqID];
  }

  private void AddAccompanyExpInfo(
    Dictionary<int, AccompanyExpInfo> dict,
    CampType campType,
    int seqID,
    int finalVal)
  {
    AccompanyExpInfo accompanyExpInfo1;
    if (!dict.TryGetValue(seqID, out accompanyExpInfo1) || accompanyExpInfo1 == null)
    {
      AccompanyExpInfo accompanyExpInfo2 = new AccompanyExpInfo()
      {
        GainExp = finalVal,
        MemberType = campType.GetHashCode(),
        IdentityID = seqID
      };
      dict[seqID] = accompanyExpInfo2;
    }
    else
      accompanyExpInfo1.GainExp += finalVal;
  }

  private void AddAccompanyBoostExpInfo(Dictionary<int, int> dict, int seqID, int boostFinalVal)
  {
    if (!dict.TryGetValue(seqID, out int _))
      dict[seqID] = boostFinalVal;
    else
      dict[seqID] += boostFinalVal;
  }

  public void AddCurStageFinalMonsterExp(float addNum) => this.curStageAddFinalMonsterExp += addNum;

  public void DisposeAllData()
  {
    Dictionary<ItemType, Dictionary<int, AccompanyExpInfo>> accompanyExpDict1 = this.allAccompanyExpDict;
    if (accompanyExpDict1 != null && accompanyExpDict1.Count > 0)
    {
      foreach (KeyValuePair<ItemType, Dictionary<int, AccompanyExpInfo>> keyValuePair in this.allAccompanyExpDict)
        keyValuePair.Value?.Clear();
    }
    Dictionary<ItemType, Dictionary<int, AccompanyExpInfo>> accompanyExpDict2 = this.curStageAccompanyExpDict;
    if (accompanyExpDict2 != null && accompanyExpDict2.Count > 0)
    {
      foreach (KeyValuePair<ItemType, Dictionary<int, AccompanyExpInfo>> keyValuePair in this.curStageAccompanyExpDict)
        keyValuePair.Value?.Clear();
    }
    Dictionary<int, FrameExpData> charaExpDict = this.charaExpDict;
    if (charaExpDict != null && charaExpDict.Count > 0)
    {
      foreach (KeyValuePair<int, FrameExpData> keyValuePair in this.charaExpDict)
        keyValuePair.Value?.Dispose();
    }
    this.allAccompanyExpDict?.Clear();
    this.curStageAccompanyExpDict?.Clear();
    this.allAccompanyBoostExpDict?.Clear();
    this.curStageAccompanyBoostExpDict?.Clear();
    this.curStageAddFinalMonsterExp = 0.0f;
  }

  public void DisposeCurStageData()
  {
    Dictionary<ItemType, Dictionary<int, AccompanyExpInfo>> accompanyExpDict = this.curStageAccompanyExpDict;
    if (accompanyExpDict != null && accompanyExpDict.Count > 0)
    {
      foreach (KeyValuePair<ItemType, Dictionary<int, AccompanyExpInfo>> keyValuePair in this.curStageAccompanyExpDict)
        keyValuePair.Value?.Clear();
    }
    Dictionary<int, FrameExpData> charaExpDict = this.charaExpDict;
    if (charaExpDict != null && charaExpDict.Count > 0)
    {
      foreach (KeyValuePair<int, FrameExpData> keyValuePair in this.charaExpDict)
        keyValuePair.Value?.DisposeCurStageData();
    }
    this.curStageAccompanyExpDict?.Clear();
    this.curStageAccompanyBoostExpDict?.Clear();
    this.curStageAccompanyBoostExpDict?.Clear();
    this.curStageAddFinalMonsterExp = 0.0f;
  }
}
