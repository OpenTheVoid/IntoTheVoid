// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.TestScripts.MoveSpeedPlaneTest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.TestScripts;

public class MoveSpeedPlaneTest : MonoBehaviour
{
  public float speed;
  public Quaternion rot;
  public bool Reset;

  public void Start() => this.Reset = false;

  public void Update()
  {
    if (this.Reset)
    {
      this.ResetButton();
      this.Reset = false;
    }
    this.transform.rotation = this.rot;
    this.transform.position += this.transform.forward.normalized * this.speed * Time.deltaTime;
  }

  public void ResetButton() => this.transform.position = Vector3.zero;
}
