// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.IsTargetAvailable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("检测玩家目标否在有效(在场上)")]
[TaskCategory("RORCustom/Indicator")]
public class IsTargetAvailable : Conditional
{
  [Tooltip("当前目标")]
  public SharedGameObject target;
  public bool revert;

  public override TaskStatus OnUpdate()
  {
    bool flag = this.target.Value.Equals((object) Singleton<CharacterManager>.GetInstance().CharacterObj.gameObject);
    return !(this.revert ? !flag : flag) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => base.OnReset();
}
