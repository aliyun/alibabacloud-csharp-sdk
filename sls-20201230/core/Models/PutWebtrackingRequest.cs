// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class PutWebtrackingRequest : TeaModel {
        /// <summary>
        /// <para>The list of log entries. Each element is a JSON object that represents a log entry.</para>
        /// <remarks>
        /// <para><b>Note</b> The time of a log entry collected by Web Tracking is the time when the log entry reaches the server. You do not need to specify the <b>time</b> field in each log entry. If this field exists, it is overwritten by the server with the arrival time of the log entry.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("__logs__")]
        [Validation(Required=false)]
        public List<Dictionary<string, string>> Logs { get; set; }

        /// <summary>
        /// <para>The source of the log.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>source</para>
        /// </summary>
        [NameInMap("__source__")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The tags.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;tag1&quot;: &quot;value1&quot;,
        ///     &quot;tag2&quot;: &quot;value2&quot;
        /// }</para>
        /// </summary>
        [NameInMap("__tags__")]
        [Validation(Required=false)]
        public Dictionary<string, string> Tags { get; set; }

        /// <summary>
        /// <para>The topic of the log.</para>
        /// 
        /// <b>Example:</b>
        /// <para>topic</para>
        /// </summary>
        [NameInMap("__topic__")]
        [Validation(Required=false)]
        public string Topic { get; set; }

    }

}
