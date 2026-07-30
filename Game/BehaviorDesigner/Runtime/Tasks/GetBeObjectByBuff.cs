// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GetBeObjectByBuff
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle.Manager;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("获取带有buff的单位")]
[TaskCategory("RORCustom/GetHatredUtilAct")]
public class GetBeObjectByBuff : Action
{
  [Header("获取到的目标")]
  public SharedGameObject Target;
  [Header("检索的BUFF")]
  public SharedInt BuffID;

  public override void OnAwake()
  {
  }

  public override TaskStatus OnUpdate()
  {
    Dictionary<BeUnitCamp, List<BeUnit>> campUnitsDict = Singleton<ThreatManager>.instance.campUnitsDict;
    BeAIUnit beUnit1 = this.gameObject.gameObject.GetComponent<BeAIObject>()?.beUnit;
    List<BeUnit> beUnitList = new List<BeUnit>();
    foreach (KeyValuePair<BeUnitCamp, List<BeUnit>> keyValuePair in campUnitsDict)
    {
      if (BeUnitCampUtility.IsEnemy(beUnit1.BeUnitCamp, keyValuePair.Key) && !LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) keyValuePair.Value))
      {
        for (int index = keyValuePair.Value.Count - 1; index >= 0; --index)
        {
          Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) keyValuePair.Value[index]);
          if (buffs != null && buffs.ContainsKey(this.BuffID.Value))
            beUnitList.Add(keyValuePair.Value[index]);
        }
      }
    }
    if (beUnitList.Count == 0)
      return TaskStatus.Failure;
    float num = 9999f;
    Vector3 position1 = beUnit1.beObject.gameObject.transform.position;
    foreach (BeUnit beUnit2 in beUnitList)
    {
      Vector3 position2 = beUnit2.beObject.gameObject.transform.position;
      if ((double) (position2 - position1).magnitude < (double) num)
      {
        num = (position2 - position1).magnitude;
        this.Target.Value = beUnit2.beObject.gameObject;
      }
    }
    return TaskStatus.Success;
  }

  public enum SelectRule : byte
  {
    距离最近单位,
    随机,
    距离最远单位,
  }
}
