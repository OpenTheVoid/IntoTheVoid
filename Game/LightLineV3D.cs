// Decompiled with JetBrains decompiler
// Type: LightLineV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class LightLineV3D : MonoBehaviour
{
  public float maxLength = 32f;
  public AnimationCurve shaderProgressCurve;
  public AnimationCurve shaderImpactCurve;
  public float moveHitToSource = 0.5f;
  public int distanceBetweenLights = 1;
  public bool scalingWithSize = true;
  public float finalSize = 1f;
  public Light lightPrefab;
  public float lightRange = 5f;
  public float lightIntensity = 1f;
  public Color finalColor;
  public bool scaleDensityWithSize;
  private Color currentColor;
  private Vector3[] pointLightSpawnPositions;
  private float globalProgress;
  private float globalimpactProgress;
  private int positionArrayLenght;
  private Light[] lights;
  private int roundedMaxLength;
  private float progress;
  private float impactProgress;
  private float resultProgress;

  private void LaserControl()
  {
    this.progress = this.shaderProgressCurve.Evaluate(this.globalProgress);
    this.impactProgress = this.shaderImpactCurve.Evaluate(this.globalimpactProgress);
    this.resultProgress = this.progress + this.impactProgress;
  }

  public void SetFinalColor(Color col) => this.finalColor = col;

  private void LaserCastRay()
  {
    RaycastHit hitInfo;
    if (Physics.Raycast(this.transform.position, this.transform.forward, out hitInfo, this.maxLength))
    {
      this.positionArrayLenght = Mathf.RoundToInt(hitInfo.distance / (float) this.distanceBetweenLights);
      this.pointLightSpawnPositions = new Vector3[this.positionArrayLenght];
    }
    else
    {
      this.positionArrayLenght = Mathf.RoundToInt(this.maxLength / (float) this.distanceBetweenLights);
      this.pointLightSpawnPositions = new Vector3[this.positionArrayLenght];
    }
  }

  private void CreateLights()
  {
    this.lights = new Light[this.roundedMaxLength];
    for (int index = 0; index < this.roundedMaxLength; ++index)
    {
      this.lights[index] = Object.Instantiate<Light>(this.lightPrefab);
      this.lights[index].transform.parent = this.transform;
      this.lights[index].gameObject.SetActive(false);
      this.lights[index].color = this.finalColor;
    }
  }

  private void ActivateLights()
  {
    for (int index = 0; index < this.roundedMaxLength; ++index)
      this.lights[index].gameObject.SetActive(false);
    for (int index = 0; index < this.positionArrayLenght; ++index)
    {
      this.lights[index].color = this.finalColor;
      this.lights[index].gameObject.SetActive(true);
    }
  }

  private void Start()
  {
    this.roundedMaxLength = Mathf.RoundToInt(this.maxLength);
    this.CreateLights();
    this.LaserCastRay();
    this.ActivateLights();
    this.LaserControl();
    this.UpdateLaserParts();
  }

  private void UpdateLaserParts()
  {
    for (int index = 0; index < this.positionArrayLenght; ++index)
    {
      this.pointLightSpawnPositions[index] = new Vector3(0.0f, 0.0f, 0.0f) + new Vector3(0.0f, 0.0f, (float) (index * this.distanceBetweenLights) * (1f / this.finalSize));
      this.lights[index].transform.localPosition = this.pointLightSpawnPositions[index];
      this.lights[index].intensity = this.resultProgress * this.lightIntensity;
      this.lights[index].range = this.lightRange * this.finalSize;
    }
  }

  public void SetGlobalProgress(float gp) => this.globalProgress = gp;

  public void SetGlobalImpactProgress(float gp) => this.globalimpactProgress = gp;

  public void OnUpdate() => this.Update();

  private void Update()
  {
    if (this.scalingWithSize)
      this.finalSize = this.gameObject.transform.lossyScale.x;
    this.LaserCastRay();
    this.LaserControl();
    if (this.positionArrayLenght != this.lights.Length || this.currentColor != this.finalColor)
      this.ActivateLights();
    this.UpdateLaserParts();
    this.currentColor = this.finalColor;
  }
}
