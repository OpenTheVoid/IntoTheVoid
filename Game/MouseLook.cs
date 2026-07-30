// Decompiled with JetBrains decompiler
// Type: MouseLook
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class MouseLook : MonoBehaviour
{
  private Vector2 _mouseAbsolute;
  private Vector2 _smoothMouse;
  [Space(20f)]
  [Header("Mouse Look Settings :")]
  public Vector2 clampInDegrees = new Vector2(360f, 180f);
  public CursorLockMode lockCursor;
  public Vector2 sensitivity = new Vector2(2f, 2f);
  public Vector2 smoothing = new Vector2(3f, 3f);
  public Vector2 targetDirection;
  public Vector2 targetCharacterDirection;
  public GameObject characterBody;
  [Space(20f)]
  [Header("Camera Move Settings :")]
  public float acceleration = 1f;
  public float maxSpeed = 5f;
  public float dampingSpeed = 0.2f;
  public KeyCode fwdKey = KeyCode.W;
  public KeyCode leftKey = KeyCode.A;
  public KeyCode backKey = KeyCode.S;
  public KeyCode rightKey = KeyCode.D;
  private float speedX;
  private float speedZ;

  private void Start()
  {
    Cursor.visible = false;
    this.targetDirection = (Vector2) this.transform.localRotation.eulerAngles;
    if (!(bool) (Object) this.characterBody)
      return;
    this.targetCharacterDirection = (Vector2) this.characterBody.transform.localRotation.eulerAngles;
  }

  private void Update()
  {
    Cursor.lockState = this.lockCursor;
    Quaternion quaternion1 = Quaternion.Euler((Vector3) this.targetDirection);
    Quaternion quaternion2 = Quaternion.Euler((Vector3) this.targetCharacterDirection);
    Vector2 vector2 = Vector2.Scale(new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")), new Vector2(this.sensitivity.x * this.smoothing.x, this.sensitivity.y * this.smoothing.y));
    this._smoothMouse.x = Mathf.Lerp(this._smoothMouse.x, vector2.x, 1f / this.smoothing.x);
    this._smoothMouse.y = Mathf.Lerp(this._smoothMouse.y, vector2.y, 1f / this.smoothing.y);
    this._mouseAbsolute += this._smoothMouse;
    if ((double) this.clampInDegrees.x < 360.0)
      this._mouseAbsolute.x = Mathf.Clamp(this._mouseAbsolute.x, (float) (-(double) this.clampInDegrees.x * 0.5), this.clampInDegrees.x * 0.5f);
    this.transform.localRotation = Quaternion.AngleAxis(-this._mouseAbsolute.y, quaternion1 * Vector3.right);
    if ((double) this.clampInDegrees.y < 360.0)
      this._mouseAbsolute.y = Mathf.Clamp(this._mouseAbsolute.y, (float) (-(double) this.clampInDegrees.y * 0.5), this.clampInDegrees.y * 0.5f);
    this.transform.localRotation *= quaternion1;
    if ((bool) (Object) this.characterBody)
    {
      this.characterBody.transform.localRotation = Quaternion.AngleAxis(this._mouseAbsolute.x, this.characterBody.transform.up);
      this.characterBody.transform.localRotation *= quaternion2;
    }
    else
      this.transform.localRotation *= Quaternion.AngleAxis(this._mouseAbsolute.x, this.transform.InverseTransformDirection(Vector3.up));
  }

  private void FixedUpdate()
  {
    if (Input.GetKey(this.rightKey))
      this.speedX += this.acceleration * Time.deltaTime;
    else if (Input.GetKey(this.leftKey))
      this.speedX -= this.acceleration * Time.deltaTime;
    if (Input.GetKey(this.backKey))
      this.speedZ -= this.acceleration * Time.deltaTime;
    else if (Input.GetKey(this.fwdKey))
      this.speedZ += this.acceleration * Time.deltaTime;
    this.speedX = Mathf.Lerp(this.speedX, 0.0f, this.dampingSpeed * Time.deltaTime);
    this.speedZ = Mathf.Lerp(this.speedZ, 0.0f, this.dampingSpeed * Time.deltaTime);
    this.speedX = Mathf.Clamp(this.speedX, -this.maxSpeed * Time.deltaTime, this.maxSpeed * Time.deltaTime);
    this.speedZ = Mathf.Clamp(this.speedZ, -this.maxSpeed * Time.deltaTime, this.maxSpeed * Time.deltaTime);
    this.transform.position = this.transform.TransformPoint(new Vector3(this.speedX, 0.0f, this.speedZ));
  }
}
