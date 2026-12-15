// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetAgentInstanceConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The process-level configuration ownership.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;workspace&quot;: &quot;test-workspace&quot;,
        ///     &quot;service&quot;: &quot;test-service&quot;
        /// }</para>
        /// </summary>
        [NameInMap("attributes")]
        [Validation(Required=false)]
        public Dictionary<string, string> Attributes { get; set; }

        /// <summary>
        /// <para>The default configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The process-level configuration type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>apm_biz_trace</para>
        /// </summary>
        [NameInMap("configType")]
        [Validation(Required=false)]
        public string ConfigType { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// <para>The UNIX timestamp in seconds, representing the number of seconds elapsed since 00:00:00 UTC on January 1, 1970.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1749543828</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public long? CreateTime { get; set; }

        /// <summary>
        /// <para>The grayscale configuration.</para>
        /// </summary>
        [NameInMap("grayConfigs")]
        [Validation(Required=false)]
        public List<AgentInstanceConfigGrayConfigs> GrayConfigs { get; set; }

        /// <summary>
        /// <para>The modification time.</para>
        /// <para>The UNIX timestamp in seconds, representing the number of seconds elapsed since 00:00:00 UTC on January 1, 1970.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1749543828</para>
        /// </summary>
        [NameInMap("lastModifyTime")]
        [Validation(Required=false)]
        public long? LastModifyTime { get; set; }

    }

}
