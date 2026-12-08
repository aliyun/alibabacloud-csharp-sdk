// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class PrecheckResourceCountShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The resource type. Optional. If not specified, no restriction is applied to the resource type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACS::ECS::Instance</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The tag resource matchers. Required. The list of rules used to match resources by tag. Each rule includes a key (the tag key), an operator (supports EQUAL for exact match of the tag key and value, KEY_EXIST for the existence of the tag key, and KEY_EXIST_NOT_EQUAL for the existence of the tag key with a mismatched value), and values (the list of tag values).</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TagResourceMatchers")]
        [Validation(Required=false)]
        public string TagResourceMatchersShrink { get; set; }

    }

}
