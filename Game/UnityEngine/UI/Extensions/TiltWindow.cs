// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.TiltWindow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

public class TiltWindow : MonoBehaviour, IDragHandler, IEventSystemHandler
{
  public Vector2 range = new Vector2(5f, 3f);
  private Transform mTrans;
  private Quaternion mStart;
  private Vector2 mRot = Vector2.zero;
  private Vector2 m_screenPos;

  private void Start()
  {
    this.mTrans = this.transform;
    this.mStart = this.mTrans.localRotation;
  }

  private void Update()
  {
    Vector3 screenPos = (Vector3) this.m_screenPos;
    float num1 = (float) Screen.width * 0.5f;
    float num2 = (float) Screen.height * 0.5f;
    this.mRot = Vector2.Lerp(this.mRot, new Vector2(Mathf.Clamp((screenPos.x - num1) / num1, -1f, 1f), Mathf.Clamp((screenPos.y - num2) / num2, -1f, 1f)), Time.deltaTime * 5f);
    this.mTrans.localRotation = this.mStart * Quaternion.Euler(-this.mRot.y * this.range.y, this.mRot.x * this.range.x, 0.0f);
  }

  public void OnDrag(PointerEventData eventData) => this.m_screenPos = eventData.position;
}
