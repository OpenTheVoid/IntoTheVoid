// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIManagerColorChanger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[AddComponentMenu("Hex UI/UI Manager/UI Manager Color Changer")]
public class UIManagerColorChanger : MonoBehaviour
{
  [Header("Resources")]
  public UIManager targetUIManager;
  [Header("Colors")]
  public Color color_EDB343 = (Color) new Color32((byte) 0, (byte) 200, byte.MaxValue, byte.MaxValue);
  public Color color_FD3F55 = (Color) new Color32((byte) 25, (byte) 35, (byte) 45, byte.MaxValue);
  public Color color_D8D8D8 = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public Color color_929292 = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public Color color_6E6E6E = (Color) new Color32(byte.MaxValue, (byte) 75, (byte) 75, byte.MaxValue);
  public Color color_3F3F3F = (Color) new Color32((byte) 25, (byte) 35, (byte) 45, byte.MaxValue);
  public Color color_252525 = (Color) new Color32((byte) 25, (byte) 35, (byte) 45, byte.MaxValue);
  public Color color_000000 = (Color) new Color32((byte) 0, (byte) 0, (byte) 0, byte.MaxValue);
  [Header("Settings")]
  [SerializeField]
  private bool applyOnStart;

  private void Start()
  {
    if (!this.applyOnStart)
      return;
    this.ApplyColors();
  }

  public void ApplyColors()
  {
    if ((Object) this.targetUIManager == (Object) null)
    {
      Debug.LogError((object) "Cannot apply the changes due to missing 'Target UI Manager'.", (Object) this);
    }
    else
    {
      this.targetUIManager.color_EDB343 = this.color_EDB343;
      this.targetUIManager.color_FD3F55 = this.color_FD3F55;
      this.targetUIManager.color_D8D8D8 = this.color_D8D8D8;
      this.targetUIManager.color_929292 = this.color_929292;
      this.targetUIManager.color_6E6E6E = this.color_6E6E6E;
      this.targetUIManager.color_3F3F3F = this.color_3F3F3F;
      this.targetUIManager.color_252525 = this.color_252525;
      this.targetUIManager.color_000000 = this.color_000000;
      if (this.targetUIManager.enableDynamicUpdate)
        return;
      this.targetUIManager.enableDynamicUpdate = true;
      this.Invoke("DisableDynamicUpdate", 1f);
    }
  }

  private void DisableDynamicUpdate() => this.targetUIManager.enableDynamicUpdate = false;
}
