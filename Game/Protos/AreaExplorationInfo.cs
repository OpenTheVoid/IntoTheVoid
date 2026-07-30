// Decompiled with JetBrains decompiler
// Type: Protos.AreaExplorationInfo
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

public sealed class AreaExplorationInfo : 
  IMessage<AreaExplorationInfo>,
  IMessage,
  IEquatable<AreaExplorationInfo>,
  IDeepCloneable<AreaExplorationInfo>
{
  private static readonly MessageParser<AreaExplorationInfo> _parser = new MessageParser<AreaExplorationInfo>((Func<AreaExplorationInfo>) (() => new AreaExplorationInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ExplorationAreaIDFieldNumber = 1;
  private int explorationAreaID_;
  public const int StateFieldNumber = 2;
  private RewardStateType state_;
  public const int ExplorationTaskInfoFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_explorationTaskInfo_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> explorationTaskInfo_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<AreaExplorationInfo> Parser => AreaExplorationInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ExplorationReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AreaExplorationInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public AreaExplorationInfo()
  {
  }

  [DebuggerNonUserCode]
  public AreaExplorationInfo(AreaExplorationInfo other)
    : this()
  {
    this.explorationAreaID_ = other.explorationAreaID_;
    this.state_ = other.state_;
    this.explorationTaskInfo_ = other.explorationTaskInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AreaExplorationInfo Clone() => new AreaExplorationInfo(this);

  [DebuggerNonUserCode]
  public int ExplorationAreaID
  {
    get => this.explorationAreaID_;
    set => this.explorationAreaID_ = value;
  }

  [DebuggerNonUserCode]
  public RewardStateType State
  {
    get => this.state_;
    set => this.state_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> ExplorationTaskInfo => this.explorationTaskInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AreaExplorationInfo);

  [DebuggerNonUserCode]
  public bool Equals(AreaExplorationInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ExplorationAreaID == other.ExplorationAreaID && this.State == other.State && this.ExplorationTaskInfo.Equals(other.ExplorationTaskInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.ExplorationAreaID != 0)
      num ^= this.ExplorationAreaID.GetHashCode();
    if (this.State != RewardStateType.QuestStateInvalid)
      num ^= this.State.GetHashCode();
    int hashCode = num ^ this.ExplorationTaskInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ExplorationAreaID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ExplorationAreaID);
    }
    if (this.State != RewardStateType.QuestStateInvalid)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.State);
    }
    this.explorationTaskInfo_.WriteTo(output, AreaExplorationInfo._map_explorationTaskInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.ExplorationAreaID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ExplorationAreaID);
    if (this.State != RewardStateType.QuestStateInvalid)
      num += 1 + CodedOutputStream.ComputeEnumSize((int) this.State);
    int size = num + this.explorationTaskInfo_.CalculateSize(AreaExplorationInfo._map_explorationTaskInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AreaExplorationInfo other)
  {
    if (other == null)
      return;
    if (other.ExplorationAreaID != 0)
      this.ExplorationAreaID = other.ExplorationAreaID;
    if (other.State != RewardStateType.QuestStateInvalid)
      this.State = other.State;
    this.explorationTaskInfo_.Add((IDictionary<int, int>) other.explorationTaskInfo_);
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
          this.ExplorationAreaID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.State = (RewardStateType) input.ReadEnum();
          continue;
        case 26:
          this.explorationTaskInfo_.AddEntriesFrom(input, AreaExplorationInfo._map_explorationTaskInfo_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
