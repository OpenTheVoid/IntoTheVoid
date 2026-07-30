// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GetHatredUtilAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using System.Text;
using TPS.RunTime;
using TPS.RunTime.Battle.Manager;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("获取仇恨目标")]
[TaskCategory("RORCustom/GetHatredUtilAct")]
public class GetHatredUtilAct : Action
{
  [Header("获取到的仇恨目标")]
  public SharedGameObject hatredTarget;
  public SharedBeUnit hatredUnit;
  public SharedBool showLogMsg = (SharedBool) true;
  private StringBuilder stringBuilder;
  public HatredFilterType hatredFilterType;
  private BeAIUnit aiUnit;

  public override void OnAwake()
  {
  }

  public override void OnStart()
  {
    BeAIObject component = this.gameObject.GetComponent<BeAIObject>();
    if (!((Object) component != (Object) null))
      return;
    this.aiUnit = component.beUnit;
  }

  public override TaskStatus OnUpdate()
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle && Singleton<RoomManagerDemo>.instance.IsSkipBehavior((BeUnit) this.aiUnit))
      return TaskStatus.Success;
    BeUnit hatredUnit = Singleton<ThreatManager>.instance.GetHatredUnit((BeUnit) this.aiUnit, out float _, this.hatredFilterType);
    if (hatredUnit == null || hatredUnit.Invalid())
      return TaskStatus.Failure;
    this.hatredTarget.Value = hatredUnit.beObject.gameObject;
    this.aiUnit.aiData?.aiConfig?.SetAttackTarget(hatredUnit);
    if (this.hatredUnit != null)
      this.hatredUnit.Value = hatredUnit;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.aiUnit = (BeAIUnit) null;
    this.stringBuilder = (StringBuilder) null;
  }
}
