// Decompiled with JetBrains decompiler
// Type: ME_PerPlatformSettings
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class ME_PerPlatformSettings : MonoBehaviour
{
  public bool DisableOnMobiles;
  public bool RenderMobileDistortion;
  [Range(0.1f, 1f)]
  public float ParticleBudgetForMobiles = 1f;
  private bool isMobile;

  private void Awake()
  {
    this.isMobile = this.IsMobilePlatform();
    if (!this.isMobile)
      return;
    if (this.DisableOnMobiles)
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      if ((double) this.ParticleBudgetForMobiles >= 0.99000000953674316)
        return;
      this.ChangeParticlesBudget(this.ParticleBudgetForMobiles);
    }
  }

  private bool IsMobilePlatform()
  {
    bool flag = false;
    if (Application.isMobilePlatform)
      flag = true;
    return flag;
  }

  private void ChangeParticlesBudget(float particlesMul)
  {
    ParticleSystem component = this.GetComponent<ParticleSystem>();
    if ((Object) component == (Object) null)
      return;
    ParticleSystem.MainModule main = component.main;
    (main).maxParticles = Mathf.Max(1, (int) ((double) (main).maxParticles * (double) particlesMul));
    ParticleSystem.EmissionModule emission = component.emission;
    if (!(emission).enabled)
      return;
    ParticleSystem.MinMaxCurve rateOverTime = (emission).rateOverTime;
    if ((double) (rateOverTime).constantMin > 1.0)
    {
      ref ParticleSystem.MinMaxCurve local = ref rateOverTime;
      (local).constantMin = (local).constantMin * particlesMul;
    }
    if ((double) (rateOverTime).constantMax > 1.0)
    {
      ref ParticleSystem.MinMaxCurve local = ref rateOverTime;
      (local).constantMax = (local).constantMax * particlesMul;
    }
    (emission).rateOverTime = rateOverTime;
    ParticleSystem.MinMaxCurve rateOverDistance = (emission).rateOverDistance;
    if ((double) (rateOverDistance).constantMin > 1.0)
    {
      if ((double) (rateOverDistance).constantMin > 1.0)
      {
        ref ParticleSystem.MinMaxCurve local = ref rateOverDistance;
        (local).constantMin = (local).constantMin * particlesMul;
      }
      if ((double) (rateOverDistance).constantMax > 1.0)
      {
        ref ParticleSystem.MinMaxCurve local = ref rateOverDistance;
        (local).constantMax = (local).constantMax * particlesMul;
      }
      (emission).rateOverDistance = rateOverDistance;
    }
    ParticleSystem.Burst[] burstArray = new ParticleSystem.Burst[(emission).burstCount];
    (emission).GetBursts(burstArray);
    for (int index = 0; index < burstArray.Length; ++index)
    {
      if ((burstArray[index]).minCount > (short) 1)
        (burstArray[index]).minCount = (short) ((double) (burstArray[index]).minCount * (double) particlesMul);
      if ((burstArray[index]).maxCount > (short) 1)
        (burstArray[index]).maxCount = (short) ((double) (burstArray[index]).maxCount * (double) particlesMul);
    }
    (emission).SetBursts(burstArray);
  }
}
