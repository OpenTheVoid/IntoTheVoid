// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.GraphicsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Michsky.UI.Hex;

public class GraphicsManager : MonoBehaviour
{
  public static GraphicsManager instance;
  [SerializeField]
  private HexDropdown resolutionDropdown;
  [SerializeField]
  private bool initializeResolutions = true;
  private Resolution[] resolutions;

  private void Awake()
  {
    GraphicsManager.instance = this;
    if (!this.initializeResolutions || !((Object) this.resolutionDropdown != (Object) null))
      return;
    this.InitializeResolutions();
  }

  public void InitializeResolutions()
  {
    this.resolutions = Screen.resolutions;
    this.resolutionDropdown.items.Clear();
    int num = 0;
    for (int index1 = 0; index1 < this.resolutions.Length; ++index1)
    {
      int index = index1;
      this.resolutionDropdown.CreateNewItem($"{this.resolutions[index1].width.ToString()}x{this.resolutions[index1].height.ToString()}", false);
      this.resolutionDropdown.items[index1].onItemSelection.AddListener((UnityAction) (() => this.SetResolution(index)));
      int refreshRate1 = this.resolutions[index1].refreshRate;
      Resolution currentResolution = Screen.currentResolution;
      int refreshRate2 = currentResolution.refreshRate;
      if (refreshRate1 != refreshRate2)
        this.resolutionDropdown.items[index1].isInvisible = true;
      int width1 = this.resolutions[index1].width;
      currentResolution = Screen.currentResolution;
      int width2 = currentResolution.width;
      if (width1 == width2)
      {
        int height1 = this.resolutions[index1].height;
        currentResolution = Screen.currentResolution;
        int height2 = currentResolution.height;
        if (height1 == height2)
        {
          int refreshRate3 = this.resolutions[index1].refreshRate;
          currentResolution = Screen.currentResolution;
          int refreshRate4 = currentResolution.refreshRate;
          if (refreshRate3 == refreshRate4)
            num = index;
        }
      }
    }
    this.resolutionDropdown.selectedItemIndex = num;
    this.resolutionDropdown.Initialize();
  }

  public void SetResolution(int resolutionIndex)
  {
    Screen.SetResolution(this.resolutions[resolutionIndex].width, this.resolutions[resolutionIndex].height, Screen.fullScreen);
  }

  public void SetVSync(bool value)
  {
    if (value)
      QualitySettings.vSyncCount = 2;
    else
      QualitySettings.vSyncCount = 0;
  }

  public void SetFrameRate(int value) => Application.targetFrameRate = value;

  public void SetWindowFullscreen()
  {
    Screen.fullScreen = true;
    Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
  }

  public void SetWindowBorderless() => Screen.fullScreenMode = FullScreenMode.FullScreenWindow;

  public void SetWindowWindowed()
  {
    Screen.fullScreen = false;
    Screen.fullScreenMode = FullScreenMode.Windowed;
  }

  public void SetTextureQuality(GraphicsManager.TextureOption option)
  {
    switch (option)
    {
      case GraphicsManager.TextureOption.FullRes:
        QualitySettings.masterTextureLimit = 0;
        break;
      case GraphicsManager.TextureOption.HalfRes:
        QualitySettings.masterTextureLimit = 1;
        break;
      case GraphicsManager.TextureOption.QuarterRes:
        QualitySettings.masterTextureLimit = 2;
        break;
      case GraphicsManager.TextureOption.EighthResh:
        QualitySettings.masterTextureLimit = 3;
        break;
    }
  }

  public void SetTextureQuality(int index)
  {
    switch (index)
    {
      case 0:
        this.SetTextureQuality(GraphicsManager.TextureOption.FullRes);
        break;
      case 1:
        this.SetTextureQuality(GraphicsManager.TextureOption.HalfRes);
        break;
      case 2:
        this.SetTextureQuality(GraphicsManager.TextureOption.QuarterRes);
        break;
      case 3:
        this.SetTextureQuality(GraphicsManager.TextureOption.EighthResh);
        break;
    }
  }

  public void SetAnisotropicFiltering(GraphicsManager.AnisotropicOption option)
  {
    switch (option)
    {
      case GraphicsManager.AnisotropicOption.None:
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
        break;
      case GraphicsManager.AnisotropicOption.PerTexture:
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
        break;
      case GraphicsManager.AnisotropicOption.ForcedOn:
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
        break;
    }
  }

  public void SetAnisotropicFiltering(int index)
  {
    switch (index)
    {
      case 0:
        this.SetAnisotropicFiltering(GraphicsManager.AnisotropicOption.None);
        break;
      case 1:
        this.SetAnisotropicFiltering(GraphicsManager.AnisotropicOption.PerTexture);
        break;
      case 2:
        this.SetAnisotropicFiltering(GraphicsManager.AnisotropicOption.ForcedOn);
        break;
    }
  }

  public enum TextureOption
  {
    FullRes,
    HalfRes,
    QuarterRes,
    EighthResh,
  }

  public enum AnisotropicOption
  {
    None,
    PerTexture,
    ForcedOn,
  }
}
