// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Action
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

public abstract class Action : Task
{
  public SharedEvaluation mEvaluation;
  [Tooltip("通用清理配置")]
  public List<ActionCleanupConfig> cleanupConfigs;
  [Tooltip("通用初始化配置")]
  public List<ActionInitConfig> initConfigs;

  public override float GetUtility(bool ignoreRefreshRate, out bool inRefreshRate)
  {
    inRefreshRate = false;
    return this.mEvaluation?.Value?.GetUtility((Task) this, ignoreRefreshRate, out inRefreshRate) ?? default;
  }

  public override float GetPriority(bool ignoreRefreshRate, out bool inRefreshRate)
  {
    inRefreshRate = false;
    return this.mEvaluation?.Value?.GetPriority((Task) this, ignoreRefreshRate, out inRefreshRate) ?? default;
  }

  public override void OnStart()
  {
    base.OnStart();
    if (this.initConfigs == null)
      return;
    for (int index = 0; index < this.initConfigs.Count; ++index)
      this.initConfigs[index].Execute(this.gameObject);
  }

  public override void OnEnd()
  {
    base.OnEnd();
    if (this.cleanupConfigs == null)
      return;
    for (int index = 0; index < this.cleanupConfigs.Count; ++index)
      this.cleanupConfigs[index].Execute(this.gameObject);
  }
}
