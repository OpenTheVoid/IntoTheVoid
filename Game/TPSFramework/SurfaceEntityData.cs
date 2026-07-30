// Decompiled with JetBrains decompiler
// Type: TPSFramework.SurfaceEntityData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class SurfaceEntityData : DataBase, IReference
{
  public CreateSurfaceSuccessCallback OnShowEntity { get; private set; }

  public SurfaceObject BeObject { get; set; }

  public void Init(int entityId, CreateSurfaceSuccessCallback loadAssetCallbacks = null)
  {
    this.id = entityId;
    this.OnShowEntity = loadAssetCallbacks;
  }

  public void OnRecycle()
  {
    if ((Object) this.BeObject != (Object) null)
      EntityExtension.HideSurface((BaseObject) this.BeObject);
    this.BeObject = (SurfaceObject) null;
  }

  public void Clear()
  {
    this.OnShowEntity = (CreateSurfaceSuccessCallback) null;
    this.OnRecycle();
    this.BeObject = (SurfaceObject) null;
  }

  public static SurfaceEntityData Acquire() => ReferencePool.Acquire<SurfaceEntityData>();
}
