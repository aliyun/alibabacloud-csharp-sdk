// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class RenderAlertMetricResponseBody : TeaModel {
        /// <summary>
        /// <para>The input metric ID used to confirm the request source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>metric-group-123</para>
        /// </summary>
        [NameInMap("alertMetricId")]
        [Validation(Required=false)]
        public string AlertMetricId { get; set; }

        /// <summary>
        /// <para>The rendered complete query expression that can be directly executed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>avg(container_cpu_usage_seconds_total{instance=&quot;i-abc123&quot;, region=&quot;cn-hangzhou&quot;}) by (pod)</para>
        /// </summary>
        [NameInMap("expr")]
        [Validation(Required=false)]
        public string Expr { get; set; }

        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0CEC5375-C554-562B-A65F-*****</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
