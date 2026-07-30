// Decompiled with JetBrains decompiler
// Type: Fow_Script2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class Fow_Script2D : MonoBehaviour
{
  public static List<FowUnit> fowUnits = new List<FowUnit>();
  public Vector3 fowPlaneScale;
  public Vector3 planeOffset;
  public float planeRotation;
  public Color color_fog = Color.black;
  public GameObject prefab_fowPlane;
  private GameObject fogPlane;
  private Camera fowCamera;
  private Camera mainCamera;
  private Mesh fogPlaneMesh;
  private Vector3[] fogPlaneVertices;
  private Color[] fogPlaneColors;
  public float updateFrequency;
  private float updateTimer;

  private void Start()
  {
    this.mainCamera = this.transform.parent.GetComponent<Camera>();
    this.fowCamera = this.GetComponent<Camera>();
    this.fowCamera.depth = this.mainCamera.depth + 1f;
    this.fowCamera.farClipPlane = this.mainCamera.farClipPlane;
    this.fowCamera.nearClipPlane = this.mainCamera.nearClipPlane;
    this.fowCamera.orthographic = this.mainCamera.orthographic;
    this.fowCamera.orthographicSize = this.mainCamera.orthographicSize;
    this.fogPlane = Object.Instantiate<GameObject>(this.prefab_fowPlane);
    if (this.fogPlane.layer == 0)
      Debug.LogError((object) "Error: Fog plane is missing the FOW layer!");
    this.fogPlaneMesh = this.fogPlane.GetComponent<MeshFilter>().mesh;
    this.fogPlane.GetComponent<Renderer>().material.SetColor("_TintColor", this.color_fog);
    this.fogPlaneVertices = this.fogPlaneMesh.vertices;
    this.fogPlaneColors = new Color[this.fogPlaneVertices.Length];
    for (int index = 0; index < this.fogPlaneColors.Length; ++index)
      this.fogPlaneColors[index] = this.color_fog;
  }

  private void Update()
  {
    this.fogPlane.transform.position = new Vector3(this.mainCamera.transform.position.x, this.mainCamera.transform.position.y, 0.0f) + this.planeOffset;
    this.fogPlane.transform.localScale = this.fowPlaneScale;
    this.fogPlane.transform.localRotation = Quaternion.Euler(180f, 0.0f, this.planeRotation);
    this.fowCamera.fieldOfView = this.mainCamera.fieldOfView;
    this.updateTimer -= 1f * Time.deltaTime;
    if ((double) this.updateTimer > 0.0)
      return;
    this.updateTimer = this.updateFrequency;
    for (int index = 0; index < this.fogPlaneVertices.Length; ++index)
      this.fogPlaneColors[index].a = 1f;
    foreach (FowUnit fowUnit in Fow_Script2D.fowUnits)
    {
      for (int index = 0; index < this.fogPlaneVertices.Length; ++index)
      {
        float num1 = Vector3.SqrMagnitude(this.fogPlane.transform.TransformPoint(this.fogPlaneVertices[index]) - new Vector3(fowUnit.transform.position.x, fowUnit.transform.position.y, this.fogPlane.transform.position.z));
        float num2 = Mathf.Min(this.fogPlaneColors[index].a, (float) (((double) num1 - (double) fowUnit.edgeSharpness * 50.0) / ((double) fowUnit.radius * (double) fowUnit.radius)));
        this.fogPlaneColors[index].a = num2;
      }
    }
    this.fogPlaneMesh.colors = this.fogPlaneColors;
  }
}
