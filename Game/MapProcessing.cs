// Decompiled with JetBrains decompiler
// Type: MapProcessing
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class MapProcessing : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  IDragHandler,
  IEndDragHandler
{
  private RectTransform _parent;
  private RectTransform _map;
  private float _maxOffset;
  private float _minOffset;
  private float screenWidth;
  private float screenHeight;
  private RectTransform _follower;
  [SerializeField]
  private float followSpeed = 1f;
  [SerializeField]
  private Vector2 followOffset = new Vector2(100f, 100f);
  [SerializeField]
  private float _dragMinOffset;
  [SerializeField]
  private float _speedOffset;
  [SerializeField]
  private float dragSpeed;
  [SerializeField]
  private float _scaleOffset;
  [SerializeField]
  private float WorldMapScale0 = GameConfigUtilities.WorldMapScale[0];
  [SerializeField]
  private float WorldMapScale1 = GameConfigUtilities.WorldMapScale[1];
  [SerializeField]
  private float WorldMapScale2 = GameConfigUtilities.WorldMapScale[2];
  [SerializeField]
  private float WorldMapScale3 = GameConfigUtilities.WorldMapScale[3];

  private void Start()
  {
    this._parent = this.transform.parent.GetComponent<RectTransform>();
    this._map = this.transform.GetComponent<RectTransform>();
    this._follower = this.transform.Find("GridLIne")?.GetComponent<RectTransform>();
    float[] worldMapScale = GameConfigUtilities.WorldMapScale;
    this._maxOffset = worldMapScale[3];
    this._minOffset = worldMapScale[0];
    this.screenWidth = this._parent.rect.width;
    this.screenHeight = this._parent.rect.height;
    Vector2 sizeDelta = this._map.sizeDelta;
    float x = this.screenWidth / sizeDelta.x;
    float y = this.screenHeight / sizeDelta.y;
    if ((double) this.screenWidth > (double) sizeDelta.x || (double) this.screenHeight > (double) sizeDelta.y)
    {
      this._minOffset = math.max(x, y);
      this._map.sizeDelta = new Vector2(sizeDelta.x * this._minOffset, sizeDelta.y * this._minOffset);
    }
    this._speedOffset = 1f;
    this.dragSpeed = 0.9f;
    this._scaleOffset = 0.05f;
    this._dragMinOffset = 0.0f;
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
  }

  public void OnPointerExit(PointerEventData eventData)
  {
  }

  public void OnDrag(PointerEventData eventData)
  {
    Vector2 anchoredPosition = this._map.anchoredPosition;
    Vector2 vector2 = eventData.delta * this._speedOffset / this._parent.transform.localScale.x;
    float x = anchoredPosition.x + vector2.x;
    float y = anchoredPosition.y + vector2.y;
    this.GetBorder(ref x, ref y);
    this._map.anchoredPosition = Vector2.Lerp(anchoredPosition, new Vector2(x, y), this.dragSpeed);
    if (!((UnityEngine.Object) this._follower != (UnityEngine.Object) null))
      return;
    this._follower.anchoredPosition = Vector2.Lerp(this._follower.anchoredPosition, new Vector2(x, y) - this.followOffset, this.followSpeed);
  }

  private void BorderClamp()
  {
    Vector2 anchoredPosition = this._map.anchoredPosition;
    float x = anchoredPosition.x;
    float y = anchoredPosition.y;
    this.GetBorder(ref x, ref y);
    this._map.anchoredPosition = new Vector2(x, y);
  }

  private void GetBorder(ref float x, ref float y)
  {
    Vector3 localScale = this._parent.localScale;
    Vector2 sizeDelta = this._map.sizeDelta;
    float max1 = (float) (((double) sizeDelta.x * (double) localScale.x - (double) this._parent.rect.width) / 2.0) / localScale.x;
    float max2 = (float) (((double) sizeDelta.y * (double) localScale.y - (double) this._parent.rect.height) / 2.0) / localScale.y;
    x = Mathf.Clamp(x, -max1, max1);
    y = Mathf.Clamp(y, -max2, max2);
  }

  public void OnEndDrag(PointerEventData eventData)
  {
  }

  private void Update()
  {
    if (Application.platform == RuntimePlatform.Android)
    {
      this.gameObject.SafeAddComponent<PickScaleListener>().Init(new Action<float>(this.MobileTouchEvent));
    }
    else
    {
      if ((double) Input.GetAxis("Mouse ScrollWheel") > 0.0)
        this.SetLocalScale(this._scaleOffset);
      if ((double) Input.GetAxis("Mouse ScrollWheel") < 0.0)
        this.SetLocalScale(this._scaleOffset * -1f);
    }
    this.BorderClamp();
  }

  private void MobileTouchEvent(float offset) => this.SetLocalScale(offset * this._scaleOffset);

  private void SetLocalScale(float scaleOffset)
  {
    float num = Mathf.Clamp(this._parent.transform.localScale.x + scaleOffset, this._minOffset, this._maxOffset);
    this._parent.transform.localScale = new Vector3(num, num, num);
  }
}
