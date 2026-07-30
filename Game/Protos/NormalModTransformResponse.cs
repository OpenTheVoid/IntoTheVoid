// Decompiled with JetBrains decompiler
// Type: Protos.NormalModTransformResponse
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

public sealed class NormalModTransformResponse : 
  IMessage<NormalModTransformResponse>,
  IMessage,
  IEquatable<NormalModTransformResponse>,
  IDeepCloneable<NormalModTransformResponse>
{
  private static readonly MessageParser<NormalModTransformResponse> _parser = new MessageParser<NormalModTransformResponse>((Func<NormalModTransformResponse>) (() => new NormalModTransformResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UpdateInfoFieldNumber = 1;
  private UpdateInfo updateInfo_;
  public const int DelItemsFieldNumber = 2;
  private static readonly FieldCodec<BackPackItem> _repeated_delItems_codec = FieldCodec.ForMessage<BackPackItem>(18U, BackPackItem.Parser);
  private readonly RepeatedField<BackPackItem> delItems_ = new RepeatedField<BackPackItem>();

  [DebuggerNonUserCode]
  public static MessageParser<NormalModTransformResponse> Parser
  {
    get => NormalModTransformResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[26];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NormalModTransformResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public NormalModTransformResponse()
  {
  }

  [DebuggerNonUserCode]
  public NormalModTransformResponse(NormalModTransformResponse other)
    : this()
  {
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.delItems_ = other.delItems_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NormalModTransformResponse Clone() => new NormalModTransformResponse(this);

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<BackPackItem> DelItems => this.delItems_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NormalModTransformResponse);

  [DebuggerNonUserCode]
  public bool Equals(NormalModTransformResponse other)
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
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.delItems_.WriteTo(output, NormalModTransformResponse._repeated_delItems_codec);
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
    int size = num + this.delItems_.CalculateSize(NormalModTransformResponse._repeated_delItems_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NormalModTransformResponse other)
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
        case 10:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 18:
          this.delItems_.AddEntriesFrom(input, NormalModTransformResponse._repeated_delItems_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
