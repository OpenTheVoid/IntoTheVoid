// Decompiled with JetBrains decompiler
// Type: InfiniteScrolling
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class InfiniteScrolling : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerDownHandler,
  IPointerUpHandler,
  IPointerExitHandler,
  IBeginDragHandler
{
  private bool isPress;
  private Vector2 curPos;
  public float interval = 10f;
  public int subChildCount = 2;
  public float moveSpeed = 1f;
  public float stopSpeed = 1f;
  public Transform childObject;
  public Transform middlePos;
  public Transform startPos;
  public Transform endPos;
  private List<ScrollItem> items;
  private float width;
  private float childWidth;
  private float startX;
  private float endX;
  private bool beSlide;
  private float speed = 1f;
  private float lastDirection;
  private int itemObjCount;
  private int inited;
  private List<int> testData = new List<int>();
  private int testCount = 4;
  private int lastInitializedDataIndex;
  private int firstInitializedDataIndex;
  private int lastGroupSatrIndex;
  public float dragThreshold = 10f;
  private Vector2 pointerStartLocalCursor;
  private Action<int, GameObject> callback;

  private void Start()
  {
    this.width = this.childObject.GetComponent<RectTransform>().sizeDelta.x;
    this.startX = this.startPos.localPosition.x;
    this.endX = this.endPos.localPosition.x;
    this.speed = this.moveSpeed - 0.0f;
  }

  public void InitScrolling(int dataCount, Action<int, GameObject> callback = null)
  {
    this.callback = callback;
    this.testCount = dataCount;
    this.InitItemObjs();
  }

  private void InitItemObjs()
  {
    this.items = new List<ScrollItem>();
    this.width = this.GetComponent<RectTransform>().rect.width;
    this.childWidth = this.childObject.GetComponent<RectTransform>().sizeDelta.x;
    this.itemObjCount = Mathf.FloorToInt((float) (((double) this.width - (double) this.interval) / ((double) this.childWidth + (double) this.interval))) + 3;
    this.items.Add(new ScrollItem(this.childObject, 0));
    for (int index = 1; index < this.itemObjCount; ++index)
      this.items.Add(new ScrollItem(UnityEngine.Object.Instantiate<Transform>(this.childObject, this.transform), index));
    this.InitData();
  }

  private void InitData()
  {
    this.testData = new List<int>();
    for (int index = 0; index < this.testCount; ++index)
      this.testData.Add(index + 1);
    this.lastGroupSatrIndex = this.testCount - this.subChildCount + this.testCount % this.subChildCount;
    this.firstInitializedDataIndex = 0;
    int index1 = 0;
    for (int index2 = 0; index2 < this.itemObjCount; ++index2)
    {
      List<int> dataList = new List<int>();
      for (int index3 = 0; index3 < this.subChildCount; ++index3)
      {
        if (index1 < this.testCount)
        {
          this.lastInitializedDataIndex = index1;
          dataList.Add(this.testData[index1]);
          ++index1;
        }
      }
      this.AssignDataToItem(this.items[index2], dataList);
      if (index1 >= this.testCount)
        index1 = 0;
    }
  }

  private void SwitchPos(float moveDirection)
  {
    if ((double) moveDirection < 0.0 && (double) this.items[0].trans.localPosition.x <= (double) this.startX)
    {
      List<int> dataList = new List<int>();
      int index1 = this.lastInitializedDataIndex == this.testCount - 1 ? 0 : this.lastInitializedDataIndex + 1;
      for (int index2 = 0; index2 < this.subChildCount; ++index2)
      {
        if (index1 < this.testCount)
        {
          dataList.Add(this.testData[index1]);
          this.lastInitializedDataIndex = index1;
          ++index1;
        }
      }
      this.items[0].trans.localPosition = new Vector3(this.items[this.itemObjCount - 1].trans.localPosition.x + this.childWidth + this.interval, this.items[this.itemObjCount - 1].trans.localPosition.y, 0.0f);
      this.AssignDataToItem(this.items[0], dataList);
      this.firstInitializedDataIndex = this.firstInitializedDataIndex + this.subChildCount >= this.testCount ? 0 : this.firstInitializedDataIndex + this.subChildCount;
      ScrollItem scrollItem = this.items[0];
      this.items.RemoveAt(0);
      this.items.Add(scrollItem);
    }
    else
    {
      if ((double) moveDirection <= 0.0 || (double) this.items[this.itemObjCount - 1].trans.localPosition.x < (double) this.endX)
        return;
      List<int> dataList = new List<int>();
      this.firstInitializedDataIndex = this.firstInitializedDataIndex == 0 ? this.lastGroupSatrIndex : this.firstInitializedDataIndex - this.subChildCount;
      for (int index = 0; index < this.subChildCount; ++index)
      {
        if (this.firstInitializedDataIndex + index < this.testCount)
        {
          dataList.Add(this.testData[this.firstInitializedDataIndex + index]);
          if (index == this.subChildCount - 1 || this.firstInitializedDataIndex + index == this.testCount - 1)
            this.lastInitializedDataIndex = this.firstInitializedDataIndex + index;
        }
      }
      this.items[this.itemObjCount - 1].trans.localPosition = new Vector3(this.items[0].trans.localPosition.x - this.childWidth - this.interval, this.items[0].trans.localPosition.y, 0.0f);
      this.AssignDataToItem(this.items[this.itemObjCount - 1], dataList);
      ScrollItem scrollItem = this.items[this.itemObjCount - 1];
      this.items.RemoveAt(this.itemObjCount - 1);
      this.items.Insert(0, scrollItem);
    }
  }

  private void AssignDataToItem(ScrollItem item, List<int> dataList)
  {
    if (this.subChildCount == 1)
    {
      item.index = dataList[0] - 1;
      if (this.callback == null)
        return;
      this.callback(dataList[0], item.trans.gameObject);
    }
    else
    {
      List<Transform> transformList = new List<Transform>();
      for (int index = 0; index < this.subChildCount; ++index)
        transformList.Add(item.trans.GetChild(index));
      for (int index = 0; index < this.subChildCount; ++index)
      {
        if (index < dataList.Count)
        {
          if (index == 0)
            item.index = dataList[index] - 1;
          if (this.callback != null)
            this.callback(dataList[index], transformList[index].gameObject);
        }
        else if (this.callback != null)
          this.callback(0, transformList[index].gameObject);
      }
    }
  }

  private void MoveItems()
  {
    float moveDirection = Mathf.Clamp(Input.mousePosition.x - this.curPos.x, -50f, 50f);
    this.curPos.x = Input.mousePosition.x;
    for (int index = 0; index < this.itemObjCount; ++index)
      this.items[index].trans.localPosition = !this.beSlide ? new Vector3(this.items[index].trans.localPosition.x + moveDirection * this.speed, this.items[index].trans.localPosition.y, 0.0f) : new Vector3(this.items[index].trans.localPosition.x + this.lastDirection * this.speed, this.items[index].trans.localPosition.y, 0.0f);
    this.SwitchPos(moveDirection);
    if (this.beSlide)
      return;
    this.lastDirection = (double) moveDirection > 0.0 ? 1f : -1f;
  }

  public void ScrollToIndex(int targetIndex)
  {
    if (this.testData == null || this.testData.Count == 0)
      return;
    float num1 = this.middlePos.localPosition.x - (this.width + this.interval) * (float) (this.itemObjCount / 2);
    targetIndex %= this.testData.Count;
    int num2 = (targetIndex / this.subChildCount - this.itemObjCount / 2) * this.subChildCount;
    this.StopMoveing();
    for (int index1 = 0; index1 < this.itemObjCount; ++index1)
    {
      int num3 = (num2 + index1 * this.subChildCount) % this.testData.Count;
      if (num3 < 0)
        num3 += this.testData.Count;
      List<int> dataList = new List<int>();
      for (int index2 = 0; index2 < this.subChildCount; ++index2)
      {
        int index3 = (num3 + index2) % this.testData.Count;
        dataList.Add(this.testData[index3]);
      }
      this.AssignDataToItem(this.items[index1], dataList);
      this.items[index1].trans.localPosition = new Vector3(num1 + (this.width + this.interval) * (float) index1, this.items[index1].trans.localPosition.y, 0.0f);
    }
  }

  private void Update()
  {
    if (this.beSlide)
    {
      this.speed -= 0.02f * this.stopSpeed;
      if ((double) this.speed <= 0.0)
        this.StopMoveing();
    }
    if (!this.isPress)
      return;
    this.MoveItems();
  }

  public void OnBeginDrag(PointerEventData eventData) => eventData.eligibleForClick = false;

  public void OnPointerClick(PointerEventData eventData) => this.beSlide = true;

  public void OnPointerUp(PointerEventData eventData) => this.beSlide = true;

  private void ZoomButton()
  {
    foreach (ScrollItem scrollItem in this.items)
      ;
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    this.beSlide = false;
    this.speed = this.moveSpeed - 0.0f;
    this.isPress = true;
    this.curPos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
    this.pointerStartLocalCursor = eventData.position;
  }

  public void OnPointerExit(PointerEventData eventData) => this.beSlide = true;

  public void StopMoveing()
  {
    this.isPress = false;
    this.curPos = Vector2.zero;
    this.speed = 0.0f;
    this.beSlide = false;
  }
}
