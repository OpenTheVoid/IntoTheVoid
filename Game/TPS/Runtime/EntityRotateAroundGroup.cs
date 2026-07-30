// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityRotateAroundGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;

#nullable disable
namespace TPS.RunTime;

public class EntityRotateAroundGroup : BattleSingletonBase<EntityRotateAroundGroup>
{
  public Dictionary<int, RotateGroup> entityGroup;
  private CoroutineHandle _timerHandle;

  public override void OnEnter()
  {
    Timing.KillCoroutines(this._timerHandle);
    if (this.entityGroup == null)
    {
      this.entityGroup = new Dictionary<int, RotateGroup>();
      this._timerHandle = Timing.CallContinuously((float) int.MaxValue, new Action(this.LateUpdate), Segment.LateUpdate);
    }
    this.entityGroup.Clear();
    base.OnEnter();
  }

  protected override void OnExit()
  {
    Timing.KillCoroutines(this._timerHandle);
    base.OnExit();
  }

  public void Register(int excelID, int uid, RotateData data)
  {
    RotateGroup rotateGroup;
    if (this.entityGroup.TryGetValue(excelID, out rotateGroup))
      rotateGroup.Register(uid, data);
    else
      this.entityGroup.Add(excelID, new RotateGroup(uid, data));
  }

  public void UnRegister(int excelID, int uid)
  {
    RotateGroup rotateGroup;
    if (!this.entityGroup.TryGetValue(excelID, out rotateGroup))
      return;
    rotateGroup.UnRegister(uid);
  }

  private void LateUpdate()
  {
    if (this.entityGroup == null)
      return;
    foreach (KeyValuePair<int, RotateGroup> keyValuePair in this.entityGroup)
      keyValuePair.Value.Update();
  }
}
