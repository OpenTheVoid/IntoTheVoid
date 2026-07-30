// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DistanceExitStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DistanceExitStrategy : INavigationExitStrategy
{
  private readonly float _exitDistance;
  private readonly float _checkInterval;
  private CoroutineHandle _checkCoroutine;
  private BeUnit _targetUnit;
  private bool _shouldExit;

  public DistanceExitStrategy(float exitDistance = 5f, float checkInterval = 0.5f)
  {
    this._exitDistance = exitDistance;
    this._checkInterval = checkInterval;
  }

  public bool ShouldExit(BeUnit targetUnit, Vector3 targetPos)
  {
    if (!this._shouldExit)
      return false;
    this._shouldExit = false;
    return true;
  }

  public void Initialize()
  {
    this._shouldExit = false;
    this._checkCoroutine = Timing.RunCoroutine(this.CheckDistance());
  }

  public void Cleanup()
  {
    if (this._checkCoroutine.IsValid)
      Timing.KillCoroutines(this._checkCoroutine);
    this._targetUnit = (BeUnit) null;
    this._shouldExit = false;
  }

  public void SetTargetUnit(BeUnit targetUnit) => this._targetUnit = targetUnit;

  private IEnumerator<float> CheckDistance()
  {
    while (this._targetUnit != null && (Object) this._targetUnit.beObject != (Object) null)
    {
      yield return Timing.WaitForSeconds(this._checkInterval);
      SelfUnit character = Singleton<CharacterManager>.instance?.Character;
      if (character != null && !((Object) character.beObject == (Object) null))
      {
        Transform transform = this._targetUnit.beObject?.transform;
        if (!((Object) transform == (Object) null) && (double) Vector3.Distance(character.beObject.transform.position, transform.position) <= (double) this._exitDistance)
        {
          this._shouldExit = true;
          break;
        }
      }
    }
  }
}
