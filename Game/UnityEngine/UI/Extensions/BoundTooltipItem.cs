// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.BoundTooltipItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Bound Tooltip/Bound Tooltip Item")]
public class BoundTooltipItem : MonoBehaviour
{
  public Text TooltipText;
  public Vector3 ToolTipOffset;
  private static BoundTooltipItem instance;

  public bool IsActive => this.gameObject.activeSelf;

  private void Awake()
  {
    BoundTooltipItem.instance = this;
    if (!(bool) (Object) this.TooltipText)
      this.TooltipText = this.GetComponentInChildren<Text>();
    this.HideTooltip();
  }

  public void ShowTooltip(string text, Vector3 pos)
  {
    if (this.TooltipText.text != text)
      this.TooltipText.text = text;
    this.transform.position = pos + this.ToolTipOffset;
    this.gameObject.SetActive(true);
  }

  public void HideTooltip() => this.gameObject.SetActive(false);

  public static BoundTooltipItem Instance
  {
    get
    {
      if ((Object) BoundTooltipItem.instance == (Object) null)
        BoundTooltipItem.instance = Object.FindObjectOfType<BoundTooltipItem>();
      return BoundTooltipItem.instance;
    }
  }
}
