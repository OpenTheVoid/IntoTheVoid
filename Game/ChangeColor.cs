// Decompiled with JetBrains decompiler
// Type: ChangeColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
[ExecuteAlways]
public class ChangeColor : MonoBehaviour
{
  public Transform faceTransform;
  public Vector3 forward;
  public Vector3 left;
  public bool useGlobalColor;
  [ColorUsage(true, true)]
  public Color _ColorLight = Color.white;
  [ColorUsage(true, true)]
  public Color _ColorDark = Color.gray;
  [Range(0.0f, 5f)]
  public float rimWidth;
  [ColorUsage(true, true)]
  public Color _DepthRimColor = Color.gray;
  public ChangeColor.OutputStyles outPutStyles;
  private Material[] _materials;
  private SkinnedMeshRenderer[] smrs;
  private static readonly int FaceDir = Shader.PropertyToID("_FaceDir");
  private static readonly int FaceDirL = Shader.PropertyToID("_FaceDirL");

  private void OnEnable()
  {
    this.smrs = this.transform.GetComponentsInChildren<SkinnedMeshRenderer>();
  }

  private void OnDisable() => this.smrs = (SkinnedMeshRenderer[]) null;

  private void Update()
  {
    if ((bool) (Object) this.faceTransform)
    {
      this.forward = this.faceTransform.up;
      this.left = -this.faceTransform.forward;
    }
    foreach (SkinnedMeshRenderer smr in this.smrs)
    {
      if ((bool) (Object) smr)
      {
        this._materials = smr.sharedMaterials;
        foreach (Material material in this._materials)
          this.UpdateMaterial(material);
      }
    }
  }

  private void UpdateMaterial(Material material)
  {
    if (this.useGlobalColor)
      material.EnableKeyword("_USEGLOBALCOLOR");
    else
      material.DisableKeyword("_USEGLOBALCOLOR");
    this.SetKeywords(material, this.outPutStyles);
    this.SetMaterialProperties(material);
    this.SetOutlinePass(material, this.outPutStyles);
  }

  private void SetKeywords(Material material, ChangeColor.OutputStyles style)
  {
    switch (style)
    {
      case ChangeColor.OutputStyles.Color:
        material.DisableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_RIMLIGHTREVERSE");
        material.DisableKeyword("_MODE_SHADOWONLY");
        material.DisableKeyword("_MODE_TOONCOLOR");
        material.EnableKeyword("_MODE_COLOR");
        break;
      case ChangeColor.OutputStyles.OutlineOnly:
        material.EnableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_COLOR");
        material.DisableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_RIMLIGHTREVERSE");
        material.DisableKeyword("_MODE_SHADOWONLY");
        material.DisableKeyword("_MODE_TOONCOLOR");
        break;
      case ChangeColor.OutputStyles.DiffuseOnly:
        material.EnableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_COLOR");
        material.DisableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_RIMLIGHTREVERSE");
        material.DisableKeyword("_MODE_SHADOWONLY");
        material.DisableKeyword("_MODE_TOONCOLOR");
        break;
      case ChangeColor.OutputStyles.Rimlight:
        material.EnableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_COLOR");
        material.DisableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_RIMLIGHTREVERSE");
        material.DisableKeyword("_MODE_SHADOWONLY");
        material.DisableKeyword("_MODE_TOONCOLOR");
        break;
      case ChangeColor.OutputStyles.RimlightReverse:
        material.EnableKeyword("_MODE_RIMLIGHTREVERSE");
        material.DisableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_COLOR");
        material.DisableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_SHADOWONLY");
        material.DisableKeyword("_MODE_TOONCOLOR");
        break;
      case ChangeColor.OutputStyles.ShadowOnly:
        material.EnableKeyword("_MODE_SHADOWONLY");
        material.DisableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_COLOR");
        material.DisableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_RIMLIGHTREVERSE");
        material.DisableKeyword("_MODE_TOONCOLOR");
        break;
      case ChangeColor.OutputStyles.ToonColor:
        material.EnableKeyword("_MODE_TOONCOLOR");
        material.DisableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_COLOR");
        material.DisableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_RIMLIGHTREVERSE");
        material.DisableKeyword("_MODE_SHADOWONLY");
        break;
      case ChangeColor.OutputStyles.ToonWithShadow:
        material.EnableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_COLOR");
        material.DisableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_RIMLIGHTREVERSE");
        material.DisableKeyword("_MODE_SHADOWONLY");
        material.DisableKeyword("_MODE_TOONCOLOR");
        break;
      default:
        material.DisableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_COLOR");
        material.DisableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_RIMLIGHTREVERSE");
        material.DisableKeyword("_MODE_SHADOWONLY");
        material.DisableKeyword("_MODE_TOONCOLOR");
        break;
    }
  }

  private void SetOutlinePass(Material material, ChangeColor.OutputStyles style)
  {
    if (style == ChangeColor.OutputStyles.OutlineOnly || style == ChangeColor.OutputStyles.None)
      material.SetShaderPassEnabled("Outline", true);
    else
      material.SetShaderPassEnabled("Outline", false);
  }

  private void SetMaterialProperties(Material material)
  {
    material.SetColor("DepthRimColor", this._DepthRimColor);
    material.SetFloat("_RimWidth", this.rimWidth);
    material.SetColor("_HColor", this._ColorLight);
    material.SetColor("_SColor", this._ColorDark);
    if (!(bool) (Object) this.faceTransform)
      return;
    material.SetVector(ChangeColor.FaceDir, new Vector4(this.forward.x, this.forward.y, this.forward.z, 0.0f));
    material.SetVector(ChangeColor.FaceDirL, new Vector4(this.left.x, this.left.y, this.left.z, 0.0f));
  }

  private void ResetMaterial(Material material)
  {
    this.SetKeywords(material, ChangeColor.OutputStyles.None);
    this.SetMaterialProperties(material);
    this.SetOutlinePass(material, ChangeColor.OutputStyles.None);
  }

  public enum OutputStyles
  {
    None,
    Color,
    OutlineOnly,
    DiffuseOnly,
    Rimlight,
    RimlightReverse,
    ShadowOnly,
    ToonColor,
    ToonWithShadow,
  }
}
