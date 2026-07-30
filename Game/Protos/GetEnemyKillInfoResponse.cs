// Decompiled with JetBrains decompiler
// Type: Protos.GetEnemyKillInfoResponse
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

public sealed class GetEnemyKillInfoResponse : 
  IMessage<GetEnemyKillInfoResponse>,
  IMessage,
  IEquatable<GetEnemyKillInfoResponse>,
  IDeepCloneable<GetEnemyKillInfoResponse>
{
  private static readonly MessageParser<GetEnemyKillInfoResponse> _parser = new MessageParser<GetEnemyKillInfoResponse>((Func<GetEnemyKillInfoResponse>) (() => new GetEnemyKillInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int EnemyKillInfoFieldNumber = 1;
  private static readonly MapField<int, int>.Codec _map_enemyKillInfo_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 10U);
  private readonly MapField<int, int> enemyKillInfo_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<GetEnemyKillInfoResponse> Parser => GetEnemyKillInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[73];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetEnemyKillInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetEnemyKillInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetEnemyKillInfoResponse(GetEnemyKillInfoResponse other)
    : this()
  {
    this.enemyKillInfo_ = other.enemyKillInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetEnemyKillInfoResponse Clone() => new GetEnemyKillInfoResponse(this);

  [DebuggerNonUserCode]
  public MapField<int, int> EnemyKillInfo => this.enemyKillInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetEnemyKillInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetEnemyKillInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.EnemyKillInfo.Equals(other.EnemyKillInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.EnemyKillInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.enemyKillInfo_.WriteTo(output, GetEnemyKillInfoResponse._map_enemyKillInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.enemyKillInfo_.CalculateSize(GetEnemyKillInfoResponse._map_enemyKillInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetEnemyKillInfoResponse other)
  {
    if (other == null)
      return;
    this.enemyKillInfo_.Add((IDictionary<int, int>) other.enemyKillInfo_);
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
        this.enemyKillInfo_.AddEntriesFrom(input, GetEnemyKillInfoResponse._map_enemyKillInfo_codec);
    }
  }
}
