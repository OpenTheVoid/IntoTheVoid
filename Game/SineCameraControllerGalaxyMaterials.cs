// Decompiled with JetBrains decompiler
// Type: SineCameraControllerGalaxyMaterials
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class SineCameraControllerGalaxyMaterials : MonoBehaviour
{
  public Camera camera;
  public Transform basePivot;
  public Transform farPivot;
  public float scrollSpeed = 10f;
  public float rotationSpeed = 10f;
  public float rotationAmount = 2f;
  [Range(10f, 40f)]
  public float maximumAngle = 20f;
  private float closeFar = 0.5f;
  private float closeFarLerp = 0.5f;
  private Vector3 mouseAxisToVector;
  private float x;
  private float y;
  private Quaternion rotation;
  private bool rotationPossible;

  private void Start()
  {
    this.rotation = this.gameObject.transform.localRotation;
    this.mouseAxisToVector = new Vector3(0.0f, 0.0f, 0.0f);
  }

  private void Update()
  {
    if ((double) Input.GetAxis("Mouse ScrollWheel") > 0.0)
    {
      if ((double) this.closeFar < 1.0)
        this.closeFar += 0.1f;
      if ((double) this.closeFar > 1.0)
        this.closeFar = 1f;
    }
    else if ((double) Input.GetAxis("Mouse ScrollWheel") < 0.0)
    {
      if ((double) this.closeFar > 0.0)
        this.closeFar -= 0.1f;
      if ((double) this.closeFar < 0.0)
        this.closeFar = 0.0f;
    }
    this.closeFarLerp = Mathf.Lerp(this.closeFarLerp, this.closeFar, Time.deltaTime * this.scrollSpeed);
    this.camera.transform.position = Vector3.Lerp(this.farPivot.position, this.basePivot.position, this.closeFarLerp);
    this.rotationPossible = Input.GetMouseButton(0);
    if (!this.rotationPossible)
      return;
    this.rotation = this.gameObject.transform.localRotation;
    this.x = this.rotation.eulerAngles.x + Input.GetAxis("Mouse Y") * this.rotationAmount;
    if ((double) this.x > (double) this.maximumAngle && (double) this.x < 180.0)
      this.x = this.maximumAngle;
    if ((double) this.x < 340.0 && (double) this.x > 180.0)
      this.x = 340f;
    this.y = this.rotation.eulerAngles.y + Input.GetAxis("Mouse X") * this.rotationAmount;
    this.mouseAxisToVector.Set(this.x, this.y, 0.0f);
    this.rotation.eulerAngles = this.mouseAxisToVector;
    this.gameObject.transform.localRotation = this.rotation;
  }
}
