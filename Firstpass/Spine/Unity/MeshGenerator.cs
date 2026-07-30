// Decompiled with JetBrains decompiler
// Type: Spine.Unity.MeshGenerator
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[Serializable]
public class MeshGenerator
{
  public MeshGenerator.Settings settings = MeshGenerator.Settings.Default;
  private const float BoundsMinDefault = float.PositiveInfinity;
  private const float BoundsMaxDefault = float.NegativeInfinity;
  [NonSerialized]
  private readonly ExposedList<Vector3> vertexBuffer = new ExposedList<Vector3>(4);
  [NonSerialized]
  private readonly ExposedList<Vector2> uvBuffer = new ExposedList<Vector2>(4);
  [NonSerialized]
  private readonly ExposedList<Color32> colorBuffer = new ExposedList<Color32>(4);
  [NonSerialized]
  private readonly ExposedList<ExposedList<int>> submeshes = new ExposedList<ExposedList<int>>()
  {
    new ExposedList<int>(6)
  };
  [NonSerialized]
  private Vector2 meshBoundsMin;
  [NonSerialized]
  private Vector2 meshBoundsMax;
  [NonSerialized]
  private float meshBoundsThickness;
  [NonSerialized]
  private int submeshIndex;
  [NonSerialized]
  private SkeletonClipping clipper = new SkeletonClipping();
  [NonSerialized]
  private float[] tempVerts = new float[8];
  [NonSerialized]
  private int[] regionTriangles = new int[6]
  {
    0,
    1,
    2,
    2,
    3,
    0
  };
  [NonSerialized]
  private Vector3[] normals;
  [NonSerialized]
  private Vector4[] tangents;
  [NonSerialized]
  private Vector2[] tempTanBuffer;
  [NonSerialized]
  private ExposedList<Vector2> uv2;
  [NonSerialized]
  private ExposedList<Vector2> uv3;
  private static List<Vector3> AttachmentVerts = new List<Vector3>();
  private static List<Vector2> AttachmentUVs = new List<Vector2>();
  private static List<Color32> AttachmentColors32 = new List<Color32>();
  private static List<int> AttachmentIndices = new List<int>();

  public int VertexCount => this.vertexBuffer.Count;

  public MeshGeneratorBuffers Buffers
  {
    get
    {
      return new MeshGeneratorBuffers()
      {
        vertexCount = this.VertexCount,
        vertexBuffer = this.vertexBuffer.Items,
        uvBuffer = this.uvBuffer.Items,
        colorBuffer = this.colorBuffer.Items,
        meshGenerator = this
      };
    }
  }

  public MeshGenerator() => this.submeshes.TrimExcess();

  public static void GenerateSingleSubmeshInstruction(
    SkeletonRendererInstruction instructionOutput,
    Skeleton skeleton,
    Material material)
  {
    ExposedList<Spine.Slot> drawOrder = skeleton.drawOrder;
    int count = drawOrder.Count;
    instructionOutput.Clear();
    ExposedList<SubmeshInstruction> submeshInstructions = instructionOutput.submeshInstructions;
    submeshInstructions.Resize(1);
    instructionOutput.attachments.Resize(count);
    Attachment[] items1 = instructionOutput.attachments.Items;
    int num1 = 0;
    SubmeshInstruction submeshInstruction = new SubmeshInstruction()
    {
      skeleton = skeleton,
      preActiveClippingSlotSource = -1,
      startSlot = 0,
      rawFirstVertexIndex = 0,
      material = material,
      forceSeparate = false,
      endSlot = count
    };
    bool flag = false;
    Spine.Slot[] items2 = drawOrder.Items;
    for (int index = 0; index < count; ++index)
    {
      Attachment attachment = items2[index].attachment;
      items1[index] = attachment;
      int num2;
      int num3;
      switch (attachment)
      {
        case RegionAttachment _:
          num2 = 4;
          num3 = 6;
          break;
        case MeshAttachment meshAttachment:
          num2 = meshAttachment.worldVerticesLength >> 1;
          num3 = meshAttachment.triangles.Length;
          break;
        case ClippingAttachment _:
          submeshInstruction.hasClipping = true;
          flag = true;
          goto default;
        default:
          num2 = 0;
          num3 = 0;
          break;
      }
      submeshInstruction.rawTriangleCount += num3;
      submeshInstruction.rawVertexCount += num2;
      num1 += num2;
    }
    instructionOutput.hasActiveClipping = flag;
    instructionOutput.rawVertexCount = num1;
    submeshInstructions.Items[0] = submeshInstruction;
  }

  public static void GenerateSkeletonRendererInstruction(
    SkeletonRendererInstruction instructionOutput,
    Skeleton skeleton,
    Dictionary<Spine.Slot, Material> customSlotMaterials,
    List<Spine.Slot> separatorSlots,
    bool generateMeshOverride,
    bool immutableTriangles = false)
  {
    ExposedList<Spine.Slot> drawOrder = skeleton.drawOrder;
    int count1 = drawOrder.Count;
    instructionOutput.Clear();
    ExposedList<SubmeshInstruction> submeshInstructions = instructionOutput.submeshInstructions;
    instructionOutput.attachments.Resize(count1);
    Attachment[] items1 = instructionOutput.attachments.Items;
    int num1 = 0;
    bool flag1 = false;
    SubmeshInstruction submeshInstruction = new SubmeshInstruction()
    {
      skeleton = skeleton,
      preActiveClippingSlotSource = -1
    };
    bool flag2 = customSlotMaterials != null && customSlotMaterials.Count > 0;
    int count2 = separatorSlots == null ? 0 : separatorSlots.Count;
    bool flag3 = count2 > 0;
    int num2 = -1;
    int num3 = -1;
    SlotData slotData = (SlotData) null;
    int index1 = 0;
    Spine.Slot[] items2 = drawOrder.Items;
    for (int index2 = 0; index2 < count1; ++index2)
    {
      Spine.Slot key = items2[index2];
      Attachment attachment = key.attachment;
      items1[index2] = attachment;
      int num4 = 0;
      int num5 = 0;
      object obj = (object) null;
      bool flag4 = false;
      switch (attachment)
      {
        case RegionAttachment regionAttachment:
          obj = regionAttachment.RendererObject;
          num4 = 4;
          num5 = 6;
          break;
        case MeshAttachment meshAttachment:
          obj = meshAttachment.RendererObject;
          num4 = meshAttachment.worldVerticesLength >> 1;
          num5 = meshAttachment.triangles.Length;
          break;
        case ClippingAttachment clippingAttachment:
          slotData = clippingAttachment.endSlot;
          num2 = index2;
          submeshInstruction.hasClipping = true;
          flag1 = true;
          goto default;
        default:
          flag4 = true;
          break;
      }
      if (slotData != null && key.data == slotData && index2 != num2)
      {
        slotData = (SlotData) null;
        num2 = -1;
      }
      if (flag3)
      {
        submeshInstruction.forceSeparate = false;
        for (int index3 = 0; index3 < count2; ++index3)
        {
          if (key == separatorSlots[index3])
          {
            submeshInstruction.forceSeparate = true;
            break;
          }
        }
      }
      if (flag4)
      {
        if (submeshInstruction.forceSeparate & generateMeshOverride)
        {
          submeshInstruction.endSlot = index2;
          submeshInstruction.preActiveClippingSlotSource = num3;
          submeshInstructions.Resize(index1 + 1);
          submeshInstructions.Items[index1] = submeshInstruction;
          ++index1;
          submeshInstruction.startSlot = index2;
          num3 = num2;
          submeshInstruction.rawTriangleCount = 0;
          submeshInstruction.rawVertexCount = 0;
          submeshInstruction.rawFirstVertexIndex = num1;
          submeshInstruction.hasClipping = num2 >= 0;
        }
      }
      else
      {
        Material rendererObject;
        if (flag2)
        {
          if (!customSlotMaterials.TryGetValue(key, out rendererObject))
            rendererObject = (Material) ((AtlasRegion) obj).page.rendererObject;
        }
        else
          rendererObject = (Material) ((AtlasRegion) obj).page.rendererObject;
        if (submeshInstruction.forceSeparate || submeshInstruction.rawVertexCount > 0 && submeshInstruction.material != rendererObject)
        {
          submeshInstruction.endSlot = index2;
          submeshInstruction.preActiveClippingSlotSource = num3;
          submeshInstructions.Resize(index1 + 1);
          submeshInstructions.Items[index1] = submeshInstruction;
          ++index1;
          submeshInstruction.startSlot = index2;
          num3 = num2;
          submeshInstruction.rawTriangleCount = 0;
          submeshInstruction.rawVertexCount = 0;
          submeshInstruction.rawFirstVertexIndex = num1;
          submeshInstruction.hasClipping = num2 >= 0;
        }
        submeshInstruction.material = rendererObject;
        submeshInstruction.rawTriangleCount += num5;
        submeshInstruction.rawVertexCount += num4;
        submeshInstruction.rawFirstVertexIndex = num1;
        num1 += num4;
      }
    }
    if (submeshInstruction.rawVertexCount > 0)
    {
      submeshInstruction.endSlot = count1;
      submeshInstruction.preActiveClippingSlotSource = num3;
      submeshInstruction.forceSeparate = false;
      submeshInstructions.Resize(index1 + 1);
      submeshInstructions.Items[index1] = submeshInstruction;
    }
    instructionOutput.hasActiveClipping = flag1;
    instructionOutput.rawVertexCount = num1;
    instructionOutput.immutableTriangles = immutableTriangles;
  }

  public static void TryReplaceMaterials(
    ExposedList<SubmeshInstruction> workingSubmeshInstructions,
    Dictionary<Material, Material> customMaterialOverride)
  {
    SubmeshInstruction[] items = workingSubmeshInstructions.Items;
    for (int index = 0; index < workingSubmeshInstructions.Count; ++index)
    {
      Material material1 = items[index].material;
      Material material2;
      if (customMaterialOverride.TryGetValue(material1, out material2))
        items[index].material = material2;
    }
  }

  public void Begin()
  {
    this.vertexBuffer.Clear(false);
    this.colorBuffer.Clear(false);
    this.uvBuffer.Clear(false);
    this.clipper.ClipEnd();
    this.meshBoundsMin.x = float.PositiveInfinity;
    this.meshBoundsMin.y = float.PositiveInfinity;
    this.meshBoundsMax.x = float.NegativeInfinity;
    this.meshBoundsMax.y = float.NegativeInfinity;
    this.meshBoundsThickness = 0.0f;
    this.submeshIndex = 0;
    this.submeshes.Count = 1;
  }

  public void AddSubmesh(SubmeshInstruction instruction, bool updateTriangles = true)
  {
    MeshGenerator.Settings settings = this.settings;
    int newSize1 = this.submeshIndex + 1;
    if (this.submeshes.Items.Length < newSize1)
      this.submeshes.Resize(newSize1);
    this.submeshes.Count = newSize1;
    ExposedList<int> exposedList = this.submeshes.Items[this.submeshIndex];
    if (exposedList == null)
      this.submeshes.Items[this.submeshIndex] = exposedList = new ExposedList<int>();
    exposedList.Clear(false);
    Skeleton skeleton = instruction.skeleton;
    Spine.Slot[] items1 = skeleton.drawOrder.Items;
    Color32 color32 = new Color32();
    float num1 = skeleton.a * (float) byte.MaxValue;
    float r = skeleton.r;
    float g = skeleton.g;
    float b = skeleton.b;
    Vector2 meshBoundsMin = this.meshBoundsMin;
    Vector2 meshBoundsMax = this.meshBoundsMax;
    float zSpacing = settings.zSpacing;
    bool pmaVertexColors = settings.pmaVertexColors;
    bool tintBlack = settings.tintBlack;
    bool flag = settings.useClipping && instruction.hasClipping;
    if (flag && instruction.preActiveClippingSlotSource >= 0)
    {
      Spine.Slot slot = items1[instruction.preActiveClippingSlotSource];
      this.clipper.ClipStart(slot, slot.attachment as ClippingAttachment);
    }
    for (int startSlot = instruction.startSlot; startSlot < instruction.endSlot; ++startSlot)
    {
      Spine.Slot slot = items1[startSlot];
      Attachment attachment = slot.attachment;
      float num2 = zSpacing * (float) startSlot;
      float[] numArray = this.tempVerts;
      Color color = new Color();
      float[] uvs;
      int[] triangles;
      int vertexCount;
      int trianglesLength;
      if (attachment is RegionAttachment regionAttachment)
      {
        regionAttachment.ComputeWorldVertices(slot.bone, numArray, 0);
        uvs = regionAttachment.uvs;
        triangles = this.regionTriangles;
        color.r = regionAttachment.r;
        color.g = regionAttachment.g;
        color.b = regionAttachment.b;
        color.a = regionAttachment.a;
        vertexCount = 4;
        trianglesLength = 6;
      }
      else if (attachment is MeshAttachment meshAttachment)
      {
        int worldVerticesLength = meshAttachment.worldVerticesLength;
        if (numArray.Length < worldVerticesLength)
        {
          numArray = new float[worldVerticesLength];
          this.tempVerts = numArray;
        }
        meshAttachment.ComputeWorldVertices(slot, 0, worldVerticesLength, numArray, 0);
        uvs = meshAttachment.uvs;
        triangles = meshAttachment.triangles;
        color.r = meshAttachment.r;
        color.g = meshAttachment.g;
        color.b = meshAttachment.b;
        color.a = meshAttachment.a;
        vertexCount = worldVerticesLength >> 1;
        trianglesLength = meshAttachment.triangles.Length;
      }
      else
      {
        if (flag && attachment is ClippingAttachment clip)
        {
          this.clipper.ClipStart(slot, clip);
          continue;
        }
        this.clipper.ClipEnd(slot);
        continue;
      }
      if (pmaVertexColors)
      {
        color32.a = (byte) ((double) num1 * (double) slot.a * (double) color.a);
        color32.r = (byte) ((double) r * (double) slot.r * (double) color.r * (double) color32.a);
        color32.g = (byte) ((double) g * (double) slot.g * (double) color.g * (double) color32.a);
        color32.b = (byte) ((double) b * (double) slot.b * (double) color.b * (double) color32.a);
        if (slot.data.blendMode == BlendMode.Additive)
          color32.a = (byte) 0;
      }
      else
      {
        color32.a = (byte) ((double) num1 * (double) slot.a * (double) color.a);
        color32.r = (byte) ((double) r * (double) slot.r * (double) color.r * (double) byte.MaxValue);
        color32.g = (byte) ((double) g * (double) slot.g * (double) color.g * (double) byte.MaxValue);
        color32.b = (byte) ((double) b * (double) slot.b * (double) color.b * (double) byte.MaxValue);
      }
      if (flag && this.clipper.IsClipping)
      {
        this.clipper.ClipTriangles(numArray, vertexCount << 1, triangles, trianglesLength, uvs);
        numArray = this.clipper.clippedVertices.Items;
        vertexCount = this.clipper.clippedVertices.Count >> 1;
        triangles = this.clipper.clippedTriangles.Items;
        trianglesLength = this.clipper.clippedTriangles.Count;
        uvs = this.clipper.clippedUVs.Items;
      }
      if (vertexCount != 0 && trianglesLength != 0)
      {
        if (tintBlack)
          this.AddAttachmentTintBlack(slot.r2, slot.g2, slot.b2, vertexCount);
        int count1 = this.vertexBuffer.Count;
        int num3 = count1 + vertexCount;
        int length = this.vertexBuffer.Items.Length;
        if (num3 > length)
        {
          int newSize2 = (int) ((double) length * 1.2999999523162842);
          if (newSize2 < num3)
            newSize2 = num3;
          Array.Resize<Vector3>(ref this.vertexBuffer.Items, newSize2);
          Array.Resize<Vector2>(ref this.uvBuffer.Items, newSize2);
          Array.Resize<Color32>(ref this.colorBuffer.Items, newSize2);
        }
        this.vertexBuffer.Count = this.uvBuffer.Count = this.colorBuffer.Count = num3;
        Vector3[] items2 = this.vertexBuffer.Items;
        Vector2[] items3 = this.uvBuffer.Items;
        Color32[] items4 = this.colorBuffer.Items;
        if (count1 == 0)
        {
          for (int index1 = 0; index1 < vertexCount; ++index1)
          {
            int index2 = count1 + index1;
            int index3 = index1 << 1;
            float num4 = numArray[index3];
            float num5 = numArray[index3 + 1];
            items2[index2].x = num4;
            items2[index2].y = num5;
            items2[index2].z = num2;
            items3[index2].x = uvs[index3];
            items3[index2].y = uvs[index3 + 1];
            items4[index2] = color32;
            if ((double) num4 < (double) meshBoundsMin.x)
              meshBoundsMin.x = num4;
            if ((double) num4 > (double) meshBoundsMax.x)
              meshBoundsMax.x = num4;
            if ((double) num5 < (double) meshBoundsMin.y)
              meshBoundsMin.y = num5;
            if ((double) num5 > (double) meshBoundsMax.y)
              meshBoundsMax.y = num5;
          }
        }
        else
        {
          for (int index4 = 0; index4 < vertexCount; ++index4)
          {
            int index5 = count1 + index4;
            int index6 = index4 << 1;
            float num6 = numArray[index6];
            float num7 = numArray[index6 + 1];
            items2[index5].x = num6;
            items2[index5].y = num7;
            items2[index5].z = num2;
            items3[index5].x = uvs[index6];
            items3[index5].y = uvs[index6 + 1];
            items4[index5] = color32;
            if ((double) num6 < (double) meshBoundsMin.x)
              meshBoundsMin.x = num6;
            else if ((double) num6 > (double) meshBoundsMax.x)
              meshBoundsMax.x = num6;
            if ((double) num7 < (double) meshBoundsMin.y)
              meshBoundsMin.y = num7;
            else if ((double) num7 > (double) meshBoundsMax.y)
              meshBoundsMax.y = num7;
          }
        }
        if (updateTriangles)
        {
          int count2 = exposedList.Count;
          int newSize3 = count2 + trianglesLength;
          if (newSize3 > exposedList.Items.Length)
            Array.Resize<int>(ref exposedList.Items, newSize3);
          exposedList.Count = newSize3;
          int[] items5 = exposedList.Items;
          for (int index = 0; index < trianglesLength; ++index)
            items5[count2 + index] = triangles[index] + count1;
        }
      }
      this.clipper.ClipEnd(slot);
    }
    this.clipper.ClipEnd();
    this.meshBoundsMin = meshBoundsMin;
    this.meshBoundsMax = meshBoundsMax;
    this.meshBoundsThickness = (float) instruction.endSlot * zSpacing;
    int[] items6 = exposedList.Items;
    int count = exposedList.Count;
    for (int length = items6.Length; count < length; ++count)
      items6[count] = 0;
    ++this.submeshIndex;
  }

  public void BuildMesh(SkeletonRendererInstruction instruction, bool updateTriangles)
  {
    SubmeshInstruction[] items = instruction.submeshInstructions.Items;
    int index = 0;
    for (int count = instruction.submeshInstructions.Count; index < count; ++index)
      this.AddSubmesh(items[index], updateTriangles);
  }

  public void BuildMeshWithArrays(SkeletonRendererInstruction instruction, bool updateTriangles)
  {
    MeshGenerator.Settings settings = this.settings;
    int rawVertexCount = instruction.rawVertexCount;
    if (rawVertexCount > this.vertexBuffer.Items.Length)
    {
      Array.Resize<Vector3>(ref this.vertexBuffer.Items, rawVertexCount);
      Array.Resize<Vector2>(ref this.uvBuffer.Items, rawVertexCount);
      Array.Resize<Color32>(ref this.colorBuffer.Items, rawVertexCount);
    }
    this.vertexBuffer.Count = this.uvBuffer.Count = this.colorBuffer.Count = rawVertexCount;
    Color32 color32 = new Color32();
    int index1 = 0;
    float[] worldVertices = this.tempVerts;
    Vector2 meshBoundsMin = this.meshBoundsMin;
    Vector2 meshBoundsMax = this.meshBoundsMax;
    Vector3[] items1 = this.vertexBuffer.Items;
    Vector2[] items2 = this.uvBuffer.Items;
    Color32[] items3 = this.colorBuffer.Items;
    int num1 = 0;
    int index2 = 0;
    for (int count = instruction.submeshInstructions.Count; index2 < count; ++index2)
    {
      SubmeshInstruction submeshInstruction = instruction.submeshInstructions.Items[index2];
      Skeleton skeleton = submeshInstruction.skeleton;
      Spine.Slot[] items4 = skeleton.drawOrder.Items;
      float num2 = skeleton.a * (float) byte.MaxValue;
      float r = skeleton.r;
      float g = skeleton.g;
      float b = skeleton.b;
      int endSlot = submeshInstruction.endSlot;
      int startSlot = submeshInstruction.startSlot;
      num1 = endSlot;
      if (settings.tintBlack)
      {
        int index3 = index1;
        Vector2 vector2_1;
        vector2_1.y = 1f;
        if (this.uv2 == null)
        {
          this.uv2 = new ExposedList<Vector2>();
          this.uv3 = new ExposedList<Vector2>();
        }
        if (rawVertexCount > this.uv2.Items.Length)
        {
          Array.Resize<Vector2>(ref this.uv2.Items, rawVertexCount);
          Array.Resize<Vector2>(ref this.uv3.Items, rawVertexCount);
        }
        this.uv2.Count = this.uv3.Count = rawVertexCount;
        Vector2[] items5 = this.uv2.Items;
        Vector2[] items6 = this.uv3.Items;
        for (int index4 = startSlot; index4 < endSlot; ++index4)
        {
          Spine.Slot slot = items4[index4];
          Attachment attachment = slot.attachment;
          Vector2 vector2_2;
          vector2_2.x = slot.r2;
          vector2_2.y = slot.g2;
          vector2_1.x = slot.b2;
          switch (attachment)
          {
            case RegionAttachment _:
              items5[index3] = vector2_2;
              items5[index3 + 1] = vector2_2;
              items5[index3 + 2] = vector2_2;
              items5[index3 + 3] = vector2_2;
              items6[index3] = vector2_1;
              items6[index3 + 1] = vector2_1;
              items6[index3 + 2] = vector2_1;
              items6[index3 + 3] = vector2_1;
              index3 += 4;
              break;
            case MeshAttachment meshAttachment:
              int worldVerticesLength = meshAttachment.worldVerticesLength;
              for (int index5 = 0; index5 < worldVerticesLength; index5 += 2)
              {
                items5[index3] = vector2_2;
                items6[index3] = vector2_1;
                ++index3;
              }
              break;
          }
        }
      }
      for (int index6 = startSlot; index6 < endSlot; ++index6)
      {
        Spine.Slot slot = items4[index6];
        Attachment attachment = slot.attachment;
        float num3 = (float) index6 * settings.zSpacing;
        switch (attachment)
        {
          case RegionAttachment regionAttachment:
            regionAttachment.ComputeWorldVertices(slot.bone, worldVertices, 0);
            float num4 = worldVertices[0];
            float num5 = worldVertices[1];
            float num6 = worldVertices[2];
            float num7 = worldVertices[3];
            float num8 = worldVertices[4];
            float num9 = worldVertices[5];
            float num10 = worldVertices[6];
            float num11 = worldVertices[7];
            items1[index1].x = num4;
            items1[index1].y = num5;
            items1[index1].z = num3;
            items1[index1 + 1].x = num10;
            items1[index1 + 1].y = num11;
            items1[index1 + 1].z = num3;
            items1[index1 + 2].x = num6;
            items1[index1 + 2].y = num7;
            items1[index1 + 2].z = num3;
            items1[index1 + 3].x = num8;
            items1[index1 + 3].y = num9;
            items1[index1 + 3].z = num3;
            if (settings.pmaVertexColors)
            {
              color32.a = (byte) ((double) num2 * (double) slot.a * (double) regionAttachment.a);
              color32.r = (byte) ((double) r * (double) slot.r * (double) regionAttachment.r * (double) color32.a);
              color32.g = (byte) ((double) g * (double) slot.g * (double) regionAttachment.g * (double) color32.a);
              color32.b = (byte) ((double) b * (double) slot.b * (double) regionAttachment.b * (double) color32.a);
              if (slot.data.blendMode == BlendMode.Additive)
                color32.a = (byte) 0;
            }
            else
            {
              color32.a = (byte) ((double) num2 * (double) slot.a * (double) regionAttachment.a);
              color32.r = (byte) ((double) r * (double) slot.r * (double) regionAttachment.r * (double) byte.MaxValue);
              color32.g = (byte) ((double) g * (double) slot.g * (double) regionAttachment.g * (double) byte.MaxValue);
              color32.b = (byte) ((double) b * (double) slot.b * (double) regionAttachment.b * (double) byte.MaxValue);
            }
            items3[index1] = color32;
            items3[index1 + 1] = color32;
            items3[index1 + 2] = color32;
            items3[index1 + 3] = color32;
            float[] uvs1 = regionAttachment.uvs;
            items2[index1].x = uvs1[0];
            items2[index1].y = uvs1[1];
            items2[index1 + 1].x = uvs1[6];
            items2[index1 + 1].y = uvs1[7];
            items2[index1 + 2].x = uvs1[2];
            items2[index1 + 2].y = uvs1[3];
            items2[index1 + 3].x = uvs1[4];
            items2[index1 + 3].y = uvs1[5];
            if ((double) num4 < (double) meshBoundsMin.x)
              meshBoundsMin.x = num4;
            if ((double) num4 > (double) meshBoundsMax.x)
              meshBoundsMax.x = num4;
            if ((double) num6 < (double) meshBoundsMin.x)
              meshBoundsMin.x = num6;
            else if ((double) num6 > (double) meshBoundsMax.x)
              meshBoundsMax.x = num6;
            if ((double) num8 < (double) meshBoundsMin.x)
              meshBoundsMin.x = num8;
            else if ((double) num8 > (double) meshBoundsMax.x)
              meshBoundsMax.x = num8;
            if ((double) num10 < (double) meshBoundsMin.x)
              meshBoundsMin.x = num10;
            else if ((double) num10 > (double) meshBoundsMax.x)
              meshBoundsMax.x = num10;
            if ((double) num5 < (double) meshBoundsMin.y)
              meshBoundsMin.y = num5;
            if ((double) num5 > (double) meshBoundsMax.y)
              meshBoundsMax.y = num5;
            if ((double) num7 < (double) meshBoundsMin.y)
              meshBoundsMin.y = num7;
            else if ((double) num7 > (double) meshBoundsMax.y)
              meshBoundsMax.y = num7;
            if ((double) num9 < (double) meshBoundsMin.y)
              meshBoundsMin.y = num9;
            else if ((double) num9 > (double) meshBoundsMax.y)
              meshBoundsMax.y = num9;
            if ((double) num11 < (double) meshBoundsMin.y)
              meshBoundsMin.y = num11;
            else if ((double) num11 > (double) meshBoundsMax.y)
              meshBoundsMax.y = num11;
            index1 += 4;
            break;
          case MeshAttachment meshAttachment:
            int worldVerticesLength = meshAttachment.worldVerticesLength;
            if (worldVertices.Length < worldVerticesLength)
              this.tempVerts = worldVertices = new float[worldVerticesLength];
            meshAttachment.ComputeWorldVertices(slot, worldVertices);
            if (settings.pmaVertexColors)
            {
              color32.a = (byte) ((double) num2 * (double) slot.a * (double) meshAttachment.a);
              color32.r = (byte) ((double) r * (double) slot.r * (double) meshAttachment.r * (double) color32.a);
              color32.g = (byte) ((double) g * (double) slot.g * (double) meshAttachment.g * (double) color32.a);
              color32.b = (byte) ((double) b * (double) slot.b * (double) meshAttachment.b * (double) color32.a);
              if (slot.data.blendMode == BlendMode.Additive)
                color32.a = (byte) 0;
            }
            else
            {
              color32.a = (byte) ((double) num2 * (double) slot.a * (double) meshAttachment.a);
              color32.r = (byte) ((double) r * (double) slot.r * (double) meshAttachment.r * (double) byte.MaxValue);
              color32.g = (byte) ((double) g * (double) slot.g * (double) meshAttachment.g * (double) byte.MaxValue);
              color32.b = (byte) ((double) b * (double) slot.b * (double) meshAttachment.b * (double) byte.MaxValue);
            }
            float[] uvs2 = meshAttachment.uvs;
            if (index1 == 0)
            {
              float num12 = worldVertices[0];
              float num13 = worldVertices[1];
              if ((double) num12 < (double) meshBoundsMin.x)
                meshBoundsMin.x = num12;
              if ((double) num12 > (double) meshBoundsMax.x)
                meshBoundsMax.x = num12;
              if ((double) num13 < (double) meshBoundsMin.y)
                meshBoundsMin.y = num13;
              if ((double) num13 > (double) meshBoundsMax.y)
                meshBoundsMax.y = num13;
            }
            for (int index7 = 0; index7 < worldVerticesLength; index7 += 2)
            {
              float num14 = worldVertices[index7];
              float num15 = worldVertices[index7 + 1];
              items1[index1].x = num14;
              items1[index1].y = num15;
              items1[index1].z = num3;
              items3[index1] = color32;
              items2[index1].x = uvs2[index7];
              items2[index1].y = uvs2[index7 + 1];
              if ((double) num14 < (double) meshBoundsMin.x)
                meshBoundsMin.x = num14;
              else if ((double) num14 > (double) meshBoundsMax.x)
                meshBoundsMax.x = num14;
              if ((double) num15 < (double) meshBoundsMin.y)
                meshBoundsMin.y = num15;
              else if ((double) num15 > (double) meshBoundsMax.y)
                meshBoundsMax.y = num15;
              ++index1;
            }
            break;
        }
      }
    }
    this.meshBoundsMin = meshBoundsMin;
    this.meshBoundsMax = meshBoundsMax;
    this.meshBoundsThickness = (float) num1 * settings.zSpacing;
    int count1 = instruction.submeshInstructions.Count;
    this.submeshes.Count = count1;
    if (!updateTriangles)
      return;
    if (this.submeshes.Items.Length < count1)
    {
      this.submeshes.Resize(count1);
      int index8 = 0;
      for (int index9 = count1; index8 < index9; ++index8)
      {
        ExposedList<int> exposedList = this.submeshes.Items[index8];
        if (exposedList == null)
          this.submeshes.Items[index8] = new ExposedList<int>();
        else
          exposedList.Clear(false);
      }
    }
    SubmeshInstruction[] items7 = instruction.submeshInstructions.Items;
    int num16 = 0;
    for (int index10 = 0; index10 < count1; ++index10)
    {
      SubmeshInstruction submeshInstruction = items7[index10];
      ExposedList<int> exposedList = this.submeshes.Items[index10];
      int rawTriangleCount = submeshInstruction.rawTriangleCount;
      if (rawTriangleCount > exposedList.Items.Length)
        Array.Resize<int>(ref exposedList.Items, rawTriangleCount);
      else if (rawTriangleCount < exposedList.Items.Length)
      {
        int[] items8 = exposedList.Items;
        int index11 = rawTriangleCount;
        for (int length = items8.Length; index11 < length; ++index11)
          items8[index11] = 0;
      }
      exposedList.Count = rawTriangleCount;
      int[] items9 = exposedList.Items;
      int index12 = 0;
      Spine.Slot[] items10 = submeshInstruction.skeleton.drawOrder.Items;
      int startSlot = submeshInstruction.startSlot;
      for (int endSlot = submeshInstruction.endSlot; startSlot < endSlot; ++startSlot)
      {
        switch (items10[startSlot].attachment)
        {
          case RegionAttachment _:
            items9[index12] = num16;
            items9[index12 + 1] = num16 + 2;
            items9[index12 + 2] = num16 + 1;
            items9[index12 + 3] = num16 + 2;
            items9[index12 + 4] = num16 + 3;
            items9[index12 + 5] = num16 + 1;
            index12 += 6;
            num16 += 4;
            break;
          case MeshAttachment meshAttachment:
            int[] triangles = meshAttachment.triangles;
            int index13 = 0;
            int length = triangles.Length;
            while (index13 < length)
            {
              items9[index12] = num16 + triangles[index13];
              ++index13;
              ++index12;
            }
            num16 += meshAttachment.worldVerticesLength >> 1;
            break;
        }
      }
    }
  }

  public void ScaleVertexData(float scale)
  {
    Vector3[] items = this.vertexBuffer.Items;
    int index = 0;
    for (int count = this.vertexBuffer.Count; index < count; ++index)
      items[index] *= scale;
    this.meshBoundsMin *= scale;
    this.meshBoundsMax *= scale;
    this.meshBoundsThickness *= scale;
  }

  private void AddAttachmentTintBlack(float r2, float g2, float b2, int vertexCount)
  {
    Vector2 vector2_1 = new Vector2(r2, g2);
    Vector2 vector2_2 = new Vector2(b2, 1f);
    int count = this.vertexBuffer.Count;
    int newSize = count + vertexCount;
    if (this.uv2 == null)
    {
      this.uv2 = new ExposedList<Vector2>();
      this.uv3 = new ExposedList<Vector2>();
    }
    if (newSize > this.uv2.Items.Length)
    {
      Array.Resize<Vector2>(ref this.uv2.Items, newSize);
      Array.Resize<Vector2>(ref this.uv3.Items, newSize);
    }
    this.uv2.Count = this.uv3.Count = newSize;
    Vector2[] items1 = this.uv2.Items;
    Vector2[] items2 = this.uv3.Items;
    for (int index = 0; index < vertexCount; ++index)
    {
      items1[count + index] = vector2_1;
      items2[count + index] = vector2_2;
    }
  }

  public void FillVertexData(Mesh mesh)
  {
    Vector3[] items1 = this.vertexBuffer.Items;
    Vector2[] items2 = this.uvBuffer.Items;
    Color32[] items3 = this.colorBuffer.Items;
    int length = items1.Length;
    int count = this.vertexBuffer.Count;
    Vector3 zero = Vector3.zero;
    for (int index = count; index < length; ++index)
      items1[index] = zero;
    mesh.vertices = items1;
    mesh.uv = items2;
    mesh.colors32 = items3;
    if (float.IsInfinity(this.meshBoundsMin.x))
    {
      mesh.bounds = new Bounds();
    }
    else
    {
      float x = (float) (((double) this.meshBoundsMax.x - (double) this.meshBoundsMin.x) * 0.5);
      float y = (float) (((double) this.meshBoundsMax.y - (double) this.meshBoundsMin.y) * 0.5);
      mesh.bounds = new Bounds()
      {
        center = new Vector3(this.meshBoundsMin.x + x, this.meshBoundsMin.y + y),
        extents = new Vector3(x, y, this.meshBoundsThickness * 0.5f)
      };
    }
    if (this.settings.addNormals)
    {
      int num = 0;
      if (this.normals == null)
        this.normals = new Vector3[length];
      else
        num = this.normals.Length;
      if (num != length)
      {
        Array.Resize<Vector3>(ref this.normals, length);
        Vector3[] normals = this.normals;
        for (int index = num; index < length; ++index)
          normals[index] = Vector3.back;
      }
      mesh.normals = this.normals;
    }
    if (!this.settings.tintBlack || this.uv2 == null)
      return;
    if (length != this.uv2.Items.Length)
    {
      Array.Resize<Vector2>(ref this.uv2.Items, length);
      Array.Resize<Vector2>(ref this.uv3.Items, length);
      this.uv2.Count = this.uv3.Count = length;
    }
    mesh.uv2 = this.uv2.Items;
    mesh.uv3 = this.uv3.Items;
  }

  public void FillLateVertexData(Mesh mesh)
  {
    if (!this.settings.calculateTangents)
      return;
    int count1 = this.vertexBuffer.Count;
    ExposedList<int>[] items1 = this.submeshes.Items;
    int count2 = this.submeshes.Count;
    Vector3[] items2 = this.vertexBuffer.Items;
    Vector2[] items3 = this.uvBuffer.Items;
    MeshGenerator.SolveTangents2DEnsureSize(ref this.tangents, ref this.tempTanBuffer, count1, items2.Length);
    for (int index = 0; index < count2; ++index)
      MeshGenerator.SolveTangents2DTriangles(this.tempTanBuffer, items1[index].Items, items1[index].Count, items2, items3, count1);
    MeshGenerator.SolveTangents2DBuffer(this.tangents, this.tempTanBuffer, count1);
    mesh.tangents = this.tangents;
  }

  public void FillTriangles(Mesh mesh)
  {
    int count = this.submeshes.Count;
    ExposedList<int>[] items = this.submeshes.Items;
    mesh.subMeshCount = count;
    for (int submesh = 0; submesh < count; ++submesh)
      mesh.SetTriangles(items[submesh].Items, submesh, false);
  }

  public void FillTrianglesSingle(Mesh mesh)
  {
    mesh.SetTriangles(this.submeshes.Items[0].Items, 0, false);
  }

  public void EnsureVertexCapacity(
    int minimumVertexCount,
    bool inlcudeTintBlack = false,
    bool includeTangents = false,
    bool includeNormals = false)
  {
    if (minimumVertexCount <= this.vertexBuffer.Items.Length)
      return;
    Array.Resize<Vector3>(ref this.vertexBuffer.Items, minimumVertexCount);
    Array.Resize<Vector2>(ref this.uvBuffer.Items, minimumVertexCount);
    Array.Resize<Color32>(ref this.colorBuffer.Items, minimumVertexCount);
    if (inlcudeTintBlack)
    {
      if (this.uv2 == null)
      {
        this.uv2 = new ExposedList<Vector2>(minimumVertexCount);
        this.uv3 = new ExposedList<Vector2>(minimumVertexCount);
      }
      this.uv2.Resize(minimumVertexCount);
      this.uv3.Resize(minimumVertexCount);
    }
    if (includeNormals)
    {
      if (this.normals == null)
        this.normals = new Vector3[minimumVertexCount];
      else
        Array.Resize<Vector3>(ref this.normals, minimumVertexCount);
    }
    if (!includeTangents)
      return;
    if (this.tangents == null)
      this.tangents = new Vector4[minimumVertexCount];
    else
      Array.Resize<Vector4>(ref this.tangents, minimumVertexCount);
  }

  public void TrimExcess()
  {
    this.vertexBuffer.TrimExcess();
    this.uvBuffer.TrimExcess();
    this.colorBuffer.TrimExcess();
    if (this.uv2 != null)
      this.uv2.TrimExcess();
    if (this.uv3 != null)
      this.uv3.TrimExcess();
    int length = this.vertexBuffer.Items.Length;
    if (this.normals != null)
      Array.Resize<Vector3>(ref this.normals, length);
    if (this.tangents == null)
      return;
    Array.Resize<Vector4>(ref this.tangents, length);
  }

  internal static void SolveTangents2DEnsureSize(
    ref Vector4[] tangentBuffer,
    ref Vector2[] tempTanBuffer,
    int vertexCount,
    int vertexBufferLength)
  {
    if (tangentBuffer == null || tangentBuffer.Length != vertexBufferLength)
      tangentBuffer = new Vector4[vertexBufferLength];
    if (tempTanBuffer != null && tempTanBuffer.Length >= vertexCount * 2)
      return;
    tempTanBuffer = new Vector2[vertexCount * 2];
  }

  internal static void SolveTangents2DTriangles(
    Vector2[] tempTanBuffer,
    int[] triangles,
    int triangleCount,
    Vector3[] vertices,
    Vector2[] uvs,
    int vertexCount)
  {
    for (int index = 0; index < triangleCount; index += 3)
    {
      int triangle1 = triangles[index];
      int triangle2 = triangles[index + 1];
      int triangle3 = triangles[index + 2];
      Vector3 vertex1 = vertices[triangle1];
      Vector3 vertex2 = vertices[triangle2];
      Vector3 vertex3 = vertices[triangle3];
      Vector2 uv1 = uvs[triangle1];
      Vector2 uv2 = uvs[triangle2];
      Vector2 uv3 = uvs[triangle3];
      float num1 = vertex2.x - vertex1.x;
      float num2 = vertex3.x - vertex1.x;
      float num3 = vertex2.y - vertex1.y;
      float num4 = vertex3.y - vertex1.y;
      float num5 = uv2.x - uv1.x;
      float num6 = uv3.x - uv1.x;
      float num7 = uv2.y - uv1.y;
      float num8 = uv3.y - uv1.y;
      float num9 = (float) ((double) num5 * (double) num8 - (double) num6 * (double) num7);
      float num10 = (double) num9 == 0.0 ? 0.0f : 1f / num9;
      Vector2 vector2_1;
      vector2_1.x = (float) ((double) num8 * (double) num1 - (double) num7 * (double) num2) * num10;
      vector2_1.y = (float) ((double) num8 * (double) num3 - (double) num7 * (double) num4) * num10;
      tempTanBuffer[triangle1] = tempTanBuffer[triangle2] = tempTanBuffer[triangle3] = vector2_1;
      Vector2 vector2_2;
      vector2_2.x = (float) ((double) num5 * (double) num2 - (double) num6 * (double) num1) * num10;
      vector2_2.y = (float) ((double) num5 * (double) num4 - (double) num6 * (double) num3) * num10;
      tempTanBuffer[vertexCount + triangle1] = tempTanBuffer[vertexCount + triangle2] = tempTanBuffer[vertexCount + triangle3] = vector2_2;
    }
  }

  internal static void SolveTangents2DBuffer(
    Vector4[] tangents,
    Vector2[] tempTanBuffer,
    int vertexCount)
  {
    Vector4 vector4;
    vector4.z = 0.0f;
    for (int index = 0; index < vertexCount; ++index)
    {
      Vector2 vector2_1 = tempTanBuffer[index];
      float num1 = Mathf.Sqrt((float) ((double) vector2_1.x * (double) vector2_1.x + (double) vector2_1.y * (double) vector2_1.y));
      if ((double) num1 > 1E-05)
      {
        float num2 = 1f / num1;
        vector2_1.x *= num2;
        vector2_1.y *= num2;
      }
      Vector2 vector2_2 = tempTanBuffer[vertexCount + index];
      vector4.x = vector2_1.x;
      vector4.y = vector2_1.y;
      vector4.w = (double) vector2_1.y * (double) vector2_2.x > (double) vector2_1.x * (double) vector2_2.y ? 1f : -1f;
      tangents[index] = vector4;
    }
  }

  public static void FillMeshLocal(Mesh mesh, RegionAttachment regionAttachment)
  {
    if ((UnityEngine.Object) mesh == (UnityEngine.Object) null || regionAttachment == null)
      return;
    MeshGenerator.AttachmentVerts.Clear();
    float[] offset = regionAttachment.Offset;
    MeshGenerator.AttachmentVerts.Add(new Vector3(offset[0], offset[1]));
    MeshGenerator.AttachmentVerts.Add(new Vector3(offset[2], offset[3]));
    MeshGenerator.AttachmentVerts.Add(new Vector3(offset[4], offset[5]));
    MeshGenerator.AttachmentVerts.Add(new Vector3(offset[6], offset[7]));
    MeshGenerator.AttachmentUVs.Clear();
    float[] uvs = regionAttachment.UVs;
    MeshGenerator.AttachmentUVs.Add(new Vector2(uvs[2], uvs[3]));
    MeshGenerator.AttachmentUVs.Add(new Vector2(uvs[4], uvs[5]));
    MeshGenerator.AttachmentUVs.Add(new Vector2(uvs[6], uvs[7]));
    MeshGenerator.AttachmentUVs.Add(new Vector2(uvs[0], uvs[1]));
    MeshGenerator.AttachmentColors32.Clear();
    Color32 color32 = (Color32) new Color(regionAttachment.r, regionAttachment.g, regionAttachment.b, regionAttachment.a);
    for (int index = 0; index < 4; ++index)
      MeshGenerator.AttachmentColors32.Add(color32);
    MeshGenerator.AttachmentIndices.Clear();
    MeshGenerator.AttachmentIndices.AddRange((IEnumerable<int>) new int[6]
    {
      0,
      2,
      1,
      0,
      3,
      2
    });
    mesh.Clear();
    mesh.name = regionAttachment.Name;
    mesh.SetVertices(MeshGenerator.AttachmentVerts);
    mesh.SetUVs(0, MeshGenerator.AttachmentUVs);
    mesh.SetColors(MeshGenerator.AttachmentColors32);
    mesh.SetTriangles(MeshGenerator.AttachmentIndices, 0);
    mesh.RecalculateBounds();
    MeshGenerator.AttachmentVerts.Clear();
    MeshGenerator.AttachmentUVs.Clear();
    MeshGenerator.AttachmentColors32.Clear();
    MeshGenerator.AttachmentIndices.Clear();
  }

  public static void FillMeshLocal(
    Mesh mesh,
    MeshAttachment meshAttachment,
    SkeletonData skeletonData)
  {
    if ((UnityEngine.Object) mesh == (UnityEngine.Object) null || meshAttachment == null)
      return;
    int num1 = meshAttachment.WorldVerticesLength / 2;
    MeshGenerator.AttachmentVerts.Clear();
    if (meshAttachment.IsWeighted())
    {
      int worldVerticesLength = meshAttachment.WorldVerticesLength;
      int[] bones = meshAttachment.bones;
      int index1 = 0;
      float[] vertices = meshAttachment.vertices;
      int num2 = 0;
      int index2 = 0;
      for (; num2 < worldVerticesLength; num2 += 2)
      {
        float x = 0.0f;
        float y = 0.0f;
        int num3 = bones[index1++] + index1;
        while (index1 < num3)
        {
          BoneMatrix setupWorld = BoneMatrix.CalculateSetupWorld(skeletonData.bones.Items[bones[index1]]);
          float num4 = vertices[index2];
          float num5 = vertices[index2 + 1];
          float num6 = vertices[index2 + 2];
          x += ((float) ((double) num4 * (double) setupWorld.a + (double) num5 * (double) setupWorld.b) + setupWorld.x) * num6;
          y += ((float) ((double) num4 * (double) setupWorld.c + (double) num5 * (double) setupWorld.d) + setupWorld.y) * num6;
          ++index1;
          index2 += 3;
        }
        MeshGenerator.AttachmentVerts.Add(new Vector3(x, y));
      }
    }
    else
    {
      float[] vertices = meshAttachment.Vertices;
      Vector3 vector3 = new Vector3();
      for (int index3 = 0; index3 < num1; ++index3)
      {
        int index4 = index3 * 2;
        vector3.x = vertices[index4];
        vector3.y = vertices[index4 + 1];
        MeshGenerator.AttachmentVerts.Add(vector3);
      }
    }
    float[] uvs = meshAttachment.uvs;
    Vector2 vector2 = new Vector2();
    Color32 color32 = (Color32) new Color(meshAttachment.r, meshAttachment.g, meshAttachment.b, meshAttachment.a);
    MeshGenerator.AttachmentUVs.Clear();
    MeshGenerator.AttachmentColors32.Clear();
    for (int index5 = 0; index5 < num1; ++index5)
    {
      int index6 = index5 * 2;
      vector2.x = uvs[index6];
      vector2.y = uvs[index6 + 1];
      MeshGenerator.AttachmentUVs.Add(vector2);
      MeshGenerator.AttachmentColors32.Add(color32);
    }
    MeshGenerator.AttachmentIndices.Clear();
    MeshGenerator.AttachmentIndices.AddRange((IEnumerable<int>) meshAttachment.triangles);
    mesh.Clear();
    mesh.name = meshAttachment.Name;
    mesh.SetVertices(MeshGenerator.AttachmentVerts);
    mesh.SetUVs(0, MeshGenerator.AttachmentUVs);
    mesh.SetColors(MeshGenerator.AttachmentColors32);
    mesh.SetTriangles(MeshGenerator.AttachmentIndices, 0);
    mesh.RecalculateBounds();
    MeshGenerator.AttachmentVerts.Clear();
    MeshGenerator.AttachmentUVs.Clear();
    MeshGenerator.AttachmentColors32.Clear();
    MeshGenerator.AttachmentIndices.Clear();
  }

  [Serializable]
  public struct Settings
  {
    public bool useClipping;
    [Space]
    [Range(-0.1f, 0.0f)]
    public float zSpacing;
    [Space]
    [Header("Vertex Data")]
    public bool pmaVertexColors;
    public bool tintBlack;
    public bool calculateTangents;
    public bool addNormals;
    public bool immutableTriangles;

    public static MeshGenerator.Settings Default
    {
      get
      {
        return new MeshGenerator.Settings()
        {
          pmaVertexColors = true,
          zSpacing = 0.0f,
          useClipping = true,
          tintBlack = false,
          calculateTangents = false,
          addNormals = false,
          immutableTriangles = false
        };
      }
    }
  }
}
