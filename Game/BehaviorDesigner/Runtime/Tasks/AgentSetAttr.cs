// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AgentSetAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Data")]
[TaskDescription("单位设置属性")]
public class AgentSetAttr : Action
{
  public AttributeType m_Attr;
  public SharedFloat AttrValue;
  private BeUnit m_BeUnit;

  public override void OnStart()
  {
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate()
  {
    this.m_BeUnit.SetAttrValue(AttributeType.PostCastDelaySpeed, this.AttrValue.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeUnit = (BeUnit) null;
  }
}
