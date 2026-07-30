// Decompiled with JetBrains decompiler
// Type: CommonGetUnitComponentFromObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Game;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetUnitComponentFromObject : CommonComponentBase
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
    CommonGetUnitComponentFromObject componentFromObject = ReferencePool.Acquire<CommonGetUnitComponentFromObject>();
    componentFromObject.BeGameObject = this.BeGameObject?.Copy();
    componentFromObject.R_BeUnitID = this.R_BeUnitID?.Copy();
    return (IComponent) componentFromObject;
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
    GameObject gameObject = this.BeGameObject?.Value;
    if (gameObject == null)
    {
      LogManager.LogError($"@策划 【通用获取指定伤害框Obj所属单位】传入的GameObject为null，请查看配置！OwnerExcelID: {this.OwnerExcelID}");
      return false;
    }
    HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(gameObject);
    if ((Object) cachedComponent == (Object) null)
      return true;
    this.R_BeUnitID.SetValue(cachedComponent.TryGetOwnerBeObject()?.beUnit);
    return base.OnEnter();
  }
}
