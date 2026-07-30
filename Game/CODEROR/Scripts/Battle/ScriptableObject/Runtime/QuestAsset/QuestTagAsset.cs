// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestTagAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset;

[Serializable]
public struct QuestTagAsset : IExcelSerializableData
{
  public int id;
  public string Name;
  public string QuestTag;
  public int InnerFlag;

  public static QuestTagAsset FromExcelRow(QuestTagSht sht)
  {
    return new QuestTagAsset()
    {
      id = sht.ID,
      InnerFlag = sht.InnerFlag,
      QuestTag = sht.QuestTag,
      Name = sht.Name
    };
  }

  public static QuestTagAsset FromExcelId(int id)
  {
    QuestTagSht sht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(id);
    if (sht != null)
      return QuestTagAsset.FromExcelRow(sht);
    Debug.LogError((object) ("找不到QuestTagSht id:" + id.ToString()));
    return new QuestTagAsset();
  }

  public List<(string, object)> ToRow()
  {
    return new List<(string, object)>()
    {
      ("ID", (object) this.id.ToString()),
      ("Name", (object) this.Name),
      ("QuestTag", (object) this.QuestTag),
      ("InnerFlag", (object) this.InnerFlag)
    };
  }
}
