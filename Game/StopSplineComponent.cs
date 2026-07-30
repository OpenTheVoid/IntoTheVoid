// Decompiled with JetBrains decompiler
// Type: StopSplineComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Spline;

#nullable disable
public class StopSplineComponent : EntityComponentBase
{
  public SharedPBool TrackSpline;
  public SharedPBool RandomSpline;
  public SharedPBool ParabolaReflectSpline;

  public override void OnAwake(int uid)
  {
    this.TrackSpline?.SafeSetReferenceID(uid);
    this.RandomSpline?.SafeSetReferenceID(uid);
    this.ParabolaReflectSpline?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    StopSplineComponent stopSplineComponent = ReferencePool.Acquire<StopSplineComponent>();
    stopSplineComponent.TrackSpline = this.TrackSpline?.Copy();
    stopSplineComponent.RandomSpline = this.RandomSpline?.Copy();
    stopSplineComponent.ParabolaReflectSpline = this.ParabolaReflectSpline?.Copy();
    return (IComponent) stopSplineComponent;
  }

  public override void Clear()
  {
    SharedPBool trackSpline = this.TrackSpline;
    if (trackSpline != null)
      ((IReference) trackSpline).Release();
    SharedPBool randomSpline = this.RandomSpline;
    if (randomSpline != null)
      ((IReference) randomSpline).Release();
    SharedPBool parabolaReflectSpline = this.ParabolaReflectSpline;
    if (parabolaReflectSpline == null)
      return;
    ((IReference) parabolaReflectSpline).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool trackSpline = this.TrackSpline;
    int num = trackSpline != null ? (trackSpline.Value ? 1 : 0) : 0;
    SharedPBool randomSpline = this.RandomSpline;
    bool flag1 = randomSpline != null && randomSpline.Value;
    SharedPBool parabolaReflectSpline = this.ParabolaReflectSpline;
    bool flag2 = parabolaReflectSpline != null && parabolaReflectSpline.Value;
    if (num != 0)
      Singleton<SplineManager>.GetInstance().CloseTrackSpline(this.UID);
    else
      Singleton<SplineManager>.GetInstance().CloseSpline(this.UID);
    if (flag1)
      Singleton<BezeirCurveManager>.GetInstance().CloseBezeirCurve(this.UID);
    if (flag2)
      Singleton<ParabolaManager>.GetInstance().CloseParabola(this.UID);
    return true;
  }

  public override bool OnExit() => true;
}
