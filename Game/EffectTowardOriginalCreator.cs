// Decompiled with JetBrains decompiler
// Type: EffectTowardOriginalCreator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (EffectObject))]
public class EffectTowardOriginalCreator : MonoBehaviour
{
  private EffectObject effectScript;
  private Transform child;

  private void Start()
  {
    this.effectScript = this.GetComponent<EffectObject>();
    this.child = this.transform.GetChild(0);
  }

  private void OnEnable()
  {
    this.effectScript = this.GetComponent<EffectObject>();
    this.child = this.transform.GetChild(0);
  }

  private void Update()
  {
    BeObject beObject = this.effectScript.OriginalCreator?.beObject;
    if ((Object) beObject == (Object) null)
      return;
    GameObject pointGameObject = beObject.GetPointGameObject(TPSData.PointType.chest);
    Vector3 worldPosition = (bool) (Object) pointGameObject ? pointGameObject.transform.position : beObject.transform.position;
    if (Utility.IsPossiblyVisible(worldPosition))
    {
      this.ShowHideEffect(false);
    }
    else
    {
      this.ShowHideEffect(true);
      this.effectScript.transform.localRotation = Quaternion.LookRotation(worldPosition - this.transform.position, Vector3.up);
    }
  }

  private void ShowHideEffect(bool active) => this.child.gameObject.CustomActive(active);
}
