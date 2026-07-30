// Decompiled with JetBrains decompiler
// Type: ImageLoadComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Image))]
public class ImageLoadComponent : MonoBehaviour
{
  public string iconName;
  private Image loadImage;

  private void Awake() => this.loadImage = this.LoadImage();

  private void OnEnable()
  {
    if (!((Object) this.loadImage == (Object) null) && !((Object) this.loadImage.sprite == (Object) null))
      return;
    this.loadImage = this.LoadImage();
  }

  public Image LoadImage()
  {
    Image component = this.GetComponent<Image>();
    if ((bool) (Object) component)
    {
      if (!string.IsNullOrEmpty(this.iconName))
        UGUITool.SetImageSprite(component, this.iconName);
    }
    else
      Debug.LogError((object) " Dont have Image!!!");
    return component;
  }

  private void OnDestroy()
  {
    if (!((Object) this.loadImage != (Object) null) || !((Object) this.loadImage.sprite == (Object) null))
      return;
    GameEntry.Resource.UnloadAsset((object) this.loadImage.sprite);
  }
}
