// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LookAtPlayerConstrain
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using RootMotion.FinalIK;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class LookAtPlayerConstrain : MonoBehaviour
{
  [SerializeField]
  private float maxAngle = 120f;
  private LookAtIK lookIK;
  private CoroutineHandle timerHandle;

  private CharacterObject character
  {
    get => (CharacterObject) Singleton<CharacterManager>.instance.CharacterObj;
  }

  private void OnEnable() => this.CalculateLookAt();

  private void OnDisable() => this.DisposeTimer();

  private void OnDestroy() => this.DisposeTimer();

  private void CalculateLookAt()
  {
    this.lookIK = this.GetComponentInChildren<LookAtIK>();
    if (!(bool) (UnityEngine.Object) this.lookIK)
    {
      LogManager.LogError("缺少LookAtIK组件，objectName=" + this.name);
    }
    else
    {
      this.DisposeTimer();
      this.timerHandle = Timing.CallContinuously(float.MaxValue, (Action) (() =>
      {
        if (!(bool) (UnityEngine.Object) this.lookIK)
        {
          this.DisposeTimer();
        }
        else
        {
          float f = Vector3.Dot(this.transform.forward, (this.character.transform.position - this.transform.position).normalized);
          if ((double) f > 0.0 && (double) Mathf.Acos(f) * 57.2957763671875 <= (double) this.maxAngle)
          {
            this.lookIK.enabled = true;
            this.lookIK.solver.target = this.character.transform;
          }
          else
            this.lookIK.enabled = false;
        }
      }));
    }
  }

  private void DisposeTimer()
  {
    if (!this.timerHandle.IsValid)
      return;
    Timing.KillCoroutines(this.timerHandle);
  }
}
