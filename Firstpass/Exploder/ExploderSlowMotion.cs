// Decompiled with JetBrains decompiler
// Type: Exploder.ExploderSlowMotion
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using Exploder.Utils;
using UnityEngine;

#nullable disable
namespace Exploder;

public class ExploderSlowMotion : MonoBehaviour
{
  public float slowMotionTime = 1f;
  private ExploderObject Exploder;
  private float slowMotionSpeed = 1f;
  private bool slowmo;

  private void Start() => this.Exploder = ExploderSingleton.Instance;

  public void EnableSlowMotion(bool status)
  {
    this.slowmo = status;
    if (this.slowmo)
    {
      this.slowMotionSpeed = 0.05f;
      if ((bool) (Object) this.Exploder)
        this.Exploder.FragmentOptions.MeshColliders = true;
    }
    else
    {
      this.slowMotionSpeed = 1f;
      if ((bool) (Object) this.Exploder)
        this.Exploder.FragmentOptions.MeshColliders = false;
    }
    this.slowMotionTime = this.slowMotionSpeed;
  }

  public void Update()
  {
    this.slowMotionSpeed = this.slowMotionTime;
    Time.timeScale = this.slowMotionSpeed;
    Time.fixedDeltaTime = this.slowMotionSpeed * 0.02f;
    if (!Input.GetKeyDown(KeyCode.T))
      return;
    this.slowmo = !this.slowmo;
    this.EnableSlowMotion(this.slowmo);
  }
}
