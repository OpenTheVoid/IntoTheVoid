// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.JitterEffectExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class JitterEffectExample : MonoBehaviour
{
  [Range(0.0f, 0.8f)]
  public float jitterMagnitude = 0.2f;
  private SkeletonRenderer skeletonRenderer;

  private void OnEnable()
  {
    this.skeletonRenderer = this.GetComponent<SkeletonRenderer>();
    if ((Object) this.skeletonRenderer == (Object) null)
      return;
    this.skeletonRenderer.OnPostProcessVertices -= new MeshGeneratorDelegate(this.ProcessVertices);
    this.skeletonRenderer.OnPostProcessVertices += new MeshGeneratorDelegate(this.ProcessVertices);
    Debug.Log((object) "Jitter Effect Enabled.");
  }

  private void ProcessVertices(MeshGeneratorBuffers buffers)
  {
    if (!this.enabled)
      return;
    int vertexCount = buffers.vertexCount;
    Vector3[] vertexBuffer = buffers.vertexBuffer;
    for (int index = 0; index < vertexCount; ++index)
      vertexBuffer[index] += (Vector3) (Random.insideUnitCircle * this.jitterMagnitude);
  }

  private void OnDisable()
  {
    if ((Object) this.skeletonRenderer == (Object) null)
      return;
    this.skeletonRenderer.OnPostProcessVertices -= new MeshGeneratorDelegate(this.ProcessVertices);
    Debug.Log((object) "Jitter Effect Disabled.");
  }
}
