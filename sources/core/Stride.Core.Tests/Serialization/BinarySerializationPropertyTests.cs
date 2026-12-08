// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using FsCheck;
using FsCheck.Xunit;

namespace Stride.Core.Tests.Serialization;

public class BinarySerializationPropertyTests
{
    private static T RoundTrip<T>(T value) => TestSerialization.CopyBySerialization(value, TestSerialization.SerializationBackend.Binary);

    [Property(MaxTest = 200)]
    public bool Int32_RoundTrips(int v) => RoundTrip(v) == v;

    [Property(MaxTest = 200)]
    public bool Int64_RoundTrips(long v) => RoundTrip(v) == v;

    [Property(MaxTest = 200)]
    public bool Double_RoundTripsBitExactly(double v) => BitConverter.DoubleToInt64Bits(RoundTrip(v)) == BitConverter.DoubleToInt64Bits(v);

    [Property(MaxTest = 200)]
    public bool Single_RoundTripsBitExactly(float v) => BitConverter.SingleToInt32Bits(RoundTrip(v)) == BitConverter.SingleToInt32Bits(v);

    [Property(MaxTest = 200)]
    public bool Boolean_RoundTrips(bool v) => RoundTrip(v) == v;

    [Property(MaxTest = 200)]
    public bool String_RoundTrips(NonNull<string> v) => string.Equals(RoundTrip(v.Get), v.Get, StringComparison.Ordinal);

    [Property(MaxTest = 200)]
    public bool Guid_RoundTrips(Guid v) => RoundTrip(v) == v;

    [Property(MaxTest = 200)]
    public bool ByteArray_RoundTrips(byte[] v)
    {
        var result = RoundTrip(v);
        if (v is null)
            return result is null;
        return result is not null && result.SequenceEqual(v);
    }
}
