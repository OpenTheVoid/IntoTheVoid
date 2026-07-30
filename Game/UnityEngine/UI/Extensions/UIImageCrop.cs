// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIImageCrop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UIImageCrop")]
[ExecuteInEditMode]
[RequireComponent(typeof (RectTransform))]
public class UIImageCrop : MonoBehaviour
{
  private MaskableGraphic mGraphic;
  private Material mat;
  private int XCropProperty;
  private int YCropProperty;
  public float XCrop;
  public float YCrop;

  private void Start() => this.SetMaterial();

  public void SetMaterial()
  {
    this.mGraphic = this.GetComponent<MaskableGraphic>();
    this.XCropProperty = Shader.PropertyToID("_XCrop");
    this.YCropProperty = Shader.PropertyToID("_YCrop");
    if ((Object) this.mGraphic != (Object) null)
    {
      if ((Object) this.mGraphic.material == (Object) null || this.mGraphic.material.name == "Default UI Material")
        this.mGraphic.material = new Material(ShaderLibrary.GetShaderInstance("UI Extensions/UI Image Crop"));
      this.mat = this.mGraphic.material;
    }
    else
      Debug.LogError((object) "Please attach component to a Graphical UI component");
  }

  public void OnValidate()
  {
    this.SetMaterial();
    this.SetXCrop(this.XCrop);
    this.SetYCrop(this.YCrop);
  }

  public void SetXCrop(float xcrop)
  {
    this.XCrop = Mathf.Clamp01(xcrop);
    this.mat.SetFloat(this.XCropProperty, this.XCrop);
  }

  public void SetYCrop(float ycrop)
  {
    this.YCrop = Mathf.Clamp01(ycrop);
    this.mat.SetFloat(this.YCropProperty, this.YCrop);
  }
}
