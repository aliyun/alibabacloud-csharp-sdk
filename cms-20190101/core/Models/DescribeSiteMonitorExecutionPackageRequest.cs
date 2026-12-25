// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DescribeSiteMonitorExecutionPackageRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the query interval, specified as a UNIX timestamp in milliseconds. If either StartTime or EndTime is not specified, the data from the last 10 minutes is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1798011060000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The source IP address of the detection point used for the task execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.0.2.24</para>
        /// </summary>
        [NameInMap("ProbeIp")]
        [Validation(Required=false)]
        public string ProbeIp { get; set; }

        /// <summary>
        /// <para>The start time of the query interval, specified as a UNIX timestamp in milliseconds. If either StartTime or EndTime is not specified, the data from the last 10 minutes is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1798011000000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The ID of the site monitoring task to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6f79d2a1-4b5c-48e2-9d13-0ac57f6b802e</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The transaction ID of a single execution of the site monitoring task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b2464c8e-91de-4a20-8f37-6c28e0a5791b</para>
        /// </summary>
        [NameInMap("TransactionId")]
        [Validation(Required=false)]
        public string TransactionId { get; set; }

    }

}
