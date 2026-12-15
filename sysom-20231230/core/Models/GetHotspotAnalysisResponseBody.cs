// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class GetHotspotAnalysisResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SysomOpenAPI.ServerError</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;AliYunDun:1657494 process (1657494): Based on the provided hotspot call stack information, the hotspots are mainly concentrated in <c>__nanosleep_nocancel</c> and the related system call <c>SyS_nanosleep</c>, indicating that the process is waiting for a specific time interval. This is usually caused by long sleep durations or high-frequency scheduled operations in the application, such as scheduled tasks and heartbeat detection.\n\nApplication code uses <c>nanosleep</c> to achieve precise delay control when it needs to periodically perform certain checks or wait for external events. To optimize this, consider the following solutions:\n- Evaluate whether the frequency of scheduled tasks can be reduced.\n- Use condition variables instead of simple sleep waits to respond to event triggers more quickly.\n- If the wait is caused by I/O-intensive operations, consider optimizing the I/O path or improving I/O efficiency. Use the I/O diagnostic tools on the SysOM platform to further identify specific I/O bottlenecks.&quot;</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public string Data { get; set; }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>2D693121-C925-5154-8DF6-C09A8B369822</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
