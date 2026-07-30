// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.ComponentBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[AddComponentMenu("")]
[ExecuteInEditMode]
public abstract class ComponentBase : MonoBehaviour
{
  [NonSerialized]
  private bool isReady;
  [NonSerialized]
  private bool isDestroyed;

  public bool IsInitialized => this.isReady;

  public bool IsDestroyed => this.isDestroyed;

  protected abstract void OnInitComponent();

  protected abstract void OnDestroyComponent();

  protected abstract void OnEnableComponent();

  protected abstract void OnDisableComponent();

  public bool CanBeUsed(bool checkActive = true)
  {
    if (this.isDestroyed)
      return false;
    if (!this.isReady)
    {
      this.isReady = true;
      this.OnInitComponent();
    }
    return !checkActive || this.gameObject.activeSelf;
  }

  public void Init()
  {
    if (this.isReady)
      return;
    this.isReady = true;
    this.OnInitComponent();
  }

  public void ForceInit()
  {
    this.isReady = true;
    this.OnInitComponent();
  }

  private void OnEnable()
  {
    this.Init();
    this.OnEnableComponent();
  }

  private void OnDisable() => this.OnDisableComponent();

  private void OnDestroy()
  {
    this.isDestroyed = true;
    this.isReady = false;
    this.OnDestroyComponent();
  }
}
