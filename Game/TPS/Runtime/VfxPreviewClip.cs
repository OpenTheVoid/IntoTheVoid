// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.VfxPreviewClip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class VfxPreviewClip
{
  public GameObject Root;
  public bool follow;
  public PointType PointType;
  public Vector3 PosOffset;
  public bool loop;
  public bool change;
  public Vector3 startPos;
  public Vector3 startRot;
  public Vector3 startScale;
  public Vector3 endPos;
  public Vector3 endRot;
  public Vector3 endScale;
  public AnimationCurve changeCurve;
  private GameObject _vfxObject;
  private GameObject _rootGameObject;
  private ParticleSystem[] pss;
  private TrailRenderer[] trails;
  [HideInInspector]
  public int StartFrame;
  [HideInInspector]
  public int EndFrame;
  private int _lastFrame;
  private Vector3 originPos;
  private Vector3 originRot;
  private Vector3 originScale;
  private GameObject _followGameObject;

  private int Duration => this.EndFrame - this.StartFrame;

  public void Init(GameObject owner) => this._rootGameObject = owner;

  public void Update(int curFrame)
  {
    if (this._lastFrame == curFrame)
      return;
    this._lastFrame = curFrame;
    if (curFrame == this.StartFrame)
      this.InitVfx();
    if (this.WithinRange(curFrame))
    {
      this.Sampler(0.033f);
      if (this.follow)
        this.Follow();
      if (this.change)
      {
        this.Move(curFrame);
        this.Rotate(curFrame);
        this.Scale(curFrame);
      }
    }
    if (curFrame < this.EndFrame)
      return;
    this.Clear();
  }

  private void Follow()
  {
    if ((Object) this._followGameObject == (Object) null)
      return;
    this._vfxObject.transform.position = this._followGameObject.transform.position;
  }

  private void Move(int curFrame)
  {
    if (this.endPos - this.startPos == Vector3.zero)
      return;
    this.originPos = (this.endPos - this.startPos) / (float) this.Duration * (float) curFrame;
    this._vfxObject.transform.position = this.originPos;
  }

  private void Rotate(int curFrame)
  {
    if (this.endRot - this.startRot == Vector3.zero)
      return;
    this.originRot = (this.endRot - this.startRot) / (float) this.Duration * (float) curFrame;
    this._vfxObject.transform.localEulerAngles = this.originRot;
  }

  private void Scale(int curFrame)
  {
    if (this.endScale - this.startScale == Vector3.zero)
      return;
    this.originScale = (this.endScale - this.startScale) / (float) this.Duration * (float) curFrame;
    this._vfxObject.transform.localScale = this.originScale;
  }

  private bool WithinRange(int curFrame)
  {
    return curFrame >= this.StartFrame && curFrame <= this.EndFrame;
  }

  private void Sampler(float fTime)
  {
    if (this.pss == null)
      return;
    for (int index = 0; index < this.pss.Length; ++index)
    {
      if ((Object) this.pss[index] != (Object) null)
      {
        this.pss[index].Stop(false, (ParticleSystemStopBehavior) 0);
        this.pss[index].Play(false);
        this.pss[index].Simulate(fTime);
      }
    }
  }

  private void InitVfx()
  {
  }

  private void InitParticleSystem()
  {
    for (int index = 0; index < this.pss.Length; ++index)
    {
      if ((Object) this.pss[index] != (Object) null)
      {
        this.pss[index].Stop(false, (ParticleSystemStopBehavior) 0);
        this.pss[index].Play(false);
      }
    }
  }

  private void Clear()
  {
  }

  private T[] InitDatas<T>(T[] data) where T : new() => new T[0];

  private void ClearCacheData()
  {
  }
}
