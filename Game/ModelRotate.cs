// Decompiled with JetBrains decompiler
// Type: ModelRotate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class ModelRotate : MonoBehaviour
{
  public float rotateSpeed = 1f;
  private Vector2 mousePos = Vector2.zero;

  private void Rotate(Vector2 delta)
  {
    this.transform.localRotation = Quaternion.Euler(this.transform.localRotation.eulerAngles + new Vector3(0.0f, -delta.x * this.rotateSpeed, 0.0f));
  }

  public void OnDrag(BaseEventData arg0)
  {
    if (this.mousePos == Vector2.zero)
    {
      this.mousePos = arg0.currentInputModule.input.mousePosition;
    }
    else
    {
      Vector2 delta = arg0.currentInputModule.input.mousePosition - this.mousePos;
      if (delta != Vector2.zero)
        this.mousePos = arg0.currentInputModule.input.mousePosition;
      this.Rotate(delta);
    }
  }
}
