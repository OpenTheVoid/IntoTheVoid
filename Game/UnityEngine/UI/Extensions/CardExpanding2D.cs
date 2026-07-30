// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.CardExpanding2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public class CardExpanding2D : MonoBehaviour
{
  [SerializeField]
  private float lerpSpeed = 8f;
  [SerializeField]
  private RectTransform buttonRect;
  private Vector2 closeButtonMin = Vector2.zero;
  private Vector2 closeButtonMax = Vector2.zero;
  [SerializeField]
  private Vector2 cardSize = Vector2.zero;
  [SerializeField]
  private Vector2 pageSize = Vector2.zero;
  private Vector2 cardCenter = Vector2.zero;
  private Vector2 pageCenter = Vector2.zero;
  private Vector2 cardMin = Vector2.zero;
  private Vector2 cardMax = Vector2.zero;
  private Vector2 pageMin = Vector2.zero;
  private Vector2 pageMax = Vector2.zero;
  private RectTransform rectTrans;
  private int animationActive = -1;

  private void Start()
  {
    this.rectTrans = this.GetComponent<RectTransform>();
    this.buttonRect.GetComponent<Image>().color = (Color) new Color32((byte) 228, (byte) 0, (byte) 0, (byte) 0);
    this.closeButtonMin = new Vector2((float) ((double) this.pageMin.x + (double) this.pageSize.x - 64.0), (float) ((double) this.pageMin.y + (double) this.pageSize.y - 64.0));
    this.closeButtonMax = new Vector2(this.pageMax.x - 16f, this.pageMax.y - 16f);
    this.cardMin = new Vector2(this.cardCenter.x - this.cardSize.x * 0.5f, this.cardCenter.y - this.cardSize.y * 0.5f);
    this.cardMax = new Vector2(this.cardCenter.x + this.cardSize.x * 0.5f, this.cardCenter.y + this.cardSize.y * 0.5f);
    this.pageMin = new Vector2(this.pageCenter.x - this.pageSize.x * 0.5f, this.pageCenter.y - this.pageSize.y * 0.5f);
    this.pageMax = new Vector2(this.pageCenter.x + this.pageSize.x * 0.5f, this.pageCenter.y + this.pageSize.y * 0.5f);
  }

  private void Update()
  {
    if (this.animationActive == 1)
    {
      this.rectTrans.offsetMin = Vector2.Lerp(this.rectTrans.offsetMin, this.pageMin, Time.deltaTime * this.lerpSpeed);
      this.rectTrans.offsetMax = Vector2.Lerp(this.rectTrans.offsetMax, this.pageMax, Time.deltaTime * this.lerpSpeed);
      if ((double) this.rectTrans.offsetMin.x >= (double) this.pageMin.x * 0.99500000476837158 || (double) this.rectTrans.offsetMin.y >= (double) this.pageMin.y * 0.99500000476837158 || (double) this.rectTrans.offsetMax.x <= (double) this.pageMax.x * 0.99500000476837158 || (double) this.rectTrans.offsetMax.y <= (double) this.pageMax.y * 0.99500000476837158)
        return;
      this.rectTrans.offsetMin = this.pageMin;
      this.rectTrans.offsetMax = this.pageMax;
      this.buttonRect.GetComponent<Image>().color = (Color) Color32.Lerp((Color32) this.buttonRect.GetComponent<Image>().color, new Color32((byte) 228, (byte) 0, (byte) 0, (byte) 191), Time.deltaTime * this.lerpSpeed);
      if ((double) Mathf.Abs(this.buttonRect.GetComponent<Image>().color.a - 191f) >= 2.0)
        return;
      this.buttonRect.GetComponent<Image>().color = (Color) new Color32((byte) 228, (byte) 0, (byte) 0, (byte) 191);
      this.animationActive = 0;
      CardStack2D.canUseHorizontalAxis = true;
    }
    else
    {
      if (this.animationActive != -1)
        return;
      this.buttonRect.GetComponent<Image>().color = (Color) Color32.Lerp((Color32) this.buttonRect.GetComponent<Image>().color, new Color32((byte) 228, (byte) 0, (byte) 0, (byte) 0), (float) ((double) Time.deltaTime * (double) this.lerpSpeed * 1.25));
      this.rectTrans.offsetMin = Vector2.Lerp(this.rectTrans.offsetMin, this.cardMin, Time.deltaTime * this.lerpSpeed);
      this.rectTrans.offsetMax = Vector2.Lerp(this.rectTrans.offsetMax, this.cardMax, Time.deltaTime * this.lerpSpeed);
      if ((double) this.rectTrans.offsetMin.x <= (double) this.cardMin.x * 1.0049999952316284 || (double) this.rectTrans.offsetMin.y <= (double) this.cardMin.y * 1.0049999952316284 || (double) this.rectTrans.offsetMax.x >= (double) this.cardMax.x * 1.0049999952316284 || (double) this.rectTrans.offsetMax.y >= (double) this.cardMax.y * 1.0049999952316284)
        return;
      this.rectTrans.offsetMin = this.cardMin;
      this.rectTrans.offsetMax = this.cardMax;
      this.buttonRect.offsetMin = Vector2.zero;
      this.buttonRect.offsetMax = Vector2.zero;
      this.animationActive = 0;
      CardStack2D.canUseHorizontalAxis = true;
    }
  }

  public void ToggleCard()
  {
    CardStack2D.canUseHorizontalAxis = false;
    if (this.animationActive != 1)
    {
      this.animationActive = 1;
      this.cardCenter = (Vector2) this.transform.localPosition;
      this.buttonRect.offsetMin = this.closeButtonMin;
      this.buttonRect.offsetMax = this.closeButtonMax;
    }
    else
    {
      if (this.animationActive == -1)
        return;
      this.animationActive = -1;
    }
  }
}
