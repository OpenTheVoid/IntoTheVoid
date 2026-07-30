// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AimBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AimBox : MonoBehaviour
{
  public GameObject FollowGameObject;
  public Vector3 Offset;
  public bool IKFollow;

  private void Update()
  {
    if (!this.IKFollow || (Object) this.FollowGameObject == (Object) null)
      return;
    this.transform.SetPositionAndRotation(this.FollowGameObject.transform.position + this.FollowGameObject.transform.rotation * Vector3.Scale(this.Offset, this.FollowGameObject.transform.lossyScale), this.FollowGameObject.transform.rotation);
  }

  private void LateUpdate()
  {
    if (this.IKFollow || (Object) this.FollowGameObject == (Object) null)
      return;
    this.transform.SetPositionAndRotation(this.FollowGameObject.transform.position + this.FollowGameObject.transform.rotation * Vector3.Scale(this.Offset, this.FollowGameObject.transform.lossyScale), this.FollowGameObject.transform.rotation);
  }
}
