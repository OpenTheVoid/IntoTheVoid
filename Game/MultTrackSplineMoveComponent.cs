// Decompiled with JetBrains decompiler
// Type: MultTrackSplineMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;

#nullable disable
public class MultTrackSplineMoveComponent : EntityComponentBase
{
  public ITrackMoveInterface[] TrackMove;
  private int _step;
  private CoroutineHandle _handle;
  private ITrackMoveInterface _CurMoveFunc;

  public override void OnAwake(int uid)
  {
    ITrackMoveInterface[] trackMove = this.TrackMove;
    if (trackMove == null)
      return;
    trackMove.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    MultTrackSplineMoveComponent splineMoveComponent = ReferencePool.Acquire<MultTrackSplineMoveComponent>();
    ITrackMoveInterface[] trackMove = this.TrackMove;
    splineMoveComponent.TrackMove = trackMove != null ? trackMove.Copy() : (ITrackMoveInterface[]) null;
    return (IComponent) splineMoveComponent;
  }

  public override void Clear()
  {
    ITrackMoveInterface[] trackMove = this.TrackMove;
    if (trackMove == null)
      return;
    trackMove.Release();
  }

  public override bool OnEnter()
  {
    for (int index = 0; index < this.TrackMove.Length; ++index)
      this.TrackMove[index]?.Init(this.UID, this.m_Entity);
    this._step = -1;
    this.Next();
    if (this._CurMoveFunc == null)
      return false;
    this._handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.OnUpdate), MEC.Segment.Update);
    return true;
  }

  private void OnUpdate()
  {
    if (this._CurMoveFunc == null || !this._CurMoveFunc.IsMoveNext())
      return;
    this.Next();
  }

  private void Next()
  {
    ++this._step;
    if (this._step > this.TrackMove.Length - 1)
    {
      this._CurMoveFunc.OnExit();
      this._CurMoveFunc = (ITrackMoveInterface) null;
    }
    else
    {
      this._CurMoveFunc?.OnExit();
      this._CurMoveFunc = this.TrackMove[this._step];
      this._CurMoveFunc.OnEnter();
    }
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._handle);
    this._step = 0;
    this._CurMoveFunc?.OnExit();
    this._CurMoveFunc = (ITrackMoveInterface) null;
    return true;
  }
}
