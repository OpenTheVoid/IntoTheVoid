// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ClearHatredNotRepeatAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Battle.Manager;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("获取仇恨目标")]
[TaskCategory("RORCustom/ClearHatredNotRepeatAct")]
public class ClearHatredNotRepeatAct : Action
{
  public override TaskStatus OnUpdate()
  {
    HatredFilterBase hatredFilterBase;
    if (!Singleton<ThreatManager>.instance.hatredFilterTypeDic.TryGetValue(HatredFilterType.NotRepeat, out hatredFilterBase) || !(hatredFilterBase is HatredFilterNotRepeat hatredFilterNotRepeat))
      return TaskStatus.Failure;
    hatredFilterNotRepeat.Clear();
    return TaskStatus.Success;
  }

  public override void OnReset() => base.OnReset();
}
