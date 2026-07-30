// Decompiled with JetBrains decompiler
// Type: ObjectLayerCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ObjectLayerCond : ConditionBase
{
  public SharedPGameObject gameObject;
  public SharedPBool isnot;
  public LayerMask layers;

  public override void EditorInit()
  {
    this.gameObject = SharedPGameObject.Acquire();
    this.isnot = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.gameObject?.SafeSetReferenceID(uid);
    this.isnot?.SafeSetReferenceID(uid);
  }

  public override bool OnCondition()
  {
    if (this.gameObject == null || (Object) this.gameObject.Value == (Object) null)
      return false;
    SharedPBool isnot = this.isnot;
    int num = isnot != null ? (isnot.Value ? 1 : 0) : 0;
    bool flag = ((int) this.layers & 1 << this.gameObject.Value.layer) > 0;
    return num != 0 ? !flag : flag;
  }

  public override IConditionComponent Copy()
  {
    ObjectLayerCond objectLayerCond = ReferencePool.Acquire<ObjectLayerCond>();
    objectLayerCond.gameObject = this.gameObject?.Copy();
    objectLayerCond.isnot = this.isnot?.Copy();
    objectLayerCond.layers = this.layers;
    return (IConditionComponent) objectLayerCond;
  }

  public override void Clear()
  {
    SharedPGameObject gameObject = this.gameObject;
    if (gameObject != null)
      ((IReference) gameObject).Release();
    SharedPBool isnot = this.isnot;
    if (isnot == null)
      return;
    ((IReference) isnot).Release();
  }
}
