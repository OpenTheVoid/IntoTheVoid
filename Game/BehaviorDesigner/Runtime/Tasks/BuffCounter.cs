// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.BuffCounter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Buff层数(层数获取失败为0,任务只返回成功)")]
[TaskCategory("RORCustom/Buff")]
public class BuffCounter : Conditional
{
  [Tooltip("BUFF ID")]
  public SharedInt m_BuffID;
  [Tooltip("返回Buff层数")]
  public SharedInt returnedBuffLayer;
  private BeAIUnit m_AIUnit;

  public override void OnStart() => this.m_AIUnit = this.Owner.GetComponent<BeAIObject>().beUnit;

  public override TaskStatus OnUpdate()
  {
    BuffUnit buff = Singleton<BuffManager>.GetInstance().GetBuff((IBuffTarget) this.m_AIUnit, this.m_BuffID.Value);
    this.returnedBuffLayer.Value = buff != null ? buff.buffLayer : 0;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_AIUnit = (BeAIUnit) null;
  }
}
