// Decompiled with JetBrains decompiler
// Type: BezierLaserGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class BezierLaserGroup : MonoBehaviour
{
  [SerializeField]
  private int laserCount = 4;
  [SerializeField]
  private BezierLaser LaserTemp;
  [SerializeField]
  private float rotateSpeedMin = 5f;
  [SerializeField]
  private float rotateSpeedMax = 10f;
  private BezierLaser[] lasers;
  [SerializeField]
  private float[] controlPointRate = new float[2]
  {
    0.1f,
    0.3f
  };
  [SerializeField]
  private float[] controlPointRandomSphere = new float[2]
  {
    0.2f,
    0.3f
  };
  public Transform target;

  public void Start()
  {
    this.lasers = new BezierLaser[this.laserCount];
    Transform transform1 = Singleton<CharacterManager>.GetInstance().Character.beObject.transform;
    this.transform.SetParent(transform1);
    Transform transform2 = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
    transform2.name = "fuck";
    transform2.position = transform1.position + transform1.forward * 10f + Vector3.up * 2f;
    this.transform.localPosition = Vector3.zero + Vector3.up * 2f;
    this.target = transform2;
    float num = Vector3.Distance(this.target.position, transform1.transform.position + Vector3.up * 2f);
    for (int index = 0; index < this.laserCount; ++index)
    {
      BezierLaser bezierLaser = Object.Instantiate<BezierLaser>(this.LaserTemp, this.transform, true);
      bezierLaser.transform.localPosition = Vector3.zero;
      bezierLaser.transform.localScale = Vector3.one;
      bezierLaser.target = transform2.transform;
      bezierLaser.gameObject.SetActive(true);
      Vector3 lhs = Random.insideUnitSphere * this.controlPointRandomSphere[0];
      bezierLaser.points[1].localPosition = new Vector3(0.0f, 0.0f, num * this.controlPointRate[0]) + lhs;
      Vector3 rhs = Random.insideUnitSphere * this.controlPointRandomSphere[1];
      while ((double) Vector3.Dot(lhs, rhs) > 0.5)
        rhs = Random.insideUnitSphere * this.controlPointRandomSphere[1];
      bezierLaser.points[2].localPosition = new Vector3(0.0f, 0.0f, num * this.controlPointRate[1]) + rhs;
      TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMoveY(bezierLaser.points[1], -lhs.y, 1f), -1, LoopType.Yoyo));
      TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMoveY(bezierLaser.points[2], -rhs.y, 1f), -1, LoopType.Yoyo));
      TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMoveZ(bezierLaser.points[1], num * this.controlPointRate[0] - lhs.z, 1f), -1, LoopType.Yoyo));
      TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMoveZ(bezierLaser.points[2], num * this.controlPointRate[1] - lhs.z, 1f), -1, LoopType.Yoyo));
      this.lasers[index] = bezierLaser;
    }
  }

  public void Update()
  {
    foreach (Component laser in this.lasers)
      laser.transform.Rotate(Vector3.forward, Random.Range(this.rotateSpeedMin, this.rotateSpeedMax) * Time.deltaTime);
  }
}
