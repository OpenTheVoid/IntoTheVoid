// Decompiled with JetBrains decompiler
// Type: EpicToonFX.ETFXLoopScript
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace EpicToonFX;

public class ETFXLoopScript : MonoBehaviour
{
  public GameObject chosenEffect;
  public float loopTimeLimit = 2f;
  [Header("Spawn without")]
  public bool disableLights = true;
  public bool disableSound = true;

  private void Start() => this.PlayEffect();

  public void PlayEffect() => this.StartCoroutine("EffectLoop");

  private IEnumerator EffectLoop()
  {
    ETFXLoopScript etfxLoopScript = this;
    GameObject effectPlayer = Object.Instantiate<GameObject>(etfxLoopScript.chosenEffect, etfxLoopScript.transform.position, etfxLoopScript.transform.rotation);
    if (etfxLoopScript.disableLights && (bool) (Object) effectPlayer.GetComponent<Light>())
      effectPlayer.GetComponent<Light>().enabled = false;
    if (etfxLoopScript.disableSound && (bool) (Object) effectPlayer.GetComponent<AudioSource>())
      effectPlayer.GetComponent<AudioSource>().enabled = false;
    yield return (object) new WaitForSeconds(etfxLoopScript.loopTimeLimit);
    Object.Destroy((Object) effectPlayer);
    etfxLoopScript.PlayEffect();
  }
}
