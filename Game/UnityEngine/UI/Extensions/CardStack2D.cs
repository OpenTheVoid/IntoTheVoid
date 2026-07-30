// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.CardStack2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;

#nullable disable
namespace UnityEngine.UI.Extensions;

public class CardStack2D : MonoBehaviour
{
  [SerializeField]
  private float cardMoveSpeed = 8f;
  [SerializeField]
  private float buttonCooldownTime = 0.125f;
  [SerializeField]
  private int cardZMultiplier = 32 /*0x20*/;
  [SerializeField]
  private bool useDefaultUsedXPos = true;
  [SerializeField]
  private int usedCardXPos = 1280 /*0x0500*/;
  [SerializeField]
  private KeyCode leftButton = KeyCode.LeftArrow;
  [SerializeField]
  private KeyCode rightButton = KeyCode.RightArrow;
  [SerializeField]
  private Transform[] cards;
  private int cardArrayOffset;
  private Vector3[] cardPositions;
  private int xPowerDifference;
  public static bool canUseHorizontalAxis = true;

  private void Start()
  {
    this.xPowerDifference = 9 - this.cards.Length;
    if (this.useDefaultUsedXPos)
      this.usedCardXPos = (int) ((double) Screen.width * 0.5 + (double) (int) this.cards[0].GetComponent<RectTransform>().rect.width);
    this.cardPositions = new Vector3[this.cards.Length * 2 - 1];
    for (int length = this.cards.Length; length > -1; --length)
      this.cardPositions[length] = length >= this.cards.Length - 1 ? Vector3.zero : new Vector3(-Mathf.Pow(2f, (float) (length + this.xPowerDifference)) + this.cardPositions[length + 1].x, 0.0f, (float) (this.cardZMultiplier * Mathf.Abs(length + 1 - this.cards.Length)));
    for (int length = this.cards.Length; length < this.cardPositions.Length; ++length)
      this.cardPositions[length] = new Vector3((float) (this.usedCardXPos + 4 * (length - this.cards.Length)), 0.0f, (float) (-2 * (length - this.cards.Length) - 2));
  }

  private void Update()
  {
    if (CardStack2D.canUseHorizontalAxis)
    {
      if (((double) UIExtensionsInputManager.GetAxisRaw("Horizontal") < 0.0 || UIExtensionsInputManager.GetKey(this.leftButton)) && this.cardArrayOffset > 0)
      {
        --this.cardArrayOffset;
        this.StartCoroutine(this.ButtonCooldown());
      }
      else if (((double) UIExtensionsInputManager.GetAxisRaw("Horizontal") > 0.0 || UIExtensionsInputManager.GetKey(this.rightButton)) && this.cardArrayOffset < this.cards.Length - 1)
      {
        ++this.cardArrayOffset;
        this.StartCoroutine(this.ButtonCooldown());
      }
    }
    for (int index = 0; index < this.cards.Length; ++index)
    {
      this.cards[index].localPosition = Vector3.Lerp(this.cards[index].localPosition, this.cardPositions[index + this.cardArrayOffset], Time.deltaTime * this.cardMoveSpeed);
      if ((double) Mathf.Abs(this.cards[index].localPosition.x - this.cardPositions[index + this.cardArrayOffset].x) < 0.0099999997764825821)
      {
        this.cards[index].localPosition = this.cardPositions[index + this.cardArrayOffset];
        if ((double) this.cards[index].localPosition.x == 0.0)
          this.cards[index].gameObject.GetComponent<CanvasGroup>().interactable = true;
        else
          this.cards[index].gameObject.GetComponent<CanvasGroup>().interactable = false;
      }
    }
  }

  private IEnumerator ButtonCooldown()
  {
    CardStack2D.canUseHorizontalAxis = false;
    yield return (object) new WaitForSeconds(this.buttonCooldownTime);
    CardStack2D.canUseHorizontalAxis = true;
  }
}
