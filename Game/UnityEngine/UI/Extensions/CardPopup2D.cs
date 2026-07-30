// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.CardPopup2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (Rigidbody))]
public class CardPopup2D : MonoBehaviour
{
  [SerializeField]
  private float rotationSpeed = 1f;
  [SerializeField]
  private float centeringSpeed = 4f;
  [SerializeField]
  private bool singleScene;
  private Rigidbody rbody;
  private bool isFalling;
  private Vector3 cardFallRotation;
  private bool fallToZero;
  private float startZPos;

  private void Start()
  {
    this.rbody = this.GetComponent<Rigidbody>();
    this.rbody.useGravity = false;
    this.startZPos = this.transform.position.z;
  }

  private void Update()
  {
    if (this.isFalling)
      this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.Euler(this.cardFallRotation), Time.deltaTime * this.rotationSpeed);
    if (this.fallToZero)
    {
      this.transform.SetPositionAndRotation(Vector3.Lerp(this.transform.position, new Vector3(0.0f, 0.0f, this.startZPos), Time.deltaTime * this.centeringSpeed), Quaternion.Lerp(this.transform.rotation, Quaternion.Euler(Vector3.zero), Time.deltaTime * this.centeringSpeed));
      if ((double) Vector3.Distance(this.transform.position, new Vector3(0.0f, 0.0f, this.startZPos)) < 1.0 / 400.0)
      {
        this.transform.position = new Vector3(0.0f, 0.0f, this.startZPos);
        this.fallToZero = false;
      }
    }
    if ((double) this.transform.position.y >= -4.0)
      return;
    this.isFalling = false;
    this.rbody.useGravity = false;
    this.rbody.velocity = Vector3.zero;
    this.transform.position = new Vector3(0.0f, 8f, this.startZPos);
    if (!this.singleScene)
      return;
    this.CardEnter();
  }

  public void CardEnter() => this.fallToZero = true;

  public void CardFallAway(float fallRotation)
  {
    this.rbody.useGravity = true;
    this.isFalling = true;
    this.cardFallRotation = new Vector3(0.0f, 0.0f, fallRotation);
  }
}
