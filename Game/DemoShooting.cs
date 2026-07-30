// Decompiled with JetBrains decompiler
// Type: DemoShooting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class DemoShooting : MonoBehaviour
{
  public GameObject FirePoint;
  public Camera Cam;
  public float MaxLength;
  public GameObject[] Prefabs;
  private Ray RayMouse;
  private Vector3 direction;
  private Quaternion rotation;
  [Header("GUI")]
  private float windowDpi;
  private int Prefab;
  private GameObject Instance;
  private float hSliderValue = 0.1f;
  private float fireCountdown;
  private float buttonSaver;
  public Animation camAnim;

  private void Start()
  {
    if ((double) Screen.dpi < 1.0)
      this.windowDpi = 1f;
    this.windowDpi = (double) Screen.dpi >= 200.0 ? Screen.dpi / 200f : 1f;
    this.Counter(0);
  }

  private void Update()
  {
    if (Input.GetMouseButtonDown(0))
    {
      this.camAnim.Play(this.camAnim.clip.name);
      Object.Instantiate<GameObject>(this.Prefabs[this.Prefab], this.FirePoint.transform.position, this.FirePoint.transform.rotation);
    }
    if (Input.GetMouseButton(1) && (double) this.fireCountdown <= 0.0)
    {
      Object.Instantiate<GameObject>(this.Prefabs[this.Prefab], this.FirePoint.transform.position, this.FirePoint.transform.rotation);
      this.fireCountdown = 0.0f;
      this.fireCountdown += this.hSliderValue;
    }
    this.fireCountdown -= Time.deltaTime;
    if ((Input.GetKey(KeyCode.A) || (double) Input.GetAxis("Horizontal") < 0.0) && (double) this.buttonSaver >= 0.40000000596046448)
    {
      this.buttonSaver = 0.0f;
      this.Counter(-1);
    }
    if ((Input.GetKey(KeyCode.D) || (double) Input.GetAxis("Horizontal") > 0.0) && (double) this.buttonSaver >= 0.40000000596046448)
    {
      this.buttonSaver = 0.0f;
      this.Counter(1);
    }
    this.buttonSaver += Time.deltaTime;
    if ((Object) this.Cam != (Object) null)
    {
      this.RayMouse = this.Cam.ScreenPointToRay(Input.mousePosition);
      RaycastHit hitInfo;
      if (!Physics.Raycast(this.RayMouse.origin, this.RayMouse.direction, out hitInfo, this.MaxLength))
        return;
      this.RotateToMouseDirection(this.gameObject, hitInfo.point);
    }
    else
      Debug.Log((object) "No camera");
  }

  private void OnGUI()
  {
    GUI.Label(new Rect(10f * this.windowDpi, 5f * this.windowDpi, 400f * this.windowDpi, 20f * this.windowDpi), "Use left mouse button to single shoot!");
    GUI.Label(new Rect(10f * this.windowDpi, 25f * this.windowDpi, 400f * this.windowDpi, 20f * this.windowDpi), "Use and hold the right mouse button for quick shooting!");
    GUI.Label(new Rect(10f * this.windowDpi, 45f * this.windowDpi, 400f * this.windowDpi, 20f * this.windowDpi), "Fire rate:");
    this.hSliderValue = GUI.HorizontalSlider(new Rect(70f * this.windowDpi, 50f * this.windowDpi, 100f * this.windowDpi, 20f * this.windowDpi), this.hSliderValue, 0.0f, 1f);
    GUI.Label(new Rect(10f * this.windowDpi, 65f * this.windowDpi, 400f * this.windowDpi, 20f * this.windowDpi), "Use the keyboard buttons A/<- and D/-> to change projectiles!");
  }

  private void Counter(int count)
  {
    this.Prefab += count;
    if (this.Prefab > this.Prefabs.Length - 1)
    {
      this.Prefab = 0;
    }
    else
    {
      if (this.Prefab >= 0)
        return;
      this.Prefab = this.Prefabs.Length - 1;
    }
  }

  private void RotateToMouseDirection(GameObject obj, Vector3 destination)
  {
    this.direction = destination - obj.transform.position;
    this.rotation = Quaternion.LookRotation(this.direction);
    obj.transform.localRotation = Quaternion.Lerp(obj.transform.rotation, this.rotation, 1f);
  }
}
