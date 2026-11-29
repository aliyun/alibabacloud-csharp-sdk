// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class PipelineOssSource : TeaModel {
        /// <summary>
        /// <para>The OSS data format. LeRobot identifies the data version from meta/info.json and supports v2.1 in the initial release. MCAP imports exact objects or directories.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lerobot</para>
        /// </summary>
        [NameInMap("format")]
        [Validation(Required=false)]
        public string Format { get; set; }

        /// <summary>
        /// <para>Optional. If omitted or set to {}, the default configurations are used.</para>
        /// <para>The following example shows the structure of mcap_mapping, where the key is the camera view and the value is the MCAP topic path.</para>
        /// <pre><code class="language-json">{
        ///   &quot;formatOptions&quot;: {
        ///     &quot;mcap_mapping&quot;: {
        ///       &quot;video_camera_right&quot;: &quot;/example/camera/right&quot;,
        ///       &quot;video_camera_left&quot;: &quot;/example/camera/left&quot;,
        ///       &quot;video_camera_head&quot;: &quot;/example/camera/head&quot;
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("formatOptions")]
        [Validation(Required=false)]
        public Dictionary<string, object> FormatOptions { get; set; }

        /// <summary>
        /// <para>The region where the OSS bucket is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The ARN of the RAM role used to access OSS. The role must belong to the current authenticated account and have the required OSS access permissions for the target data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:role/oss-reader</para>
        /// </summary>
        [NameInMap("roleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>The OSS URI in the format of oss://<bucket>/<path>. LeRobot accepts package directories or parent directories, and the batch scope includes direct candidate packages in the first batch of OSS list results. MCAP accepts exact object keys ending with .mcap or directories ending with /, where directories match only direct .mcap objects.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket/robot-datasets/example/</para>
        /// </summary>
        [NameInMap("uri")]
        [Validation(Required=false)]
        public string Uri { get; set; }

    }

}
