// Decompiled with JetBrains decompiler
// Type: BF_RainActivator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class BF_RainActivator : MonoBehaviour
{
  public Material skyboxDefault;
  public Material skyboxRain;
  private Color fogDefault;
  public Color fogRain;
  private Color equatorColorDefault;
  public Color equatorColorRain;

  private void Awake()
  {
    this.fogDefault = RenderSettings.fogColor;
    this.equatorColorDefault = RenderSettings.ambientEquatorColor;
  }

  private void OnEnable() => this.EnableRain();

  private void OnDisable() => this.DisableRain();

  private void OnDestroy() => this.DisableRain();

  private void EnableRain()
  {
    RenderSettings.fogColor = this.fogRain;
    RenderSettings.skybox = this.skyboxRain;
    RenderSettings.ambientEquatorColor = this.equatorColorRain;
  }

  private void DisableRain()
  {
    RenderSettings.fogColor = this.fogDefault;
    RenderSettings.skybox = this.skyboxDefault;
    RenderSettings.ambientEquatorColor = this.equatorColorDefault;
  }
}
