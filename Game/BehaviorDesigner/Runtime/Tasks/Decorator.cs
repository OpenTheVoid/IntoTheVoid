// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Decorator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

public class Decorator : ParentTask
{
  public SharedEvaluation mEvaluation;

  public override int MaxChildren() => 1;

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
}
