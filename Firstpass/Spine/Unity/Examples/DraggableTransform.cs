// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.DraggableTransform
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class DraggableTransform : MonoBehaviour
{
  private Vector2 mousePreviousWorld;
  private Vector2 mouseDeltaWorld;
  private Camera mainCamera;

  private void Start() => this.mainCamera = Camera.main;

  private void Update()
  {
    Vector2 mousePosition = (Vector2) Input.mousePosition;
    Vector2 worldPoint = (Vector2) this.mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -this.mainCamera.transform.position.z));
    this.mouseDeltaWorld = worldPoint - this.mousePreviousWorld;
    this.mousePreviousWorld = worldPoint;
  }

  private void OnMouseDrag() => this.transform.Translate((Vector3) this.mouseDeltaWorld);
}
