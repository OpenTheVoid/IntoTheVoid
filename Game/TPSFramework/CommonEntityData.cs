// Decompiled with JetBrains decompiler
// Type: TPSFramework.CommonEntityData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class CommonEntityData : DataBase, IReference
{
  public CreateBeObjectSuccessCallback OnShowEntity { get; private set; }

  public CommonEntityObject BeObject { get; set; }

  public void Init(int entityId, CreateBeObjectSuccessCallback loadAssetCallbacks = null)
  {
    this.id = entityId;
    this.OnShowEntity = loadAssetCallbacks;
  }

  public void OnRecycle()
  {
    if ((Object) this.BeObject != (Object) null)
      EntityExtension.HideCommonEntity((BaseObject) this.BeObject);
    else
      EntityExtension.HideEntityWithLoading(this.Id);
    this.BeObject = (CommonEntityObject) null;
  }

  public virtual void Clear() => this.OnShowEntity = (CreateBeObjectSuccessCallback) null;

  public static CommonEntityData Acquire() => ReferencePool.Acquire<CommonEntityData>();

  public static T Acquire<T>() where T : CommonEntityData, new() => ReferencePool.Acquire<T>();
}
