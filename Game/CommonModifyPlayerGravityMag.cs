// Decompiled with JetBrains decompiler
// Type: CommonModifyPlayerGravityMag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonModifyPlayerGravityMag : CommonComponentBase
{
  public SharedPFloat targetValue;
  public SharedPInt Priority;
  public SharedPFloat durTime;
  private Tweener tweener;
  private PriorityFloat _GravityMagnitude;
  private CharacterObject _characterObject;

  public override void EditorInit()
  {
    this.targetValue = SharedPFloat.Acquire();
    this.Priority = SharedPInt.Acquire();
    this.durTime = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.targetValue?.SafeSetReferenceID(uid);
    this.Priority?.SafeSetReferenceID(uid);
    this.durTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonModifyPlayerGravityMag playerGravityMag = ReferencePool.Acquire<CommonModifyPlayerGravityMag>();
    playerGravityMag.targetValue = this.targetValue?.Copy();
    playerGravityMag.Priority = this.Priority?.Copy();
    playerGravityMag.durTime = this.durTime?.Copy();
    return (IComponent) playerGravityMag;
  }

  public override void Clear()
  {
    SharedPFloat targetValue = this.targetValue;
    if (targetValue != null)
      ((IReference) targetValue).Release();
    SharedPInt priority = this.Priority;
    if (priority != null)
      ((IReference) priority).Release();
    SharedPFloat durTime = this.durTime;
    if (durTime == null)
      return;
    ((IReference) durTime).Release();
  }

  public override bool OnEnter()
  {
    if (this.targetValue == null || (Object) this.Owner?.beObject == (Object) null)
      return false;
    if (!(this.Owner.beObject is CharacterObject beObject))
    {
      LogManager.LogError($"{this.Self.ExcelID} [修改角色重力参数] 只支持角色！");
      return false;
    }
    this._characterObject = beObject;
    if (this._GravityMagnitude != null)
      return false;
    float to = this.targetValue.Value;
    PriorityFloat priorityFloat = new PriorityFloat();
    SharedPInt priority = this.Priority;
    priorityFloat.priority = priority != null ? priority.GetValue() : 0;
    priorityFloat.value = to;
    this._GravityMagnitude = priorityFloat;
    SharedPFloat durTime = this.durTime;
    if ((durTime != null ? ((double) durTime.Value > 0.0 ? 1 : 0) : 0) != 0)
    {
      if (this.tweener != null && this.tweener.active)
        TweenExtensions.Pause<Tweener>(this.tweener);
      this.tweener = TweenSettingsExtensions.SetAutoKill<Tweener>(DOVirtual.Float(this._GravityMagnitude.value, to, this.durTime.Value, (TweenCallback<float>) (num => this._GravityMagnitude.value = num)), true);
      beObject.CharacterLocomotion.AddGravity(this._GravityMagnitude);
      TweenExtensions.Restart((Tween) this.tweener);
    }
    else
      beObject.CharacterLocomotion.AddGravity(this._GravityMagnitude);
    return true;
  }

  public override bool OnExit()
  {
    Tweener tweener = this.tweener;
    if (tweener != null)
      TweenExtensions.Kill((Tween) tweener);
    this.tweener = (Tweener) null;
    if (this.targetValue == null || !(bool) (Object) this._characterObject)
      return false;
    this._characterObject.CharacterLocomotion.RemoveGravity(this._GravityMagnitude);
    this._GravityMagnitude = (PriorityFloat) null;
    return true;
  }
}
