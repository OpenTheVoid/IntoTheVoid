// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.StepActionAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
namespace CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset;

[Serializable]
public struct StepActionAsset : IExcelSerializableData
{
  public int id;
  public int QuestTagID;
  public string Name;
  public ActionTag ActionTag;
  public int Val1;
  public int Val2;
  public int Val3;
  public int Val4;
  public int Val5;
  public int Val6;
  public static StepActionAsset ErrNotFindStepActionAsset = new StepActionAsset()
  {
    id = 9999999
  };

  private string FoldGroupName => "+++++++++++++++++++++" + this.Name;

  public StepActionAsset Copy() => this with { id = 0 };

  public static StepActionAsset FromExcel(int id)
  {
    StepActionAsset stepActionAsset = new StepActionAsset();
    StepActionSht stepActionSht = Singleton<ExcelDataLoader>.GetInstance().Get<StepActionSht>(id);
    if (stepActionSht == null)
      return StepActionAsset.ErrNotFindStepActionAsset;
    stepActionAsset.id = id;
    stepActionAsset.QuestTagID = stepActionSht.QuestTagID;
    stepActionAsset.ActionTag = stepActionSht.ActionTag;
    stepActionAsset.Name = stepActionSht.Name;
    stepActionAsset.Val1 = stepActionSht.Val1;
    stepActionAsset.Val2 = stepActionSht.Val2;
    stepActionAsset.Val3 = stepActionSht.Val3;
    stepActionAsset.Val4 = stepActionSht.Val4;
    stepActionAsset.Val5 = stepActionSht.Val5;
    stepActionAsset.Val6 = stepActionSht.Val6;
    return stepActionAsset;
  }

  public static IEnumerable GetDropdownList()
  {
    ValueDropdownList<int> dropdownList = new ValueDropdownList<int>();
    if ((UnityEngine.Object) CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset == (UnityEngine.Object) null)
      return (IEnumerable) dropdownList;
    ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>("无", 0));
    foreach (QuestTagAsset tag in CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.selectingAsset.InnerQuestTags.tags)
      ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>("local/" + tag.Name, tag.id));
    foreach (QuestTagAsset globalTag in CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.QuestAsset.globalTags.globalTags)
      ((List<ValueDropdownItem<int>>) dropdownList).Add(new ValueDropdownItem<int>("global/" + globalTag.Name, globalTag.id));
    return (IEnumerable) dropdownList;
  }

  public List<(string, object)> ToRow()
  {
    return new List<(string, object)>()
    {
      ("ID", (object) this.id.ToString()),
      ("Name", (object) this.Name),
      ("ActionTag", (object) this.ActionTag),
      ("QuestTagID", (object) this.QuestTagID),
      ("Val1", (object) this.Val1.ToString()),
      ("Val2", (object) this.Val2.ToString()),
      ("Val3", (object) this.Val3.ToString()),
      ("Val4", (object) this.Val4.ToString()),
      ("Val5", (object) this.Val5.ToString()),
      ("Val6", (object) this.Val6.ToString())
    };
  }
}
