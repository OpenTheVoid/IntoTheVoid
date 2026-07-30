// Decompiled with JetBrains decompiler
// Type: PixelCrushers.TriggerEvent
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class TriggerEvent : TagMaskEvent
{
  [SerializeField]
  private GameObjectUnityEvent m_onTriggerEnter = new GameObjectUnityEvent();
  [SerializeField]
  private GameObjectUnityEvent m_onTriggerExit = new GameObjectUnityEvent();

  public GameObjectUnityEvent onTriggerEnter
  {
    get => this.m_onTriggerEnter;
    set => this.m_onTriggerEnter = value;
  }

  public GameObjectUnityEvent onTriggerExit
  {
    get => this.m_onTriggerExit;
    set => this.m_onTriggerExit = value;
  }

  protected virtual void OnTriggerEnter(Collider other)
  {
    if (!this.IsInTagMask(other.tag))
      return;
    this.onTriggerEnter.Invoke(other.gameObject);
  }

  protected virtual void OnTriggerExit(Collider other)
  {
    if (!this.IsInTagMask(other.tag))
      return;
    this.onTriggerExit.Invoke(other.gameObject);
  }
}
