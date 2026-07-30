// Decompiled with JetBrains decompiler
// Type: Protos.ConveneGetCalledRewardResponse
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

public sealed class ConveneGetCalledRewardResponse : 
  IMessage<ConveneGetCalledRewardResponse>,
  IMessage,
  IEquatable<ConveneGetCalledRewardResponse>,
  IDeepCloneable<ConveneGetCalledRewardResponse>
{
  private static readonly MessageParser<ConveneGetCalledRewardResponse> _parser = new MessageParser<ConveneGetCalledRewardResponse>((Func<ConveneGetCalledRewardResponse>) (() => new ConveneGetCalledRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int CalledRewardFieldNumber = 2;
  private static readonly MapField<string, int>.Codec _map_calledReward_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<string, int> calledReward_ = new MapField<string, int>();
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ConveneGetCalledRewardResponse> Parser
  {
    get => ConveneGetCalledRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[12];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ConveneGetCalledRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ConveneGetCalledRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public ConveneGetCalledRewardResponse(ConveneGetCalledRewardResponse other)
    : this()
  {
    this.uID_ = other.uID_;
    this.calledReward_ = other.calledReward_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ConveneGetCalledRewardResponse Clone() => new ConveneGetCalledRewardResponse(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public MapField<string, int> CalledReward => this.calledReward_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ConveneGetCalledRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(ConveneGetCalledRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.CalledReward.Equals(other.CalledReward) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.UID.Length != 0)
      num ^= this.UID.GetHashCode();
    int hashCode = num ^ this.CalledReward.GetHashCode();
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
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.UID);
    }
    this.calledReward_.WriteTo(output, ConveneGetCalledRewardResponse._map_calledReward_codec);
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
    if (this.UID.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    int size = num + this.calledReward_.CalculateSize(ConveneGetCalledRewardResponse._map_calledReward_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ConveneGetCalledRewardResponse other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    this.calledReward_.Add((IDictionary<string, int>) other.calledReward_);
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
        case 10:
          this.UID = input.ReadString();
          continue;
        case 18:
          this.calledReward_.AddEntriesFrom(input, ConveneGetCalledRewardResponse._map_calledReward_codec);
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
