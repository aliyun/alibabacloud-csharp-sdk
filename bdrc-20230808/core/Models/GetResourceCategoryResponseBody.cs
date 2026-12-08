// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class GetResourceCategoryResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetResourceCategoryResponseBodyData Data { get; set; }
        public class GetResourceCategoryResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The applicable product type. An empty value indicates that all products are matched.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("ProductType")]
            [Validation(Required=false)]
            public string ProductType { get; set; }

            /// <summary>
            /// <para>The globally unique ID of the resource category.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rc-123***7890</para>
            /// </summary>
            [NameInMap("ResourceCategoryId")]
            [Validation(Required=false)]
            public string ResourceCategoryId { get; set; }

            /// <summary>
            /// <para>The name of the resource category. The name is unique within a namespace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>My***ResourceCategory</para>
            /// </summary>
            [NameInMap("ResourceCategoryName")]
            [Validation(Required=false)]
            public string ResourceCategoryName { get; set; }

            /// <summary>
            /// <para>The type of the resource category. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DEFAULT: The default group. It is created by the system and cannot be deleted.</description></item>
            /// <item><description>CUSTOM: The custom group. It can be deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CUSTOM</para>
            /// </summary>
            [NameInMap("ResourceCategoryType")]
            [Validation(Required=false)]
            public string ResourceCategoryType { get; set; }

            /// <summary>
            /// <para>The resource count of each type.</para>
            /// </summary>
            [NameInMap("ResourceCount")]
            [Validation(Required=false)]
            public List<GetResourceCategoryResponseBodyDataResourceCount> ResourceCount { get; set; }
            public class GetResourceCategoryResponseBodyDataResourceCount : TeaModel {
                /// <summary>
                /// <para>The resource count of each type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Count")]
                [Validation(Required=false)]
                public long? Count { get; set; }

                /// <summary>
                /// <para>The type of the resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ACS::ECS::Instance</para>
                /// </summary>
                [NameInMap("ResourceType")]
                [Validation(Required=false)]
                public string ResourceType { get; set; }

            }

            /// <summary>
            /// <para>The resource matcher. An empty value indicates that no resources are matched.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;type&quot;:&quot;BOOL&quot;,&quot;operator&quot;:&quot;AND&quot;,&quot;values&quot;:[{&quot;type&quot;:&quot;TAG&quot;,&quot;key&quot;:&quot;createdBy&quot;,&quot;operator&quot;:&quot;EQUAL&quot;,&quot;values&quot;:[&quot;me&quot;]}]}</para>
            /// </summary>
            [NameInMap("ResourceMatcher")]
            [Validation(Required=false)]
            public string ResourceMatcher { get; set; }

            /// <summary>
            /// <para>The applicable resource type. An empty value indicates that all resources are matched.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACS::ECS::Instance</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

        }

        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AE43C4CB-8074-5EBD-9806-8CA6D12800B1</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
