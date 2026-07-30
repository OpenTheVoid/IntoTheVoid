// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultEntityHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Entity;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultEntityHelper : EntityHelperBase
{
  private ResourceComponent m_ResourceComponent;

  public override object InstantiateEntity(object entityAsset)
  {
    return (object) Object.Instantiate((Object) entityAsset);
  }

  public override IEntity CreateEntity(
    object entityInstance,
    IEntityGroup entityGroup,
    object userData)
  {
    GameObject gameObject = entityInstance as GameObject;
    if ((Object) gameObject == (Object) null)
    {
      Log.Error("Entity instance is invalid. name=" + entityGroup?.Name);
      return (IEntity) null;
    }
    gameObject.transform.SetParent(((Component) entityGroup.Helper).transform);
    return (IEntity) gameObject.SafeAddComponent<UnityGameFramework.Runtime.Entity>();
  }

  public override void ReleaseEntity(object entityAsset, object entityInstance)
  {
    this.m_ResourceComponent.UnloadAsset(entityAsset);
    if (entityInstance != null)
    {
      GameObject gameObject = entityInstance as GameObject;
      if ((Object) gameObject != (Object) null)
        gameObject.GetComponent<UnityGameFramework.Runtime.Entity>()?.OnBeforeDestroy();
    }
    Object.Destroy((Object) entityInstance);
  }

  private void Start()
  {
    this.m_ResourceComponent = GameEntry.GetComponent<ResourceComponent>();
    if (!((Object) this.m_ResourceComponent == (Object) null))
      return;
    Log.Fatal("Resource component is invalid.");
  }
}
