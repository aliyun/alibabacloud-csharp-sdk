// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class UpdateOptimizationProjectResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the optimization project.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;projectName&quot;:&quot;dingtalk-qa&quot;,&quot;status&quot;:&quot;Active&quot;}</para>
        /// </summary>
        [NameInMap("project")]
        [Validation(Required=false)]
        public OptimizationProject Project { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9ACFB10A-1B2C-3D4E-5F6A-7B8C9D0E1F2A</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
