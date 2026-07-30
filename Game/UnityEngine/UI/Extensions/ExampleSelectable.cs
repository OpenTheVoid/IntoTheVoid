// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ExampleSelectable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Runtime.CompilerServices;

#nullable disable
namespace UnityEngine.UI.Extensions;

public class ExampleSelectable : MonoBehaviour, IBoxSelectable
{
  private bool _selected;
  private bool _preSelected;
  private SpriteRenderer spriteRenderer;
  private Image image;
  private Text text;

  public bool selected
  {
    get => this._selected;
    set => this._selected = value;
  }

  public bool preSelected
  {
    get => this._preSelected;
    set => this._preSelected = value;
  }

  private void Start()
  {
    this.spriteRenderer = this.transform.GetComponent<SpriteRenderer>();
    this.image = this.transform.GetComponent<Image>();
    this.text = this.transform.GetComponent<Text>();
  }

  private void Update()
  {
    Color color = Color.white;
    if (this.preSelected)
      color = Color.yellow;
    if (this.selected)
      color = Color.green;
    if ((bool) (Object) this.spriteRenderer)
      this.spriteRenderer.color = color;
    else if ((bool) (Object) this.text)
      this.text.color = color;
    else if ((bool) (Object) this.image)
    {
      this.image.color = color;
    }
    else
    {
      if (!(bool) (Object) this.GetComponent<Renderer>())
        return;
      this.GetComponent<Renderer>().material.color = color;
    }
  }

  Transform IBoxSelectable.transform => this.transform;
}
