// Decompiled with JetBrains decompiler
// Type: CommonRefreshAimIkPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonRefreshAimIkPoint : CommonComponentBase
{
  public SharedPString gunPoint;
  public SharedPString gunTail;

  public override void OnAwake(int uid)
  {
    this.gunPoint?.SafeSetReferenceID(uid);
    this.gunTail?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonRefreshAimIkPoint refreshAimIkPoint = ReferencePool.Acquire<CommonRefreshAimIkPoint>();
    refreshAimIkPoint.gunPoint = this.gunPoint?.Copy();
    refreshAimIkPoint.gunTail = this.gunTail?.Copy();
    return (IComponent) refreshAimIkPoint;
  }

  public override void Clear()
  {
    SharedPString gunPoint = this.gunPoint;
    if (gunPoint != null)
      ((IReference) gunPoint).Release();
    SharedPString gunTail = this.gunTail;
    if (gunTail == null)
      return;
    ((IReference) gunTail).Release();
  }

  public override bool OnEnter()
  {
    if (this.Owner is CharacterUnit owner)
      owner.beObject.RefreshAimIkPoint(this.gunPoint?.Value ?? string.Empty, this.gunTail?.Value ?? string.Empty);
    return true;
  }

  public override bool OnExit() => true;
}
