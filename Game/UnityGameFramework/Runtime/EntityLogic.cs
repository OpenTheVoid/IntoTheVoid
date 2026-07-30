// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.EntityLogic
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class EntityLogic : MonoBehaviour
{
  private bool m_Available;
  private bool m_Visible;
  private Entity m_Entity;
  private Transform m_CachedTransform;
  private Transform m_OriginalTransform;

  public Entity Entity => this.m_Entity;

  public string Name
  {
    get => this.gameObject.name;
    set => this.gameObject.name = value;
  }

  public bool Available => this.m_Available;

  public bool Visible
  {
    get => this.m_Available && this.m_Visible;
    set
    {
      if (!this.m_Available || this.m_Visible == value)
        return;
      this.m_Visible = value;
      this.InternalSetVisible(value);
    }
  }

  public Transform CachedTransform => this.m_CachedTransform;

  protected internal virtual void OnInit(object userData)
  {
    if ((Object) this.m_CachedTransform == (Object) null)
      this.m_CachedTransform = this.transform;
    this.m_Entity = this.GetComponent<Entity>();
    this.m_OriginalTransform = this.CachedTransform.parent;
  }

  protected internal virtual void OnRecycle()
  {
  }

  protected internal virtual void OnPreLoad(object userData)
  {
    this.m_Available = true;
    this.Visible = false;
    this.InternalSetVisible(false);
  }

  protected internal virtual void OnShow(object userData)
  {
    this.m_Available = true;
    this.Visible = true;
  }

  protected internal virtual void OnShowNextFrame(object userData)
  {
  }

  protected internal virtual void OnHide(bool isShutdown, object userData)
  {
    this.Visible = false;
    this.m_Available = false;
  }

  protected internal virtual void OnAttached(
    EntityLogic childEntity,
    Transform parentTransform,
    object userData)
  {
  }

  protected internal virtual void OnDetached(EntityLogic childEntity, object userData)
  {
  }

  protected internal virtual void OnAttachTo(
    EntityLogic parentEntity,
    Transform parentTransform,
    object userData)
  {
    this.CachedTransform.SetParent(parentTransform);
  }

  protected internal virtual void OnDetachFrom(EntityLogic parentEntity, object userData)
  {
    this.CachedTransform.SetParent(this.m_OriginalTransform);
  }

  protected internal virtual void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
  }

  protected virtual void InternalSetVisible(bool visible) => this.gameObject?.SetActive(visible);

  public virtual void OnBeforeDestroy()
  {
  }

  protected void HideAllChildEntity()
  {
    Entity[] componentsInChildren = this.GetComponentsInChildren<Entity>(true);
    if (componentsInChildren == null || componentsInChildren.Length == 0)
      return;
    EntityComponent component = GameEntry.GetComponent<EntityComponent>();
    if (!((Object) component != (Object) null))
      return;
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      if ((Object) componentsInChildren[index] != (Object) this && componentsInChildren[index].Id != 0)
        component.HideEntity(componentsInChildren[index].Id);
    }
  }

  protected virtual void OnDestroy()
  {
  }
}
