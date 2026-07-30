// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.CardExpanding3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
public class CardExpanding3D : MonoBehaviour
{
  [SerializeField]
  private float lerpSpeed = 12f;
  [SerializeField]
  private float cornerSize = 64f;
  [Header("Parts")]
  public RectTransform[] cardCorners;
  public RectTransform[] cardEdges;
  public RectTransform cardCenter;
  [Header("Card Info")]
  [Tooltip("Positions and sizes card to its current transform.")]
  public bool cardAutoSize = true;
  public Vector2 cardSize;
  public Vector2 cardPosition;
  [Range(1f, 96f)]
  public int cardSuperness = 4;
  [Header("Page Info")]
  [Tooltip("Positions and sizes the page to the top third of the screen.")]
  public bool pageAutoSize = true;
  public Vector2 pageSize;
  public Vector2 pagePosition;
  [Range(1f, 96f)]
  public int pageSuperness = 96 /*0x60*/;
  private int animationActive;
  private Vector2[] nextCornerPos = new Vector2[4];
  private Vector2[] nextEdgePos = new Vector2[4];
  private Vector2[] nextEdgeScale = new Vector2[4];
  private Vector2 nextCenterScale;
  private Vector2 nextPos;
  private int nextSuperness;
  private RectTransform rect;
  private Vector2 nextMin;
  private Vector2 nextMax;

  private void Start()
  {
    if (this.cardAutoSize)
    {
      this.cardSize = new Vector2(this.cardCorners[0].localScale.x * 2f + this.cardEdges[0].localScale.x, this.cardCorners[0].localScale.y * 2f + this.cardEdges[0].localScale.y);
      this.cardPosition = (Vector2) this.cardCenter.localPosition;
    }
    if (this.pageAutoSize)
    {
      this.pageSize = new Vector2((float) Screen.width, (float) (Screen.height / 3));
      this.pagePosition = new Vector2(0.0f, (float) (Screen.height / 2) - this.pageSize.y / 2f);
    }
    this.rect = this.GetComponent<RectTransform>();
  }

  private void Update()
  {
    if (this.animationActive != 1 && this.animationActive != -1)
      return;
    for (int index = 0; index < this.cardCorners.Length; ++index)
    {
      this.cardCorners[index].localPosition = Vector3.Lerp(this.cardCorners[index].localPosition, (Vector3) this.nextCornerPos[index], Time.deltaTime * this.lerpSpeed);
      this.cardCorners[index].GetComponent<SuperellipsePoints>().superness = Mathf.Lerp(this.cardCorners[index].GetComponent<SuperellipsePoints>().superness, (float) this.nextSuperness, Time.deltaTime * this.lerpSpeed);
      if ((double) Mathf.Abs(this.cardCorners[index].GetComponent<SuperellipsePoints>().superness - (float) this.nextSuperness) <= 1.0)
      {
        this.cardCorners[index].localPosition = (Vector3) this.nextCornerPos[index];
        this.cardEdges[index].localPosition = (Vector3) this.nextEdgePos[index];
        this.cardEdges[index].localScale = new Vector3(this.nextEdgeScale[index].x, this.nextEdgeScale[index].y, 1f);
        this.transform.localPosition = (Vector3) this.nextPos;
        this.cardCenter.localScale = new Vector3(this.nextCenterScale.x, this.nextCenterScale.y, 1f);
        this.cardCorners[index].GetComponent<SuperellipsePoints>().superness = (float) this.nextSuperness;
        this.rect.offsetMin = this.nextMin;
        this.rect.offsetMax = this.nextMax;
      }
    }
    for (int index = 0; index < this.cardEdges.Length; ++index)
    {
      this.cardEdges[index].localPosition = Vector3.Lerp(this.cardEdges[index].localPosition, (Vector3) this.nextEdgePos[index], Time.deltaTime * this.lerpSpeed);
      this.cardEdges[index].localScale = Vector3.Lerp(this.cardEdges[index].localScale, new Vector3(this.nextEdgeScale[index].x, this.nextEdgeScale[index].y, 1f), Time.deltaTime * this.lerpSpeed);
    }
    this.transform.localPosition = Vector3.Lerp(this.transform.localPosition, (Vector3) this.nextPos, Time.deltaTime * this.lerpSpeed);
    this.cardCenter.localScale = Vector3.Lerp(this.cardCenter.localScale, new Vector3(this.nextCenterScale.x, this.nextCenterScale.y, 1f), Time.deltaTime * this.lerpSpeed);
    this.rect.offsetMin = (Vector2) Vector3.Lerp((Vector3) this.rect.offsetMin, (Vector3) this.nextMin, Time.deltaTime * this.lerpSpeed);
    this.rect.offsetMax = (Vector2) Vector3.Lerp((Vector3) this.rect.offsetMax, (Vector3) this.nextMax, Time.deltaTime * this.lerpSpeed);
  }

  public void ToggleCard()
  {
    if (this.animationActive != 1 || this.animationActive == 0)
    {
      this.animationActive = 1;
      for (int index = 0; index < this.cardCorners.Length; ++index)
      {
        float x = this.pageSize.x / 2f * Mathf.Sign(this.cardCorners[index].localScale.x) - this.cardCorners[index].localScale.x;
        float y = this.pageSize.y / 2f * Mathf.Sign(this.cardCorners[index].localScale.y) - this.cardCorners[index].localScale.y;
        this.nextCornerPos[index] = new Vector2(x, y);
      }
      for (int index = 0; index < this.cardEdges.Length; ++index)
      {
        float x1 = 0.0f;
        float y1 = 0.0f;
        float x2 = 0.0f;
        float y2 = 0.0f;
        if ((double) this.cardEdges[index].localPosition.x != 0.0)
        {
          x1 = Mathf.Sign(this.cardEdges[index].localPosition.x) * (float) ((double) this.pageSize.x / 2.0 - (double) this.cardEdges[index].localScale.x / 2.0);
          y1 = 0.0f;
          x2 = this.cornerSize;
          y2 = this.pageSize.y - this.cornerSize * 2f;
        }
        else if ((double) this.cardEdges[index].localPosition.y != 0.0)
        {
          x1 = 0.0f;
          y1 = Mathf.Sign(this.cardEdges[index].localPosition.y) * (float) ((double) this.pageSize.y / 2.0 - (double) this.cardEdges[index].localScale.y / 2.0);
          x2 = this.pageSize.x - this.cornerSize * 2f;
          y2 = this.cornerSize;
        }
        this.nextEdgePos[index] = new Vector2(x1, y1);
        this.nextEdgeScale[index] = new Vector2(x2, y2);
      }
      this.nextCenterScale = this.pageSize - new Vector2(this.cornerSize * 2f, this.cornerSize * 2f);
      this.nextPos = this.pagePosition;
      this.nextSuperness = this.pageSuperness;
      this.nextMin = new Vector2((float) (-(double) this.pageSize.x / 2.0), (float) (-(double) this.pageSize.y / 2.0)) + this.nextPos;
      this.nextMax = new Vector2(this.pageSize.x / 2f, this.pageSize.y / 2f) + this.nextPos;
    }
    else
    {
      if (this.animationActive == -1)
        return;
      this.animationActive = -1;
      for (int index = 0; index < this.cardCorners.Length; ++index)
      {
        float x = Mathf.Sign(this.cardCorners[index].localScale.x) * (this.cardSize.x / 2f) - this.cardCorners[index].localScale.x;
        float y = Mathf.Sign(this.cardCorners[index].localScale.y) * (this.cardSize.y / 2f) - this.cardCorners[index].localScale.y;
        this.nextCornerPos[index] = new Vector2(x, y);
      }
      for (int index = 0; index < this.cardEdges.Length; ++index)
      {
        float x3 = 0.0f;
        float y3 = 0.0f;
        float x4 = 0.0f;
        float y4 = 0.0f;
        if ((double) this.cardEdges[index].localPosition.x != 0.0)
        {
          x3 = (float) ((double) Mathf.Sign(this.cardEdges[index].localPosition.x) * ((double) this.cardSize.x / 2.0) - (double) Mathf.Sign(this.cardEdges[index].localPosition.x) * ((double) this.cardEdges[index].localScale.x / 2.0));
          y3 = 0.0f;
          x4 = this.cornerSize;
          y4 = this.cardSize.y - this.cornerSize * 2f;
        }
        else if ((double) this.cardEdges[index].localPosition.y != 0.0)
        {
          x3 = 0.0f;
          y3 = (float) ((double) Mathf.Sign(this.cardEdges[index].localPosition.y) * ((double) this.cardSize.y / 2.0) - (double) Mathf.Sign(this.cardEdges[index].localPosition.y) * ((double) this.cardEdges[index].localScale.y / 2.0));
          x4 = this.cardSize.x - this.cornerSize * 2f;
          y4 = this.cornerSize;
        }
        this.nextEdgePos[index] = new Vector2(x3, y3);
        this.nextEdgeScale[index] = new Vector2(x4, y4);
      }
      this.nextCenterScale = this.cardSize - new Vector2(this.cornerSize * 2f, this.cornerSize * 2f);
      this.nextPos = this.cardPosition;
      this.nextSuperness = this.cardSuperness;
      this.nextMin = new Vector2((float) (-(double) this.cardSize.x / 2.0), (float) (-(double) this.cardSize.y / 2.0)) + this.nextPos;
      this.nextMax = new Vector2(this.cardSize.x / 2f, this.cardSize.y / 2f) + this.nextPos;
    }
  }
}
