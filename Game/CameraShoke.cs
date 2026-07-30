// Decompiled with JetBrains decompiler
// Type: CameraShoke
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class CameraShoke : MonoBehaviour
{
  public Transform camTransform;
  public float n_shake;
  public float n_shakeAmount = 0.15f;
  public float n_decreaseFactor = 1f;
  private Vector3 m_v3_randomOffest = new Vector3(-0.1f, 0.0f, 0.1f);
  private Vector3 m_v3_weight = Vector3.one;

  public void Init(GameObject l_go_camera) => this.camTransform = l_go_camera.transform;

  public void Shoke(
    float l_n_shokeTime,
    float l_n_amount,
    float l_n_decreaseFactor,
    Vector3 l_v3_randomOffest,
    Vector3 l_v3_weight)
  {
    this.n_shake = l_n_shokeTime;
    this.n_shakeAmount = l_n_amount;
    this.n_decreaseFactor = l_n_decreaseFactor;
    this.m_v3_randomOffest = l_v3_randomOffest;
    this.m_v3_weight = l_v3_weight;
  }

  public void UpdateShoke()
  {
    if ((double) this.n_shake > 0.0)
    {
      Vector3 vector3 = Random.insideUnitSphere * this.n_shakeAmount + this.m_v3_randomOffest;
      float num = this.m_v3_weight.x + this.m_v3_weight.y + this.m_v3_weight.z;
      if ((double) num == 0.0)
        return;
      vector3.x *= this.m_v3_weight.x / num;
      vector3.y *= this.m_v3_weight.y / num;
      vector3.z *= this.m_v3_weight.z / num;
      this.camTransform.localPosition = vector3;
      this.n_shake -= Time.deltaTime * this.n_decreaseFactor;
    }
    else
    {
      this.camTransform.localPosition = Vector3.zero;
      this.n_shake = 0.0f;
    }
  }
}
