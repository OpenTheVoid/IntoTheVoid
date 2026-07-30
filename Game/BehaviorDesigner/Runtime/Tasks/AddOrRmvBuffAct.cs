// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AddOrRmvBuffAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RORCustom/Buff")]
[TaskDescription("添加或者移除buff")]
public class AddOrRmvBuffAct : Action
{
  [Header("Buff ID")]
  public SharedInt buffID;
  [Header("Buff层级")]
  public SharedInt buffLayer;
  [Header("true:添加 false:移除")]
  public bool isAdd;
  [Header("目标对象(为空时默认为自己)")]
  public SharedGameObject targetObject;
  private BeAIObject _targetBeObj;

  public override void OnStart()
  {
    if (this.targetObject != null && (Object) this.targetObject.Value != (Object) null)
      this._targetBeObj = this.targetObject.Value.GetComponent<BeAIObject>();
    else
      this._targetBeObj = this.gameObject.GetComponent<BeAIObject>();
  }

  public override TaskStatus OnUpdate()
  {
    if (this.buffID.Value <= 0 || this.buffLayer.Value <= 0 || this._targetBeObj.beUnit.Invalid())
      return TaskStatus.Failure;
    if (this.isAdd)
      Singleton<BuffManager>.instance.AddBuff((IBuffTarget) this._targetBeObj.beUnit, this.buffID.Value, this.buffLayer.Value, originalCreator: (BeUnit) this._targetBeObj.beUnit);
    else
      Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) this._targetBeObj.beUnit, this.buffID.Value, this.buffLayer.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this._targetBeObj = (BeAIObject) null;
  }
}
