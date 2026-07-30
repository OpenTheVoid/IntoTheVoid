// Decompiled with JetBrains decompiler
// Type: Protos.GetDecorateInfoListResponse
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

public sealed class GetDecorateInfoListResponse : 
  IMessage<GetDecorateInfoListResponse>,
  IMessage,
  IEquatable<GetDecorateInfoListResponse>,
  IDeepCloneable<GetDecorateInfoListResponse>
{
  private static readonly MessageParser<GetDecorateInfoListResponse> _parser = new MessageParser<GetDecorateInfoListResponse>((Func<GetDecorateInfoListResponse>) (() => new GetDecorateInfoListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int DecorateInfoListFieldNumber = 1;
  private static readonly FieldCodec<DecorateInfo> _repeated_decorateInfoList_codec = FieldCodec.ForMessage<DecorateInfo>(10U, DecorateInfo.Parser);
  private readonly RepeatedField<DecorateInfo> decorateInfoList_ = new RepeatedField<DecorateInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<GetDecorateInfoListResponse> Parser
  {
    get => GetDecorateInfoListResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => DecorateReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetDecorateInfoListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetDecorateInfoListResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetDecorateInfoListResponse(GetDecorateInfoListResponse other)
    : this()
  {
    this.decorateInfoList_ = other.decorateInfoList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetDecorateInfoListResponse Clone() => new GetDecorateInfoListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<DecorateInfo> DecorateInfoList => this.decorateInfoList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetDecorateInfoListResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetDecorateInfoListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.decorateInfoList_.Equals(other.decorateInfoList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.decorateInfoList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.decorateInfoList_.WriteTo(output, GetDecorateInfoListResponse._repeated_decorateInfoList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.decorateInfoList_.CalculateSize(GetDecorateInfoListResponse._repeated_decorateInfoList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetDecorateInfoListResponse other)
  {
    if (other == null)
      return;
    this.decorateInfoList_.Add((IEnumerable<DecorateInfo>) other.decorateInfoList_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.decorateInfoList_.AddEntriesFrom(input, GetDecorateInfoListResponse._repeated_decorateInfoList_codec);
    }
  }
}
