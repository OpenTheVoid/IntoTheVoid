// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonExtensions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

public static class SkeletonExtensions
{
  private const float ByteToFloat = 0.003921569f;

  public static Color GetColor(this Skeleton s) => new Color(s.r, s.g, s.b, s.a);

  public static Color GetColor(this RegionAttachment a) => new Color(a.r, a.g, a.b, a.a);

  public static Color GetColor(this MeshAttachment a) => new Color(a.r, a.g, a.b, a.a);

  public static Color GetColor(this Slot s) => new Color(s.r, s.g, s.b, s.a);

  public static Color GetColorTintBlack(this Slot s) => new Color(s.r2, s.g2, s.b2, 1f);

  public static void SetColor(this Skeleton skeleton, Color color)
  {
    skeleton.A = color.a;
    skeleton.R = color.r;
    skeleton.G = color.g;
    skeleton.B = color.b;
  }

  public static void SetColor(this Skeleton skeleton, Color32 color)
  {
    skeleton.A = (float) color.a * 0.003921569f;
    skeleton.R = (float) color.r * 0.003921569f;
    skeleton.G = (float) color.g * 0.003921569f;
    skeleton.B = (float) color.b * 0.003921569f;
  }

  public static void SetColor(this Slot slot, Color color)
  {
    slot.A = color.a;
    slot.R = color.r;
    slot.G = color.g;
    slot.B = color.b;
  }

  public static void SetColor(this Slot slot, Color32 color)
  {
    slot.A = (float) color.a * 0.003921569f;
    slot.R = (float) color.r * 0.003921569f;
    slot.G = (float) color.g * 0.003921569f;
    slot.B = (float) color.b * 0.003921569f;
  }

  public static void SetColor(this RegionAttachment attachment, Color color)
  {
    attachment.A = color.a;
    attachment.R = color.r;
    attachment.G = color.g;
    attachment.B = color.b;
  }

  public static void SetColor(this RegionAttachment attachment, Color32 color)
  {
    attachment.A = (float) color.a * 0.003921569f;
    attachment.R = (float) color.r * 0.003921569f;
    attachment.G = (float) color.g * 0.003921569f;
    attachment.B = (float) color.b * 0.003921569f;
  }

  public static void SetColor(this MeshAttachment attachment, Color color)
  {
    attachment.A = color.a;
    attachment.R = color.r;
    attachment.G = color.g;
    attachment.B = color.b;
  }

  public static void SetColor(this MeshAttachment attachment, Color32 color)
  {
    attachment.A = (float) color.a * 0.003921569f;
    attachment.R = (float) color.r * 0.003921569f;
    attachment.G = (float) color.g * 0.003921569f;
    attachment.B = (float) color.b * 0.003921569f;
  }

  public static void SetLocalScale(this Skeleton skeleton, Vector2 scale)
  {
    skeleton.scaleX = scale.x;
    skeleton.scaleY = scale.y;
  }

  public static Matrix4x4 GetMatrix4x4(this Bone bone)
  {
    return new Matrix4x4()
    {
      m00 = bone.a,
      m01 = bone.b,
      m03 = bone.worldX,
      m10 = bone.c,
      m11 = bone.d,
      m13 = bone.worldY,
      m33 = 1f
    };
  }

  public static void SetLocalPosition(this Bone bone, Vector2 position)
  {
    bone.X = position.x;
    bone.Y = position.y;
  }

  public static void SetLocalPosition(this Bone bone, Vector3 position)
  {
    bone.X = position.x;
    bone.Y = position.y;
  }

  public static Vector2 GetLocalPosition(this Bone bone) => new Vector2(bone.x, bone.y);

  public static Vector2 GetSkeletonSpacePosition(this Bone bone)
  {
    return new Vector2(bone.worldX, bone.worldY);
  }

  public static Vector2 GetSkeletonSpacePosition(this Bone bone, Vector2 boneLocal)
  {
    Vector2 skeletonSpacePosition;
    bone.LocalToWorld(boneLocal.x, boneLocal.y, out skeletonSpacePosition.x, out skeletonSpacePosition.y);
    return skeletonSpacePosition;
  }

  public static Vector3 GetWorldPosition(this Bone bone, Transform spineGameObjectTransform)
  {
    return spineGameObjectTransform.TransformPoint(new Vector3(bone.worldX, bone.worldY));
  }

  public static Vector3 GetWorldPosition(
    this Bone bone,
    Transform spineGameObjectTransform,
    float positionScale)
  {
    return spineGameObjectTransform.TransformPoint(new Vector3(bone.worldX * positionScale, bone.worldY * positionScale));
  }

  public static Quaternion GetQuaternion(this Bone bone)
  {
    float f = Mathf.Atan2(bone.c, bone.a) * 0.5f;
    return new Quaternion(0.0f, 0.0f, Mathf.Sin(f), Mathf.Cos(f));
  }

  public static Quaternion GetLocalQuaternion(this Bone bone)
  {
    float f = (float) ((double) bone.rotation * (Math.PI / 180.0) * 0.5);
    return new Quaternion(0.0f, 0.0f, Mathf.Sin(f), Mathf.Cos(f));
  }

  public static Vector2 GetLocalScale(this Skeleton skeleton)
  {
    return new Vector2(skeleton.scaleX, skeleton.scaleY);
  }

  public static void GetWorldToLocalMatrix(
    this Bone bone,
    out float ia,
    out float ib,
    out float ic,
    out float id)
  {
    float a = bone.a;
    float b = bone.b;
    float c = bone.c;
    float d = bone.d;
    float num = (float) (1.0 / ((double) a * (double) d - (double) b * (double) c));
    ia = num * d;
    ib = num * -b;
    ic = num * -c;
    id = num * a;
  }

  public static Vector2 WorldToLocal(this Bone bone, Vector2 worldPosition)
  {
    Vector2 local;
    bone.WorldToLocal(worldPosition.x, worldPosition.y, out local.x, out local.y);
    return local;
  }

  public static Vector2 SetPositionSkeletonSpace(this Bone bone, Vector2 skeletonSpacePosition)
  {
    if (bone.parent == null)
    {
      bone.SetLocalPosition(skeletonSpacePosition);
      return skeletonSpacePosition;
    }
    Vector2 local = bone.parent.WorldToLocal(skeletonSpacePosition);
    bone.SetLocalPosition(local);
    return local;
  }

  public static Material GetMaterial(this Attachment a)
  {
    object obj = (object) null;
    if (a is IHasRendererObject hasRendererObject)
      obj = hasRendererObject.RendererObject;
    return obj == null ? (Material) null : (Material) ((AtlasRegion) obj).page.rendererObject;
  }

  public static Vector2[] GetLocalVertices(this VertexAttachment va, Slot slot, Vector2[] buffer)
  {
    int worldVerticesLength = va.worldVerticesLength;
    int length = worldVerticesLength >> 1;
    buffer = buffer ?? new Vector2[length];
    if (buffer.Length < length)
      throw new ArgumentException($"Vector2 buffer too small. {va.Name} requires an array of size {worldVerticesLength}. Use the attachment's .WorldVerticesLength to get the correct size.", nameof (buffer));
    if (va.bones == null)
    {
      float[] vertices = va.vertices;
      for (int index1 = 0; index1 < length; ++index1)
      {
        int index2 = index1 * 2;
        buffer[index1] = new Vector2(vertices[index2], vertices[index2 + 1]);
      }
    }
    else
    {
      float[] worldVertices = new float[worldVerticesLength];
      va.ComputeWorldVertices(slot, worldVertices);
      Bone bone = slot.bone;
      float worldX = bone.worldX;
      float worldY = bone.worldY;
      float ia;
      float ib;
      float ic;
      float id;
      bone.GetWorldToLocalMatrix(out ia, out ib, out ic, out id);
      for (int index3 = 0; index3 < length; ++index3)
      {
        int index4 = index3 * 2;
        float num1 = worldVertices[index4] - worldX;
        float num2 = worldVertices[index4 + 1] - worldY;
        buffer[index3] = new Vector2((float) ((double) num1 * (double) ia + (double) num2 * (double) ib), (float) ((double) num1 * (double) ic + (double) num2 * (double) id));
      }
    }
    return buffer;
  }

  public static Vector2[] GetWorldVertices(this VertexAttachment a, Slot slot, Vector2[] buffer)
  {
    int worldVerticesLength = a.worldVerticesLength;
    int length = worldVerticesLength >> 1;
    buffer = buffer ?? new Vector2[length];
    if (buffer.Length < length)
      throw new ArgumentException($"Vector2 buffer too small. {a.Name} requires an array of size {worldVerticesLength}. Use the attachment's .WorldVerticesLength to get the correct size.", nameof (buffer));
    float[] worldVertices = new float[worldVerticesLength];
    a.ComputeWorldVertices(slot, worldVertices);
    int index1 = 0;
    for (int index2 = worldVerticesLength >> 1; index1 < index2; ++index1)
    {
      int index3 = index1 * 2;
      buffer[index1] = new Vector2(worldVertices[index3], worldVertices[index3 + 1]);
    }
    return buffer;
  }

  public static Vector3 GetWorldPosition(
    this PointAttachment attachment,
    Slot slot,
    Transform spineGameObjectTransform)
  {
    Vector3 position;
    position.z = 0.0f;
    attachment.ComputeWorldPosition(slot.bone, out position.x, out position.y);
    return spineGameObjectTransform.TransformPoint(position);
  }

  public static Vector3 GetWorldPosition(
    this PointAttachment attachment,
    Bone bone,
    Transform spineGameObjectTransform)
  {
    Vector3 position;
    position.z = 0.0f;
    attachment.ComputeWorldPosition(bone, out position.x, out position.y);
    return spineGameObjectTransform.TransformPoint(position);
  }
}
