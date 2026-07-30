// Decompiled with JetBrains decompiler
// Type: Protos.IngameInteractionChangeResponse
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

public sealed class IngameInteractionChangeResponse : 
  IMessage<IngameInteractionChangeResponse>,
  IMessage,
  IEquatable<IngameInteractionChangeResponse>,
  IDeepCloneable<IngameInteractionChangeResponse>
{
  private static readonly MessageParser<IngameInteractionChangeResponse> _parser = new MessageParser<IngameInteractionChangeResponse>((Func<IngameInteractionChangeResponse>) (() => new IngameInteractionChangeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int NodeIDFieldNumber = 1;
  private int nodeID_;
  public const int InteractionIDsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_interactionIDs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> interactionIDs_ = new RepeatedField<int>();
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<IngameInteractionChangeResponse> Parser
  {
    get => IngameInteractionChangeResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => IngameInteractionChangeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public IngameInteractionChangeResponse()
  {
  }

  [DebuggerNonUserCode]
  public IngameInteractionChangeResponse(IngameInteractionChangeResponse other)
    : this()
  {
    this.nodeID_ = other.nodeID_;
    this.interactionIDs_ = other.interactionIDs_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public IngameInteractionChangeResponse Clone() => new IngameInteractionChangeResponse(this);

  [DebuggerNonUserCode]
  public int NodeID
  {
    get => this.nodeID_;
    set => this.nodeID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> InteractionIDs => this.interactionIDs_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as IngameInteractionChangeResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(IngameInteractionChangeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NodeID == other.NodeID && this.interactionIDs_.Equals(other.interactionIDs_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.NodeID != 0)
      num ^= this.NodeID.GetHashCode();
    int hashCode = num ^ this.interactionIDs_.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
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
    this.interactionIDs_.WriteTo(output, IngameInteractionChangeResponse._repeated_interactionIDs_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.NodeID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.NodeID);
    int size = num + this.interactionIDs_.CalculateSize(IngameInteractionChangeResponse._repeated_interactionIDs_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(IngameInteractionChangeResponse other)
  {
    if (other == null)
      return;
    if (other.NodeID != 0)
      this.NodeID = other.NodeID;
    this.interactionIDs_.Add((IEnumerable<int>) other.interactionIDs_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
        case 16 /*0x10*/:
        case 18:
          this.interactionIDs_.AddEntriesFrom(input, IngameInteractionChangeResponse._repeated_interactionIDs_codec);
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
