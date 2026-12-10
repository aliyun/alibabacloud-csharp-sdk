// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class CreateAccessKeyResponseBody : TeaModel {
        /// <summary>
        /// <para>The access key.</para>
        /// </summary>
        [NameInMap("AccessKey")]
        [Validation(Required=false)]
        public CreateAccessKeyResponseBodyAccessKey AccessKey { get; set; }
        public class CreateAccessKeyResponseBodyAccessKey : TeaModel {
            /// <summary>
            /// <para>The access key ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>yourAccessKeyID</para>
            /// </summary>
            [NameInMap("AccessKeyId")]
            [Validation(Required=false)]
            public string AccessKeyId { get; set; }

            /// <summary>
            /// <para>The access key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>yourAccessKeySecret</para>
            /// </summary>
            [NameInMap("AccessKeySecret")]
            [Validation(Required=false)]
            public string AccessKeySecret { get; set; }

            /// <summary>
            /// <para>The creation time of the access key. Format: RFC 3339 (UTC). Example: 2020-10-15T08:08:54Z.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-10-15T08:08:54Z</para>
            /// </summary>
            [NameInMap("CreateDate")]
            [Validation(Required=false)]
            public string CreateDate { get; set; }

            /// <summary>
            /// <para>The status of the access key. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Active: Activated.</description></item>
            /// <item><description>Inactive: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>19DDD9F7-AFCC-4D72-8CBA-CCE5A142E7AB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
