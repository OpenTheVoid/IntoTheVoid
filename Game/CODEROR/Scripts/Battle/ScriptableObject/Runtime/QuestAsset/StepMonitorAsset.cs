// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset.StepMonitorAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
namespace CODEROR.Scripts.Battle.ScriptableObject.Runtime.QuestAsset;

[Serializable]
public struct StepMonitorAsset : IExcelSerializableData
{
  public int id;
  public string Name;
  public MonitorName MonitorName;
  public int Val1;
  public int Val2;
  public int Val3;
  public int Val4;
  public int Val5;
  public int Val6;

  public static StepMonitorAsset FromExcel(int id)
  {
    StepMonitorAsset stepMonitorAsset = new StepMonitorAsset();
    StepMonitorSht stepMonitorSht = Singleton<ExcelDataLoader>.GetInstance().Get<StepMonitorSht>(id);
    stepMonitorAsset.id = id;
    stepMonitorAsset.Name = stepMonitorSht.Name;
    if (!Enum.TryParse<MonitorName>(stepMonitorSht.MonitorName, out stepMonitorAsset.MonitorName))
      stepMonitorAsset.MonitorName = MonitorName.Null;
    stepMonitorAsset.Val1 = stepMonitorSht.Val1;
    stepMonitorAsset.Val2 = stepMonitorSht.Val2;
    stepMonitorAsset.Val3 = stepMonitorSht.Val3;
    stepMonitorAsset.Val4 = stepMonitorSht.Val4;
    stepMonitorAsset.Val5 = stepMonitorSht.Val5;
    stepMonitorAsset.Val6 = stepMonitorSht.Val6;
    return stepMonitorAsset;
  }

  public StepMonitorAsset Copy() => this with { id = 0 };

  public List<(string, object)> ToRow()
  {
    return new List<(string, object)>()
    {
      ("ID", (object) this.id.ToString()),
      ("Name", (object) this.Name),
      ("MonitorName", this.MonitorName == MonitorName.Null ? (object) "" : (object) this.MonitorName.ToString()),
      ("Val1", (object) this.Val1.ToString()),
      ("Val2", (object) this.Val2.ToString()),
      ("Val3", (object) this.Val3.ToString()),
      ("Val4", (object) this.Val4.ToString()),
      ("Val5", (object) this.Val5.ToString()),
      ("Val6", (object) this.Val6.ToString())
    };
  }
}
