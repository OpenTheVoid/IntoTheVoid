// Decompiled with JetBrains decompiler
// Type: Protos.NodeInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class NodeInfo : 
  IMessage<NodeInfo>,
  IMessage,
  IEquatable<NodeInfo>,
  IDeepCloneable<NodeInfo>
{
  private static readonly MessageParser<NodeInfo> _parser = new MessageParser<NodeInfo>((Func<NodeInfo>) (() => new NodeInfo()));
  private UnknownFieldSet _unknownFields;
  public const int NodeIDFieldNumber = 1;
  private int nodeID_;
  public const int StoryInfosFieldNumber = 2;
  private static readonly MapField<int, bool>.Codec _map_storyInfos_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForBool(16U /*0x10*/, false), 18U);
  private readonly MapField<int, bool> storyInfos_ = new MapField<int, bool>();
  public const int SideInfosFieldNumber = 3;
  private static readonly MapField<int, bool>.Codec _map_sideInfos_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForBool(16U /*0x10*/, false), 26U);
  private readonly MapField<int, bool> sideInfos_ = new MapField<int, bool>();
  public const int NormalInfosFieldNumber = 4;
  private static readonly MapField<int, bool>.Codec _map_normalInfos_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForBool(16U /*0x10*/, false), 34U);
  private readonly MapField<int, bool> normalInfos_ = new MapField<int, bool>();
  public const int HardInfosFieldNumber = 5;
  private static readonly MapField<int, bool>.Codec _map_hardInfos_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForBool(16U /*0x10*/, false), 42U);
  private readonly MapField<int, bool> hardInfos_ = new MapField<int, bool>();
  public const int HiddenFieldNumber = 6;
  private bool hidden_;
  public const int InteractionIDsFieldNumber = 7;
  private static readonly FieldCodec<int> _repeated_interactionIDs_codec = FieldCodec.ForInt32(58U);
  private readonly RepeatedField<int> interactionIDs_ = new RepeatedField<int>();
  public const int NormalUnlockedFieldNumber = 8;
  private bool normalUnlocked_;
  public const int HardUnlockedFieldNumber = 9;
  private bool hardUnlocked_;

  [DebuggerNonUserCode]
  public static MessageParser<NodeInfo> Parser => NodeInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[47];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NodeInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public NodeInfo()
  {
  }

  [DebuggerNonUserCode]
  public NodeInfo(NodeInfo other)
    : this()
  {
    this.nodeID_ = other.nodeID_;
    this.storyInfos_ = other.storyInfos_.Clone();
    this.sideInfos_ = other.sideInfos_.Clone();
    this.normalInfos_ = other.normalInfos_.Clone();
    this.hardInfos_ = other.hardInfos_.Clone();
    this.hidden_ = other.hidden_;
    this.interactionIDs_ = other.interactionIDs_.Clone();
    this.normalUnlocked_ = other.normalUnlocked_;
    this.hardUnlocked_ = other.hardUnlocked_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NodeInfo Clone() => new NodeInfo(this);

  [DebuggerNonUserCode]
  public int NodeID
  {
    get => this.nodeID_;
    set => this.nodeID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, bool> StoryInfos => this.storyInfos_;

  [DebuggerNonUserCode]
  public MapField<int, bool> SideInfos => this.sideInfos_;

  [DebuggerNonUserCode]
  public MapField<int, bool> NormalInfos => this.normalInfos_;

  [DebuggerNonUserCode]
  public MapField<int, bool> HardInfos => this.hardInfos_;

  [DebuggerNonUserCode]
  public bool Hidden
  {
    get => this.hidden_;
    set => this.hidden_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> InteractionIDs => this.interactionIDs_;

  [DebuggerNonUserCode]
  public bool NormalUnlocked
  {
    get => this.normalUnlocked_;
    set => this.normalUnlocked_ = value;
  }

  [DebuggerNonUserCode]
  public bool HardUnlocked
  {
    get => this.hardUnlocked_;
    set => this.hardUnlocked_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NodeInfo);

  [DebuggerNonUserCode]
  public bool Equals(NodeInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NodeID == other.NodeID && this.StoryInfos.Equals(other.StoryInfos) && this.SideInfos.Equals(other.SideInfos) && this.NormalInfos.Equals(other.NormalInfos) && this.HardInfos.Equals(other.HardInfos) && this.Hidden == other.Hidden && this.interactionIDs_.Equals(other.interactionIDs_) && this.NormalUnlocked == other.NormalUnlocked && this.HardUnlocked == other.HardUnlocked && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.NodeID != 0)
      num1 ^= this.NodeID.GetHashCode();
    int num2 = num1 ^ this.StoryInfos.GetHashCode() ^ this.SideInfos.GetHashCode() ^ this.NormalInfos.GetHashCode() ^ this.HardInfos.GetHashCode();
    bool flag;
    if (this.Hidden)
    {
      int num3 = num2;
      flag = this.Hidden;
      int hashCode = flag.GetHashCode();
      num2 = num3 ^ hashCode;
    }
    int hashCode1 = num2 ^ this.interactionIDs_.GetHashCode();
    if (this.NormalUnlocked)
    {
      int num4 = hashCode1;
      flag = this.NormalUnlocked;
      int hashCode2 = flag.GetHashCode();
      hashCode1 = num4 ^ hashCode2;
    }
    if (this.HardUnlocked)
    {
      int num5 = hashCode1;
      flag = this.HardUnlocked;
      int hashCode3 = flag.GetHashCode();
      hashCode1 = num5 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NodeID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NodeID);
    }
    this.storyInfos_.WriteTo(output, NodeInfo._map_storyInfos_codec);
    this.sideInfos_.WriteTo(output, NodeInfo._map_sideInfos_codec);
    this.normalInfos_.WriteTo(output, NodeInfo._map_normalInfos_codec);
    this.hardInfos_.WriteTo(output, NodeInfo._map_hardInfos_codec);
    if (this.Hidden)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteBool(this.Hidden);
    }
    this.interactionIDs_.WriteTo(output, NodeInfo._repeated_interactionIDs_codec);
    if (this.NormalUnlocked)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteBool(this.NormalUnlocked);
    }
    if (this.HardUnlocked)
    {
      output.WriteRawTag((byte) 72);
      output.WriteBool(this.HardUnlocked);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num1 = 0;
    if (this.NodeID != 0)
      num1 += 1 + CodedOutputStream.ComputeInt32Size(this.NodeID);
    int num2 = num1 + this.storyInfos_.CalculateSize(NodeInfo._map_storyInfos_codec) + this.sideInfos_.CalculateSize(NodeInfo._map_sideInfos_codec) + this.normalInfos_.CalculateSize(NodeInfo._map_normalInfos_codec) + this.hardInfos_.CalculateSize(NodeInfo._map_hardInfos_codec);
    if (this.Hidden)
      num2 += 2;
    int size = num2 + this.interactionIDs_.CalculateSize(NodeInfo._repeated_interactionIDs_codec);
    if (this.NormalUnlocked)
      size += 2;
    if (this.HardUnlocked)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NodeInfo other)
  {
    if (other == null)
      return;
    if (other.NodeID != 0)
      this.NodeID = other.NodeID;
    this.storyInfos_.Add((IDictionary<int, bool>) other.storyInfos_);
    this.sideInfos_.Add((IDictionary<int, bool>) other.sideInfos_);
    this.normalInfos_.Add((IDictionary<int, bool>) other.normalInfos_);
    this.hardInfos_.Add((IDictionary<int, bool>) other.hardInfos_);
    if (other.Hidden)
      this.Hidden = other.Hidden;
    this.interactionIDs_.Add((IEnumerable<int>) other.interactionIDs_);
    if (other.NormalUnlocked)
      this.NormalUnlocked = other.NormalUnlocked;
    if (other.HardUnlocked)
      this.HardUnlocked = other.HardUnlocked;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.NodeID = input.ReadInt32();
          continue;
        case 18:
          this.storyInfos_.AddEntriesFrom(input, NodeInfo._map_storyInfos_codec);
          continue;
        case 26:
          this.sideInfos_.AddEntriesFrom(input, NodeInfo._map_sideInfos_codec);
          continue;
        case 34:
          this.normalInfos_.AddEntriesFrom(input, NodeInfo._map_normalInfos_codec);
          continue;
        case 42:
          this.hardInfos_.AddEntriesFrom(input, NodeInfo._map_hardInfos_codec);
          continue;
        case 48 /*0x30*/:
          this.Hidden = input.ReadBool();
          continue;
        case 56:
        case 58:
          this.interactionIDs_.AddEntriesFrom(input, NodeInfo._repeated_interactionIDs_codec);
          continue;
        case 64 /*0x40*/:
          this.NormalUnlocked = input.ReadBool();
          continue;
        case 72:
          this.HardUnlocked = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
