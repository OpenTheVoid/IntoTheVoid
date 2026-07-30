// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.TwoByTwoTransformEffectExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class TwoByTwoTransformEffectExample : MonoBehaviour
{
  public Vector2 xAxis = new Vector2(1f, 0.0f);
  public Vector2 yAxis = new Vector2(0.0f, 1f);
  private SkeletonRenderer skeletonRenderer;

  private void OnEnable()
  {
    this.skeletonRenderer = this.GetComponent<SkeletonRenderer>();
    if ((Object) this.skeletonRenderer == (Object) null)
      return;
    this.skeletonRenderer.OnPostProcessVertices -= new MeshGeneratorDelegate(this.ProcessVertices);
    this.skeletonRenderer.OnPostProcessVertices += new MeshGeneratorDelegate(this.ProcessVertices);
    Debug.Log((object) "2x2 Transform Effect Enabled.");
  }

  private void ProcessVertices(MeshGeneratorBuffers buffers)
  {
    if (!this.enabled)
      return;
    int vertexCount = buffers.vertexCount;
    Vector3[] vertexBuffer = buffers.vertexBuffer;
    Vector3 vector3_1 = new Vector3();
    for (int index = 0; index < vertexCount; ++index)
    {
      Vector3 vector3_2 = vertexBuffer[index];
      vector3_1.x = (float) ((double) this.xAxis.x * (double) vector3_2.x + (double) this.yAxis.x * (double) vector3_2.y);
      vector3_1.y = (float) ((double) this.xAxis.y * (double) vector3_2.x + (double) this.yAxis.y * (double) vector3_2.y);
      vertexBuffer[index] = vector3_1;
    }
  }

  private void OnDisable()
  {
    if ((Object) this.skeletonRenderer == (Object) null)
      return;
    this.skeletonRenderer.OnPostProcessVertices -= new MeshGeneratorDelegate(this.ProcessVertices);
    Debug.Log((object) "2x2 Transform Effect Disabled.");
  }
}
