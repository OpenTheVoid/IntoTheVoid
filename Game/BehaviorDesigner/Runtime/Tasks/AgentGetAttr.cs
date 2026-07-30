// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AgentGetAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Data")]
[TaskDescription("获取单位属性")]
public class AgentGetAttr : Action
{
  public AttributeType m_Attr;
  public SharedFloat R_AttrValue = new SharedFloat();
  public SharedInt R_IntAttrValue = new SharedInt();
  private BeUnit m_BeUnit;

  public override void OnStart()
  {
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate()
  {
    this.R_AttrValue?.SetValue((object) this.m_BeUnit.GetAttrValue(this.m_Attr, AttributeStateType.Final, false));
    this.R_IntAttrValue?.SetValue((object) (int) this.m_BeUnit.GetAttrValue(this.m_Attr, AttributeStateType.Final, false));
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeUnit = (BeUnit) null;
  }
}
