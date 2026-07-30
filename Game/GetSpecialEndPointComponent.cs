// Decompiled with JetBrains decompiler
// Type: GetSpecialEndPointComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class GetSpecialEndPointComponent : EntityComponentBase
{
  public SharedPVector3 specialEndPoint;

  public override void EditorInit() => this.specialEndPoint = SharedPVector3.Acquire();

  public override void OnAwake(int uid) => this.specialEndPoint?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetSpecialEndPointComponent endPointComponent = ReferencePool.Acquire<GetSpecialEndPointComponent>();
    endPointComponent.specialEndPoint = this.specialEndPoint?.Copy();
    return (IComponent) endPointComponent;
  }

  public override void Clear()
  {
    SharedPVector3 specialEndPoint = this.specialEndPoint;
    if (specialEndPoint == null)
      return;
    ((IReference) specialEndPoint).Release();
  }

  public override bool OnEnter()
  {
    this.specialEndPoint?.SetValue(this.m_Entity.specialEndPoint);
    return true;
  }

  public override bool OnExit() => true;
}
