// Decompiled with JetBrains decompiler
// Type: GameEventBossLookAtTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
public class GameEventBossLookAtTarget : IGameEvent
{
  private EnemyUnit _enemyUnit;
  protected LookAtConstraint _lookAtConstraint;

  public override string GameEventTag => nameof (GameEventBossLookAtTarget);

  private static Transform LookAtTarget
  {
    get => Singleton<CharacterManager>.GetInstance().CharacterObj.transform;
  }

  public override void Init(BaseUnit baseUnit)
  {
    if (baseUnit is EnemyUnit enemyUnit)
    {
      this._enemyUnit = enemyUnit;
      this.SetLookTarget();
    }
    base.Init(baseUnit);
  }

  private void SetLookTarget()
  {
    this._lookAtConstraint = this._enemyUnit.beObject.transform.GetComponentInChildren<LookAtConstraint>();
    if ((Object) this._lookAtConstraint == (Object) null)
      return;
    this._lookAtConstraint.SetSources(new List<ConstraintSource>()
    {
      new ConstraintSource()
      {
        sourceTransform = GameEventBossLookAtTarget.LookAtTarget,
        weight = 1f
      }
    });
    this._lookAtConstraint.rotationOffset = new Vector3(0.0f, -90f, -100f);
    this._lookAtConstraint.constraintActive = true;
  }

  public override void UnInit()
  {
    if ((Object) this._lookAtConstraint == (Object) null)
      return;
    this._lookAtConstraint.constraintActive = false;
    this._enemyUnit = (EnemyUnit) null;
  }
}
