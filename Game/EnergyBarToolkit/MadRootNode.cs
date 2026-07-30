// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadRootNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
public class MadRootNode : MadNode
{
  public MadRootNode.ResizeMode resizeMode = MadRootNode.ResizeMode.FixedSize;
  public int manualHeight = 720;
  public int minimumHeight = 320;
  public int maximumHeight = 1536 /*0x0600*/;

  public float pixelSize
  {
    get
    {
      return this.resizeMode == MadRootNode.ResizeMode.FixedSize ? (float) Screen.height / (float) this.manualHeight : 0.5f;
    }
  }

  public float screenHeight
  {
    get
    {
      switch (this.resizeMode)
      {
        case MadRootNode.ResizeMode.PixelPerfect:
          return (float) MadScreen.height;
        case MadRootNode.ResizeMode.FixedSize:
          return (float) this.manualHeight;
        default:
          Debug.Log((object) ("Unknown resize mode: " + this.resizeMode.ToString()));
          return 128f;
      }
    }
  }

  public float screenWidth
  {
    get
    {
      int width = MadScreen.width;
      int height = MadScreen.height;
      switch (this.resizeMode)
      {
        case MadRootNode.ResizeMode.PixelPerfect:
          return (float) width;
        case MadRootNode.ResizeMode.FixedSize:
          return (float) this.manualHeight * ((float) width / (float) height);
        default:
          Debug.Log((object) ("Unknown resize mode: " + this.resizeMode.ToString()));
          return 128f;
      }
    }
  }

  private void OnEnable() => this.UpdateScale();

  private void Start() => this.UpdateScale();

  private void Update() => this.UpdateScale();

  private void UpdateScale()
  {
    float scale;
    switch (this.resizeMode)
    {
      case MadRootNode.ResizeMode.PixelPerfect:
        scale = (float) (1.0 / (double) Mathf.Clamp(this.screenHeight, (float) this.minimumHeight, (float) this.maximumHeight) * 2.0);
        break;
      case MadRootNode.ResizeMode.FixedSize:
        scale = (float) (1.0 / (double) this.manualHeight * 2.0);
        break;
      default:
        Debug.LogError((object) ("Unknown option: " + this.resizeMode.ToString()));
        scale = (float) (1.0 / (double) this.manualHeight * 2.0);
        break;
    }
    MadTransform.SetLocalScale(this.transform, scale);
  }

  public Vector3 ScreenToLocal(Vector3 v)
  {
    return new Vector3(v.x / this.transform.localScale.x, v.y / this.transform.localScale.y, v.z);
  }

  public Vector3 ScreenGlobal(float x, float y)
  {
    x = (float) ((double) x * 2.0 - 1.0);
    y = (float) ((double) y * 2.0 - 1.0);
    float num = this.screenWidth / this.screenHeight;
    return this.transform.position + new Vector3(x * num, y, this.transform.position.z);
  }

  public enum ResizeMode
  {
    PixelPerfect,
    FixedSize,
  }
}
