// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class GetGlobalConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The queried global configuration.</para>
        /// </summary>
        [NameInMap("GlobalConfig")]
        [Validation(Required=false)]
        public GetGlobalConfigResponseBodyGlobalConfig GlobalConfig { get; set; }
        public class GetGlobalConfigResponseBodyGlobalConfig : TeaModel {
            /// <summary>
            /// <para>The name of the configuration item queried in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>observability_config</para>
            /// </summary>
            [NameInMap("GlobalConfigName")]
            [Validation(Required=false)]
            public string GlobalConfigName { get; set; }

            /// <summary>
            /// <para>The value of the configuration item. The observability configuration is returned as a JSON object string. This value may be empty if the configuration item does not have a corresponding value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;observabilityEnabled&quot;:true,&quot;healthObservabilityEnabled&quot;:true,&quot;meteringObservabilityEnabled&quot;:false,&quot;observabilityTtl&quot;:30,&quot;observabilityLang&quot;:&quot;zh&quot;,&quot;observabilityRegionId&quot;:&quot;cn-hangzhou&quot;}</para>
            /// </summary>
            [NameInMap("GlobalConfigValue")]
            [Validation(Required=false)]
            public string GlobalConfigValue { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4A15D31E-B38B-5F7F-8DC0-1C74408875AA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
