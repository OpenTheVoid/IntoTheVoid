// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenCYInstruction
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenCYInstruction
{
  public class WaitForCompletion : CustomYieldInstruction
  {
    private readonly Tween t;

    public override bool keepWaiting => this.t.active && !TweenExtensions.IsComplete(this.t);

    public WaitForCompletion(Tween tween) => this.t = tween;
  }

  public class WaitForRewind : CustomYieldInstruction
  {
    private readonly Tween t;

    public override bool keepWaiting
    {
      get
      {
        if (!this.t.active)
          return false;
        return !this.t.playedOnce || (double) this.t.position * (double) (TweenExtensions.CompletedLoops(this.t) + 1) > 0.0;
      }
    }

    public WaitForRewind(Tween tween) => this.t = tween;
  }

  public class WaitForKill : CustomYieldInstruction
  {
    private readonly Tween t;

    public override bool keepWaiting => this.t.active;

    public WaitForKill(Tween tween) => this.t = tween;
  }

  public class WaitForElapsedLoops : CustomYieldInstruction
  {
    private readonly Tween t;
    private readonly int elapsedLoops;

    public override bool keepWaiting
    {
      get => this.t.active && TweenExtensions.CompletedLoops(this.t) < this.elapsedLoops;
    }

    public WaitForElapsedLoops(Tween tween, int elapsedLoops)
    {
      this.t = tween;
      this.elapsedLoops = elapsedLoops;
    }
  }

  public class WaitForPosition : CustomYieldInstruction
  {
    private readonly Tween t;
    private readonly float position;

    public override bool keepWaiting
    {
      get
      {
        return this.t.active && (double) this.t.position * (double) (TweenExtensions.CompletedLoops(this.t) + 1) < (double) this.position;
      }
    }

    public WaitForPosition(Tween tween, float position)
    {
      this.t = tween;
      this.position = position;
    }
  }

  public class WaitForStart : CustomYieldInstruction
  {
    private readonly Tween t;

    public override bool keepWaiting => this.t.active && !this.t.playedOnce;

    public WaitForStart(Tween tween) => this.t = tween;
  }
}
