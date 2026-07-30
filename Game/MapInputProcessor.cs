// Decompiled with JetBrains decompiler
// Type: MapInputProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using System;
using UnityEngine;

#nullable disable
public class MapInputProcessor
{
  private Vector3 downPos;
  private Camera mapCamera;
  private bool isDown;
  private int isScroll = 5;
  public Action onMouseDown;
  public Action onMouseUp;
  public Action<Vector3> onMove;
  public Action<Vector3> onInertiaMove;
  public Action<float> onScroll;
  public Action<float> onStopScroll;
  public GameObject mapCamGo;
  public IMapInput mapInput;
  public bool UseOriginMouseOffset;
  public bool CanOperateOverUI;
  public bool FirstFrame = true;
  private Vector3 hp;
  private float depth;
  private Vector3 hp2;
  private Vector3 cacheScrollPos;
  private float depth2;

  public MapInputProcessor(GameObject mapCamera, IMapInput mapInput)
  {
    this.mapCamGo = mapCamera;
    this.mapInput = mapInput;
    this.mapCamera = this.mapCamGo.GetComponent<Camera>();
  }

  private Vector3 GetIntersectWithLineAndPlane(
    Vector3 linePoint,
    Vector3 lineVec,
    Vector3 planePoint,
    Vector3 planeNormal)
  {
    float num = Vector3.Dot(planePoint - linePoint, planeNormal) / Vector3.Dot(lineVec, planeNormal);
    return linePoint + lineVec * num;
  }

  private Vector3 CalculateOffset()
  {
    Vector3 mousePosition = Input.mousePosition;
    if (!this.UseOriginMouseOffset)
      return this.GetIntersectWithLineAndPlane(this.mapCamGo.transform.position, (this.mapCamGo.transform.position - this.mapCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, this.depth))).normalized, this.hp, Vector3.up) - this.hp;
    Vector3 offset = mousePosition - this.downPos;
    this.downPos = mousePosition;
    return offset;
  }

  public Vector3 CalculateOffsetScrollPos()
  {
    Vector3 cacheScrollPos = this.cacheScrollPos;
    return this.GetIntersectWithLineAndPlane(this.mapCamGo.transform.position, (this.mapCamGo.transform.position - this.mapCamera.ScreenToWorldPoint(new Vector3(cacheScrollPos.x, cacheScrollPos.y, this.depth2))).normalized, this.hp2, Vector3.up) - this.hp2;
  }

  public void ScrollHit()
  {
    this.cacheScrollPos = this.mapInput.ScrollPos();
    RaycastHit hitInfo;
    if (!Physics.Raycast(this.mapCamera.ScreenPointToRay(this.mapInput.ScrollPos()), out hitInfo, 1000f, 1 << LayerManager.WorldMap))
      return;
    this.hp2 = hitInfo.point;
    this.depth2 = Vector3.Project(this.mapCamGo.transform.position - hitInfo.point, this.mapCamera.transform.forward).magnitude;
  }

  public void TickScrollEvent()
  {
    if (!this.mapCamera.gameObject.activeSelf || !this.mapInput.IsInputInWindow() || this.mapInput.IsPlayMapDialogue() || !this.CanOperateOverUI && this.mapInput.IsOverUI())
      return;
    float scroll = this.mapInput.GetScroll();
    if ((double) Math.Abs(scroll) > 0.01)
      this.isDown = false;
    if ((double) Math.Abs(scroll) > 0.01)
    {
      this.isScroll = 5;
      this.ScrollHit();
      Action<float> onScroll = this.onScroll;
      if (onScroll == null)
        return;
      onScroll(scroll);
    }
    else
    {
      --this.isScroll;
      if (this.isScroll == 0)
      {
        Action<float> onStopScroll = this.onStopScroll;
        if (onStopScroll != null)
          onStopScroll(scroll);
      }
      if (this.isScroll >= 0)
        return;
      this.isScroll = 0;
    }
  }

  public void TickBtnEvent()
  {
    if (this.FirstFrame)
    {
      this.FirstFrame = false;
    }
    else
    {
      if (!this.CanOperateOverUI && this.mapInput.IsOverUI())
        return;
      if (this.mapInput.MouseDown0())
      {
        this.isDown = true;
        this.downPos = Input.mousePosition;
        Action onMouseDown = this.onMouseDown;
        if (onMouseDown != null)
          onMouseDown();
        RaycastHit hitInfo;
        if (!this.UseOriginMouseOffset && Physics.Raycast(this.mapCamera.ScreenPointToRay(this.downPos), out hitInfo, 1000f, 1 << LayerManager.WorldMap))
        {
          this.hp = hitInfo.point;
          this.depth = Vector3.Project(this.mapCamGo.transform.position - hitInfo.point, this.mapCamera.transform.forward).magnitude;
        }
      }
      if (this.mapInput.MouseUp0() && this.isDown)
      {
        Vector3 offset = this.CalculateOffset();
        Action onMouseUp = this.onMouseUp;
        if (onMouseUp != null)
          onMouseUp();
        Action<Vector3> onInertiaMove = this.onInertiaMove;
        if (onInertiaMove != null)
          onInertiaMove(offset);
        this.isDown = false;
      }
      if (!this.mapInput.MousePress0() || !this.isDown)
        return;
      Vector3 offset1 = this.CalculateOffset();
      Action<Vector3> onMove = this.onMove;
      if (onMove == null)
        return;
      onMove(offset1);
    }
  }
}
