// Decompiled with JetBrains decompiler
// Type: Protos.NoobBookItemsRewardResponse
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

public sealed class NoobBookItemsRewardResponse : 
  IMessage<NoobBookItemsRewardResponse>,
  IMessage,
  IEquatable<NoobBookItemsRewardResponse>,
  IDeepCloneable<NoobBookItemsRewardResponse>
{
  private static readonly MessageParser<NoobBookItemsRewardResponse> _parser = new MessageParser<NoobBookItemsRewardResponse>((Func<NoobBookItemsRewardResponse>) (() => new NoobBookItemsRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int NoobBookItemsFieldNumber = 1;
  private static readonly FieldCodec<NoobBookItem> _repeated_noobBookItems_codec = FieldCodec.ForMessage<NoobBookItem>(10U, NoobBookItem.Parser);
  private readonly RepeatedField<NoobBookItem> noobBookItems_ = new RepeatedField<NoobBookItem>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<NoobBookItemsRewardResponse> Parser
  {
    get => NoobBookItemsRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[27];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NoobBookItemsRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public NoobBookItemsRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public NoobBookItemsRewardResponse(NoobBookItemsRewardResponse other)
    : this()
  {
    this.noobBookItems_ = other.noobBookItems_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NoobBookItemsRewardResponse Clone() => new NoobBookItemsRewardResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<NoobBookItem> NoobBookItems => this.noobBookItems_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NoobBookItemsRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(NoobBookItemsRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.noobBookItems_.Equals(other.noobBookItems_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.noobBookItems_.GetHashCode();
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
    this.noobBookItems_.WriteTo(output, NoobBookItemsRewardResponse._repeated_noobBookItems_codec);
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
    int size = 0 + this.noobBookItems_.CalculateSize(NoobBookItemsRewardResponse._repeated_noobBookItems_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NoobBookItemsRewardResponse other)
  {
    if (other == null)
      return;
    this.noobBookItems_.Add((IEnumerable<NoobBookItem>) other.noobBookItems_);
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
          this.noobBookItems_.AddEntriesFrom(input, NoobBookItemsRewardResponse._repeated_noobBookItems_codec);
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
