// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.DroneSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RORCustom/Drone")]
[TaskDescription("Drone技能组件(废弃)")]
public class DroneSkill : Action
{
  public bool onlyYAxis;
  private SkillUnitBase skilldata;
  protected AlliedObject Allied;
  protected BeObject target;
  protected int curFrame;
  private AnimatorMonitor _animator;

  private int skillID
  {
    get
    {
      SkillUnitBase skilldata = this.skilldata;
      return skilldata == null ? 0 : skilldata.ExcelID;
    }
  }

  public override void OnStart()
  {
    this.Allied = this.gameObject.GetComponent<AlliedObject>();
    this._animator = this.Allied.transform.GetComponent<AnimatorMonitor>();
    this.curFrame = 0;
  }

  public override TaskStatus OnUpdate()
  {
    this.target = Singleton<EnemyManager>.GetInstance().DroneTryFindTarget(this.transform.position, 100f);
    if ((Object) this.target == (Object) null)
    {
      this.Allied.beUnit.SetStateMachine("STATE_IDLE");
      this._animator.UpdateSkillAnim(this.skillID, 0, SkillFrameData.Default());
      return TaskStatus.Success;
    }
    this.Allied.Target = this.target.gameObject;
    if ((bool) (Object) this.target.gameObject)
    {
      if (this.onlyYAxis)
      {
        Vector3 position = this.target.gameObject.transform.position;
        this.transform.LookAt(new Vector3(position.x, this.transform.position.y, position.z));
      }
      else
        this.transform.LookAt(this.target.gameObject.transform);
    }
    if (this.curFrame == 0)
    {
      this._animator.UpdateSkillAnim(this.skillID, 0, SkillFrameData.Default());
      this.Allied.beUnit.SetStateMachine("STATE_AIM8DIR");
    }
    this._animator.UpdateSkillAnim(this.skillID, 0, SkillFrameData.Crete(this.curFrame, (float) this.curFrame));
    bool skillStopped = false;
    this.skilldata.TryTriggerSkillControl(this.curFrame, ref skillStopped);
    ++this.curFrame;
    if (this.skilldata.SkillRunning)
      return TaskStatus.Running;
    this.Allied.beUnit.SetStateMachine("STATE_IDLE");
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.curFrame = 0;
    this.skilldata = (SkillUnitBase) null;
    this.Allied = (AlliedObject) null;
    this.target = (BeObject) null;
    this._animator = (AnimatorMonitor) null;
  }
}
