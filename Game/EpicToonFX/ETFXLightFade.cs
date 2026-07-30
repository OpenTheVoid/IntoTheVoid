// Decompiled with JetBrains decompiler
// Type: EpicToonFX.ETFXLightFade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EpicToonFX;

public class ETFXLightFade : MonoBehaviour
{
  [Header("Seconds to dim the light")]
  public float life = 0.2f;
  public bool killAfterLife = true;
  private Light li;
  private float initIntensity;

  private void Start()
  {
    if ((bool) (Object) this.gameObject.GetComponent<Light>())
    {
      this.li = this.gameObject.GetComponent<Light>();
      this.initIntensity = this.li.intensity;
    }
    else
      MonoBehaviour.print((object) ("No light object found on " + this.gameObject.name));
  }

  private void Update()
  {
    if (!(bool) (Object) this.gameObject.GetComponent<Light>())
      return;
    this.li.intensity -= this.initIntensity * (Time.deltaTime / this.life);
    if (!this.killAfterLife || (double) this.li.intensity > 0.0)
      return;
    Object.Destroy((Object) this.gameObject.GetComponent<Light>());
  }
}
