// Decompiled with JetBrains decompiler
// Type: ScatteredObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class ScatteredObject : ICloneable
{
  public bool enable;
  public GameObject prefab;
  public bool isPrefab;
  public bool isScaleOption;
  public bool isScale;
  public bool uniformScale = true;
  public bool isScaleParticle = true;
  public bool isScaleLight = true;
  public float xMinScale = 0.8f;
  public float xmaxScale = 1.2f;
  public float yMinScale = 0.8f;
  public float yMaxScale = 1.2f;
  public float zMinScale = 0.8f;
  public float zMaxScale = 1.2f;
  public bool isRotationOption;
  public bool isRotationX;
  public float xMinRot = -25f;
  public float xMaxRot = 25f;
  public bool isRotationY;
  public float yMinRot = -180f;
  public float yMaxRot = 180f;
  public bool isRotationZ;
  public float zMinRot = -25f;
  public float zMaxRot = 25f;
  public float offset;
  public bool isWait2delete;
  public bool showOption;
  public Texture2D preview;

  public object Clone() => this.MemberwiseClone();

  public static void ApplyRS(Transform tr, ScatteredObject scatter)
  {
    if (scatter.isScale)
    {
      if (scatter.uniformScale)
      {
        float num = UnityEngine.Random.Range(scatter.xMinScale, scatter.xmaxScale);
        tr.localScale = new Vector3(num, num, num);
        ScatteredObject.ScaleEffect(tr, num, scatter.isScaleLight, scatter.isScaleParticle);
      }
      else
      {
        tr.localScale = new Vector3(UnityEngine.Random.Range(scatter.xMinScale, scatter.xmaxScale), UnityEngine.Random.Range(scatter.yMinScale, scatter.yMaxScale), UnityEngine.Random.Range(scatter.zMinScale, scatter.zMaxScale));
        ScatteredObject.ScaleEffect(tr, (float) (((double) tr.localScale.x + (double) tr.localScale.y + (double) tr.localScale.z) / 3.0), scatter.isScaleLight, scatter.isScaleParticle);
      }
    }
    if (!scatter.isRotationX && !scatter.isRotationY && !scatter.isRotationZ)
      return;
    Vector3 eulerAngles = tr.eulerAngles;
    if (scatter.isRotationX)
      eulerAngles.x = UnityEngine.Random.Range(scatter.xMinRot, scatter.xMaxRot);
    if (scatter.isRotationY)
      eulerAngles.y = UnityEngine.Random.Range(scatter.yMinRot, scatter.yMaxRot);
    if (scatter.isRotationZ)
      eulerAngles.z = UnityEngine.Random.Range(scatter.zMinRot, scatter.zMaxRot);
    tr.eulerAngles = eulerAngles;
  }

  public static void ScaleEffect(
    Transform tr,
    float scaleFactor,
    bool isScaleLight,
    bool isScaleParticle)
  {
  }
}
