// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class JobStatus : TeaModel {
        /// <summary>
        /// <para>The current status of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>STARTING: Starting.</description></item>
        /// <item><description>RUNNING: Running.</description></item>
        /// <item><description>CANCELLING: Stopping.</description></item>
        /// <item><description>FAILED: Failed.</description></item>
        /// <item><description>CANCELLED: Stopped.</description></item>
        /// <item><description>FINISHED: Completed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>RUNNING</para>
        /// </summary>
        [NameInMap("currentJobStatus")]
        [Validation(Required=false)]
        public string CurrentJobStatus { get; set; }

        /// <summary>
        /// <para>The instance failure information. This data structure has a value when the job status is FAILED.</para>
        /// </summary>
        [NameInMap("failure")]
        [Validation(Required=false)]
        public JobFailure Failure { get; set; }

        /// <summary>
        /// <para>The health score. The value ranges from 0 to 100 when it is not empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("healthScore")]
        [Validation(Required=false)]
        public int? HealthScore { get; set; }

        /// <summary>
        /// <para>The risk level.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RISK_LEVEL_LOW</para>
        /// </summary>
        [NameInMap("riskLevel")]
        [Validation(Required=false)]
        public string RiskLevel { get; set; }

        /// <summary>
        /// <para>The instance running information. This data structure has a value when the job status is RUNNING.</para>
        /// </summary>
        [NameInMap("running")]
        [Validation(Required=false)]
        public JobStatusRunning Running { get; set; }

    }

}
