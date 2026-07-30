// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.EntityHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Entity;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class EntityHelperBase : MonoBehaviour, IEntityHelper
{
  public abstract object InstantiateEntity(object entityAsset);

  public abstract IEntity CreateEntity(
    object entityInstance,
    IEntityGroup entityGroup,
    object userData);

  public abstract void ReleaseEntity(object entityAsset, object entityInstance);
}
