/*
* Copyright 2025-present the original author or authors.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *      https://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using Konna.Core.Tests.Fixtures;

namespace Konna.Core.Tests.Memory;

using global::Konna.Core.Memory;

public class KBumpAllocatorTests: IDisposable, IClassFixture<KBumpAllocatorFixture> {
    
    private readonly struct KAllocationTestStruct {

        private readonly int _a;
        private readonly int _b;
        
        public int A => this._a;
        public int B => this._b;

        public KAllocationTestStruct(int a, int b) {
            this._a = a;
            this._b = b;
        }

    }
    
    private readonly KBumpAllocatorFixture _fixture;

    public KBumpAllocatorTests(KBumpAllocatorFixture fixture) {
        this._fixture = fixture;
    }

    [Fact]
    public void TestAllocateSuccess() {
        
        KMemorySegment seg1 = this._fixture.Allocator.Allocate(16);
        Assert.Equal((nuint) 16, seg1.Size);
        
        KMemorySegment seg2 = this._fixture.Allocator.Allocate(16);
        Assert.NotEqual(seg1.Start, seg2.Start);
        Assert.NotEqual(seg1.End, seg2.End);
        Assert.Equal(seg1.Size, seg2.Size);
        
        this._fixture.Allocator.Free();
        KMemorySegment seg3 = this._fixture.Allocator.Allocate(16);
        Assert.Equal(seg1.Start, seg3.Start);
        Assert.Equal(seg1.End, seg3.End);
        Assert.Equal(seg1.Size, seg3.Size);

    }
    
    [Fact]
    public void TestAllocateFailedBecauseItsFull() {
        
        this._fixture.Allocator.Allocate(16);
        KMemorySegment seg2 = this._fixture.Allocator.Allocate(KMemory.Kilobytes(2));
        Assert.Equal(KMemorySegment.NULL, seg2);
        
        this._fixture.Allocator.Free();
        Assert.Equal(KMemorySegment.NULL, this._fixture.Allocator.Allocate(KMemory.Kilobytes(2)));
        
    }

    [Fact]
    public void TestAllocateUnmanaged() {
        this._fixture.Allocator.Allocate<KAllocationTestStruct>();
        KMemorySegment seg = this._fixture.Allocator.Allocate(1);
        unsafe {
            Assert.NotEqual((nuint) sizeof(KAllocationTestStruct), seg.Size);
        }
    }
    
    [Fact]
    public void TestAllocateAlignedSuccess() {
        
        KMemorySegment seg1 = this._fixture.AlignedAllocator.Allocate(16);
        Assert.Equal((nuint) 16, seg1.Size);
        
        KMemorySegment seg2 = this._fixture.AlignedAllocator.Allocate(16);
        Assert.NotEqual(seg1.Start, seg2.Start);
        Assert.NotEqual(seg1.End, seg2.End);
        Assert.Equal(seg1.Size, seg2.Size);
        
        this._fixture.AlignedAllocator.Free();
        KMemorySegment seg3 = this._fixture.AlignedAllocator.Allocate(16);
        Assert.Equal(seg1.Start, seg3.Start);
        Assert.Equal(seg1.End, seg3.End);
        Assert.Equal(seg1.Size, seg3.Size);

    }
    
    [Fact]
    public void TestAllocateAlignedFailedBecauseItsFull() {
        
        this._fixture.AlignedAllocator.Allocate(16);
        KMemorySegment seg2 = this._fixture.Allocator.Allocate(KMemory.Kilobytes(2));
        Assert.Equal(KMemorySegment.NULL, seg2);
        
        this._fixture.AlignedAllocator.Free();
        Assert.Equal(KMemorySegment.NULL, this._fixture.Allocator.Allocate(KMemory.Kilobytes(2)));
        
    }

    [Fact]
    public void TestAllocateAlignedUnmanaged() {
        this._fixture.AlignedAllocator.Allocate<KAllocationTestStruct>();
        KMemorySegment seg = this._fixture.Allocator.Allocate(1);
        unsafe {
            Assert.NotEqual((nuint) sizeof(KAllocationTestStruct), seg.Size);
        }
    }

    [Fact]
    public void TestAllocateWithUsing() {
        using KBumpAllocator allocator = KMemory.CreateBumpAllocator(KMemory.Kilobytes(1), "using");
        
        KMemorySegment seg1 = allocator.Allocate(16);
        Assert.Equal((nuint) 16, seg1.Size);
        
        KMemorySegment seg2 = allocator.Allocate(16);
        Assert.NotEqual(seg1.Start, seg2.Start);
        Assert.NotEqual(seg1.End, seg2.End);
        Assert.Equal(seg1.Size, seg2.Size);
        
        allocator.Free();
        KMemorySegment seg3 = allocator.Allocate(16);
        Assert.Equal(seg1.Start, seg3.Start);
        Assert.Equal(seg1.End, seg3.End);
        Assert.Equal(seg1.Size, seg3.Size);
    }

    public void Dispose() {
        this._fixture.Allocator.Free();
        GC.SuppressFinalize(this);
    }

    

}
