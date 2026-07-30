// Decompiled with JetBrains decompiler
// Type: CameraController
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class CameraController : MonoBehaviour
{
  private GameObject cameraTarget;
  public float rotateSpeed;
  private float rotate;
  public float offsetDistance;
  public float offsetHeight;
  public float smoothing;
  private Vector3 offset;
  private bool following = true;
  private Vector3 lastPosition;

  private void Start()
  {
    this.cameraTarget = GameObject.FindGameObjectWithTag("Player");
    this.lastPosition = new Vector3(this.cameraTarget.transform.position.x, this.cameraTarget.transform.position.y + this.offsetHeight, this.cameraTarget.transform.position.z - this.offsetDistance);
    this.offset = new Vector3(this.cameraTarget.transform.position.x, this.cameraTarget.transform.position.y + this.offsetHeight, this.cameraTarget.transform.position.z - this.offsetDistance);
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.F))
      this.following = !this.following;
    this.rotate = !Input.GetKey(KeyCode.Q) ? (!Input.GetKey(KeyCode.E) ? 0.0f : 1f) : -1f;
    if (this.following)
    {
      this.offset = Quaternion.AngleAxis(this.rotate * this.rotateSpeed, Vector3.up) * this.offset;
      this.transform.position = this.cameraTarget.transform.position + this.offset;
      this.transform.position = new Vector3(Mathf.Lerp(this.lastPosition.x, this.cameraTarget.transform.position.x + this.offset.x, this.smoothing * Time.deltaTime), Mathf.Lerp(this.lastPosition.y, this.cameraTarget.transform.position.y + this.offset.y, this.smoothing * Time.deltaTime), Mathf.Lerp(this.lastPosition.z, this.cameraTarget.transform.position.z + this.offset.z, this.smoothing * Time.deltaTime));
    }
    else
      this.transform.position = this.lastPosition;
    this.transform.LookAt(this.cameraTarget.transform.position);
  }

  private void LateUpdate() => this.lastPosition = this.transform.position;
}
