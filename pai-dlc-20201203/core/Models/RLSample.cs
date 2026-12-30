// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLSample : TeaModel {
        /// <summary>
        /// <para>The global step to which the latest matched evaluation reward event belongs when GlobalStep or Task is specified. The value is returned as a decimal string. This field is omitted if the global step is not recorded for the event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("GlobalStep")]
        [Validation(Required=false)]
        public string GlobalStep { get; set; }

        /// <summary>
        /// <para>The detail of the latest event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>actor_parameters_updated</para>
        /// </summary>
        [NameInMap("LatestDetail")]
        [Validation(Required=false)]
        public string LatestDetail { get; set; }

        /// <summary>
        /// <para>The stage of the latest event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TRAIN_UPDATE</para>
        /// </summary>
        [NameInMap("LatestStage")]
        [Validation(Required=false)]
        public string LatestStage { get; set; }

        /// <summary>
        /// <para>The latest sample status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>COMPLETE</para>
        /// </summary>
        [NameInMap("LatestStatus")]
        [Validation(Required=false)]
        public string LatestStatus { get; set; }

        /// <summary>
        /// <para>The timestamp of the latest event in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1787293215480</para>
        /// </summary>
        [NameInMap("LatestTimestampMs")]
        [Validation(Required=false)]
        public long? LatestTimestampMs { get; set; }

        /// <summary>
        /// <para>The sample UID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>321fa56f-e1e5-4eb3-8047-db7a230c9a75</para>
        /// </summary>
        [NameInMap("PromptUid")]
        [Validation(Required=false)]
        public string PromptUid { get; set; }

        /// <summary>
        /// <para>The trajectory index represented as a numeric string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("SampleIndex")]
        [Validation(Required=false)]
        public string SampleIndex { get; set; }

        /// <summary>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description>trained: Training is completed.</description></item>
        /// <item><description>eval: Evaluation trajectory.</description></item>
        /// <item><description>discarded: Discarded.</description></item>
        /// <item><description>cancelled: Cancelled.
        /// An empty string indicates that the terminal state is not yet recorded.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>trained</para>
        /// </summary>
        [NameInMap("TerminalState")]
        [Validation(Required=false)]
        public string TerminalState { get; set; }

        /// <summary>
        /// <para>The number of event records for the trajectory within the query window. When GlobalStep or Task is specified, only matched evaluation reward events are counted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TraceCount")]
        [Validation(Required=false)]
        public long? TraceCount { get; set; }

    }

}
