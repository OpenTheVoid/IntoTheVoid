// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.DropDownListButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform), typeof (Button))]
public class DropDownListButton
{
  public RectTransform rectTransform;
  public Button btn;
  public Text txt;
  public Image btnImg;
  public Image img;
  public GameObject gameobject;

  public DropDownListButton(GameObject btnObj)
  {
    this.gameobject = btnObj;
    this.rectTransform = btnObj.GetComponent<RectTransform>();
    this.btnImg = btnObj.GetComponent<Image>();
    this.btn = btnObj.GetComponent<Button>();
    this.txt = this.rectTransform.Find("Text").GetComponent<Text>();
    this.img = this.rectTransform.Find("Image").GetComponent<Image>();
  }
}
