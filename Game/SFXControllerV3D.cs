// Decompiled with JetBrains decompiler
// Type: SFXControllerV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class SFXControllerV3D : MonoBehaviour
{
  public AudioSource loopingSFX;
  public GameObject[] waveSfxPrefabs;
  private float globalProgress;

  public void SetGlobalProgress(float gp) => this.globalProgress = gp;

  private void Update()
  {
    Object.Instantiate<GameObject>(this.waveSfxPrefabs[Random.Range(0, this.waveSfxPrefabs.Length)], this.transform.position, this.transform.rotation);
    if (!(bool) (Object) this.loopingSFX)
      return;
    this.loopingSFX.volume = this.globalProgress;
  }
}
