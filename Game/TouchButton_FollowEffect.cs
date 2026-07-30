// Decompiled with JetBrains decompiler
// Type: TouchButton_FollowEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class TouchButton_FollowEffect : MonoBehaviour
{
  public Transform followTarget;
  public Transform effect;
  public float showOffset = 10f;
  private Vector3 orinPos;

  private void Start()
  {
    if ((Object) this.followTarget == (Object) null)
      this.followTarget = this.transform.parent.Find("Move-Joystick-Hat");
    if ((Object) this.effect == (Object) null)
      this.effect = this.transform.Find("Effect");
    if ((Object) this.followTarget != (Object) null)
      this.orinPos = this.followTarget.localPosition;
    if (!((Object) this.effect != (Object) null))
      return;
    this.effect.gameObject.SetActive(true);
    this.effect.gameObject.UICustomActive(false);
  }

  private void Update()
  {
    if ((Object) this.followTarget == (Object) null)
      return;
    Vector3 vector3 = this.followTarget.localPosition - this.orinPos;
    if (!((Object) this.effect != (Object) null))
      return;
    this.effect.gameObject.UICustomActive((double) vector3.magnitude > (double) this.showOffset);
    if ((double) vector3.magnitude <= (double) this.showOffset)
      return;
    this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, Mathf.Atan(vector3.y / vector3.x) * 57.29578f + ((double) vector3.x < 0.0 ? 180f : 0.0f));
  }
}
