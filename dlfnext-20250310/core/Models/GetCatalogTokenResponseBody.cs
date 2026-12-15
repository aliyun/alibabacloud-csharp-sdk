// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class GetCatalogTokenResponseBody : TeaModel {
        /// <summary>
        /// <para>The expiration time of the temporary access credentials.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1749160909000</para>
        /// </summary>
        [NameInMap("expiresAtMillis")]
        [Validation(Required=false)]
        public long? ExpiresAtMillis { get; set; }

        /// <summary>
        /// <para>The temporary access credentials for the data catalog.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;fs.oss.accessKeyId&quot;: &quot;STS.EXAMPLE_AK_ID&quot;,
        ///   &quot;fs.oss.accessKeySecret&quot;: &quot;EXAMPLE_AK_SECRET&quot;,
        ///   &quot;fs.oss.securityToken&quot;: &quot;EXAMPLE_STS_TOKEN&quot;,
        ///   &quot;fs.oss.endpoint&quot;: &quot;oss-cn-hangzhou-internal.aliyuncs.com&quot;,
        ///   &quot;fs.oss.bucket.name&quot;: &quot;example-bucket&quot;
        /// }</para>
        /// </summary>
        [NameInMap("token")]
        [Validation(Required=false)]
        public Dictionary<string, string> Token { get; set; }

    }

}
