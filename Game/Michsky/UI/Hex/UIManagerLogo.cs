// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIManagerLogo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[ExecuteInEditMode]
[DisallowMultipleComponent]
[AddComponentMenu("Hex UI/UI Manager/UI Manager Logo")]
public class UIManagerLogo : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private UIManager UIManagerAsset;
  private Image objImage;
  [Header("Settings")]
  [SerializeField]
  private UIManagerLogo.LogoType logoType = UIManagerLogo.LogoType.GameLogo;

  private void Awake()
  {
    this.enabled = true;
    if ((Object) this.UIManagerAsset == (Object) null)
      this.UIManagerAsset = UnityEngine.Resources.Load<UIManager>("Hex UI Manager");
    if ((Object) this.objImage == (Object) null)
      this.objImage = this.GetComponent<Image>();
    if (this.UIManagerAsset.enableDynamicUpdate)
      return;
    this.UpdateImage();
    this.enabled = false;
  }

  private void Update()
  {
    if ((Object) this.UIManagerAsset == (Object) null || !this.UIManagerAsset.enableDynamicUpdate)
      return;
    this.UpdateImage();
  }

  private void UpdateImage()
  {
    if ((Object) this.objImage == (Object) null)
      return;
    if (this.logoType == UIManagerLogo.LogoType.GameIcon)
      this.objImage.sprite = this.UIManagerAsset.gameIcon;
    else if (this.logoType == UIManagerLogo.LogoType.GameLogo)
    {
      this.objImage.sprite = this.UIManagerAsset.gameLogo;
    }
    else
    {
      if (this.logoType != UIManagerLogo.LogoType.BrandLogo)
        return;
      this.objImage.sprite = this.UIManagerAsset.brandLogo;
    }
  }

  public enum LogoType
  {
    GameIcon,
    GameLogo,
    BrandLogo,
  }
}
