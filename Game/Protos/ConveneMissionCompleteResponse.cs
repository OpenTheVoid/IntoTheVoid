// Decompiled with JetBrains decompiler
// Type: Protos.ConveneMissionCompleteResponse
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

public sealed class ConveneMissionCompleteResponse : 
  IMessage<ConveneMissionCompleteResponse>,
  IMessage,
  IEquatable<ConveneMissionCompleteResponse>,
  IDeepCloneable<ConveneMissionCompleteResponse>
{
  private static readonly MessageParser<ConveneMissionCompleteResponse> _parser = new MessageParser<ConveneMissionCompleteResponse>((Func<ConveneMissionCompleteResponse>) (() => new ConveneMissionCompleteResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MissionIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_missionIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> missionIDs_ = new RepeatedField<int>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ConveneMissionCompleteResponse> Parser
  {
    get => ConveneMissionCompleteResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ConveneMissionCompleteResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ConveneMissionCompleteResponse()
  {
  }

  [DebuggerNonUserCode]
  public ConveneMissionCompleteResponse(ConveneMissionCompleteResponse other)
    : this()
  {
    this.missionIDs_ = other.missionIDs_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ConveneMissionCompleteResponse Clone() => new ConveneMissionCompleteResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> MissionIDs => this.missionIDs_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ConveneMissionCompleteResponse);

  [DebuggerNonUserCode]
  public bool Equals(ConveneMissionCompleteResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.missionIDs_.Equals(other.missionIDs_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.missionIDs_.GetHashCode();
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
    this.missionIDs_.WriteTo(output, ConveneMissionCompleteResponse._repeated_missionIDs_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.missionIDs_.CalculateSize(ConveneMissionCompleteResponse._repeated_missionIDs_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ConveneMissionCompleteResponse other)
  {
    if (other == null)
      return;
    this.missionIDs_.Add((IEnumerable<int>) other.missionIDs_);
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
        case 10:
          this.missionIDs_.AddEntriesFrom(input, ConveneMissionCompleteResponse._repeated_missionIDs_codec);
          continue;
        case 18:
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
