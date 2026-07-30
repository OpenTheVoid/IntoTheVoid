// Decompiled with JetBrains decompiler
// Type: Protos.GetMilestoneRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetMilestoneRewardRequest : 
  IMessage<GetMilestoneRewardRequest>,
  IMessage,
  IEquatable<GetMilestoneRewardRequest>,
  IDeepCloneable<GetMilestoneRewardRequest>
{
  private static readonly MessageParser<GetMilestoneRewardRequest> _parser = new MessageParser<GetMilestoneRewardRequest>((Func<GetMilestoneRewardRequest>) (() => new GetMilestoneRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int EventIDFieldNumber = 1;
  private int eventID_;
  public const int PositionFieldNumber = 2;
  private int position_;
  public const int MileTypeFieldNumber = 3;
  private int mileType_;

  [DebuggerNonUserCode]
  public static MessageParser<GetMilestoneRewardRequest> Parser
  {
    get => GetMilestoneRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => EventReflection.Descriptor.MessageTypes[80 /*0x50*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetMilestoneRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetMilestoneRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetMilestoneRewardRequest(GetMilestoneRewardRequest other)
    : this()
  {
    this.eventID_ = other.eventID_;
    this.position_ = other.position_;
    this.mileType_ = other.mileType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetMilestoneRewardRequest Clone() => new GetMilestoneRewardRequest(this);

  [DebuggerNonUserCode]
  public int EventID
  {
    get => this.eventID_;
    set => this.eventID_ = value;
  }

  [DebuggerNonUserCode]
  public int Position
  {
    get => this.position_;
    set => this.position_ = value;
  }

  [DebuggerNonUserCode]
  public int MileType
  {
    get => this.mileType_;
    set => this.mileType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetMilestoneRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetMilestoneRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EventID == other.EventID && this.Position == other.Position && this.MileType == other.MileType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.EventID != 0)
    {
      int num2 = hashCode1;
      num1 = this.EventID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Position != 0)
    {
      int num3 = hashCode1;
      num1 = this.Position;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.MileType != 0)
    {
      int num4 = hashCode1;
      num1 = this.MileType;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.EventID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.EventID);
    }
    if (this.Position != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Position);
    }
    if (this.MileType != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.MileType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.EventID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.EventID);
    if (this.Position != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Position);
    if (this.MileType != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.MileType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetMilestoneRewardRequest other)
  {
    if (other == null)
      return;
    if (other.EventID != 0)
      this.EventID = other.EventID;
    if (other.Position != 0)
      this.Position = other.Position;
    if (other.MileType != 0)
      this.MileType = other.MileType;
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
          this.EventID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Position = input.ReadInt32();
          continue;
        case 24:
          this.MileType = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
