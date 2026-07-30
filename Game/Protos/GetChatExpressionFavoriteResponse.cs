// Decompiled with JetBrains decompiler
// Type: Protos.GetChatExpressionFavoriteResponse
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

public sealed class GetChatExpressionFavoriteResponse : 
  IMessage<GetChatExpressionFavoriteResponse>,
  IMessage,
  IEquatable<GetChatExpressionFavoriteResponse>,
  IDeepCloneable<GetChatExpressionFavoriteResponse>
{
  private static readonly MessageParser<GetChatExpressionFavoriteResponse> _parser = new MessageParser<GetChatExpressionFavoriteResponse>((Func<GetChatExpressionFavoriteResponse>) (() => new GetChatExpressionFavoriteResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ExpressionMapFieldNumber = 1;
  private static readonly MapField<int, long>.Codec _map_expressionMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt64(16U /*0x10*/, 0L), 10U);
  private readonly MapField<int, long> expressionMap_ = new MapField<int, long>();

  [DebuggerNonUserCode]
  public static MessageParser<GetChatExpressionFavoriteResponse> Parser
  {
    get => GetChatExpressionFavoriteResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes[15];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetChatExpressionFavoriteResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetChatExpressionFavoriteResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetChatExpressionFavoriteResponse(GetChatExpressionFavoriteResponse other)
    : this()
  {
    this.expressionMap_ = other.expressionMap_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetChatExpressionFavoriteResponse Clone() => new GetChatExpressionFavoriteResponse(this);

  [DebuggerNonUserCode]
  public MapField<int, long> ExpressionMap => this.expressionMap_;

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as GetChatExpressionFavoriteResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(GetChatExpressionFavoriteResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ExpressionMap.Equals(other.ExpressionMap) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.ExpressionMap.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.expressionMap_.WriteTo(output, GetChatExpressionFavoriteResponse._map_expressionMap_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.expressionMap_.CalculateSize(GetChatExpressionFavoriteResponse._map_expressionMap_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetChatExpressionFavoriteResponse other)
  {
    if (other == null)
      return;
    this.expressionMap_.Add((IDictionary<int, long>) other.expressionMap_);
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
        this.expressionMap_.AddEntriesFrom(input, GetChatExpressionFavoriteResponse._map_expressionMap_codec);
    }
  }
}
