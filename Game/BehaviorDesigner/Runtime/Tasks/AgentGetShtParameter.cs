// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AgentGetShtParameter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Data")]
[TaskDescription("获取随从单位表格参数")]
public class AgentGetShtParameter : Action
{
  public SharedFloat AtkSpdShtPama = new SharedFloat();
  private BeUnit m_BeUnit;

  public override void OnStart()
  {
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate()
  {
    if (this.m_BeUnit is AlliedUnit beUnit)
      this.AtkSpdShtPama?.SetValue((object) beUnit.AlliedLevelSht.AtkSpd);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeUnit = (BeUnit) null;
  }
}
