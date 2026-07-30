// Decompiled with JetBrains decompiler
// Type: DragMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class DragMoveComponent : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler
{
  public float longPressTime = 1f;
  public float clickMoveSpd = 10f;
  public float longPressMoveSpd = 1f;
  public Vector2 moveDir;
  private float m_Timer;
  private bool m_HadPressed;
  private bool m_HadLongPressed;
  private float tanRadia;
  private RectTransform moveTarget;
  public InputUIEventMouseCallBack m_MoveEndEvent;

  private bool isValid => (Object) this.moveTarget != (Object) null;

  public void SetMoveLinkObj(RectTransform moveTrans)
  {
    if (moveTrans == this.moveTarget)
      return;
    this.moveTarget = (RectTransform) null;
    this.moveTarget = moveTrans;
  }

  private void OnEnable()
  {
    this.moveDir = new Vector2(this.moveDir.x, this.moveDir.y);
    this.tanRadia = Mathf.Atan2(this.moveDir.y, this.moveDir.x);
    this.ResetData();
  }

  private void Update()
  {
    if (!this.isValid)
      return;
    if (this.m_HadPressed && !this.m_HadLongPressed)
    {
      this.m_Timer += Time.deltaTime;
      if ((double) this.m_Timer > (double) this.longPressTime)
        this.m_HadLongPressed = true;
    }
    if (!this.m_HadLongPressed)
      return;
    this.CalculateMovePos(this.longPressMoveSpd, Time.deltaTime);
  }

  private void CalculateMovePos(float speed, float timer)
  {
    float num1 = timer * speed;
    float num2 = Mathf.Cos(this.tanRadia) * num1;
    float num3 = Mathf.Sin(this.tanRadia) * num1;
    float x;
    float y;
    this.moveTarget.GetLocalPosition(out x, out y, out float _);
    this.moveTarget.SetLocalPosition(num2 + x, num3 + y, 0.0f);
  }

  private void ResetData()
  {
    this.m_HadPressed = false;
    this.m_Timer = 0.0f;
    this.m_HadLongPressed = false;
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    if (!this.isValid)
      return;
    this.m_HadPressed = true;
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    if (!this.isValid)
      return;
    if (!this.m_HadLongPressed)
      this.CalculateMovePos(this.clickMoveSpd, 1f);
    this.ResetData();
    InputUIEventMouseCallBack moveEndEvent = this.m_MoveEndEvent;
    if (moveEndEvent == null)
      return;
    moveEndEvent(eventData);
  }

  private void OnDestroy() => this.moveTarget = (RectTransform) null;
}
