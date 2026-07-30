// Decompiled with JetBrains decompiler
// Type: CameraController2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CameraController2 : MonoBehaviour
{
  public float mainSpeed = 10f;
  public float shiftAdd = 25f;
  public float maxShift = 100f;
  public float camSens = 0.25f;
  private float totalRun;
  private Vector3 lastMouse;

  private void Start()
  {
    this.totalRun = 1f;
    this.lastMouse = new Vector3((float) byte.MaxValue, (float) byte.MaxValue, (float) byte.MaxValue);
  }

  private Vector3 GetBaseInput()
  {
    Vector3 baseInput = new Vector3(0.0f, 0.0f, 0.0f);
    if (Input.GetKey(KeyCode.W))
      baseInput += new Vector3(0.0f, 0.0f, 1f);
    if (Input.GetKey(KeyCode.S))
      baseInput += new Vector3(0.0f, 0.0f, -1f);
    if (Input.GetKey(KeyCode.A))
      baseInput += new Vector3(-1f, 0.0f, 0.0f);
    if (Input.GetKey(KeyCode.D))
      baseInput += new Vector3(1f, 0.0f, 0.0f);
    return baseInput;
  }

  private void Update()
  {
    this.lastMouse = Input.mousePosition - this.lastMouse;
    this.lastMouse = new Vector3(-this.lastMouse.y * this.camSens, this.lastMouse.x * this.camSens, 0.0f);
    this.lastMouse = new Vector3(this.transform.eulerAngles.x + this.lastMouse.x, this.transform.eulerAngles.y + this.lastMouse.y, 0.0f);
    this.transform.eulerAngles = this.lastMouse;
    this.lastMouse = Input.mousePosition;
    Vector3 baseInput = this.GetBaseInput();
    Vector3 vector3;
    if (Input.GetKey(KeyCode.LeftShift))
    {
      this.totalRun += Time.deltaTime;
      vector3 = baseInput * this.totalRun * this.shiftAdd;
      vector3.x = Mathf.Clamp(vector3.x, -this.maxShift, this.maxShift);
      vector3.y = Mathf.Clamp(vector3.y, -this.maxShift, this.maxShift);
      vector3.z = Mathf.Clamp(vector3.z, -this.maxShift, this.maxShift);
    }
    else
    {
      this.totalRun = Mathf.Clamp(this.totalRun * 0.5f, 1f, 1000f);
      vector3 = baseInput * this.mainSpeed;
    }
    Vector3 translation = vector3 * Time.deltaTime;
    if (Input.GetKey(KeyCode.Space))
    {
      float y = this.transform.position.y;
      this.transform.Translate(translation);
      this.transform.position = new Vector3(this.transform.position.x, y, this.transform.position.z);
    }
    else
      this.transform.Translate(translation);
  }
}
