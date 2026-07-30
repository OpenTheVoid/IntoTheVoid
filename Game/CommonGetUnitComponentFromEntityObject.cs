// Decompiled with JetBrains decompiler
// Type: CommonGetUnitComponentFromEntityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetUnitComponentFromEntityObject : CommonComponentBase
{
  public SharedPGameObject BeGameObject;
  public SharedPBeUnit R_BeUnitID;

  public override void EditorInit()
  {
    this.BeGameObject = SharedPGameObject.Acquire();
    this.R_BeUnitID = SharedPBeUnit.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeGameObject?.SafeSetReferenceID(uid);
    this.R_BeUnitID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetUnitComponentFromEntityObject fromEntityObject = ReferencePool.Acquire<CommonGetUnitComponentFromEntityObject>();
    fromEntityObject.BeGameObject = this.BeGameObject?.Copy();
    fromEntityObject.R_BeUnitID = this.R_BeUnitID?.Copy();
    return (IComponent) fromEntityObject;
  }

  public override void Clear()
  {
    SharedPGameObject beGameObject = this.BeGameObject;
    if (beGameObject != null)
      ((IReference) beGameObject).Release();
    SharedPBeUnit rBeUnitId = this.R_BeUnitID;
    if (rBeUnitId == null)
      return;
    ((IReference) rBeUnitId).Release();
  }

  public override bool OnEnter()
  {
    this.R_BeUnitID.SetValue((BeUnit) null);
    if (this.BeGameObject != null && (Object) this.BeGameObject.Value != (Object) null)
    {
      BeUnit originalCreator = this.BeGameObject.Value.TryGetBeUnit().OriginalCreator;
      if (originalCreator != null)
      {
        this.R_BeUnitID.SetValue(originalCreator);
        return base.OnEnter();
      }
      LogManager.LogError("@策划 【通用获取指定实体Obj所属单位】传入的gameobj实体找不到创建者,请查看配置! " + this.OwnerExcelID.ToString());
      return false;
    }
    LogManager.LogError("@策划 【通用获取指定实体Obj所属单位】传入的gameobj为null,请查看配置! " + this.OwnerExcelID.ToString());
    return false;
  }
}
