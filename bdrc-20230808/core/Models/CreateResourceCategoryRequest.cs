// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class CreateResourceCategoryRequest : TeaModel {
        /// <summary>
        /// <para>The resource category name. Required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>My***ResourceCategory</para>
        /// </summary>
        [NameInMap("ResourceCategoryName")]
        [Validation(Required=false)]
        public string ResourceCategoryName { get; set; }

        /// <summary>
        /// <para>The resource matcher. Required. A matching rule in JSON format that supports TAG (tag) conditions and BOOL (Boolean) combinations. TAG conditions support three operators: EQUAL (tag key-value pair is equal), KEY_EXIST (tag key exists), and KEY_EXIST_NOT_EQUAL (tag key exists but the value is not equal). BOOL conditions support only the AND operator, which indicates that all sub-conditions must be matched.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///    &quot;type&quot;: &quot;BOOL&quot;,
        ///    &quot;operator&quot;: &quot;AND&quot;,
        ///    &quot;values&quot;: [
        ///      {
        ///        &quot;type&quot;: &quot;TAG&quot;,
        ///        &quot;operator&quot;: &quot;EQUAL&quot;,
        ///        &quot;key&quot;: &quot;key0&quot;,
        ///        &quot;values&quot;: [
        ///          &quot;value0&quot;
        ///        ]
        ///      },
        ///      {
        ///        &quot;type&quot;: &quot;TAG&quot;,
        ///        &quot;operator&quot;: &quot;KEY_EXIST&quot;,
        ///        &quot;key&quot;: &quot;key1&quot;
        ///      },
        ///      {
        ///        &quot;type&quot;: &quot;TAG&quot;,
        ///        &quot;operator&quot;: &quot;KEY_EXIST_NOT_EQUAL&quot;,
        ///        &quot;key&quot;: &quot;key2&quot;,
        ///        &quot;values&quot;: [
        ///          &quot;value2-wrong&quot;
        ///        ]
        ///      }
        ///    ]
        ///  }</para>
        /// </summary>
        [NameInMap("ResourceMatcher")]
        [Validation(Required=false)]
        public string ResourceMatcher { get; set; }

        /// <summary>
        /// <para>The resource type. Optional. If specified, the resource category matches only resources of this type. If not specified, the resource type is not restricted, and the matcher can match resources of all types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACS::ECS::Instance</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
