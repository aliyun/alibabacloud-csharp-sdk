// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class UntagResourcesRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to remove all tags from the resources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: removes all tags.</description></item>
        /// <item><description>false: does not remove all tags. This is the default value.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter takes effect only when TagKey is not specified in the request.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("All")]
        [Validation(Required=false)]
        public bool? All { get; set; }

        /// <summary>
        /// <para>The resource ID.</para>
        /// <para>Valid values of N: 1 to 50. If the resource type is user, the resource ID is the Resource Access Management (RAM) user ID.</para>
        /// <remarks>
        /// <para>You must specify one of the ResourceId and ResourcePrincipalName parameters, but you cannot specify both.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public List<string> ResourceId { get; set; }

        /// <summary>
        /// <para>The resource name.</para>
        /// <para>Valid values of N: 1 to 50. If the resource type is user, the resource name is the Resource Access Management (RAM) username.</para>
        /// <remarks>
        /// <para>You must specify one of the ResourceId and ResourcePrincipalName parameters, but you cannot specify both.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("ResourcePrincipalName")]
        [Validation(Required=false)]
        public List<string> ResourcePrincipalName { get; set; }

        /// <summary>
        /// <para>The resource type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>user: Resource Access Management (RAM) user.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The tag key of the resources.</para>
        /// <para>Valid values of N: 1 to 20. The value of N must be consecutive.</para>
        /// </summary>
        [NameInMap("TagKey")]
        [Validation(Required=false)]
        public List<string> TagKey { get; set; }

    }

}
