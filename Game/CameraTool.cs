// Decompiled with JetBrains decompiler
// Type: CameraTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using UnityEngine;

#nullable disable
public class CameraTool : MonoBehaviour
{
  private static float decay = 0.01f;
  private static float time;
  private static float dctime = 0.0f;
  private static float intensity;
  private static float nwintensity;
  private static Vector3 oldpos;
  private static Transform ts;
  private static CoroutineHandle te;
  private static bool _lock = true;

  public static void shake(Transform _ts, float _intensity = 0.2f, float _time = 1f)
  {
    CameraTool._lock = false;
    CameraTool.ts = _ts;
    CameraTool.time = _time * _intensity;
    CameraTool.dctime = 0.0f;
    CameraTool.nwintensity = (float) ((double) CameraTool.decay / (double) _intensity / (double) _time * 0.20000000298023224);
    CameraTool.intensity = _intensity;
    CameraTool.oldpos = CameraTool.ts.position;
    CameraTool.te = Timing.CallContinuously(float.MaxValue, new Action(CameraTool.doUpdate));
  }

  private static void doUpdate()
  {
    if ((UnityEngine.Object) CameraTool.ts == (UnityEngine.Object) null || CameraTool._lock)
      return;
    if ((double) CameraTool.time >= (double) CameraTool.dctime)
    {
      CameraTool.ts.position = CameraTool.oldpos + UnityEngine.Random.insideUnitSphere * CameraTool.intensity;
      CameraTool.intensity -= CameraTool.nwintensity;
      CameraTool.dctime += CameraTool.decay;
    }
    else
    {
      CameraTool._lock = true;
      CameraTool.ts.position = CameraTool.oldpos;
      Timing.KillCoroutines(CameraTool.te);
    }
  }
}
