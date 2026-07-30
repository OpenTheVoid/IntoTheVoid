// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.BlinkIndicator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class BlinkIndicator : MonoBehaviour
{
  private readonly Color32 DEFAULT_COLOR = new Color32((byte) 131, (byte) 130, (byte) 144 /*0x90*/, byte.MaxValue);
  private const float BLINK_DURATION = 0.2f;
  [SerializeField]
  private Color TargetColor;
  private Image _image;
  private Text _text;
  private Color _targetColor;

  private void Awake()
  {
    this._image = this.GetComponent<Image>();
    this._text = this.GetComponentInChildren<Text>();
    this._text.text = "0";
    this._targetColor = this.TargetColor;
  }

  public void Blink(int count)
  {
    this._text.text = Mathf.Clamp(count, 0, 99).ToString() ?? "";
    this.StartCoroutine(this.BlinkColor());
  }

  public void Clear()
  {
    this._text.text = "0";
    this._targetColor = this.TargetColor;
  }

  private void Update()
  {
    this._image.color = Color.Lerp(this._image.color, this._targetColor, 0.1f);
  }

  private IEnumerator BlinkColor()
  {
    this._targetColor = Color.white;
    yield return (object) new WaitForSeconds(0.2f);
    this._targetColor = this.TargetColor;
  }
}
