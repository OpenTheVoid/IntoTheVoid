// Decompiled with JetBrains decompiler
// Type: TextureQualityController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class TextureQualityController : MonoBehaviour
{
  public bool uiCamera;

  private void Start()
  {
    Camera.onPreCull += new Camera.CameraCallback(this.OnCameraPreCull);
    Camera.onPreRender += new Camera.CameraCallback(this.onPreRender);
    Camera.onPostRender += new Camera.CameraCallback(this.OnCameraPostRender);
  }

  private void OnDestroy()
  {
    Camera.onPreRender -= new Camera.CameraCallback(this.onPreRender);
    Camera.onPreCull -= new Camera.CameraCallback(this.OnCameraPreCull);
    Camera.onPostRender -= new Camera.CameraCallback(this.OnCameraPostRender);
  }

  private void OnCameraPreCull(Camera cam)
  {
    if (this.uiCamera)
      QualitySettings.masterTextureLimit = 0;
    else
      QualitySettings.masterTextureLimit = QualityManager.MasterTextureLimit;
  }

  private void onPreRender(Camera cam)
  {
    if (this.uiCamera)
      QualitySettings.masterTextureLimit = 0;
    else
      QualitySettings.masterTextureLimit = QualityManager.MasterTextureLimit;
  }

  private void OnCameraPostRender(Camera cam)
  {
  }
}
