// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineboyBeginnerModel
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

[SelectionBase]
public class SpineboyBeginnerModel : MonoBehaviour
{
  [Header("Current State")]
  public SpineBeginnerBodyState state;
  public bool facingLeft;
  [Range(-1f, 1f)]
  public float currentSpeed;
  [Header("Balance")]
  public float shootInterval = 0.12f;
  private float lastShootTime;

  public event Action ShootEvent;

  public void TryJump() => this.StartCoroutine(this.JumpRoutine());

  public void TryShoot()
  {
    float time = Time.time;
    if ((double) time - (double) this.lastShootTime <= (double) this.shootInterval)
      return;
    this.lastShootTime = time;
    if (this.ShootEvent == null)
      return;
    this.ShootEvent();
  }

  public void TryMove(float speed)
  {
    this.currentSpeed = speed;
    if ((double) speed != 0.0)
      this.facingLeft = (double) speed < 0.0;
    if (this.state == SpineBeginnerBodyState.Jumping)
      return;
    this.state = (double) speed == 0.0 ? SpineBeginnerBodyState.Idle : SpineBeginnerBodyState.Running;
  }

  private IEnumerator JumpRoutine()
  {
    SpineboyBeginnerModel spineboyBeginnerModel = this;
    if (spineboyBeginnerModel.state != SpineBeginnerBodyState.Jumping)
    {
      spineboyBeginnerModel.state = SpineBeginnerBodyState.Jumping;
      Vector3 pos = spineboyBeginnerModel.transform.localPosition;
      float t;
      for (t = 0.0f; (double) t < 0.60000002384185791; t += Time.deltaTime)
      {
        float num = (float) (20.0 * (0.60000002384185791 - (double) t));
        spineboyBeginnerModel.transform.Translate(num * Time.deltaTime * Vector3.up);
        yield return (object) null;
      }
      for (t = 0.0f; (double) t < 0.60000002384185791; t += Time.deltaTime)
      {
        float num = 20f * t;
        spineboyBeginnerModel.transform.Translate(num * Time.deltaTime * Vector3.down);
        yield return (object) null;
      }
      spineboyBeginnerModel.transform.localPosition = pos;
      pos = new Vector3();
      spineboyBeginnerModel.state = SpineBeginnerBodyState.Idle;
    }
  }
}
