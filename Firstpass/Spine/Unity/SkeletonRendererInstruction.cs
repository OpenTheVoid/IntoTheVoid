// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SkeletonRendererInstruction
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine.Unity;

public class SkeletonRendererInstruction
{
  public readonly ExposedList<SubmeshInstruction> submeshInstructions = new ExposedList<SubmeshInstruction>();
  public bool immutableTriangles;
  public bool hasActiveClipping;
  public int rawVertexCount = -1;
  public readonly ExposedList<Attachment> attachments = new ExposedList<Attachment>();

  public void Clear()
  {
    this.attachments.Clear(false);
    this.rawVertexCount = -1;
    this.hasActiveClipping = false;
    this.submeshInstructions.Clear(false);
  }

  public void Dispose() => this.attachments.Clear();

  public void SetWithSubset(
    ExposedList<SubmeshInstruction> instructions,
    int startSubmesh,
    int endSubmesh)
  {
    int num1 = 0;
    ExposedList<SubmeshInstruction> submeshInstructions = this.submeshInstructions;
    submeshInstructions.Clear(false);
    int newSize1 = endSubmesh - startSubmesh;
    submeshInstructions.Resize(newSize1);
    SubmeshInstruction[] items1 = submeshInstructions.Items;
    SubmeshInstruction[] items2 = instructions.Items;
    for (int index = 0; index < newSize1; ++index)
    {
      SubmeshInstruction submeshInstruction = items2[startSubmesh + index];
      items1[index] = submeshInstruction;
      this.hasActiveClipping |= submeshInstruction.hasClipping;
      items1[index].rawFirstVertexIndex = num1;
      num1 += submeshInstruction.rawVertexCount;
    }
    this.rawVertexCount = num1;
    int startSlot = items2[startSubmesh].startSlot;
    int endSlot = items2[endSubmesh - 1].endSlot;
    this.attachments.Clear(false);
    int num2 = startSlot;
    int newSize2 = endSlot - num2;
    this.attachments.Resize(newSize2);
    Attachment[] items3 = this.attachments.Items;
    Slot[] items4 = items2[0].skeleton.drawOrder.Items;
    for (int index = 0; index < newSize2; ++index)
      items3[index] = items4[startSlot + index].attachment;
  }

  public void Set(SkeletonRendererInstruction other)
  {
    this.immutableTriangles = other.immutableTriangles;
    this.hasActiveClipping = other.hasActiveClipping;
    this.rawVertexCount = other.rawVertexCount;
    this.attachments.Clear(false);
    this.attachments.EnsureCapacity(other.attachments.Capacity);
    this.attachments.Count = other.attachments.Count;
    other.attachments.CopyTo(this.attachments.Items);
    this.submeshInstructions.Clear(false);
    this.submeshInstructions.EnsureCapacity(other.submeshInstructions.Capacity);
    this.submeshInstructions.Count = other.submeshInstructions.Count;
    other.submeshInstructions.CopyTo(this.submeshInstructions.Items);
  }

  public static bool GeometryNotEqual(SkeletonRendererInstruction a, SkeletonRendererInstruction b)
  {
    if (a.hasActiveClipping || b.hasActiveClipping || a.rawVertexCount != b.rawVertexCount || a.immutableTriangles != b.immutableTriangles)
      return true;
    int count1 = b.attachments.Count;
    if (a.attachments.Count != count1)
      return true;
    int count2 = a.submeshInstructions.Count;
    int count3 = b.submeshInstructions.Count;
    int num = count3;
    if (count2 != num)
      return true;
    SubmeshInstruction[] items1 = a.submeshInstructions.Items;
    SubmeshInstruction[] items2 = b.submeshInstructions.Items;
    Attachment[] items3 = a.attachments.Items;
    Attachment[] items4 = b.attachments.Items;
    for (int index = 0; index < count1; ++index)
    {
      if (items3[index] != items4[index])
        return true;
    }
    for (int index = 0; index < count3; ++index)
    {
      SubmeshInstruction submeshInstruction1 = items1[index];
      SubmeshInstruction submeshInstruction2 = items2[index];
      if (submeshInstruction1.rawVertexCount != submeshInstruction2.rawVertexCount || submeshInstruction1.startSlot != submeshInstruction2.startSlot || submeshInstruction1.endSlot != submeshInstruction2.endSlot || submeshInstruction1.rawTriangleCount != submeshInstruction2.rawTriangleCount || submeshInstruction1.rawFirstVertexIndex != submeshInstruction2.rawFirstVertexIndex)
        return true;
    }
    return false;
  }
}
