// Copyright 2016 Google Inc. All Rights Reserved.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;

namespace Google.Cloud.Storage.V1.Tests
{
    public class Crc32cTest
    {
        private static readonly byte[] ScsiReadCommand =
        {
            0x01, 0xc0, 0x00, 0x00,
            0x00, 0x00, 0x00, 0x00,
            0x00, 0x00, 0x00, 0x00,
            0x00, 0x00, 0x00, 0x00,
            0x14, 0x00, 0x00, 0x00,
            0x00, 0x00, 0x04, 0x00,
            0x00, 0x00, 0x00, 0x14,
            0x00, 0x00, 0x00, 0x18,
            0x28, 0x00, 0x00, 0x00,
            0x00, 0x00, 0x00, 0x00,
            0x02, 0x00, 0x00, 0x00,
            0x00, 0x00, 0x00, 0x00
        };

        // Samples as per https://github.com/google/guava/blob/master/guava-tests/test/com/google/common/hash/Crc32cHashFunctionTest.java
        public static IEnumerable<object[]> SampleData => new object[][]
        {
            new object[] { Enumerable.Repeat((byte) 0, 32), new byte[] { 0x8a, 0x91, 0x36, 0xaa } },
            new object[] { Enumerable.Repeat((byte) 0xff, 32), new byte[] { 0x62, 0xa8, 0xab, 0x43 } },
            new object[] { Enumerable.Range(0, 32).Select(i => (byte) i), new byte[] { 0x46, 0xdd, 0x79, 0x4e } },
            new object[] { Enumerable.Range(0, 32).Select(i => (byte) (31 - i)), new byte[] { 0x11, 0x3f, 0xdb, 0x5c } },
            new object[] { ScsiReadCommand, new byte[] { 0xd9, 0x96, 0x3a, 0x56 } },
            new object[] { Encoding.UTF8.GetBytes("The quick brown fox jumps over the lazy dog"), new byte[] { 0x22, 0x62, 0x04, 0x04 } },
            new object[] { Encoding.UTF8.GetBytes("123456789"), new byte[] { 0xe3, 0x06, 0x92, 0x83 } },
            new object[] { Encoding.UTF8.GetBytes("1234567890"), new byte[] { 0xf3, 0xdb, 0xd4, 0xfe } },
            new object[] { Encoding.UTF8.GetBytes("23456789"), new byte[] { 0xbf, 0xe9, 0x2a, 0x83 } }
        };

        [Theory]
        [MemberData(nameof(SampleData))]
        public void Hash(IEnumerable<byte> source, byte[] expectedHash)
        {
            var hasher = new Crc32c();
            hasher.UpdateHash(source.ToArray(), 0, source.Count());
            byte[] actualHash = hasher.GetHash();
            Assert.Equal(expectedHash, actualHash);
        }

        // The hash is computed 8 bytes at a time, so these tests cover each position within
        // a group of 8, and each number of bytes left over.

        [Fact]
        public void Hash_EveryByteValueInEveryPosition()
        {
            for (int position = 0; position < 8; position++)
            {
                for (int value = 0; value < 256; value++)
                {
                    byte[] data = new byte[8];
                    data[position] = (byte) value;
                    AssertHash(data, 0, data.Length);
                }
            }
        }

        [Fact]
        public void Hash_EveryOffsetAndLength()
        {
            byte[] data = CreateRandomData(50);
            for (int offset = 0; offset <= data.Length; offset++)
            {
                for (int length = 0; length <= data.Length - offset; length++)
                {
                    AssertHash(data, offset, length);
                }
            }
        }

        [Fact]
        public void Hash_SplitAnywhere()
        {
            byte[] data = CreateRandomData(50);
            byte[] expectedHash = ComputeHashBitByBit(data, 0, data.Length);
            for (int split = 0; split <= data.Length; split++)
            {
                var hasher = new Crc32c();
                hasher.UpdateHash(data, 0, split);
                hasher.UpdateHash(data, split, data.Length - split);
                Assert.Equal(expectedHash, hasher.GetHash());
            }
        }

        private static void AssertHash(byte[] data, int offset, int length)
        {
            var hasher = new Crc32c();
            hasher.UpdateHash(data, offset, length);
            Assert.Equal(ComputeHashBitByBit(data, offset, length), hasher.GetHash());
        }

        private static byte[] CreateRandomData(int length)
        {
            byte[] data = new byte[length];
            new Random(1).NextBytes(data);
            return data;
        }

        /// <summary>
        /// Computes the hash directly from the CRC32C polynomial, without any lookup tables.
        /// </summary>
        private static byte[] ComputeHashBitByBit(byte[] data, int offset, int length)
        {
            uint crc = 0xffffffff;
            for (int i = offset; i < offset + length; i++)
            {
                crc ^= data[i];
                for (int bit = 0; bit < 8; bit++)
                {
                    crc = (crc & 1) == 0 ? crc >> 1 : (crc >> 1) ^ 0x82f63b78;
                }
            }
            crc = ~crc;
            return new[] { (byte) (crc >> 24), (byte) (crc >> 16), (byte) (crc >> 8), (byte) crc };
        }
    }
}
