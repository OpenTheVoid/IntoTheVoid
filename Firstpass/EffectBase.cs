// Decompiled with JetBrains decompiler
// Type: EffectBase
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public abstract class EffectBase : MonoBehaviour
{
  public void EnsureArray<T>(ref T[] array, int size, T initialValue = default)
  {
    if (array != null && array.Length == size)
      return;
    array = new T[size];
    for (int index = 0; index != size; ++index)
      array[index] = initialValue;
  }

  public void EnsureArray<T>(ref T[,] array, int size0, int size1, T defaultValue = default)
  {
    if (array != null && array.Length == size0 * size1)
      return;
    array = new T[size0, size1];
    for (int index1 = 0; index1 != size0; ++index1)
    {
      for (int index2 = 0; index2 != size1; ++index2)
        array[index1, index2] = defaultValue;
    }
  }

  public void EnsureMaterial(ref Material material, Shader shader)
  {
    if ((Object) shader != (Object) null)
    {
      if ((Object) material == (Object) null || (Object) material.shader != (Object) shader)
        material = new Material(shader);
      if (!((Object) material != (Object) null))
        return;
      material.hideFlags = HideFlags.DontSave;
    }
    else
      Debug.LogWarning((object) "missing shader", (Object) this);
  }

  public void EnsureDepthTexture(Camera camera)
  {
    if ((camera.depthTextureMode & DepthTextureMode.Depth) != DepthTextureMode.None)
      return;
    camera.depthTextureMode |= DepthTextureMode.Depth;
  }

  public void EnsureKeyword(Material material, string name, bool enabled)
  {
    if (enabled == material.IsKeywordEnabled(name))
      return;
    if (enabled)
      material.EnableKeyword(name);
    else
      material.DisableKeyword(name);
  }

  public bool EnsureRenderTarget(
    ref RenderTexture rt,
    int width,
    int height,
    RenderTextureFormat format,
    FilterMode filterMode,
    int depthBits = 0,
    int antiAliasing = 1)
  {
    if ((Object) rt != (Object) null && (rt.width != width || rt.height != height || rt.format != format || rt.filterMode != filterMode || rt.antiAliasing != antiAliasing))
    {
      RenderTexture.ReleaseTemporary(rt);
      rt = (RenderTexture) null;
    }
    if (!((Object) rt == (Object) null))
      return false;
    rt = RenderTexture.GetTemporary(width, height, depthBits, format, RenderTextureReadWrite.Default, antiAliasing);
    rt.filterMode = filterMode;
    rt.wrapMode = TextureWrapMode.Clamp;
    return true;
  }

  public void ReleaseRenderTarget(ref RenderTexture rt)
  {
    if (!((Object) rt != (Object) null))
      return;
    RenderTexture.ReleaseTemporary(rt);
    rt = (RenderTexture) null;
  }

  public void DrawFullscreenQuad()
  {
    GL.PushMatrix();
    GL.LoadOrtho();
    GL.Begin(7);
    GL.MultiTexCoord2(0, 0.0f, 0.0f);
    GL.Vertex3(0.0f, 0.0f, 0.0f);
    GL.MultiTexCoord2(0, 1f, 0.0f);
    GL.Vertex3(1f, 0.0f, 0.0f);
    GL.MultiTexCoord2(0, 1f, 1f);
    GL.Vertex3(1f, 1f, 0.0f);
    GL.MultiTexCoord2(0, 0.0f, 1f);
    GL.Vertex3(0.0f, 1f, 0.0f);
    GL.End();
    GL.PopMatrix();
  }
}
