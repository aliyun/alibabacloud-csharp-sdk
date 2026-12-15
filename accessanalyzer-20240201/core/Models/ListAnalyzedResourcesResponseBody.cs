// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class ListAnalyzedResourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of analyzed resources.</para>
        /// </summary>
        [NameInMap("AnalyzedResources")]
        [Validation(Required=false)]
        public List<ListAnalyzedResourcesResponseBodyAnalyzedResources> AnalyzedResources { get; set; }
        public class ListAnalyzedResourcesResponseBodyAnalyzedResources : TeaModel {
            /// <summary>
            /// <para>The resource ARN.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:oss:oss-cn-hangzhou:1234567890:my-bucket</para>
            /// </summary>
            [NameInMap("ResourceArn")]
            [Validation(Required=false)]
            public string ResourceArn { get; set; }

            /// <summary>
            /// <para>The ID of the account that owns the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890</para>
            /// </summary>
            [NameInMap("ResourceOwnerAccount")]
            [Validation(Required=false)]
            public string ResourceOwnerAccount { get; set; }

            /// <summary>
            /// <para>The resource type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACS::OSS::Bucket</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

        }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpbmRleCI6IjIifQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-7890-ABCD-EF1234567890</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
