// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictDetection : TeaModel {
        /// <summary>
        /// <para>The time when the detection succeeded or failed, in ISO 8601 format with time zone. This field is empty while the detection is running.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:02:07+08:00</para>
        /// </summary>
        [NameInMap("completedAt")]
        [Validation(Required=false)]
        public string CompletedAt { get; set; }

        /// <summary>
        /// <para>The opaque identifier of the most recent detection. This is not a credential for querying arbitrary historical tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>det-20261117-0001</para>
        /// </summary>
        [NameInMap("detectionId")]
        [Validation(Required=false)]
        public string DetectionId { get; set; }

        /// <summary>
        /// <para>The number of evaluations. The same identity can be evaluated multiple times, so this value does not equal the final number of deduplicated objects.</para>
        /// 
        /// <b>Example:</b>
        /// <para>256</para>
        /// </summary>
        [NameInMap("evaluatedCount")]
        [Validation(Required=false)]
        public long? EvaluatedCount { get; set; }

        /// <summary>
        /// <para>The sanitized failure description. When a failure occurs, a security code and a general description are returned. This does not include SQL statements, raw configurations, credentials, or parsed causes. This field can be empty for other states.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("failure")]
        [Validation(Required=false)]
        public AlertTargetConflictFailure Failure { get; set; }

        /// <summary>
        /// <para>The detection phase. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>READ_AND_COMPARE: Read and compare.</description></item>
        /// <item><description>FINALIZE: Freeze results and summarize.</description></item>
        /// <item><description>PUBLISH: Atomic publishing.
        /// This field can be empty when the detection is queued.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLISH</para>
        /// </summary>
        [NameInMap("phase")]
        [Validation(Required=false)]
        public string Phase { get; set; }

        /// <summary>
        /// <para>The progress count of processed source rows. This is not the total number of independent objects and cannot be used to calculate an exact percentage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>128</para>
        /// </summary>
        [NameInMap("processedRows")]
        [Validation(Required=false)]
        public long? ProcessedRows { get; set; }

        /// <summary>
        /// <para>The time when the detection was persistently accepted, in ISO 8601 format with time zone. This does not indicate that reading has started.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:00:02+08:00</para>
        /// </summary>
        [NameInMap("queuedAt")]
        [Validation(Required=false)]
        public string QueuedAt { get; set; }

        /// <summary>
        /// <para>The time when reading was completed, in ISO 8601 format with time zone. This field is empty if reading is not completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:02:07+08:00</para>
        /// </summary>
        [NameInMap("readCompletedAt")]
        [Validation(Required=false)]
        public string ReadCompletedAt { get; set; }

        /// <summary>
        /// <para>The time when reading started, in ISO 8601 format with time zone. This is not the account-wide consistency snapshot time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:00:02+08:00</para>
        /// </summary>
        [NameInMap("readStartedAt")]
        [Validation(Required=false)]
        public string ReadStartedAt { get; set; }

        /// <summary>
        /// <para>The time when the detection started, in ISO 8601 format with time zone. This field is empty if the detection has not started.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-17T17:00:02+08:00</para>
        /// </summary>
        [NameInMap("startedAt")]
        [Validation(Required=false)]
        public string StartedAt { get; set; }

        /// <summary>
        /// <para>The detection status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>QUEUED: Persistently accepted.</description></item>
        /// <item><description>RUNNING: Detection in progress.</description></item>
        /// <item><description>SUCCESS: Full detection and successful publishing. This does not indicate the absence of conflicts.</description></item>
        /// <item><description>FAILED: Detection failed. The previous successful result remains unchanged.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
