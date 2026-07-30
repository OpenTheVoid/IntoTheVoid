// Decompiled with JetBrains decompiler
// Type: Spine.SkeletonBinary
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

#nullable disable
namespace Spine;

public class SkeletonBinary
{
  public const int BONE_ROTATE = 0;
  public const int BONE_TRANSLATE = 1;
  public const int BONE_SCALE = 2;
  public const int BONE_SHEAR = 3;
  public const int SLOT_ATTACHMENT = 0;
  public const int SLOT_COLOR = 1;
  public const int SLOT_TWO_COLOR = 2;
  public const int PATH_POSITION = 0;
  public const int PATH_SPACING = 1;
  public const int PATH_MIX = 2;
  public const int CURVE_LINEAR = 0;
  public const int CURVE_STEPPED = 1;
  public const int CURVE_BEZIER = 2;
  private AttachmentLoader attachmentLoader;
  private byte[] buffer = new byte[32 /*0x20*/];
  private List<SkeletonJson.LinkedMesh> linkedMeshes = new List<SkeletonJson.LinkedMesh>();
  public static readonly TransformMode[] TransformModeValues = new TransformMode[5]
  {
    TransformMode.Normal,
    TransformMode.OnlyTranslation,
    TransformMode.NoRotationOrReflection,
    TransformMode.NoScale,
    TransformMode.NoScaleOrReflection
  };

  public float Scale { get; set; }

  public SkeletonBinary(params Atlas[] atlasArray)
    : this((AttachmentLoader) new AtlasAttachmentLoader(atlasArray))
  {
  }

  public SkeletonBinary(AttachmentLoader attachmentLoader)
  {
    this.attachmentLoader = attachmentLoader != null ? attachmentLoader : throw new ArgumentNullException(nameof (attachmentLoader));
    this.Scale = 1f;
  }

  public SkeletonData ReadSkeletonData(string path)
  {
    using (FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
    {
      SkeletonData skeletonData = this.ReadSkeletonData((Stream) input);
      skeletonData.name = Path.GetFileNameWithoutExtension(path);
      return skeletonData;
    }
  }

  public static string GetVersionString(Stream input)
  {
    if (input == null)
      throw new ArgumentNullException(nameof (input));
    try
    {
      int num1 = SkeletonBinary.ReadVarint(input, true);
      if (num1 > 1)
        input.Position += (long) (num1 - 1);
      int num2 = SkeletonBinary.ReadVarint(input, true);
      if (num2 <= 1)
        throw new ArgumentException("Stream does not contain a valid binary Skeleton Data.", nameof (input));
      int length = num2 - 1;
      byte[] numArray = new byte[length];
      SkeletonBinary.ReadFully(input, numArray, 0, length);
      return Encoding.UTF8.GetString(numArray, 0, length);
    }
    catch (Exception ex)
    {
      throw new ArgumentException("Stream does not contain a valid binary Skeleton Data.\n" + ex?.ToString(), nameof (input));
    }
  }

  public SkeletonData ReadSkeletonData(Stream input)
  {
    if (input == null)
      throw new ArgumentNullException(nameof (input));
    float scale = this.Scale;
    SkeletonData skeletonData = new SkeletonData();
    skeletonData.hash = this.ReadString(input);
    if (skeletonData.hash.Length == 0)
      skeletonData.hash = (string) null;
    skeletonData.version = this.ReadString(input);
    if (skeletonData.version.Length == 0)
      skeletonData.version = (string) null;
    skeletonData.width = this.ReadFloat(input);
    skeletonData.height = this.ReadFloat(input);
    bool nonessential = SkeletonBinary.ReadBoolean(input);
    if (nonessential)
    {
      skeletonData.fps = this.ReadFloat(input);
      skeletonData.imagesPath = this.ReadString(input);
      if (string.IsNullOrEmpty(skeletonData.imagesPath))
        skeletonData.imagesPath = (string) null;
      skeletonData.audioPath = this.ReadString(input);
      if (string.IsNullOrEmpty(skeletonData.audioPath))
        skeletonData.audioPath = (string) null;
    }
    int index1 = 0;
    for (int index2 = SkeletonBinary.ReadVarint(input, true); index1 < index2; ++index1)
    {
      string name = this.ReadString(input);
      BoneData parent = index1 == 0 ? (BoneData) null : skeletonData.bones.Items[SkeletonBinary.ReadVarint(input, true)];
      BoneData boneData = new BoneData(index1, name, parent);
      boneData.rotation = this.ReadFloat(input);
      boneData.x = this.ReadFloat(input) * scale;
      boneData.y = this.ReadFloat(input) * scale;
      boneData.scaleX = this.ReadFloat(input);
      boneData.scaleY = this.ReadFloat(input);
      boneData.shearX = this.ReadFloat(input);
      boneData.shearY = this.ReadFloat(input);
      boneData.length = this.ReadFloat(input) * scale;
      boneData.transformMode = SkeletonBinary.TransformModeValues[SkeletonBinary.ReadVarint(input, true)];
      if (nonessential)
        SkeletonBinary.ReadInt(input);
      skeletonData.bones.Add(boneData);
    }
    int index3 = 0;
    for (int index4 = SkeletonBinary.ReadVarint(input, true); index3 < index4; ++index3)
    {
      string name = this.ReadString(input);
      BoneData boneData = skeletonData.bones.Items[SkeletonBinary.ReadVarint(input, true)];
      SlotData slotData = new SlotData(index3, name, boneData);
      int num1 = SkeletonBinary.ReadInt(input);
      slotData.r = (float) (((long) num1 & 4278190080L /*0xFF000000*/) >> 24) / (float) byte.MaxValue;
      slotData.g = (float) ((num1 & 16711680 /*0xFF0000*/) >> 16 /*0x10*/) / (float) byte.MaxValue;
      slotData.b = (float) ((num1 & 65280) >> 8) / (float) byte.MaxValue;
      slotData.a = (float) (num1 & (int) byte.MaxValue) / (float) byte.MaxValue;
      int num2 = SkeletonBinary.ReadInt(input);
      if (num2 != -1)
      {
        slotData.hasSecondColor = true;
        slotData.r2 = (float) ((num2 & 16711680 /*0xFF0000*/) >> 16 /*0x10*/) / (float) byte.MaxValue;
        slotData.g2 = (float) ((num2 & 65280) >> 8) / (float) byte.MaxValue;
        slotData.b2 = (float) (num2 & (int) byte.MaxValue) / (float) byte.MaxValue;
      }
      slotData.attachmentName = this.ReadString(input);
      slotData.blendMode = (BlendMode) SkeletonBinary.ReadVarint(input, true);
      skeletonData.slots.Add(slotData);
    }
    int num3 = 0;
    for (int index5 = SkeletonBinary.ReadVarint(input, true); num3 < index5; ++num3)
    {
      IkConstraintData ikConstraintData = new IkConstraintData(this.ReadString(input));
      ikConstraintData.order = SkeletonBinary.ReadVarint(input, true);
      int num4 = 0;
      for (int index6 = SkeletonBinary.ReadVarint(input, true); num4 < index6; ++num4)
        ikConstraintData.bones.Add(skeletonData.bones.Items[SkeletonBinary.ReadVarint(input, true)]);
      ikConstraintData.target = skeletonData.bones.Items[SkeletonBinary.ReadVarint(input, true)];
      ikConstraintData.mix = this.ReadFloat(input);
      ikConstraintData.bendDirection = (int) SkeletonBinary.ReadSByte(input);
      ikConstraintData.compress = SkeletonBinary.ReadBoolean(input);
      ikConstraintData.stretch = SkeletonBinary.ReadBoolean(input);
      ikConstraintData.uniform = SkeletonBinary.ReadBoolean(input);
      skeletonData.ikConstraints.Add(ikConstraintData);
    }
    int num5 = 0;
    for (int index7 = SkeletonBinary.ReadVarint(input, true); num5 < index7; ++num5)
    {
      TransformConstraintData transformConstraintData = new TransformConstraintData(this.ReadString(input));
      transformConstraintData.order = SkeletonBinary.ReadVarint(input, true);
      int num6 = 0;
      for (int index8 = SkeletonBinary.ReadVarint(input, true); num6 < index8; ++num6)
        transformConstraintData.bones.Add(skeletonData.bones.Items[SkeletonBinary.ReadVarint(input, true)]);
      transformConstraintData.target = skeletonData.bones.Items[SkeletonBinary.ReadVarint(input, true)];
      transformConstraintData.local = SkeletonBinary.ReadBoolean(input);
      transformConstraintData.relative = SkeletonBinary.ReadBoolean(input);
      transformConstraintData.offsetRotation = this.ReadFloat(input);
      transformConstraintData.offsetX = this.ReadFloat(input) * scale;
      transformConstraintData.offsetY = this.ReadFloat(input) * scale;
      transformConstraintData.offsetScaleX = this.ReadFloat(input);
      transformConstraintData.offsetScaleY = this.ReadFloat(input);
      transformConstraintData.offsetShearY = this.ReadFloat(input);
      transformConstraintData.rotateMix = this.ReadFloat(input);
      transformConstraintData.translateMix = this.ReadFloat(input);
      transformConstraintData.scaleMix = this.ReadFloat(input);
      transformConstraintData.shearMix = this.ReadFloat(input);
      skeletonData.transformConstraints.Add(transformConstraintData);
    }
    int num7 = 0;
    for (int index9 = SkeletonBinary.ReadVarint(input, true); num7 < index9; ++num7)
    {
      PathConstraintData pathConstraintData = new PathConstraintData(this.ReadString(input));
      pathConstraintData.order = SkeletonBinary.ReadVarint(input, true);
      int num8 = 0;
      for (int index10 = SkeletonBinary.ReadVarint(input, true); num8 < index10; ++num8)
        pathConstraintData.bones.Add(skeletonData.bones.Items[SkeletonBinary.ReadVarint(input, true)]);
      pathConstraintData.target = skeletonData.slots.Items[SkeletonBinary.ReadVarint(input, true)];
      pathConstraintData.positionMode = (PositionMode) Enum.GetValues(typeof (PositionMode)).GetValue(SkeletonBinary.ReadVarint(input, true));
      pathConstraintData.spacingMode = (SpacingMode) Enum.GetValues(typeof (SpacingMode)).GetValue(SkeletonBinary.ReadVarint(input, true));
      pathConstraintData.rotateMode = (RotateMode) Enum.GetValues(typeof (RotateMode)).GetValue(SkeletonBinary.ReadVarint(input, true));
      pathConstraintData.offsetRotation = this.ReadFloat(input);
      pathConstraintData.position = this.ReadFloat(input);
      if (pathConstraintData.positionMode == PositionMode.Fixed)
        pathConstraintData.position *= scale;
      pathConstraintData.spacing = this.ReadFloat(input);
      if (pathConstraintData.spacingMode == SpacingMode.Length || pathConstraintData.spacingMode == SpacingMode.Fixed)
        pathConstraintData.spacing *= scale;
      pathConstraintData.rotateMix = this.ReadFloat(input);
      pathConstraintData.translateMix = this.ReadFloat(input);
      skeletonData.pathConstraints.Add(pathConstraintData);
    }
    Skin skin = this.ReadSkin(input, skeletonData, "default", nonessential);
    if (skin != null)
    {
      skeletonData.defaultSkin = skin;
      skeletonData.skins.Add(skin);
    }
    int num9 = 0;
    for (int index11 = SkeletonBinary.ReadVarint(input, true); num9 < index11; ++num9)
      skeletonData.skins.Add(this.ReadSkin(input, skeletonData, this.ReadString(input), nonessential));
    int index12 = 0;
    for (int count = this.linkedMeshes.Count; index12 < count; ++index12)
    {
      SkeletonJson.LinkedMesh linkedMesh = this.linkedMeshes[index12];
      linkedMesh.mesh.ParentMesh = (MeshAttachment) (((linkedMesh.skin == null ? skeletonData.DefaultSkin : skeletonData.FindSkin(linkedMesh.skin)) ?? throw new Exception("Skin not found: " + linkedMesh.skin)).GetAttachment(linkedMesh.slotIndex, linkedMesh.parent) ?? throw new Exception("Parent mesh not found: " + linkedMesh.parent));
      linkedMesh.mesh.UpdateUVs();
    }
    this.linkedMeshes.Clear();
    int num10 = 0;
    for (int index13 = SkeletonBinary.ReadVarint(input, true); num10 < index13; ++num10)
    {
      EventData eventData = new EventData(this.ReadString(input));
      eventData.Int = SkeletonBinary.ReadVarint(input, false);
      eventData.Float = this.ReadFloat(input);
      eventData.String = this.ReadString(input);
      eventData.AudioPath = this.ReadString(input);
      if (eventData.AudioPath != null)
      {
        eventData.Volume = this.ReadFloat(input);
        eventData.Balance = this.ReadFloat(input);
      }
      skeletonData.events.Add(eventData);
    }
    int num11 = 0;
    for (int index14 = SkeletonBinary.ReadVarint(input, true); num11 < index14; ++num11)
      this.ReadAnimation(this.ReadString(input), input, skeletonData);
    skeletonData.bones.TrimExcess();
    skeletonData.slots.TrimExcess();
    skeletonData.skins.TrimExcess();
    skeletonData.events.TrimExcess();
    skeletonData.animations.TrimExcess();
    skeletonData.ikConstraints.TrimExcess();
    skeletonData.pathConstraints.TrimExcess();
    return skeletonData;
  }

  private Skin ReadSkin(
    Stream input,
    SkeletonData skeletonData,
    string skinName,
    bool nonessential)
  {
    int num1 = SkeletonBinary.ReadVarint(input, true);
    if (num1 == 0)
      return (Skin) null;
    Skin skin = new Skin(skinName);
    for (int index1 = 0; index1 < num1; ++index1)
    {
      int slotIndex = SkeletonBinary.ReadVarint(input, true);
      int num2 = 0;
      for (int index2 = SkeletonBinary.ReadVarint(input, true); num2 < index2; ++num2)
      {
        string str = this.ReadString(input);
        Attachment attachment = this.ReadAttachment(input, skeletonData, skin, slotIndex, str, nonessential);
        if (attachment != null)
          skin.AddAttachment(slotIndex, str, attachment);
      }
    }
    return skin;
  }

  private Attachment ReadAttachment(
    Stream input,
    SkeletonData skeletonData,
    Skin skin,
    int slotIndex,
    string attachmentName,
    bool nonessential)
  {
    float scale = this.Scale;
    string name = this.ReadString(input) ?? attachmentName;
    switch (input.ReadByte())
    {
      case 0:
        string path1 = this.ReadString(input);
        float num1 = this.ReadFloat(input);
        float num2 = this.ReadFloat(input);
        float num3 = this.ReadFloat(input);
        float num4 = this.ReadFloat(input);
        float num5 = this.ReadFloat(input);
        float num6 = this.ReadFloat(input);
        float num7 = this.ReadFloat(input);
        int num8 = SkeletonBinary.ReadInt(input);
        if (path1 == null)
          path1 = name;
        RegionAttachment regionAttachment = this.attachmentLoader.NewRegionAttachment(skin, name, path1);
        if (regionAttachment == null)
          return (Attachment) null;
        regionAttachment.Path = path1;
        regionAttachment.x = num2 * scale;
        regionAttachment.y = num3 * scale;
        regionAttachment.scaleX = num4;
        regionAttachment.scaleY = num5;
        regionAttachment.rotation = num1;
        regionAttachment.width = num6 * scale;
        regionAttachment.height = num7 * scale;
        regionAttachment.r = (float) (((long) num8 & 4278190080L /*0xFF000000*/) >> 24) / (float) byte.MaxValue;
        regionAttachment.g = (float) ((num8 & 16711680 /*0xFF0000*/) >> 16 /*0x10*/) / (float) byte.MaxValue;
        regionAttachment.b = (float) ((num8 & 65280) >> 8) / (float) byte.MaxValue;
        regionAttachment.a = (float) (num8 & (int) byte.MaxValue) / (float) byte.MaxValue;
        regionAttachment.UpdateOffset();
        return (Attachment) regionAttachment;
      case 1:
        int vertexCount1 = SkeletonBinary.ReadVarint(input, true);
        SkeletonBinary.Vertices vertices1 = this.ReadVertices(input, vertexCount1);
        if (nonessential)
          SkeletonBinary.ReadInt(input);
        BoundingBoxAttachment boundingBoxAttachment = this.attachmentLoader.NewBoundingBoxAttachment(skin, name);
        if (boundingBoxAttachment == null)
          return (Attachment) null;
        boundingBoxAttachment.worldVerticesLength = vertexCount1 << 1;
        boundingBoxAttachment.vertices = vertices1.vertices;
        boundingBoxAttachment.bones = vertices1.bones;
        return (Attachment) boundingBoxAttachment;
      case 2:
        string path2 = this.ReadString(input);
        int num9 = SkeletonBinary.ReadInt(input);
        int vertexCount2 = SkeletonBinary.ReadVarint(input, true);
        float[] numArray1 = this.ReadFloatArray(input, vertexCount2 << 1, 1f);
        int[] numArray2 = this.ReadShortArray(input);
        SkeletonBinary.Vertices vertices2 = this.ReadVertices(input, vertexCount2);
        int num10 = SkeletonBinary.ReadVarint(input, true);
        int[] numArray3 = (int[]) null;
        float num11 = 0.0f;
        float num12 = 0.0f;
        if (nonessential)
        {
          numArray3 = this.ReadShortArray(input);
          num11 = this.ReadFloat(input);
          num12 = this.ReadFloat(input);
        }
        if (path2 == null)
          path2 = name;
        MeshAttachment meshAttachment = this.attachmentLoader.NewMeshAttachment(skin, name, path2);
        if (meshAttachment == null)
          return (Attachment) null;
        meshAttachment.Path = path2;
        meshAttachment.r = (float) (((long) num9 & 4278190080L /*0xFF000000*/) >> 24) / (float) byte.MaxValue;
        meshAttachment.g = (float) ((num9 & 16711680 /*0xFF0000*/) >> 16 /*0x10*/) / (float) byte.MaxValue;
        meshAttachment.b = (float) ((num9 & 65280) >> 8) / (float) byte.MaxValue;
        meshAttachment.a = (float) (num9 & (int) byte.MaxValue) / (float) byte.MaxValue;
        meshAttachment.bones = vertices2.bones;
        meshAttachment.vertices = vertices2.vertices;
        meshAttachment.WorldVerticesLength = vertexCount2 << 1;
        meshAttachment.triangles = numArray2;
        meshAttachment.regionUVs = numArray1;
        meshAttachment.UpdateUVs();
        meshAttachment.HullLength = num10 << 1;
        if (nonessential)
        {
          meshAttachment.Edges = numArray3;
          meshAttachment.Width = num11 * scale;
          meshAttachment.Height = num12 * scale;
        }
        return (Attachment) meshAttachment;
      case 3:
        string path3 = this.ReadString(input);
        int num13 = SkeletonBinary.ReadInt(input);
        string skin1 = this.ReadString(input);
        string parent = this.ReadString(input);
        bool flag1 = SkeletonBinary.ReadBoolean(input);
        float num14 = 0.0f;
        float num15 = 0.0f;
        if (nonessential)
        {
          num14 = this.ReadFloat(input);
          num15 = this.ReadFloat(input);
        }
        if (path3 == null)
          path3 = name;
        MeshAttachment mesh = this.attachmentLoader.NewMeshAttachment(skin, name, path3);
        if (mesh == null)
          return (Attachment) null;
        mesh.Path = path3;
        mesh.r = (float) (((long) num13 & 4278190080L /*0xFF000000*/) >> 24) / (float) byte.MaxValue;
        mesh.g = (float) ((num13 & 16711680 /*0xFF0000*/) >> 16 /*0x10*/) / (float) byte.MaxValue;
        mesh.b = (float) ((num13 & 65280) >> 8) / (float) byte.MaxValue;
        mesh.a = (float) (num13 & (int) byte.MaxValue) / (float) byte.MaxValue;
        mesh.inheritDeform = flag1;
        if (nonessential)
        {
          mesh.Width = num14 * scale;
          mesh.Height = num15 * scale;
        }
        this.linkedMeshes.Add(new SkeletonJson.LinkedMesh(mesh, skin1, slotIndex, parent));
        return (Attachment) mesh;
      case 4:
        bool flag2 = SkeletonBinary.ReadBoolean(input);
        bool flag3 = SkeletonBinary.ReadBoolean(input);
        int vertexCount3 = SkeletonBinary.ReadVarint(input, true);
        SkeletonBinary.Vertices vertices3 = this.ReadVertices(input, vertexCount3);
        float[] numArray4 = new float[vertexCount3 / 3];
        int index1 = 0;
        for (int length = numArray4.Length; index1 < length; ++index1)
          numArray4[index1] = this.ReadFloat(input) * scale;
        if (nonessential)
          SkeletonBinary.ReadInt(input);
        PathAttachment pathAttachment = this.attachmentLoader.NewPathAttachment(skin, name);
        if (pathAttachment == null)
          return (Attachment) null;
        pathAttachment.closed = flag2;
        pathAttachment.constantSpeed = flag3;
        pathAttachment.worldVerticesLength = vertexCount3 << 1;
        pathAttachment.vertices = vertices3.vertices;
        pathAttachment.bones = vertices3.bones;
        pathAttachment.lengths = numArray4;
        return (Attachment) pathAttachment;
      case 5:
        float num16 = this.ReadFloat(input);
        float num17 = this.ReadFloat(input);
        float num18 = this.ReadFloat(input);
        if (nonessential)
          SkeletonBinary.ReadInt(input);
        PointAttachment pointAttachment = this.attachmentLoader.NewPointAttachment(skin, name);
        if (pointAttachment == null)
          return (Attachment) null;
        pointAttachment.x = num17 * scale;
        pointAttachment.y = num18 * scale;
        pointAttachment.rotation = num16;
        return (Attachment) pointAttachment;
      case 6:
        int index2 = SkeletonBinary.ReadVarint(input, true);
        int vertexCount4 = SkeletonBinary.ReadVarint(input, true);
        SkeletonBinary.Vertices vertices4 = this.ReadVertices(input, vertexCount4);
        if (nonessential)
          SkeletonBinary.ReadInt(input);
        ClippingAttachment clippingAttachment = this.attachmentLoader.NewClippingAttachment(skin, name);
        if (clippingAttachment == null)
          return (Attachment) null;
        clippingAttachment.EndSlot = skeletonData.slots.Items[index2];
        clippingAttachment.worldVerticesLength = vertexCount4 << 1;
        clippingAttachment.vertices = vertices4.vertices;
        clippingAttachment.bones = vertices4.bones;
        return (Attachment) clippingAttachment;
      default:
        return (Attachment) null;
    }
  }

  private SkeletonBinary.Vertices ReadVertices(Stream input, int vertexCount)
  {
    float scale = this.Scale;
    int n = vertexCount << 1;
    SkeletonBinary.Vertices vertices = new SkeletonBinary.Vertices();
    if (!SkeletonBinary.ReadBoolean(input))
    {
      vertices.vertices = this.ReadFloatArray(input, n, scale);
      return vertices;
    }
    ExposedList<float> exposedList1 = new ExposedList<float>(n * 3 * 3);
    ExposedList<int> exposedList2 = new ExposedList<int>(n * 3);
    for (int index1 = 0; index1 < vertexCount; ++index1)
    {
      int num = SkeletonBinary.ReadVarint(input, true);
      exposedList2.Add(num);
      for (int index2 = 0; index2 < num; ++index2)
      {
        exposedList2.Add(SkeletonBinary.ReadVarint(input, true));
        exposedList1.Add(this.ReadFloat(input) * scale);
        exposedList1.Add(this.ReadFloat(input) * scale);
        exposedList1.Add(this.ReadFloat(input));
      }
    }
    vertices.vertices = exposedList1.ToArray();
    vertices.bones = exposedList2.ToArray();
    return vertices;
  }

  private float[] ReadFloatArray(Stream input, int n, float scale)
  {
    float[] numArray = new float[n];
    if ((double) scale == 1.0)
    {
      for (int index = 0; index < n; ++index)
        numArray[index] = this.ReadFloat(input);
    }
    else
    {
      for (int index = 0; index < n; ++index)
        numArray[index] = this.ReadFloat(input) * scale;
    }
    return numArray;
  }

  private int[] ReadShortArray(Stream input)
  {
    int length = SkeletonBinary.ReadVarint(input, true);
    int[] numArray = new int[length];
    for (int index = 0; index < length; ++index)
      numArray[index] = input.ReadByte() << 8 | input.ReadByte();
    return numArray;
  }

  private void ReadAnimation(string name, Stream input, SkeletonData skeletonData)
  {
    ExposedList<Timeline> timelines = new ExposedList<Timeline>();
    float scale = this.Scale;
    float num1 = 0.0f;
    int num2 = 0;
    for (int index1 = SkeletonBinary.ReadVarint(input, true); num2 < index1; ++num2)
    {
      int num3 = SkeletonBinary.ReadVarint(input, true);
      int num4 = 0;
      for (int index2 = SkeletonBinary.ReadVarint(input, true); num4 < index2; ++num4)
      {
        int num5 = input.ReadByte();
        int frameCount = SkeletonBinary.ReadVarint(input, true);
        switch (num5)
        {
          case 0:
            AttachmentTimeline attachmentTimeline = new AttachmentTimeline(frameCount);
            attachmentTimeline.slotIndex = num3;
            for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
              attachmentTimeline.SetFrame(frameIndex, this.ReadFloat(input), this.ReadString(input));
            timelines.Add((Timeline) attachmentTimeline);
            num1 = Math.Max(num1, attachmentTimeline.frames[frameCount - 1]);
            break;
          case 1:
            ColorTimeline timeline1 = new ColorTimeline(frameCount);
            timeline1.slotIndex = num3;
            for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
            {
              float time = this.ReadFloat(input);
              int num6;
              float r = (float) (((long) (num6 = SkeletonBinary.ReadInt(input)) & 4278190080L /*0xFF000000*/) >> 24) / (float) byte.MaxValue;
              float g = (float) ((num6 & 16711680 /*0xFF0000*/) >> 16 /*0x10*/) / (float) byte.MaxValue;
              float b = (float) ((num6 & 65280) >> 8) / (float) byte.MaxValue;
              float a = (float) (num6 & (int) byte.MaxValue) / (float) byte.MaxValue;
              timeline1.SetFrame(frameIndex, time, r, g, b, a);
              if (frameIndex < frameCount - 1)
                this.ReadCurve(input, frameIndex, (CurveTimeline) timeline1);
            }
            timelines.Add((Timeline) timeline1);
            num1 = Math.Max(num1, timeline1.frames[(timeline1.FrameCount - 1) * 5]);
            break;
          case 2:
            TwoColorTimeline timeline2 = new TwoColorTimeline(frameCount);
            timeline2.slotIndex = num3;
            for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
            {
              float time = this.ReadFloat(input);
              int num7;
              float r = (float) (((long) (num7 = SkeletonBinary.ReadInt(input)) & 4278190080L /*0xFF000000*/) >> 24) / (float) byte.MaxValue;
              float g = (float) ((num7 & 16711680 /*0xFF0000*/) >> 16 /*0x10*/) / (float) byte.MaxValue;
              float b = (float) ((num7 & 65280) >> 8) / (float) byte.MaxValue;
              float a = (float) (num7 & (int) byte.MaxValue) / (float) byte.MaxValue;
              int num8 = SkeletonBinary.ReadInt(input);
              float r2 = (float) ((num8 & 16711680 /*0xFF0000*/) >> 16 /*0x10*/) / (float) byte.MaxValue;
              float g2 = (float) ((num8 & 65280) >> 8) / (float) byte.MaxValue;
              float b2 = (float) (num8 & (int) byte.MaxValue) / (float) byte.MaxValue;
              timeline2.SetFrame(frameIndex, time, r, g, b, a, r2, g2, b2);
              if (frameIndex < frameCount - 1)
                this.ReadCurve(input, frameIndex, (CurveTimeline) timeline2);
            }
            timelines.Add((Timeline) timeline2);
            num1 = Math.Max(num1, timeline2.frames[(timeline2.FrameCount - 1) * 8]);
            break;
        }
      }
    }
    int num9 = 0;
    for (int index3 = SkeletonBinary.ReadVarint(input, true); num9 < index3; ++num9)
    {
      int num10 = SkeletonBinary.ReadVarint(input, true);
      int num11 = 0;
      for (int index4 = SkeletonBinary.ReadVarint(input, true); num11 < index4; ++num11)
      {
        int num12 = input.ReadByte();
        int frameCount = SkeletonBinary.ReadVarint(input, true);
        switch (num12)
        {
          case 0:
            RotateTimeline timeline3 = new RotateTimeline(frameCount);
            timeline3.boneIndex = num10;
            for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
            {
              timeline3.SetFrame(frameIndex, this.ReadFloat(input), this.ReadFloat(input));
              if (frameIndex < frameCount - 1)
                this.ReadCurve(input, frameIndex, (CurveTimeline) timeline3);
            }
            timelines.Add((Timeline) timeline3);
            num1 = Math.Max(num1, timeline3.frames[(frameCount - 1) * 2]);
            break;
          case 1:
          case 2:
          case 3:
            float num13 = 1f;
            TranslateTimeline timeline4;
            if (num12 == 2)
              timeline4 = (TranslateTimeline) new ScaleTimeline(frameCount);
            else if (num12 == 3)
            {
              timeline4 = (TranslateTimeline) new ShearTimeline(frameCount);
            }
            else
            {
              timeline4 = new TranslateTimeline(frameCount);
              num13 = scale;
            }
            timeline4.boneIndex = num10;
            for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
            {
              timeline4.SetFrame(frameIndex, this.ReadFloat(input), this.ReadFloat(input) * num13, this.ReadFloat(input) * num13);
              if (frameIndex < frameCount - 1)
                this.ReadCurve(input, frameIndex, (CurveTimeline) timeline4);
            }
            timelines.Add((Timeline) timeline4);
            num1 = Math.Max(num1, timeline4.frames[(frameCount - 1) * 3]);
            break;
        }
      }
    }
    int num14 = 0;
    for (int index = SkeletonBinary.ReadVarint(input, true); num14 < index; ++num14)
    {
      int num15 = SkeletonBinary.ReadVarint(input, true);
      int frameCount = SkeletonBinary.ReadVarint(input, true);
      IkConstraintTimeline timeline = new IkConstraintTimeline(frameCount)
      {
        ikConstraintIndex = num15
      };
      for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
      {
        timeline.SetFrame(frameIndex, this.ReadFloat(input), this.ReadFloat(input), (int) SkeletonBinary.ReadSByte(input), SkeletonBinary.ReadBoolean(input), SkeletonBinary.ReadBoolean(input));
        if (frameIndex < frameCount - 1)
          this.ReadCurve(input, frameIndex, (CurveTimeline) timeline);
      }
      timelines.Add((Timeline) timeline);
      num1 = Math.Max(num1, timeline.frames[(frameCount - 1) * 5]);
    }
    int num16 = 0;
    for (int index = SkeletonBinary.ReadVarint(input, true); num16 < index; ++num16)
    {
      int num17 = SkeletonBinary.ReadVarint(input, true);
      int frameCount = SkeletonBinary.ReadVarint(input, true);
      TransformConstraintTimeline timeline = new TransformConstraintTimeline(frameCount);
      timeline.transformConstraintIndex = num17;
      for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
      {
        timeline.SetFrame(frameIndex, this.ReadFloat(input), this.ReadFloat(input), this.ReadFloat(input), this.ReadFloat(input), this.ReadFloat(input));
        if (frameIndex < frameCount - 1)
          this.ReadCurve(input, frameIndex, (CurveTimeline) timeline);
      }
      timelines.Add((Timeline) timeline);
      num1 = Math.Max(num1, timeline.frames[(frameCount - 1) * 5]);
    }
    int num18 = 0;
    for (int index5 = SkeletonBinary.ReadVarint(input, true); num18 < index5; ++num18)
    {
      int index6 = SkeletonBinary.ReadVarint(input, true);
      PathConstraintData pathConstraintData = skeletonData.pathConstraints.Items[index6];
      int num19 = 0;
      for (int index7 = SkeletonBinary.ReadVarint(input, true); num19 < index7; ++num19)
      {
        int num20 = (int) SkeletonBinary.ReadSByte(input);
        int frameCount = SkeletonBinary.ReadVarint(input, true);
        switch (num20)
        {
          case 0:
          case 1:
            float num21 = 1f;
            PathConstraintPositionTimeline timeline5;
            if (num20 == 1)
            {
              timeline5 = (PathConstraintPositionTimeline) new PathConstraintSpacingTimeline(frameCount);
              if (pathConstraintData.spacingMode == SpacingMode.Length || pathConstraintData.spacingMode == SpacingMode.Fixed)
                num21 = scale;
            }
            else
            {
              timeline5 = new PathConstraintPositionTimeline(frameCount);
              if (pathConstraintData.positionMode == PositionMode.Fixed)
                num21 = scale;
            }
            timeline5.pathConstraintIndex = index6;
            for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
            {
              timeline5.SetFrame(frameIndex, this.ReadFloat(input), this.ReadFloat(input) * num21);
              if (frameIndex < frameCount - 1)
                this.ReadCurve(input, frameIndex, (CurveTimeline) timeline5);
            }
            timelines.Add((Timeline) timeline5);
            num1 = Math.Max(num1, timeline5.frames[(frameCount - 1) * 2]);
            break;
          case 2:
            PathConstraintMixTimeline timeline6 = new PathConstraintMixTimeline(frameCount);
            timeline6.pathConstraintIndex = index6;
            for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
            {
              timeline6.SetFrame(frameIndex, this.ReadFloat(input), this.ReadFloat(input), this.ReadFloat(input));
              if (frameIndex < frameCount - 1)
                this.ReadCurve(input, frameIndex, (CurveTimeline) timeline6);
            }
            timelines.Add((Timeline) timeline6);
            num1 = Math.Max(num1, timeline6.frames[(frameCount - 1) * 3]);
            break;
        }
      }
    }
    int num22 = 0;
    for (int index8 = SkeletonBinary.ReadVarint(input, true); num22 < index8; ++num22)
    {
      Skin skin = skeletonData.skins.Items[SkeletonBinary.ReadVarint(input, true)];
      int num23 = 0;
      for (int index9 = SkeletonBinary.ReadVarint(input, true); num23 < index9; ++num23)
      {
        int slotIndex = SkeletonBinary.ReadVarint(input, true);
        int num24 = 0;
        for (int index10 = SkeletonBinary.ReadVarint(input, true); num24 < index10; ++num24)
        {
          VertexAttachment attachment = (VertexAttachment) skin.GetAttachment(slotIndex, this.ReadString(input));
          bool flag = attachment.bones != null;
          float[] vertices1 = attachment.vertices;
          int length1 = flag ? vertices1.Length / 3 * 2 : vertices1.Length;
          int frameCount = SkeletonBinary.ReadVarint(input, true);
          DeformTimeline timeline = new DeformTimeline(frameCount);
          timeline.slotIndex = slotIndex;
          timeline.attachment = attachment;
          for (int frameIndex = 0; frameIndex < frameCount; ++frameIndex)
          {
            float time = this.ReadFloat(input);
            int num25 = SkeletonBinary.ReadVarint(input, true);
            float[] vertices2;
            if (num25 == 0)
            {
              vertices2 = flag ? new float[length1] : vertices1;
            }
            else
            {
              vertices2 = new float[length1];
              int num26 = SkeletonBinary.ReadVarint(input, true);
              int num27 = num25 + num26;
              if ((double) scale == 1.0)
              {
                for (int index11 = num26; index11 < num27; ++index11)
                  vertices2[index11] = this.ReadFloat(input);
              }
              else
              {
                for (int index12 = num26; index12 < num27; ++index12)
                  vertices2[index12] = this.ReadFloat(input) * scale;
              }
              if (!flag)
              {
                int index13 = 0;
                for (int length2 = vertices2.Length; index13 < length2; ++index13)
                  vertices2[index13] += vertices1[index13];
              }
            }
            timeline.SetFrame(frameIndex, time, vertices2);
            if (frameIndex < frameCount - 1)
              this.ReadCurve(input, frameIndex, (CurveTimeline) timeline);
          }
          timelines.Add((Timeline) timeline);
          num1 = Math.Max(num1, timeline.frames[frameCount - 1]);
        }
      }
    }
    int frameCount1 = SkeletonBinary.ReadVarint(input, true);
    if (frameCount1 > 0)
    {
      DrawOrderTimeline drawOrderTimeline = new DrawOrderTimeline(frameCount1);
      int count = skeletonData.slots.Count;
      for (int frameIndex = 0; frameIndex < frameCount1; ++frameIndex)
      {
        float time = this.ReadFloat(input);
        int num28 = SkeletonBinary.ReadVarint(input, true);
        int[] drawOrder = new int[count];
        for (int index = count - 1; index >= 0; --index)
          drawOrder[index] = -1;
        int[] numArray = new int[count - num28];
        int num29 = 0;
        int num30 = 0;
        for (int index = 0; index < num28; ++index)
        {
          int num31 = SkeletonBinary.ReadVarint(input, true);
          while (num29 != num31)
            numArray[num30++] = num29++;
          drawOrder[num29 + SkeletonBinary.ReadVarint(input, true)] = num29++;
        }
        while (num29 < count)
          numArray[num30++] = num29++;
        for (int index = count - 1; index >= 0; --index)
        {
          if (drawOrder[index] == -1)
            drawOrder[index] = numArray[--num30];
        }
        drawOrderTimeline.SetFrame(frameIndex, time, drawOrder);
      }
      timelines.Add((Timeline) drawOrderTimeline);
      num1 = Math.Max(num1, drawOrderTimeline.frames[frameCount1 - 1]);
    }
    int frameCount2 = SkeletonBinary.ReadVarint(input, true);
    if (frameCount2 > 0)
    {
      EventTimeline eventTimeline = new EventTimeline(frameCount2);
      for (int frameIndex = 0; frameIndex < frameCount2; ++frameIndex)
      {
        double time = (double) this.ReadFloat(input);
        EventData eventData = skeletonData.events.Items[SkeletonBinary.ReadVarint(input, true)];
        EventData data = eventData;
        Event e = new Event((float) time, data)
        {
          Int = SkeletonBinary.ReadVarint(input, false),
          Float = this.ReadFloat(input),
          String = SkeletonBinary.ReadBoolean(input) ? this.ReadString(input) : eventData.String
        };
        if (e.data.AudioPath != null)
        {
          e.volume = this.ReadFloat(input);
          e.balance = this.ReadFloat(input);
        }
        eventTimeline.SetFrame(frameIndex, e);
      }
      timelines.Add((Timeline) eventTimeline);
      num1 = Math.Max(num1, eventTimeline.frames[frameCount2 - 1]);
    }
    timelines.TrimExcess();
    skeletonData.animations.Add(new Animation(name, timelines, num1));
  }

  private void ReadCurve(Stream input, int frameIndex, CurveTimeline timeline)
  {
    switch (input.ReadByte())
    {
      case 1:
        timeline.SetStepped(frameIndex);
        break;
      case 2:
        timeline.SetCurve(frameIndex, this.ReadFloat(input), this.ReadFloat(input), this.ReadFloat(input), this.ReadFloat(input));
        break;
    }
  }

  private static sbyte ReadSByte(Stream input)
  {
    int num = input.ReadByte();
    return num != -1 ? (sbyte) num : throw new EndOfStreamException();
  }

  private static bool ReadBoolean(Stream input) => input.ReadByte() != 0;

  private float ReadFloat(Stream input)
  {
    this.buffer[3] = (byte) input.ReadByte();
    this.buffer[2] = (byte) input.ReadByte();
    this.buffer[1] = (byte) input.ReadByte();
    this.buffer[0] = (byte) input.ReadByte();
    return BitConverter.ToSingle(this.buffer, 0);
  }

  private static int ReadInt(Stream input)
  {
    return (input.ReadByte() << 24) + (input.ReadByte() << 16 /*0x10*/) + (input.ReadByte() << 8) + input.ReadByte();
  }

  private static int ReadVarint(Stream input, bool optimizePositive)
  {
    int num1 = input.ReadByte();
    int num2 = num1 & (int) sbyte.MaxValue;
    if ((num1 & 128 /*0x80*/) != 0)
    {
      int num3 = input.ReadByte();
      num2 |= (num3 & (int) sbyte.MaxValue) << 7;
      if ((num3 & 128 /*0x80*/) != 0)
      {
        int num4 = input.ReadByte();
        num2 |= (num4 & (int) sbyte.MaxValue) << 14;
        if ((num4 & 128 /*0x80*/) != 0)
        {
          int num5 = input.ReadByte();
          num2 |= (num5 & (int) sbyte.MaxValue) << 21;
          if ((num5 & 128 /*0x80*/) != 0)
            num2 |= (input.ReadByte() & (int) sbyte.MaxValue) << 28;
        }
      }
    }
    return !optimizePositive ? num2 >> 1 ^ -(num2 & 1) : num2;
  }

  private string ReadString(Stream input)
  {
    int num = SkeletonBinary.ReadVarint(input, true);
    switch (num)
    {
      case 0:
        return (string) null;
      case 1:
        return "";
      default:
        int length = num - 1;
        byte[] numArray = this.buffer;
        if (numArray.Length < length)
          numArray = new byte[length];
        SkeletonBinary.ReadFully(input, numArray, 0, length);
        return Encoding.UTF8.GetString(numArray, 0, length);
    }
  }

  private static void ReadFully(Stream input, byte[] buffer, int offset, int length)
  {
    int num;
    for (; length > 0; length -= num)
    {
      num = input.Read(buffer, offset, length);
      if (num <= 0)
        throw new EndOfStreamException();
      offset += num;
    }
  }

  internal class Vertices
  {
    public int[] bones;
    public float[] vertices;
  }
}
