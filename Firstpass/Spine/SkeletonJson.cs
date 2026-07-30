// Decompiled with JetBrains decompiler
// Type: Spine.SkeletonJson
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;

#nullable disable
namespace Spine;

public class SkeletonJson
{
  private AttachmentLoader attachmentLoader;
  private List<SkeletonJson.LinkedMesh> linkedMeshes = new List<SkeletonJson.LinkedMesh>();

  public float Scale { get; set; }

  public SkeletonJson(params Atlas[] atlasArray)
    : this((AttachmentLoader) new AtlasAttachmentLoader(atlasArray))
  {
  }

  public SkeletonJson(AttachmentLoader attachmentLoader)
  {
    this.attachmentLoader = attachmentLoader != null ? attachmentLoader : throw new ArgumentNullException(nameof (attachmentLoader), "attachmentLoader cannot be null.");
    this.Scale = 1f;
  }

  public SkeletonData ReadSkeletonData(string path)
  {
    using (StreamReader reader = new StreamReader((Stream) new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)))
    {
      SkeletonData skeletonData = this.ReadSkeletonData((TextReader) reader);
      skeletonData.name = Path.GetFileNameWithoutExtension(path);
      return skeletonData;
    }
  }

  public SkeletonData ReadSkeletonData(TextReader reader)
  {
    if (reader == null)
      throw new ArgumentNullException(nameof (reader), "reader cannot be null.");
    float scale = this.Scale;
    SkeletonData skeletonData = new SkeletonData();
    if (!(Json.Deserialize(reader) is Dictionary<string, object> dictionary))
      throw new Exception("Invalid JSON.");
    if (dictionary.ContainsKey("skeleton"))
    {
      Dictionary<string, object> map = (Dictionary<string, object>) dictionary["skeleton"];
      skeletonData.hash = (string) map["hash"];
      skeletonData.version = (string) map["spine"];
      skeletonData.width = SkeletonJson.GetFloat(map, "width", 0.0f);
      skeletonData.height = SkeletonJson.GetFloat(map, "height", 0.0f);
      skeletonData.fps = SkeletonJson.GetFloat(map, "fps", 0.0f);
      skeletonData.imagesPath = SkeletonJson.GetString(map, "images", (string) null);
      skeletonData.audioPath = SkeletonJson.GetString(map, "audio", (string) null);
    }
    foreach (Dictionary<string, object> map in (List<object>) dictionary["bones"])
    {
      BoneData parent = (BoneData) null;
      if (map.ContainsKey("parent"))
      {
        parent = skeletonData.FindBone((string) map["parent"]);
        if (parent == null)
          throw new Exception("Parent bone not found: " + map["parent"]?.ToString());
      }
      BoneData boneData = new BoneData(skeletonData.Bones.Count, (string) map["name"], parent);
      boneData.length = SkeletonJson.GetFloat(map, "length", 0.0f) * scale;
      boneData.x = SkeletonJson.GetFloat(map, "x", 0.0f) * scale;
      boneData.y = SkeletonJson.GetFloat(map, "y", 0.0f) * scale;
      boneData.rotation = SkeletonJson.GetFloat(map, "rotation", 0.0f);
      boneData.scaleX = SkeletonJson.GetFloat(map, "scaleX", 1f);
      boneData.scaleY = SkeletonJson.GetFloat(map, "scaleY", 1f);
      boneData.shearX = SkeletonJson.GetFloat(map, "shearX", 0.0f);
      boneData.shearY = SkeletonJson.GetFloat(map, "shearY", 0.0f);
      string str = SkeletonJson.GetString(map, "transform", TransformMode.Normal.ToString());
      boneData.transformMode = (TransformMode) Enum.Parse(typeof (TransformMode), str, true);
      skeletonData.bones.Add(boneData);
    }
    if (dictionary.ContainsKey("slots"))
    {
      foreach (Dictionary<string, object> map in (List<object>) dictionary["slots"])
      {
        string name = (string) map["name"];
        string boneName = (string) map["bone"];
        SlotData slotData = new SlotData(skeletonData.Slots.Count, name, skeletonData.FindBone(boneName) ?? throw new Exception("Slot bone not found: " + boneName));
        if (map.ContainsKey("color"))
        {
          string hexString = (string) map["color"];
          slotData.r = SkeletonJson.ToColor(hexString, 0);
          slotData.g = SkeletonJson.ToColor(hexString, 1);
          slotData.b = SkeletonJson.ToColor(hexString, 2);
          slotData.a = SkeletonJson.ToColor(hexString, 3);
        }
        if (map.ContainsKey("dark"))
        {
          string hexString = (string) map["dark"];
          slotData.r2 = SkeletonJson.ToColor(hexString, 0, 6);
          slotData.g2 = SkeletonJson.ToColor(hexString, 1, 6);
          slotData.b2 = SkeletonJson.ToColor(hexString, 2, 6);
          slotData.hasSecondColor = true;
        }
        slotData.attachmentName = SkeletonJson.GetString(map, "attachment", (string) null);
        slotData.blendMode = !map.ContainsKey("blend") ? BlendMode.Normal : (BlendMode) Enum.Parse(typeof (BlendMode), (string) map["blend"], true);
        skeletonData.slots.Add(slotData);
      }
    }
    if (dictionary.ContainsKey("ik"))
    {
      foreach (Dictionary<string, object> map in (List<object>) dictionary["ik"])
      {
        IkConstraintData ikConstraintData = new IkConstraintData((string) map["name"]);
        ikConstraintData.order = SkeletonJson.GetInt(map, "order", 0);
        foreach (string boneName in (List<object>) map["bones"])
          ikConstraintData.bones.Add(skeletonData.FindBone(boneName) ?? throw new Exception("IK constraint bone not found: " + boneName));
        string boneName1 = (string) map["target"];
        ikConstraintData.target = skeletonData.FindBone(boneName1);
        if (ikConstraintData.target == null)
          throw new Exception("Target bone not found: " + boneName1);
        ikConstraintData.mix = SkeletonJson.GetFloat(map, "mix", 1f);
        ikConstraintData.bendDirection = SkeletonJson.GetBoolean(map, "bendPositive", true) ? 1 : -1;
        ikConstraintData.compress = SkeletonJson.GetBoolean(map, "compress", false);
        ikConstraintData.stretch = SkeletonJson.GetBoolean(map, "stretch", false);
        ikConstraintData.uniform = SkeletonJson.GetBoolean(map, "uniform", false);
        skeletonData.ikConstraints.Add(ikConstraintData);
      }
    }
    if (dictionary.ContainsKey("transform"))
    {
      foreach (Dictionary<string, object> map in (List<object>) dictionary["transform"])
      {
        TransformConstraintData transformConstraintData = new TransformConstraintData((string) map["name"]);
        transformConstraintData.order = SkeletonJson.GetInt(map, "order", 0);
        foreach (string boneName in (List<object>) map["bones"])
          transformConstraintData.bones.Add(skeletonData.FindBone(boneName) ?? throw new Exception("Transform constraint bone not found: " + boneName));
        string boneName2 = (string) map["target"];
        transformConstraintData.target = skeletonData.FindBone(boneName2);
        if (transformConstraintData.target == null)
          throw new Exception("Target bone not found: " + boneName2);
        transformConstraintData.local = SkeletonJson.GetBoolean(map, "local", false);
        transformConstraintData.relative = SkeletonJson.GetBoolean(map, "relative", false);
        transformConstraintData.offsetRotation = SkeletonJson.GetFloat(map, "rotation", 0.0f);
        transformConstraintData.offsetX = SkeletonJson.GetFloat(map, "x", 0.0f) * scale;
        transformConstraintData.offsetY = SkeletonJson.GetFloat(map, "y", 0.0f) * scale;
        transformConstraintData.offsetScaleX = SkeletonJson.GetFloat(map, "scaleX", 0.0f);
        transformConstraintData.offsetScaleY = SkeletonJson.GetFloat(map, "scaleY", 0.0f);
        transformConstraintData.offsetShearY = SkeletonJson.GetFloat(map, "shearY", 0.0f);
        transformConstraintData.rotateMix = SkeletonJson.GetFloat(map, "rotateMix", 1f);
        transformConstraintData.translateMix = SkeletonJson.GetFloat(map, "translateMix", 1f);
        transformConstraintData.scaleMix = SkeletonJson.GetFloat(map, "scaleMix", 1f);
        transformConstraintData.shearMix = SkeletonJson.GetFloat(map, "shearMix", 1f);
        skeletonData.transformConstraints.Add(transformConstraintData);
      }
    }
    if (dictionary.ContainsKey("path"))
    {
      foreach (Dictionary<string, object> map in (List<object>) dictionary["path"])
      {
        PathConstraintData pathConstraintData = new PathConstraintData((string) map["name"]);
        pathConstraintData.order = SkeletonJson.GetInt(map, "order", 0);
        foreach (string boneName in (List<object>) map["bones"])
          pathConstraintData.bones.Add(skeletonData.FindBone(boneName) ?? throw new Exception("Path bone not found: " + boneName));
        string slotName = (string) map["target"];
        pathConstraintData.target = skeletonData.FindSlot(slotName);
        if (pathConstraintData.target == null)
          throw new Exception("Target slot not found: " + slotName);
        pathConstraintData.positionMode = (PositionMode) Enum.Parse(typeof (PositionMode), SkeletonJson.GetString(map, "positionMode", "percent"), true);
        pathConstraintData.spacingMode = (SpacingMode) Enum.Parse(typeof (SpacingMode), SkeletonJson.GetString(map, "spacingMode", "length"), true);
        pathConstraintData.rotateMode = (RotateMode) Enum.Parse(typeof (RotateMode), SkeletonJson.GetString(map, "rotateMode", "tangent"), true);
        pathConstraintData.offsetRotation = SkeletonJson.GetFloat(map, "rotation", 0.0f);
        pathConstraintData.position = SkeletonJson.GetFloat(map, "position", 0.0f);
        if (pathConstraintData.positionMode == PositionMode.Fixed)
          pathConstraintData.position *= scale;
        pathConstraintData.spacing = SkeletonJson.GetFloat(map, "spacing", 0.0f);
        if (pathConstraintData.spacingMode == SpacingMode.Length || pathConstraintData.spacingMode == SpacingMode.Fixed)
          pathConstraintData.spacing *= scale;
        pathConstraintData.rotateMix = SkeletonJson.GetFloat(map, "rotateMix", 1f);
        pathConstraintData.translateMix = SkeletonJson.GetFloat(map, "translateMix", 1f);
        skeletonData.pathConstraints.Add(pathConstraintData);
      }
    }
    if (dictionary.ContainsKey("skins"))
    {
      foreach (KeyValuePair<string, object> keyValuePair1 in (Dictionary<string, object>) dictionary["skins"])
      {
        Skin skin = new Skin(keyValuePair1.Key);
        foreach (KeyValuePair<string, object> keyValuePair2 in (Dictionary<string, object>) keyValuePair1.Value)
        {
          int slotIndex = skeletonData.FindSlotIndex(keyValuePair2.Key);
          foreach (KeyValuePair<string, object> keyValuePair3 in (Dictionary<string, object>) keyValuePair2.Value)
          {
            try
            {
              Attachment attachment = this.ReadAttachment((Dictionary<string, object>) keyValuePair3.Value, skin, slotIndex, keyValuePair3.Key, skeletonData);
              if (attachment != null)
                skin.AddAttachment(slotIndex, keyValuePair3.Key, attachment);
            }
            catch (Exception ex)
            {
              throw new Exception($"Error reading attachment: {keyValuePair3.Key}, skin: {skin?.ToString()}", ex);
            }
          }
        }
        skeletonData.skins.Add(skin);
        if (skin.name == "default")
          skeletonData.defaultSkin = skin;
      }
    }
    int index = 0;
    for (int count = this.linkedMeshes.Count; index < count; ++index)
    {
      SkeletonJson.LinkedMesh linkedMesh = this.linkedMeshes[index];
      linkedMesh.mesh.ParentMesh = (MeshAttachment) (((linkedMesh.skin == null ? skeletonData.defaultSkin : skeletonData.FindSkin(linkedMesh.skin)) ?? throw new Exception("Slot not found: " + linkedMesh.skin)).GetAttachment(linkedMesh.slotIndex, linkedMesh.parent) ?? throw new Exception("Parent mesh not found: " + linkedMesh.parent));
      linkedMesh.mesh.UpdateUVs();
    }
    this.linkedMeshes.Clear();
    if (dictionary.ContainsKey("events"))
    {
      foreach (KeyValuePair<string, object> keyValuePair in (Dictionary<string, object>) dictionary["events"])
      {
        Dictionary<string, object> map = (Dictionary<string, object>) keyValuePair.Value;
        EventData eventData = new EventData(keyValuePair.Key);
        eventData.Int = SkeletonJson.GetInt(map, "int", 0);
        eventData.Float = SkeletonJson.GetFloat(map, "float", 0.0f);
        eventData.String = SkeletonJson.GetString(map, "string", string.Empty);
        eventData.AudioPath = SkeletonJson.GetString(map, "audio", (string) null);
        if (eventData.AudioPath != null)
        {
          eventData.Volume = SkeletonJson.GetFloat(map, "volume", 1f);
          eventData.Balance = SkeletonJson.GetFloat(map, "balance", 0.0f);
        }
        skeletonData.events.Add(eventData);
      }
    }
    if (dictionary.ContainsKey("animations"))
    {
      foreach (KeyValuePair<string, object> keyValuePair in (Dictionary<string, object>) dictionary["animations"])
      {
        try
        {
          this.ReadAnimation((Dictionary<string, object>) keyValuePair.Value, keyValuePair.Key, skeletonData);
        }
        catch (Exception ex)
        {
          throw new Exception("Error reading animation: " + keyValuePair.Key, ex);
        }
      }
    }
    skeletonData.bones.TrimExcess();
    skeletonData.slots.TrimExcess();
    skeletonData.skins.TrimExcess();
    skeletonData.events.TrimExcess();
    skeletonData.animations.TrimExcess();
    skeletonData.ikConstraints.TrimExcess();
    return skeletonData;
  }

  private Attachment ReadAttachment(
    Dictionary<string, object> map,
    Skin skin,
    int slotIndex,
    string name,
    SkeletonData skeletonData)
  {
    float scale = this.Scale;
    name = SkeletonJson.GetString(map, nameof (name), name);
    string str = SkeletonJson.GetString(map, "type", "region");
    if (str == "skinnedmesh")
      str = "weightedmesh";
    if (str == "weightedmesh")
      str = "mesh";
    if (str == "weightedlinkedmesh")
      str = "linkedmesh";
    AttachmentType attachmentType = (AttachmentType) Enum.Parse(typeof (AttachmentType), str, true);
    string path = SkeletonJson.GetString(map, "path", name);
    switch (attachmentType)
    {
      case AttachmentType.Region:
        RegionAttachment regionAttachment = this.attachmentLoader.NewRegionAttachment(skin, name, path);
        if (regionAttachment == null)
          return (Attachment) null;
        regionAttachment.Path = path;
        regionAttachment.x = SkeletonJson.GetFloat(map, "x", 0.0f) * scale;
        regionAttachment.y = SkeletonJson.GetFloat(map, "y", 0.0f) * scale;
        regionAttachment.scaleX = SkeletonJson.GetFloat(map, "scaleX", 1f);
        regionAttachment.scaleY = SkeletonJson.GetFloat(map, "scaleY", 1f);
        regionAttachment.rotation = SkeletonJson.GetFloat(map, "rotation", 0.0f);
        regionAttachment.width = SkeletonJson.GetFloat(map, "width", 32f) * scale;
        regionAttachment.height = SkeletonJson.GetFloat(map, "height", 32f) * scale;
        if (map.ContainsKey("color"))
        {
          string hexString = (string) map["color"];
          regionAttachment.r = SkeletonJson.ToColor(hexString, 0);
          regionAttachment.g = SkeletonJson.ToColor(hexString, 1);
          regionAttachment.b = SkeletonJson.ToColor(hexString, 2);
          regionAttachment.a = SkeletonJson.ToColor(hexString, 3);
        }
        regionAttachment.UpdateOffset();
        return (Attachment) regionAttachment;
      case AttachmentType.Boundingbox:
        BoundingBoxAttachment attachment1 = this.attachmentLoader.NewBoundingBoxAttachment(skin, name);
        if (attachment1 == null)
          return (Attachment) null;
        this.ReadVertices(map, (VertexAttachment) attachment1, SkeletonJson.GetInt(map, "vertexCount", 0) << 1);
        return (Attachment) attachment1;
      case AttachmentType.Mesh:
      case AttachmentType.Linkedmesh:
        MeshAttachment meshAttachment = this.attachmentLoader.NewMeshAttachment(skin, name, path);
        if (meshAttachment == null)
          return (Attachment) null;
        meshAttachment.Path = path;
        if (map.ContainsKey("color"))
        {
          string hexString = (string) map["color"];
          meshAttachment.r = SkeletonJson.ToColor(hexString, 0);
          meshAttachment.g = SkeletonJson.ToColor(hexString, 1);
          meshAttachment.b = SkeletonJson.ToColor(hexString, 2);
          meshAttachment.a = SkeletonJson.ToColor(hexString, 3);
        }
        meshAttachment.Width = SkeletonJson.GetFloat(map, "width", 0.0f) * scale;
        meshAttachment.Height = SkeletonJson.GetFloat(map, "height", 0.0f) * scale;
        string parent = SkeletonJson.GetString(map, "parent", (string) null);
        if (parent != null)
        {
          meshAttachment.InheritDeform = SkeletonJson.GetBoolean(map, "deform", true);
          this.linkedMeshes.Add(new SkeletonJson.LinkedMesh(meshAttachment, SkeletonJson.GetString(map, nameof (skin), (string) null), slotIndex, parent));
          return (Attachment) meshAttachment;
        }
        float[] floatArray = SkeletonJson.GetFloatArray(map, "uvs", 1f);
        this.ReadVertices(map, (VertexAttachment) meshAttachment, floatArray.Length);
        meshAttachment.triangles = SkeletonJson.GetIntArray(map, "triangles");
        meshAttachment.regionUVs = floatArray;
        meshAttachment.UpdateUVs();
        if (map.ContainsKey("hull"))
          meshAttachment.HullLength = SkeletonJson.GetInt(map, "hull", 0) * 2;
        if (map.ContainsKey("edges"))
          meshAttachment.Edges = SkeletonJson.GetIntArray(map, "edges");
        return (Attachment) meshAttachment;
      case AttachmentType.Path:
        PathAttachment attachment2 = this.attachmentLoader.NewPathAttachment(skin, name);
        if (attachment2 == null)
          return (Attachment) null;
        attachment2.closed = SkeletonJson.GetBoolean(map, "closed", false);
        attachment2.constantSpeed = SkeletonJson.GetBoolean(map, "constantSpeed", true);
        int num = SkeletonJson.GetInt(map, "vertexCount", 0);
        this.ReadVertices(map, (VertexAttachment) attachment2, num << 1);
        attachment2.lengths = SkeletonJson.GetFloatArray(map, "lengths", scale);
        return (Attachment) attachment2;
      case AttachmentType.Point:
        PointAttachment pointAttachment = this.attachmentLoader.NewPointAttachment(skin, name);
        if (pointAttachment == null)
          return (Attachment) null;
        pointAttachment.x = SkeletonJson.GetFloat(map, "x", 0.0f) * scale;
        pointAttachment.y = SkeletonJson.GetFloat(map, "y", 0.0f) * scale;
        pointAttachment.rotation = SkeletonJson.GetFloat(map, "rotation", 0.0f);
        return (Attachment) pointAttachment;
      case AttachmentType.Clipping:
        ClippingAttachment attachment3 = this.attachmentLoader.NewClippingAttachment(skin, name);
        if (attachment3 == null)
          return (Attachment) null;
        string slotName = SkeletonJson.GetString(map, "end", (string) null);
        if (slotName != null)
          attachment3.EndSlot = skeletonData.FindSlot(slotName) ?? throw new Exception("Clipping end slot not found: " + slotName);
        this.ReadVertices(map, (VertexAttachment) attachment3, SkeletonJson.GetInt(map, "vertexCount", 0) << 1);
        return (Attachment) attachment3;
      default:
        return (Attachment) null;
    }
  }

  private void ReadVertices(
    Dictionary<string, object> map,
    VertexAttachment attachment,
    int verticesLength)
  {
    attachment.WorldVerticesLength = verticesLength;
    float[] floatArray = SkeletonJson.GetFloatArray(map, "vertices", 1f);
    float scale = this.Scale;
    if (verticesLength == floatArray.Length)
    {
      if ((double) scale != 1.0)
      {
        for (int index = 0; index < floatArray.Length; ++index)
          floatArray[index] *= scale;
      }
      attachment.vertices = floatArray;
    }
    else
    {
      ExposedList<float> exposedList1 = new ExposedList<float>(verticesLength * 3 * 3);
      ExposedList<int> exposedList2 = new ExposedList<int>(verticesLength * 3);
      int index1 = 0;
      int length = floatArray.Length;
      while (index1 < length)
      {
        int num = (int) floatArray[index1++];
        exposedList2.Add(num);
        for (int index2 = index1 + num * 4; index1 < index2; index1 += 4)
        {
          exposedList2.Add((int) floatArray[index1]);
          exposedList1.Add(floatArray[index1 + 1] * this.Scale);
          exposedList1.Add(floatArray[index1 + 2] * this.Scale);
          exposedList1.Add(floatArray[index1 + 3]);
        }
      }
      attachment.bones = exposedList2.ToArray();
      attachment.vertices = exposedList1.ToArray();
    }
  }

  private void ReadAnimation(
    Dictionary<string, object> map,
    string name,
    SkeletonData skeletonData)
  {
    float scale = this.Scale;
    ExposedList<Timeline> timelines = new ExposedList<Timeline>();
    float num1 = 0.0f;
    if (map.ContainsKey("slots"))
    {
      foreach (KeyValuePair<string, object> keyValuePair1 in (Dictionary<string, object>) map["slots"])
      {
        string key1 = keyValuePair1.Key;
        int slotIndex = skeletonData.FindSlotIndex(key1);
        foreach (KeyValuePair<string, object> keyValuePair2 in (Dictionary<string, object>) keyValuePair1.Value)
        {
          List<object> objectList = (List<object>) keyValuePair2.Value;
          string key2 = keyValuePair2.Key;
          switch (key2)
          {
            case "attachment":
              AttachmentTimeline attachmentTimeline = new AttachmentTimeline(objectList.Count);
              attachmentTimeline.slotIndex = slotIndex;
              int num2 = 0;
              foreach (Dictionary<string, object> dictionary in objectList)
              {
                float time = (float) dictionary["time"];
                attachmentTimeline.SetFrame(num2++, time, (string) dictionary[nameof (name)]);
              }
              timelines.Add((Timeline) attachmentTimeline);
              num1 = Math.Max(num1, attachmentTimeline.frames[attachmentTimeline.FrameCount - 1]);
              continue;
            case "color":
              ColorTimeline timeline1 = new ColorTimeline(objectList.Count);
              timeline1.slotIndex = slotIndex;
              int frameIndex1 = 0;
              foreach (Dictionary<string, object> valueMap in objectList)
              {
                float time = (float) valueMap["time"];
                string hexString = (string) valueMap["color"];
                timeline1.SetFrame(frameIndex1, time, SkeletonJson.ToColor(hexString, 0), SkeletonJson.ToColor(hexString, 1), SkeletonJson.ToColor(hexString, 2), SkeletonJson.ToColor(hexString, 3));
                SkeletonJson.ReadCurve(valueMap, (CurveTimeline) timeline1, frameIndex1);
                ++frameIndex1;
              }
              timelines.Add((Timeline) timeline1);
              num1 = Math.Max(num1, timeline1.frames[(timeline1.FrameCount - 1) * 5]);
              continue;
            case "twoColor":
              TwoColorTimeline timeline2 = new TwoColorTimeline(objectList.Count);
              timeline2.slotIndex = slotIndex;
              int frameIndex2 = 0;
              foreach (Dictionary<string, object> valueMap in objectList)
              {
                float time = (float) valueMap["time"];
                string hexString1 = (string) valueMap["light"];
                string hexString2 = (string) valueMap["dark"];
                timeline2.SetFrame(frameIndex2, time, SkeletonJson.ToColor(hexString1, 0), SkeletonJson.ToColor(hexString1, 1), SkeletonJson.ToColor(hexString1, 2), SkeletonJson.ToColor(hexString1, 3), SkeletonJson.ToColor(hexString2, 0, 6), SkeletonJson.ToColor(hexString2, 1, 6), SkeletonJson.ToColor(hexString2, 2, 6));
                SkeletonJson.ReadCurve(valueMap, (CurveTimeline) timeline2, frameIndex2);
                ++frameIndex2;
              }
              timelines.Add((Timeline) timeline2);
              num1 = Math.Max(num1, timeline2.frames[(timeline2.FrameCount - 1) * 8]);
              continue;
            default:
              throw new Exception($"Invalid timeline type for a slot: {key2} ({key1})");
          }
        }
      }
    }
    if (map.ContainsKey("bones"))
    {
      foreach (KeyValuePair<string, object> keyValuePair3 in (Dictionary<string, object>) map["bones"])
      {
        string key3 = keyValuePair3.Key;
        int boneIndex = skeletonData.FindBoneIndex(key3);
        if (boneIndex == -1)
          throw new Exception("Bone not found: " + key3);
        foreach (KeyValuePair<string, object> keyValuePair4 in (Dictionary<string, object>) keyValuePair3.Value)
        {
          List<object> objectList = (List<object>) keyValuePair4.Value;
          string key4 = keyValuePair4.Key;
          switch (key4)
          {
            case "rotate":
              RotateTimeline timeline3 = new RotateTimeline(objectList.Count);
              timeline3.boneIndex = boneIndex;
              int frameIndex3 = 0;
              foreach (Dictionary<string, object> valueMap in objectList)
              {
                timeline3.SetFrame(frameIndex3, (float) valueMap["time"], (float) valueMap["angle"]);
                SkeletonJson.ReadCurve(valueMap, (CurveTimeline) timeline3, frameIndex3);
                ++frameIndex3;
              }
              timelines.Add((Timeline) timeline3);
              num1 = Math.Max(num1, timeline3.frames[(timeline3.FrameCount - 1) * 2]);
              continue;
            case "translate":
            case "scale":
            case "shear":
              float num3 = 1f;
              TranslateTimeline timeline4;
              switch (key4)
              {
                case "scale":
                  timeline4 = (TranslateTimeline) new ScaleTimeline(objectList.Count);
                  break;
                case "shear":
                  timeline4 = (TranslateTimeline) new ShearTimeline(objectList.Count);
                  break;
                default:
                  timeline4 = new TranslateTimeline(objectList.Count);
                  num3 = scale;
                  break;
              }
              timeline4.boneIndex = boneIndex;
              int frameIndex4 = 0;
              foreach (Dictionary<string, object> dictionary in objectList)
              {
                float time = (float) dictionary["time"];
                float num4 = SkeletonJson.GetFloat(dictionary, "x", 0.0f);
                float num5 = SkeletonJson.GetFloat(dictionary, "y", 0.0f);
                timeline4.SetFrame(frameIndex4, time, num4 * num3, num5 * num3);
                SkeletonJson.ReadCurve(dictionary, (CurveTimeline) timeline4, frameIndex4);
                ++frameIndex4;
              }
              timelines.Add((Timeline) timeline4);
              num1 = Math.Max(num1, timeline4.frames[(timeline4.FrameCount - 1) * 3]);
              continue;
            default:
              throw new Exception($"Invalid timeline type for a bone: {key4} ({key3})");
          }
        }
      }
    }
    if (map.ContainsKey("ik"))
    {
      foreach (KeyValuePair<string, object> keyValuePair in (Dictionary<string, object>) map["ik"])
      {
        IkConstraintData ikConstraint = skeletonData.FindIkConstraint(keyValuePair.Key);
        List<object> objectList = (List<object>) keyValuePair.Value;
        IkConstraintTimeline timeline = new IkConstraintTimeline(objectList.Count);
        timeline.ikConstraintIndex = skeletonData.ikConstraints.IndexOf(ikConstraint);
        int frameIndex = 0;
        foreach (Dictionary<string, object> dictionary in objectList)
        {
          timeline.SetFrame(frameIndex, (float) dictionary["time"], SkeletonJson.GetFloat(dictionary, "mix", 1f), SkeletonJson.GetBoolean(dictionary, "bendPositive", true) ? 1 : -1, SkeletonJson.GetBoolean(dictionary, "compress", true), SkeletonJson.GetBoolean(dictionary, "stretch", false));
          SkeletonJson.ReadCurve(dictionary, (CurveTimeline) timeline, frameIndex);
          ++frameIndex;
        }
        timelines.Add((Timeline) timeline);
        num1 = Math.Max(num1, timeline.frames[(timeline.FrameCount - 1) * 5]);
      }
    }
    if (map.ContainsKey("transform"))
    {
      foreach (KeyValuePair<string, object> keyValuePair in (Dictionary<string, object>) map["transform"])
      {
        TransformConstraintData transformConstraint = skeletonData.FindTransformConstraint(keyValuePair.Key);
        List<object> objectList = (List<object>) keyValuePair.Value;
        TransformConstraintTimeline timeline = new TransformConstraintTimeline(objectList.Count);
        timeline.transformConstraintIndex = skeletonData.transformConstraints.IndexOf(transformConstraint);
        int frameIndex = 0;
        foreach (Dictionary<string, object> dictionary in objectList)
        {
          float time = (float) dictionary["time"];
          float rotateMix = SkeletonJson.GetFloat(dictionary, "rotateMix", 1f);
          float translateMix = SkeletonJson.GetFloat(dictionary, "translateMix", 1f);
          float scaleMix = SkeletonJson.GetFloat(dictionary, "scaleMix", 1f);
          float shearMix = SkeletonJson.GetFloat(dictionary, "shearMix", 1f);
          timeline.SetFrame(frameIndex, time, rotateMix, translateMix, scaleMix, shearMix);
          SkeletonJson.ReadCurve(dictionary, (CurveTimeline) timeline, frameIndex);
          ++frameIndex;
        }
        timelines.Add((Timeline) timeline);
        num1 = Math.Max(num1, timeline.frames[(timeline.FrameCount - 1) * 5]);
      }
    }
    if (map.ContainsKey("paths"))
    {
      foreach (KeyValuePair<string, object> keyValuePair5 in (Dictionary<string, object>) map["paths"])
      {
        int pathConstraintIndex = skeletonData.FindPathConstraintIndex(keyValuePair5.Key);
        if (pathConstraintIndex == -1)
          throw new Exception("Path constraint not found: " + keyValuePair5.Key);
        PathConstraintData pathConstraintData = skeletonData.pathConstraints.Items[pathConstraintIndex];
        foreach (KeyValuePair<string, object> keyValuePair6 in (Dictionary<string, object>) keyValuePair5.Value)
        {
          List<object> objectList = (List<object>) keyValuePair6.Value;
          string key = keyValuePair6.Key;
          switch (key)
          {
            case "position":
            case "spacing":
              float num6 = 1f;
              PathConstraintPositionTimeline timeline5;
              if (key == "spacing")
              {
                timeline5 = (PathConstraintPositionTimeline) new PathConstraintSpacingTimeline(objectList.Count);
                if (pathConstraintData.spacingMode == SpacingMode.Length || pathConstraintData.spacingMode == SpacingMode.Fixed)
                  num6 = scale;
              }
              else
              {
                timeline5 = new PathConstraintPositionTimeline(objectList.Count);
                if (pathConstraintData.positionMode == PositionMode.Fixed)
                  num6 = scale;
              }
              timeline5.pathConstraintIndex = pathConstraintIndex;
              int frameIndex5 = 0;
              foreach (Dictionary<string, object> dictionary in objectList)
              {
                timeline5.SetFrame(frameIndex5, (float) dictionary["time"], SkeletonJson.GetFloat(dictionary, key, 0.0f) * num6);
                SkeletonJson.ReadCurve(dictionary, (CurveTimeline) timeline5, frameIndex5);
                ++frameIndex5;
              }
              timelines.Add((Timeline) timeline5);
              num1 = Math.Max(num1, timeline5.frames[(timeline5.FrameCount - 1) * 2]);
              continue;
            case "mix":
              PathConstraintMixTimeline timeline6 = new PathConstraintMixTimeline(objectList.Count);
              timeline6.pathConstraintIndex = pathConstraintIndex;
              int frameIndex6 = 0;
              foreach (Dictionary<string, object> dictionary in objectList)
              {
                timeline6.SetFrame(frameIndex6, (float) dictionary["time"], SkeletonJson.GetFloat(dictionary, "rotateMix", 1f), SkeletonJson.GetFloat(dictionary, "translateMix", 1f));
                SkeletonJson.ReadCurve(dictionary, (CurveTimeline) timeline6, frameIndex6);
                ++frameIndex6;
              }
              timelines.Add((Timeline) timeline6);
              num1 = Math.Max(num1, timeline6.frames[(timeline6.FrameCount - 1) * 3]);
              continue;
            default:
              continue;
          }
        }
      }
    }
    if (map.ContainsKey("deform"))
    {
      foreach (KeyValuePair<string, object> keyValuePair7 in (Dictionary<string, object>) map["deform"])
      {
        Skin skin = skeletonData.FindSkin(keyValuePair7.Key);
        foreach (KeyValuePair<string, object> keyValuePair8 in (Dictionary<string, object>) keyValuePair7.Value)
        {
          int slotIndex = skeletonData.FindSlotIndex(keyValuePair8.Key);
          if (slotIndex == -1)
            throw new Exception("Slot not found: " + keyValuePair8.Key);
          foreach (KeyValuePair<string, object> keyValuePair9 in (Dictionary<string, object>) keyValuePair8.Value)
          {
            List<object> objectList = (List<object>) keyValuePair9.Value;
            VertexAttachment attachment = (VertexAttachment) skin.GetAttachment(slotIndex, keyValuePair9.Key);
            if (attachment == null)
              throw new Exception("Deform attachment not found: " + keyValuePair9.Key);
            bool flag = attachment.bones != null;
            float[] vertices = attachment.vertices;
            int length = flag ? vertices.Length / 3 * 2 : vertices.Length;
            DeformTimeline timeline = new DeformTimeline(objectList.Count);
            timeline.slotIndex = slotIndex;
            timeline.attachment = attachment;
            int frameIndex = 0;
            foreach (Dictionary<string, object> dictionary in objectList)
            {
              float[] numArray;
              if (!dictionary.ContainsKey("vertices"))
              {
                numArray = flag ? new float[length] : vertices;
              }
              else
              {
                numArray = new float[length];
                int destinationIndex = SkeletonJson.GetInt(dictionary, "offset", 0);
                float[] floatArray = SkeletonJson.GetFloatArray(dictionary, "vertices", 1f);
                Array.Copy((Array) floatArray, 0, (Array) numArray, destinationIndex, floatArray.Length);
                if ((double) scale != 1.0)
                {
                  int index1 = destinationIndex;
                  for (int index2 = index1 + floatArray.Length; index1 < index2; ++index1)
                    numArray[index1] *= scale;
                }
                if (!flag)
                {
                  for (int index = 0; index < length; ++index)
                    numArray[index] += vertices[index];
                }
              }
              timeline.SetFrame(frameIndex, (float) dictionary["time"], numArray);
              SkeletonJson.ReadCurve(dictionary, (CurveTimeline) timeline, frameIndex);
              ++frameIndex;
            }
            timelines.Add((Timeline) timeline);
            num1 = Math.Max(num1, timeline.frames[timeline.FrameCount - 1]);
          }
        }
      }
    }
    if (map.ContainsKey("drawOrder") || map.ContainsKey("draworder"))
    {
      List<object> objectList1 = (List<object>) map[map.ContainsKey("drawOrder") ? "drawOrder" : "draworder"];
      DrawOrderTimeline drawOrderTimeline = new DrawOrderTimeline(objectList1.Count);
      int count = skeletonData.slots.Count;
      int num7 = 0;
      foreach (Dictionary<string, object> dictionary1 in objectList1)
      {
        int[] drawOrder = (int[]) null;
        if (dictionary1.ContainsKey("offsets"))
        {
          drawOrder = new int[count];
          for (int index = count - 1; index >= 0; --index)
            drawOrder[index] = -1;
          List<object> objectList2 = (List<object>) dictionary1["offsets"];
          int[] numArray = new int[count - objectList2.Count];
          int num8 = 0;
          int num9 = 0;
          foreach (Dictionary<string, object> dictionary2 in objectList2)
          {
            int slotIndex = skeletonData.FindSlotIndex((string) dictionary2["slot"]);
            if (slotIndex == -1)
              throw new Exception("Slot not found: " + dictionary2["slot"]?.ToString());
            while (num8 != slotIndex)
              numArray[num9++] = num8++;
            int index = num8 + (int) (float) dictionary2["offset"];
            drawOrder[index] = num8++;
          }
          while (num8 < count)
            numArray[num9++] = num8++;
          for (int index = count - 1; index >= 0; --index)
          {
            if (drawOrder[index] == -1)
              drawOrder[index] = numArray[--num9];
          }
        }
        drawOrderTimeline.SetFrame(num7++, (float) dictionary1["time"], drawOrder);
      }
      timelines.Add((Timeline) drawOrderTimeline);
      num1 = Math.Max(num1, drawOrderTimeline.frames[drawOrderTimeline.FrameCount - 1]);
    }
    if (map.ContainsKey("events"))
    {
      List<object> objectList = (List<object>) map["events"];
      EventTimeline eventTimeline = new EventTimeline(objectList.Count);
      int num10 = 0;
      foreach (Dictionary<string, object> map1 in objectList)
      {
        EventData data = skeletonData.FindEvent((string) map1[nameof (name)]);
        if (data == null)
          throw new Exception("Event not found: " + map1[nameof (name)]?.ToString());
        Event e = new Event((float) map1["time"], data)
        {
          intValue = SkeletonJson.GetInt(map1, "int", data.Int),
          floatValue = SkeletonJson.GetFloat(map1, "float", data.Float),
          stringValue = SkeletonJson.GetString(map1, "string", data.String)
        };
        if (e.data.AudioPath != null)
        {
          e.volume = SkeletonJson.GetFloat(map1, "volume", data.Volume);
          e.balance = SkeletonJson.GetFloat(map1, "balance", data.Balance);
        }
        eventTimeline.SetFrame(num10++, e);
      }
      timelines.Add((Timeline) eventTimeline);
      num1 = Math.Max(num1, eventTimeline.frames[eventTimeline.FrameCount - 1]);
    }
    timelines.TrimExcess();
    skeletonData.animations.Add(new Animation(name, timelines, num1));
  }

  private static void ReadCurve(
    Dictionary<string, object> valueMap,
    CurveTimeline timeline,
    int frameIndex)
  {
    if (!valueMap.ContainsKey("curve"))
      return;
    object obj = valueMap["curve"];
    if (obj.Equals((object) "stepped"))
    {
      timeline.SetStepped(frameIndex);
    }
    else
    {
      if (!(obj is List<object> objectList))
        return;
      timeline.SetCurve(frameIndex, (float) objectList[0], (float) objectList[1], (float) objectList[2], (float) objectList[3]);
    }
  }

  private static float[] GetFloatArray(Dictionary<string, object> map, string name, float scale)
  {
    List<object> objectList = (List<object>) map[name];
    float[] floatArray = new float[objectList.Count];
    if ((double) scale == 1.0)
    {
      int index = 0;
      for (int count = objectList.Count; index < count; ++index)
        floatArray[index] = (float) objectList[index];
    }
    else
    {
      int index = 0;
      for (int count = objectList.Count; index < count; ++index)
        floatArray[index] = (float) objectList[index] * scale;
    }
    return floatArray;
  }

  private static int[] GetIntArray(Dictionary<string, object> map, string name)
  {
    List<object> objectList = (List<object>) map[name];
    int[] intArray = new int[objectList.Count];
    int index = 0;
    for (int count = objectList.Count; index < count; ++index)
      intArray[index] = (int) (float) objectList[index];
    return intArray;
  }

  private static float GetFloat(Dictionary<string, object> map, string name, float defaultValue)
  {
    return !map.ContainsKey(name) ? defaultValue : (float) map[name];
  }

  private static int GetInt(Dictionary<string, object> map, string name, int defaultValue)
  {
    return !map.ContainsKey(name) ? defaultValue : (int) (float) map[name];
  }

  private static bool GetBoolean(Dictionary<string, object> map, string name, bool defaultValue)
  {
    return !map.ContainsKey(name) ? defaultValue : (bool) map[name];
  }

  private static string GetString(Dictionary<string, object> map, string name, string defaultValue)
  {
    return !map.ContainsKey(name) ? defaultValue : (string) map[name];
  }

  private static float ToColor(string hexString, int colorIndex, int expectedLength = 8)
  {
    if (hexString.Length != expectedLength)
      throw new ArgumentException($"Color hexidecimal length must be {expectedLength.ToString()}, recieved: {hexString}", nameof (hexString));
    return (float) Convert.ToInt32(hexString.Substring(colorIndex * 2, 2), 16 /*0x10*/) / (float) byte.MaxValue;
  }

  internal class LinkedMesh
  {
    internal string parent;
    internal string skin;
    internal int slotIndex;
    internal MeshAttachment mesh;

    public LinkedMesh(MeshAttachment mesh, string skin, int slotIndex, string parent)
    {
      this.mesh = mesh;
      this.skin = skin;
      this.slotIndex = slotIndex;
      this.parent = parent;
    }
  }
}
