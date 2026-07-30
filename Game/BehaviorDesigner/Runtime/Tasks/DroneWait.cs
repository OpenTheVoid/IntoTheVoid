// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.DroneWait
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RORCustom/Drone")]
[TaskDescription("Drone技能冷却组件")]
public class DroneWait : Wait
{
  private AlliedObject _mAlliedObj;

  public override void OnStart()
  {
    this._mAlliedObj = this.gameObject.GetComponent<AlliedObject>();
    this.SetWaitTime();
    this.StartTime = Time.time;
    this.WaitDuration = (float) this.waitTime.Value;
    this.WaitDuration /= 1000f;
  }

  private void SetWaitTime()
  {
    if ((UnityEngine.Object) this._mAlliedObj == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Drone 数据出错");
    }
    else
    {
      AlliedUnit beUnit = this._mAlliedObj.beUnit;
      if (beUnit == null)
      {
        Debug.LogError((object) "Drone 数据出错");
      }
      else
      {
        switch (this.type)
        {
          case Wait.WaitTimeEnum.Fixed:
            break;
          case Wait.WaitTimeEnum.Random:
            this.waitTime = (SharedInt) UnityEngine.Random.Range(this.randomWaitMin.Value, this.randomWaitMax.Value);
            break;
          case Wait.WaitTimeEnum.Attr:
            this.waitTime = (SharedInt) (int) beUnit.GetAttrValue(AttributeType.AtkSpd, AttributeStateType.Final, false);
            break;
          case Wait.WaitTimeEnum.IndexedSkill:
            this.waitTime = (SharedInt) (int) beUnit.GetSkillCoolDown(this.index.Value);
            break;
          default:
            throw new ArgumentOutOfRangeException();
        }
      }
    }
  }

  public override void OnReset()
  {
    base.OnReset();
    this._mAlliedObj = (AlliedObject) null;
  }
}
