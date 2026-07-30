// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.UIFormLogic
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class UIFormLogic : MonoBehaviour
{
  private bool m_Available;
  private bool m_Visible;
  private UIForm m_UIForm;
  private Transform m_CachedTransform;
  private int m_OriginalLayer;

  public UIForm UIForm => this.m_UIForm;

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
    this.m_UIForm = this.GetComponent<UIForm>();
    this.m_OriginalLayer = this.gameObject.layer;
  }

  protected internal virtual void OnRecycle()
  {
  }

  protected internal virtual void OnOpen(object userData)
  {
    this.m_Available = true;
    this.Visible = true;
  }

  protected internal virtual void OnClose(bool isShutdown, object userData)
  {
    this.gameObject.SetLayerRecursively(this.m_OriginalLayer);
    this.Visible = false;
    this.m_Available = false;
  }

  protected internal virtual void OnPause() => this.Visible = false;

  protected internal virtual void OnResume() => this.Visible = true;

  protected internal virtual void OnCover()
  {
  }

  protected internal virtual void OnReveal()
  {
  }

  protected internal virtual void OnRefocus(object userData)
  {
  }

  protected internal virtual void OnUpdate(float elapseSeconds, float realElapseSeconds)
  {
  }

  protected internal virtual void OnDepthChanged(int uiGroupDepth, int depthInUIGroup)
  {
  }

  protected virtual void InternalSetVisible(bool visible) => this.gameObject.SetActive(visible);
}
