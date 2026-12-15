// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CallAiToolsRequest : TeaModel {
        /// <summary>
        /// <para>The tool parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;durationMs&quot;: 386.5,
        ///     &quot;modelCalls&quot;: 2,
        ///     &quot;relevanceValidation&quot;: &quot;semantic&quot;,
        ///     &quot;candidateCount&quot;: 1,
        ///     &quot;filtering&quot;: {
        ///         &quot;model_not_relevant&quot;: 0
        ///     }
        /// }</para>
        /// </summary>
        [NameInMap("params")]
        [Validation(Required=false)]
        public Dictionary<string, string> Params { get; set; }

        /// <summary>
        /// <para>The target region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shenzhen</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The name of the tool. This parameter is required. It is used to identify and reference the tool and must be unique within the workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>elevator-timeline-tools</para>
        /// </summary>
        [NameInMap("toolName")]
        [Validation(Required=false)]
        public string ToolName { get; set; }

    }

}
