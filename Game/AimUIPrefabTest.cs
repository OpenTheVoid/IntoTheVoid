// Decompiled with JetBrains decompiler
// Type: AimUIPrefabTest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class AimUIPrefabTest : MonoBehaviour
{
  [SerializeField]
  private float radius;
  private Image[] picture;
  private Vector2[] pictureDir;

  private void UpdateRaduis()
  {
    this.picture = new Image[9];
    this.pictureDir = new Vector2[9];
    for (int index = 0; index < this.picture.Length; ++index)
      this.picture[index] = this.transform.Find(index.ToString())?.GetComponent<Image>();
    this.pictureDir[0] = new Vector2(0.0f, 1f);
    this.pictureDir[1] = new Vector2(-1f, 1f);
    this.pictureDir[2] = new Vector2(0.0f, 1f);
    this.pictureDir[3] = new Vector2(1f, 1f);
    this.pictureDir[4] = new Vector2(-1f, 0.0f);
    this.pictureDir[5] = new Vector2(1f, 0.0f);
    this.pictureDir[6] = new Vector2(-1f, -1f);
    this.pictureDir[7] = new Vector2(0.0f, -1f);
    this.pictureDir[8] = new Vector2(1f, -1f);
    if ((Object) this.picture[0] != (Object) null)
      this.picture[0].GetComponent<RectTransform>().sizeDelta = new Vector2(this.radius, this.radius);
    for (int index = 1; index < this.picture.Length; ++index)
    {
      if ((Object) this.picture[index] != (Object) null)
        this.picture[index].GetComponent<RectTransform>().anchoredPosition = this.pictureDir[index] * this.radius;
    }
  }
}
