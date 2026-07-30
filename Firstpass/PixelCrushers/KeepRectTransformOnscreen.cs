// Decompiled with JetBrains decompiler
// Type: PixelCrushers.KeepRectTransformOnscreen
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class KeepRectTransformOnscreen : MonoBehaviour
{
  private Vector3 originalLocalPosition;
  private RectTransform rectTransform;

  private void Awake()
  {
    this.originalLocalPosition = this.transform.localPosition;
    this.rectTransform = this.GetComponent<RectTransform>();
  }

  private void LateUpdate()
  {
    this.transform.localPosition = this.originalLocalPosition;
    Vector3[] fourCornersArray = new Vector3[4];
    this.rectTransform.GetWorldCorners(fourCornersArray);
    float num1 = Mathf.Abs(fourCornersArray[2].x - fourCornersArray[0].x);
    float num2 = Mathf.Abs(fourCornersArray[2].y - fourCornersArray[0].y);
    Vector3 worldPoint1 = Camera.main.ScreenToWorldPoint(Vector3.zero);
    Vector3 worldPoint2 = Camera.main.ScreenToWorldPoint(new Vector3((float) Camera.main.pixelWidth, (float) Camera.main.pixelHeight));
    Rect rect1 = new Rect(worldPoint1.x, worldPoint1.y, worldPoint2.x - worldPoint1.x, worldPoint2.y - worldPoint1.y);
    Rect rect2 = new Rect(rect1.x + num1 / 2f, rect1.y, rect1.width - num1, rect1.height - num2);
    this.transform.position = new Vector3(Mathf.Clamp(this.transform.position.x, rect2.xMin, rect2.xMax), Mathf.Clamp(this.transform.position.y, rect2.yMin, rect2.yMax), this.transform.position.z);
  }
}
