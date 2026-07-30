// Decompiled with JetBrains decompiler
// Type: TakeUnitMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
[DefaultExecutionOrder(-1000)]
public class TakeUnitMove : MonoBehaviour
{
  private List<BeUnit> unitList = new List<BeUnit>(5);
  private Vector3 lastPosition;
  private Vector3 deltMove;
  private Vector3 speed;
  private Rigidbody _rigidbody;

  private void Start() => this._rigidbody = this.GetComponent<Rigidbody>();

  private void OnTriggerEnter(Collider other)
  {
    BeObject beObject = other.gameObject.TryGetBeObject();
    if (!((Object) beObject != (Object) null) || !(beObject.beUnit is CharacterUnit))
      return;
    if (this.unitList != null)
    {
      if (this.unitList.Contains(beObject.beUnit))
        return;
      this.unitList.Add(beObject.beUnit);
    }
    else
      this.unitList[0] = beObject.beUnit;
  }

  private void OnTriggerExit(Collider other)
  {
    BeObject beObject = other.gameObject.TryGetBeObject();
    if (!((Object) beObject != (Object) null) || !(beObject.beUnit is CharacterUnit beUnit))
      return;
    beUnit.beObject.CharacterLocomotion.AddForce(this.speed, 1, false, false);
    if (this.unitList == null || !this.unitList.Contains(beObject.beUnit))
      return;
    this.unitList.Remove(beObject.beUnit);
  }

  private void FixedUpdate()
  {
    if (this.lastPosition != Vector3.zero)
    {
      this.deltMove = this.transform.position - this.lastPosition;
      this.speed = this.deltMove / Time.fixedDeltaTime;
      if (this.unitList != null)
      {
        foreach (BeUnit unit in this.unitList)
        {
          if (unit != null && unit is CharacterUnit characterUnit)
            characterUnit.beObject.CharacterLocomotion.AddSustainedForce(this.speed);
        }
      }
    }
    this.lastPosition = this.transform.position;
  }
}
