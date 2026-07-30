// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.DroneIsCoolDown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("检测Drone技能冷却")]
[TaskCategory("RORCustom/Indicator")]
public class DroneIsCoolDown : Conditional
{
  [Tooltip("技能组配置技能序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  [Tooltip("返回反向结果")]
  public SharedBool returnNotCD;
  private AlliedObject _mAlliedObj;

  public override void OnStart() => this._mAlliedObj = this.Owner.GetComponent<AlliedObject>();

  public override TaskStatus OnUpdate()
  {
    bool flag = this._mAlliedObj.beUnit.IsSkillInCd(this.index.Value);
    if (this.returnNotCD.Value)
      flag = !flag;
    return !flag ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this._mAlliedObj = (AlliedObject) null;
  }
}
