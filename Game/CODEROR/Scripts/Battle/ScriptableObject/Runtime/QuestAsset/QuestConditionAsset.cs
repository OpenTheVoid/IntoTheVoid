// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestConditionAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TPS.RunTime;
using TPSData;

#nullable disable
namespace CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset;

[Serializable]
public struct QuestConditionAsset : IExcelSerializableData
{
  public int id;
  public int QuestTagID;
  public ConditionTag ConditionTag;
  public int Val1;
  public int Val2;
  public int Val3;
  public int Val4;
  public int Val5;
  public int Val6;
  public int Val7;
  public int Val8;
  public string Name;
  public int _ShowNameID;
  public string ShowName;
  public static QuestConditionAsset ErrNotFindConditionAsset = new QuestConditionAsset()
  {
    id = 9999999
  };

  public static QuestConditionAsset FromExcel(int id)
  {
    QuestConditionAsset questConditionAsset = new QuestConditionAsset();
    questConditionAsset.id = id;
    QuestConditionSht questConditionSht = Singleton<ExcelDataLoader>.GetInstance().Get<QuestConditionSht>(id);
    if (questConditionSht == null)
      return QuestConditionAsset.ErrNotFindConditionAsset;
    questConditionAsset.id = id;
    questConditionAsset.Name = questConditionSht.Name;
    questConditionAsset.ShowName = questConditionSht.ShowName;
    questConditionAsset._ShowNameID = (int) questConditionSht.GetType().GetField("_ShowName", BindingFlags.Instance | BindingFlags.NonPublic).GetValue((object) questConditionSht);
    questConditionAsset.QuestTagID = questConditionSht.QuestTagID;
    questConditionAsset.ConditionTag = questConditionSht.ConditionTag;
    questConditionAsset.Val1 = questConditionSht.Val1;
    questConditionAsset.Val2 = questConditionSht.Val2;
    questConditionAsset.Val3 = questConditionSht.Val3;
    questConditionAsset.Val4 = questConditionSht.Val4;
    questConditionAsset.Val5 = questConditionSht.Val5;
    questConditionAsset.Val6 = questConditionSht.Val6;
    questConditionAsset.Val7 = questConditionSht.Val7;
    questConditionAsset.Val8 = questConditionSht.Val8;
    return questConditionAsset;
  }

  public QuestConditionAsset Copy() => this with { id = 0 };

  public List<QuestTagAsset> GetQuestTagFromExcel()
  {
    List<QuestTagAsset> questTagFromExcel = new List<QuestTagAsset>();
    if (this.QuestTagID != 0)
      questTagFromExcel.Add(QuestTagAsset.FromExcelId(this.QuestTagID));
    return questTagFromExcel;
  }

  public string GetTagName() => "Tag:";

  public static IEnumerable GetDropdownList()
  {
    ValueDropdownList<int> dropdownList = new ValueDropdownList<int>();
    ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>("无", 0));
    if ((UnityEngine.Object) CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset != (UnityEngine.Object) null)
    {
      foreach (QuestTagAsset tag in CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset.InnerQuestTags.tags)
        ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>("local/" + tag.Name, tag.id));
      foreach (QuestTagAsset globalTag in CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.globalTags.globalTags)
        ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>("global/" + globalTag.Name, globalTag.id));
    }
    return (IEnumerable) dropdownList;
  }

  public List<(string, object)> ToRow()
  {
    return new List<(string, object)>()
    {
      ("ID", (object) this.id.ToString()),
      ("QuestTagID", (object) this.QuestTagID),
      ("ConditionTag", (object) this.ConditionTag),
      ("Val1", (object) this.Val1.ToString()),
      ("Val2", (object) this.Val2.ToString()),
      ("Val3", (object) this.Val3.ToString()),
      ("Val4", (object) this.Val4.ToString()),
      ("Val5", (object) this.Val5.ToString()),
      ("Val6", (object) this.Val6.ToString()),
      ("Val7", (object) this.Val7.ToString()),
      ("Val8", (object) this.Val8.ToString()),
      ("Name", (object) (this.Name ?? "")),
      ("ShowName", (object) this._ShowNameID)
    };
  }
}
