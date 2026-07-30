// Decompiled with JetBrains decompiler
// Type: Protos.RivenModTransformResponse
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

public sealed class RivenModTransformResponse : 
  IMessage<RivenModTransformResponse>,
  IMessage,
  IEquatable<RivenModTransformResponse>,
  IDeepCloneable<RivenModTransformResponse>
{
  private static readonly MessageParser<RivenModTransformResponse> _parser = new MessageParser<RivenModTransformResponse>((Func<RivenModTransformResponse>) (() => new RivenModTransformResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;
  public const int DelItemsFieldNumber = 2;
  private static readonly FieldCodec<BackPackItem> _repeated_delItems_codec = FieldCodec.ForMessage<BackPackItem>(18U, BackPackItem.Parser);
  private readonly RepeatedField<BackPackItem> delItems_ = new RepeatedField<BackPackItem>();

  [DebuggerNonUserCode]
  public static MessageParser<RivenModTransformResponse> Parser
  {
    get => RivenModTransformResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[28];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RivenModTransformResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public RivenModTransformResponse()
  {
  }

  [DebuggerNonUserCode]
  public RivenModTransformResponse(RivenModTransformResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.delItems_ = other.delItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RivenModTransformResponse Clone() => new RivenModTransformResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BackPackItem> DelItems => this.delItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RivenModTransformResponse);

  [DebuggerNonUserCode]
  public bool Equals(RivenModTransformResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.delItems_.Equals(other.delItems_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.delItems_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.delItems_.WriteTo(output, RivenModTransformResponse._repeated_delItems_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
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
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.delItems_.CalculateSize(RivenModTransformResponse._repeated_delItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RivenModTransformResponse other)
  {
    if (other == null)
      return;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    this.delItems_.Add((IEnumerable<BackPackItem>) other.delItems_);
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
        case 18:
          this.delItems_.AddEntriesFrom(input, RivenModTransformResponse._repeated_delItems_codec);
          continue;
        case 34:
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
