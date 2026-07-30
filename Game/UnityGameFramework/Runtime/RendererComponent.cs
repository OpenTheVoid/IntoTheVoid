// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.RendererComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/RendererComponent")]
public class RendererComponent : GameFrameworkComponent
{
  [SerializeField]
  private PostProcessData m_postProcessData;

  public PostProcessData postProcessData => this.m_postProcessData;

  protected override void Awake()
  {
    base.Awake();
    if (!((Object) this.m_postProcessData == (Object) null))
      return;
    LogManager.LogError("[RenderComponent 后处理引用丢失]");
  }
}
