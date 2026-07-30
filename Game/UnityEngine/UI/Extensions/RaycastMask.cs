// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.RaycastMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform))]
[RequireComponent(typeof (Image))]
[AddComponentMenu("UI/Extensions/Raycast Mask")]
public class RaycastMask : MonoBehaviour, ICanvasRaycastFilter
{
  private Image _image;
  private Sprite _sprite;

  private void Start() => this._image = this.GetComponent<Image>();

  public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
  {
    this._sprite = this._image.sprite;
    RectTransform transform = (RectTransform) this.transform;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform) this.transform, sp, eventCamera, out localPoint);
    Vector2 vector2 = new Vector2(localPoint.x + transform.pivot.x * transform.rect.width, localPoint.y + transform.pivot.y * transform.rect.height);
    Rect textureRect = this._sprite.textureRect;
    Rect rect = transform.rect;
    int x;
    int y;
    switch (this._image.type)
    {
      case Image.Type.Sliced:
        Vector4 border = this._sprite.border;
        x = (double) vector2.x >= (double) border.x ? ((double) vector2.x <= (double) rect.width - (double) border.z ? Mathf.FloorToInt((float) ((double) textureRect.x + (double) border.x + ((double) vector2.x - (double) border.x) / ((double) rect.width - (double) border.x - (double) border.z) * ((double) textureRect.width - (double) border.x - (double) border.z))) : Mathf.FloorToInt((float) ((double) textureRect.x + (double) textureRect.width - ((double) rect.width - (double) vector2.x)))) : Mathf.FloorToInt(textureRect.x + vector2.x);
        y = (double) vector2.y >= (double) border.y ? ((double) vector2.y <= (double) rect.height - (double) border.w ? Mathf.FloorToInt((float) ((double) textureRect.y + (double) border.y + ((double) vector2.y - (double) border.y) / ((double) rect.height - (double) border.y - (double) border.w) * ((double) textureRect.height - (double) border.y - (double) border.w))) : Mathf.FloorToInt((float) ((double) textureRect.y + (double) textureRect.height - ((double) rect.height - (double) vector2.y)))) : Mathf.FloorToInt(textureRect.y + vector2.y);
        break;
      default:
        x = Mathf.FloorToInt(textureRect.x + textureRect.width * vector2.x / rect.width);
        y = Mathf.FloorToInt(textureRect.y + textureRect.height * vector2.y / rect.height);
        break;
    }
    try
    {
      return (double) this._sprite.texture.GetPixel(x, y).a > 0.0;
    }
    catch (UnityException ex)
    {
      Debug.LogWarning((object) "Mask texture not readable, set your sprite to Texture Type 'Advanced' and check 'Read/Write Enabled'");
      Object.Destroy((Object) this);
      return false;
    }
  }
}
