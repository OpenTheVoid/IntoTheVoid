// Decompiled with JetBrains decompiler
// Type: Protos.GetLibraryDataResponse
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

public sealed class GetLibraryDataResponse : 
  IMessage<GetLibraryDataResponse>,
  IMessage,
  IEquatable<GetLibraryDataResponse>,
  IDeepCloneable<GetLibraryDataResponse>
{
  private static readonly MessageParser<GetLibraryDataResponse> _parser = new MessageParser<GetLibraryDataResponse>((Func<GetLibraryDataResponse>) (() => new GetLibraryDataResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ModItemIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_modItemIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> modItemIDs_ = new RepeatedField<int>();
  public const int EnemyDataFieldNumber = 2;
  private static readonly FieldCodec<EnemyCount> _repeated_enemyData_codec = FieldCodec.ForMessage<EnemyCount>(18U, EnemyCount.Parser);
  private readonly RepeatedField<EnemyCount> enemyData_ = new RepeatedField<EnemyCount>();

  [DebuggerNonUserCode]
  public static MessageParser<GetLibraryDataResponse> Parser => GetLibraryDataResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[75];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetLibraryDataResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetLibraryDataResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetLibraryDataResponse(GetLibraryDataResponse other)
    : this()
  {
    this.modItemIDs_ = other.modItemIDs_.Clone();
    this.enemyData_ = other.enemyData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetLibraryDataResponse Clone() => new GetLibraryDataResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> ModItemIDs => this.modItemIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<EnemyCount> EnemyData => this.enemyData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetLibraryDataResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetLibraryDataResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.modItemIDs_.Equals(other.modItemIDs_) && this.enemyData_.Equals(other.enemyData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.modItemIDs_.GetHashCode() ^ this.enemyData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.modItemIDs_.WriteTo(output, GetLibraryDataResponse._repeated_modItemIDs_codec);
    this.enemyData_.WriteTo(output, GetLibraryDataResponse._repeated_enemyData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.modItemIDs_.CalculateSize(GetLibraryDataResponse._repeated_modItemIDs_codec) + this.enemyData_.CalculateSize(GetLibraryDataResponse._repeated_enemyData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetLibraryDataResponse other)
  {
    if (other == null)
      return;
    this.modItemIDs_.Add((IEnumerable<int>) other.modItemIDs_);
    this.enemyData_.Add((IEnumerable<EnemyCount>) other.enemyData_);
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
          this.modItemIDs_.AddEntriesFrom(input, GetLibraryDataResponse._repeated_modItemIDs_codec);
          continue;
        case 18:
          this.enemyData_.AddEntriesFrom(input, GetLibraryDataResponse._repeated_enemyData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
