// Decompiled with JetBrains decompiler
// Type: Protos.GetEnemyKillInfoRequest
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

public sealed class GetEnemyKillInfoRequest : 
  IMessage<GetEnemyKillInfoRequest>,
  IMessage,
  IEquatable<GetEnemyKillInfoRequest>,
  IDeepCloneable<GetEnemyKillInfoRequest>
{
  private static readonly MessageParser<GetEnemyKillInfoRequest> _parser = new MessageParser<GetEnemyKillInfoRequest>((Func<GetEnemyKillInfoRequest>) (() => new GetEnemyKillInfoRequest()));
  private UnknownFieldSet _unknownFields;
  public const int EnemyIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_enemyIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> enemyIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<GetEnemyKillInfoRequest> Parser => GetEnemyKillInfoRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[72];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetEnemyKillInfoRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetEnemyKillInfoRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetEnemyKillInfoRequest(GetEnemyKillInfoRequest other)
    : this()
  {
    this.enemyIDs_ = other.enemyIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetEnemyKillInfoRequest Clone() => new GetEnemyKillInfoRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> EnemyIDs => this.enemyIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetEnemyKillInfoRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetEnemyKillInfoRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.enemyIDs_.Equals(other.enemyIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.enemyIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.enemyIDs_.WriteTo(output, GetEnemyKillInfoRequest._repeated_enemyIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.enemyIDs_.CalculateSize(GetEnemyKillInfoRequest._repeated_enemyIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetEnemyKillInfoRequest other)
  {
    if (other == null)
      return;
    this.enemyIDs_.Add((IEnumerable<int>) other.enemyIDs_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.enemyIDs_.AddEntriesFrom(input, GetEnemyKillInfoRequest._repeated_enemyIDs_codec);
    }
  }
}
