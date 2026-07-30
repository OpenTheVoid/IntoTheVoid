// Decompiled with JetBrains decompiler
// Type: ScenePropAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ScenePropAnimator : MonoBehaviour
{
  [Header("Angles (deg)")]
  public float swingZ = 15f;
  public float swingX = 8f;
  public float twistY = 2f;
  [Header("Speed")]
  public float freqZ = 1f;
  public float freqX = 1.37f;
  public float freqY = 0.7f;
  [Header("Wind randomness")]
  [Range(0.0f, 0.6f)]
  public float noise = 0.2f;
  public float timeScale = 1f;
  [Header("Seed from world position")]
  public float worldSeedScale = 0.37f;
  private Quaternion _baseLocalRot;
  private float _seed;

  private static float Hash31(Vector3 p)
  {
    double f = (double) Mathf.Sin(Vector3.Dot(p, new Vector3(12.9898f, 78.233f, 37.719f))) * 43758.546875;
    return (float) f - Mathf.Floor((float) f);
  }

  private void Awake()
  {
    this._baseLocalRot = this.transform.localRotation;
    this._seed = ScenePropAnimator.Hash31(this.transform.position * this.worldSeedScale) * 1000f;
  }

  private void Update()
  {
    float num1 = Time.time * this.timeScale;
    float num2 = (float) (((double) Mathf.PerlinNoise(this._seed * 0.01f, num1 * 0.2f) - 0.5) * 2.0);
    float num3 = (float) (1.0 + (double) num2 * (double) this.noise);
    float z = Mathf.Sin(num1 * this.freqZ + this._seed) * this.swingZ * num3;
    this.transform.localRotation = this._baseLocalRot * Quaternion.Euler((float) ((double) Mathf.Sin((float) ((double) num1 * (double) this.freqX + (double) this._seed * 1.309999942779541)) * (double) this.swingX * (1.0 + (double) num2 * (double) this.noise * 0.699999988079071)), Mathf.Sin((float) ((double) num1 * (double) this.freqY + (double) this._seed * 0.76999998092651367)) * this.twistY, z);
  }
}
