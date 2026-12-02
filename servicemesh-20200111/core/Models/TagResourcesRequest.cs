// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class TagResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the region where the Service Mesh instance is located.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>A list of mesh instance IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public List<string> ResourceId { get; set; }

        /// <summary>
        /// <para>A required parameter. Set the value to <c>servicemesh</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>servicemesh</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<TagResourcesRequestTag> Tag { get; set; }
        public class TagResourcesRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// <para>Constraints:</para>
            /// <list type="bullet">
            /// <item><description><para>The tag key cannot be an empty string.</para>
            /// </description></item>
            /// <item><description><para>The tag key can be up to 128 characters in length.</para>
            /// </description></item>
            /// <item><description><para>The tag key cannot start with <c>aliyun</c> or <c>acs:</c>.</para>
            /// </description></item>
            /// <item><description><para>The tag key cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// </description></item>
            /// <item><description><para>Must not contain <c>http://</c> or <c>https://</c>.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.</para>
            /// <para>Constraints:</para>
            /// <list type="bullet">
            /// <item><description><para>The tag value cannot be an empty string.</para>
            /// </description></item>
            /// <item><description><para>The tag value can be up to 128 characters in length.</para>
            /// </description></item>
            /// <item><description><para>The tag value cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// </description></item>
            /// <item><description><para>Cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>yahaha</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
