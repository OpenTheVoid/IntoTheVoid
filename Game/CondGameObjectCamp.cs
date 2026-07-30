// Decompiled with JetBrains decompiler
// Type: CondGameObjectCamp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CondGameObjectCamp : ConditionBase
{
  public SharedPGameObject gameObject;
  public SharedPBool isnot;
  public BeUnitCampRelation Camp;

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
    bool flag = BeUnitCampUtility.CheckCampRelation(this.GetOwnerFromUnit(), this.gameObject.Value.TryGetBeUnit(), this.Camp);
    return num != 0 ? !flag : flag;
  }

  public override IConditionComponent Copy()
  {
    CondGameObjectCamp condGameObjectCamp = ReferencePool.Acquire<CondGameObjectCamp>();
    condGameObjectCamp.gameObject = this.gameObject?.Copy();
    condGameObjectCamp.isnot = this.isnot?.Copy();
    condGameObjectCamp.Camp = this.Camp;
    return (IConditionComponent) condGameObjectCamp;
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
