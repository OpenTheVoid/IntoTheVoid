// Decompiled with JetBrains decompiler
// Type: SetCameraQuality
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
[RequireComponent(typeof (Camera))]
public class SetCameraQuality : MonoBehaviour
{
  private UniversalAdditionalCameraData universal;
  private Camera camera;

  private void Awake() => this.camera = this.GetComponent<Camera>();

  private void OnEnable()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<AntiAliasingType>("SetAntiAliasing", new Action<AntiAliasingType>(this.AAChangeEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<GraphicsQualityType>("SetSceneLevel", new Action<GraphicsQualityType>(this.QualityChangeEvent));
    this.SetQuality();
  }

  private void QualityChangeEvent(GraphicsQualityType graphicsQualityType) => this.SetQuality();

  private void AAChangeEvent(AntiAliasingType antiAliasingType) => this.SetQuality();

  private void SetQuality()
  {
    if (!(bool) (UnityEngine.Object) this.camera)
      return;
    Singleton<QualityManager>.instance.SetDynamicCameraDataByQuality(this.camera);
  }

  private void OnDisable()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<AntiAliasingType>("SetAntiAliasing", new Action<AntiAliasingType>(this.AAChangeEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GraphicsQualityType>("SetSceneLevel", new Action<GraphicsQualityType>(this.QualityChangeEvent));
  }
}
