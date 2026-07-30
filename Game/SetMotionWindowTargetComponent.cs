// Decompiled with JetBrains decompiler
// Type: SetMotionWindowTargetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class SetMotionWindowTargetComponent : SkillComponentBase
{
  public int MotionWindowId = -1;
  public SharedPVector3 TargetPosition;

  public override void EditorInit() => this.TargetPosition = SharedPVector3.Acquire();

  public override void OnAwake(int uid) => this.TargetPosition?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    SetMotionWindowTargetComponent windowTargetComponent = ReferencePool.Acquire<SetMotionWindowTargetComponent>();
    windowTargetComponent.TargetPosition = this.TargetPosition?.Copy();
    windowTargetComponent.MotionWindowId = this.MotionWindowId;
    return (IComponent) windowTargetComponent;
  }

  public override void Clear()
  {
    SharedPVector3 targetPosition = this.TargetPosition;
    if (targetPosition == null)
      return;
    ((IReference) targetPosition).Release();
  }

  public override bool OnEnter() => true;

  public override bool OnExit() => true;
}
