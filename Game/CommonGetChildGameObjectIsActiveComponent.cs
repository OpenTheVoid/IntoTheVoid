// Decompiled with JetBrains decompiler
// Type: CommonGetChildGameObjectIsActiveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetChildGameObjectIsActiveComponent : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public SharedPString GameObjectName;
  public SharedPBool IsActive;

  public override void EditorInit()
  {
    this.TargetBeUnit = SharedPBeUnit.Acquire();
    this.GameObjectName = SharedPString.Acquire();
    this.IsActive = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.GameObjectName?.SafeSetReferenceID(uid);
    this.IsActive?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetChildGameObjectIsActiveComponent isActiveComponent = ReferencePool.Acquire<CommonGetChildGameObjectIsActiveComponent>();
    isActiveComponent.TargetBeUnit = this.TargetBeUnit?.Copy();
    isActiveComponent.GameObjectName = this.GameObjectName?.Copy();
    isActiveComponent.IsActive = this.IsActive?.Copy();
    return (IComponent) isActiveComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPString gameObjectName = this.GameObjectName;
    if (gameObjectName != null)
      ((IReference) gameObjectName).Release();
    SharedPBool isActive = this.IsActive;
    if (isActive == null)
      return;
    ((IReference) isActive).Release();
  }

  public override bool OnEnter()
  {
    if (this.TargetBeUnit == null)
    {
      LogManager.LogError($"[获取子物体是否隐藏]组件 id:{this.OwnerExcelID} 目标不存在!!");
      return false;
    }
    if (this.TargetBeUnit.Value != null)
    {
      int num = (Object) this.TargetBeUnit.Value.beObject == (Object) null ? 1 : 0;
    }
    BeObject beObject = this.TargetBeUnit?.Value?.beObject;
    if ((Object) beObject == (Object) null)
      return false;
    string pointName = this.GameObjectName?.Value ?? "";
    this.IsActive.Value = beObject.GetPointObjByName(pointName).ObjIsActive();
    return true;
  }

  public override bool OnExit() => true;
}
