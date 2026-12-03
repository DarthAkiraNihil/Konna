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

using Konna.Core.Memory;

namespace Konna.Core.Tests.Memory;

public class KMemorySegmentAdditionalTests {

    [Fact]
    public void TestEqualsOperator() {
        KMemorySegment s1 =  new KMemorySegment(0, 0);
        KMemorySegment s2 =  new KMemorySegment(0, 1);
        KMemorySegment s3 =  new KMemorySegment(1, 0);
        KMemorySegment s4 =  new KMemorySegment(1, 1);
        KMemorySegment same1 =  new KMemorySegment(0, 0);
        
        Assert.True(s1 != s2);
        Assert.True(s1 != s3);
        Assert.True(s1 != s4);
        Assert.True(s1 == same1);
    }
    
    [Fact]
    public void TestEqualsAndHashCode() {
        KMemorySegment s1 =  new KMemorySegment(0, 0);
        KMemorySegment s2 =  new KMemorySegment(0, 1);
        KMemorySegment s3 =  new KMemorySegment(1, 0);
        KMemorySegment s4 =  new KMemorySegment(1, 1);
        KMemorySegment same1 =  new KMemorySegment(0, 0);
        
        Assert.False(s1.Equals(null));
        Assert.False(s1.Equals(1));
        
        Assert.False(s1.Equals(s2));
        Assert.False(s1.Equals(s3));
        Assert.False(s1.Equals(s4));
        Assert.True(s1.Equals(same1));
        Assert.True(s1.Equals(s1));
        
        Assert.True(s1.GetHashCode() != s2.GetHashCode());
        Assert.True(s1.GetHashCode() != s3.GetHashCode());
        Assert.True(s1.GetHashCode() != s4.GetHashCode());
        Assert.True(s1.GetHashCode() == same1.GetHashCode());
    }

}
