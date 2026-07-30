// Decompiled with JetBrains decompiler
// Type: CameraMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CameraMovement : MonoBehaviour
{
  public Transform cameraParent;
  public float panSpeed = 100f;
  public float minPanZ;
  public float maxPanZ;
  public float minPanX;
  public float maxPanX;
  public bool edgeScreenPan = true;
  public float edgeDistance = 10f;
  public float zoomSpeed = 30f;
  public float zoomSensitivity = 1f;
  public float zoomLevel;
  public float zoomPosition;
  public float minZoomY;
  public float maxZoomY;

  private void Update()
  {
    Vector3 position1 = this.cameraParent.transform.position;
    Vector3 position2 = this.transform.position;
    Vector3 pos = this.PanWithKeyboard(position1);
    if (this.edgeScreenPan)
      pos = this.EdgePan(pos);
    Vector3 vector3 = this.Scroll(position2);
    this.cameraParent.transform.position = this.ClampPositions(pos);
    this.transform.position = vector3;
  }

  private Vector3 Scroll(Vector3 pos)
  {
    this.zoomLevel += Input.mouseScrollDelta.y * this.zoomSensitivity;
    this.zoomLevel = Mathf.Clamp(this.zoomLevel, this.minZoomY, this.maxZoomY);
    this.zoomPosition = Mathf.MoveTowards(this.zoomPosition, this.zoomLevel, this.zoomSpeed * Time.deltaTime);
    pos = this.cameraParent.position + this.transform.forward * this.zoomPosition;
    return pos;
  }

  private Vector3 EdgePan(Vector3 pos)
  {
    if ((double) Input.mousePosition.x >= (double) Screen.width - (double) this.edgeDistance)
      pos.x += this.panSpeed * Time.deltaTime;
    if ((double) Input.mousePosition.x <= 0.0 + (double) this.edgeDistance)
      pos.x -= this.panSpeed * Time.deltaTime;
    if ((double) Input.mousePosition.y >= (double) Screen.height - (double) this.edgeDistance)
      pos.z += this.panSpeed * Time.deltaTime;
    if ((double) Input.mousePosition.y <= 0.0 + (double) this.edgeDistance)
      pos.z -= this.panSpeed * Time.deltaTime;
    return pos;
  }

  private Vector3 PanWithKeyboard(Vector3 pos)
  {
    if (Input.GetKey("w"))
      pos.z += this.panSpeed * Time.deltaTime;
    if (Input.GetKey("s"))
      pos.z -= this.panSpeed * Time.deltaTime;
    if (Input.GetKey("a"))
      pos.x -= this.panSpeed * Time.deltaTime;
    if (Input.GetKey("d"))
      pos.x += this.panSpeed * Time.deltaTime;
    return pos;
  }

  private Vector3 ClampPositions(Vector3 pos)
  {
    pos.z = Mathf.Clamp(pos.z, this.minPanZ, this.maxPanZ);
    pos.x = Mathf.Clamp(pos.x, this.minPanX, this.maxPanX);
    return pos;
  }
}
