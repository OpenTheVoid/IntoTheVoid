// Decompiled with JetBrains decompiler
// Type: PixelCrushers.CollisionEvent
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class CollisionEvent : TagMaskEvent
{
  [SerializeField]
  private GameObjectUnityEvent m_onCollisionEnter = new GameObjectUnityEvent();
  [SerializeField]
  private GameObjectUnityEvent m_onCollisionExit = new GameObjectUnityEvent();

  public GameObjectUnityEvent onCollisionEnter
  {
    get => this.m_onCollisionEnter;
    set => this.m_onCollisionEnter = value;
  }

  public GameObjectUnityEvent onCollisionExit
  {
    get => this.m_onCollisionExit;
    set => this.m_onCollisionExit = value;
  }

  protected virtual void OnCollisionEnter(Collision collision)
  {
    if (!this.IsInTagMask(collision.gameObject.tag))
      return;
    this.onCollisionEnter.Invoke(collision.gameObject);
  }

  protected virtual void OnCollisionExit(Collision collision)
  {
    if (!this.IsInTagMask(collision.gameObject.tag))
      return;
    this.onCollisionExit.Invoke(collision.gameObject);
  }
}
