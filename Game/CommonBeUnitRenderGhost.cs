// Decompiled with JetBrains decompiler
// Type: CommonBeUnitRenderGhost
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonBeUnitRenderGhost : CommonComponentBase
{
  public SharedPBeUnit Target;
  public string GameObjectName;
  public SharedPInt Duration;
  public SharedPFloat Power;
  private BeObject _ownerObj;

  public override void OnAwake(int uid)
  {
    this.Target?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
    this.Power?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonBeUnitRenderGhost beUnitRenderGhost = ReferencePool.Acquire<CommonBeUnitRenderGhost>();
    beUnitRenderGhost.Target = this.Target?.Copy();
    beUnitRenderGhost.Duration = this.Duration?.Copy();
    beUnitRenderGhost.Power = this.Power?.Copy();
    beUnitRenderGhost.GameObjectName = this.GameObjectName;
    return (IComponent) beUnitRenderGhost;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.Target;
    if (target != null)
      ((IReference) target).Release();
    SharedPInt duration = this.Duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPFloat power = this.Power;
    if (power == null)
      return;
    ((IReference) power).Release();
  }

  public override bool OnEnter()
  {
    LogManager.LogError("[角色残影效果]组件: 组件已失效，让程序重新实现");
    return false;
  }

  public override bool OnExit() => true;
}
