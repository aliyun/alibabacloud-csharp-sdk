// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class RunPipelineRequest : TeaModel {
        /// <summary>
        /// <para>The backfill configuration. If provided, you must specify a start time and an end time, with a maximum span of 30 days. If omitted, the standard run semantics apply.</para>
        /// </summary>
        [NameInMap("backfill")]
        [Validation(Required=false)]
        public RunPipelineRequestBackfill Backfill { get; set; }
        public class RunPipelineRequestBackfill : TeaModel {
            /// <summary>
            /// <para>The UUID v4 for this confirmation, shared across all windows.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e806cf4b-3548-45cc-9404-0f1567aa2147</para>
            /// </summary>
            [NameInMap("backfillId")]
            [Validation(Required=false)]
            public string BackfillId { get; set; }

            /// <summary>
            /// <para>The UUID v4 for single-window submission, which remains unchanged during network retries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>239ec39b-ed3a-42ba-b41a-56034edc82d6</para>
            /// </summary>
            [NameInMap("clientToken")]
            [Validation(Required=false)]
            public string ClientToken { get; set; }

            /// <summary>
            /// <para>The saved pipeline version confirmed by the user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("expectedVersion")]
            [Validation(Required=false)]
            public int? ExpectedVersion { get; set; }

            /// <summary>
            /// <para>The business key columns used to match the original table. You must select at least one column. Records are considered identical only if the values of all selected columns are the same.</para>
            /// </summary>
            [NameInMap("keyColumns")]
            [Validation(Required=false)]
            public List<string> KeyColumns { get; set; }

            /// <summary>
            /// <para>The conflict resolution policy for business keys. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>SkipExisting: Skips existing records.</description></item>
            /// <item><description>UpdateExisting: Updates only the changed writable columns when the business key uniquely matches.
            /// Both policies insert missing records. Default value: SkipExisting. When overwriting, you must retain at least one updatable non-business key field.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SkipExisting</para>
            /// </summary>
            [NameInMap("onConflict")]
            [Validation(Required=false)]
            public string OnConflict { get; set; }

        }

        /// <summary>
        /// <para>The start time of the data processing window in UNIX seconds. This parameter is required for SQL pipelines and time window-based WorkItem sources. It can be omitted for checkpoint-based WorkItem sources such as Dataset and Logstore Pull.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735660800</para>
        /// </summary>
        [NameInMap("fromTime")]
        [Validation(Required=false)]
        public long? FromTime { get; set; }

        /// <summary>
        /// <para>The output control settings. SQL pipelines support overriding these settings. WorkItem pipelines use the saved sink configurations and must keep the default values.</para>
        /// </summary>
        [NameInMap("output")]
        [Validation(Required=false)]
        public RunPipelineRequestOutput Output { get; set; }
        public class RunPipelineRequestOutput : TeaModel {
            /// <summary>
            /// <para>Specifies whether to write data to the destination dataset. Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("dataset")]
            [Validation(Required=false)]
            public bool? Dataset { get; set; }

            /// <summary>
            /// <para>Specifies whether to return inline results in the response. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("inline")]
            [Validation(Required=false)]
            public bool? Inline { get; set; }

        }

        /// <summary>
        /// <para>The end time of the data processing window in UNIX seconds. This parameter must be provided together with fromTime and must be greater than fromTime when a time window is applicable. It can be omitted for checkpoint-based WorkItem sources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735747200</para>
        /// </summary>
        [NameInMap("toTime")]
        [Validation(Required=false)]
        public long? ToTime { get; set; }

    }

}
