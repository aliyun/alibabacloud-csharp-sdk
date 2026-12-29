// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLTrajectory : TeaModel {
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
        /// <para>The trajectory index.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("SampleIndex")]
        [Validation(Required=false)]
        public string SampleIndex { get; set; }

        /// <summary>
        /// <para>A value of trained indicates that training is complete, eval indicates an evaluation trajectory, discarded indicates a discarded trajectory, and cancelled indicates a canceled trajectory. An empty string indicates that the terminal state is not yet recorded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>trained</para>
        /// </summary>
        [NameInMap("TerminalState")]
        [Validation(Required=false)]
        public string TerminalState { get; set; }

        /// <summary>
        /// <para>The number of trace lines.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TraceCount")]
        [Validation(Required=false)]
        public long? TraceCount { get; set; }

    }

}
