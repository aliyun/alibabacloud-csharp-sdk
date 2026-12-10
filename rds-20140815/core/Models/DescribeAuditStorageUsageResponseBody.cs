// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeAuditStorageUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The billing eligibility frozen for the hour.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Billable")]
        [Validation(Required=false)]
        public bool? Billable { get; set; }

        /// <summary>
        /// <para>The most recently sampled billable bytes. This value is not the billed amount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("BillableStorageBytes")]
        [Validation(Required=false)]
        public long? BillableStorageBytes { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-example</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The end time of the attributed hour in UNIX seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("HourEndUtc")]
        [Validation(Required=false)]
        public long? HourEndUtc { get; set; }

        /// <summary>
        /// <para>The start time of the attributed hour in UNIX seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("HourStartUtc")]
        [Validation(Required=false)]
        public long? HourStartUtc { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000000</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The actual end time of the sampling in UNIX seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SampleFinishedAtUtc")]
        [Validation(Required=false)]
        public long? SampleFinishedAtUtc { get; set; }

        /// <summary>
        /// <para>The actual start time of the sampling in UNIX seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SampleStartedAtUtc")]
        [Validation(Required=false)]
        public long? SampleStartedAtUtc { get; set; }

        /// <summary>
        /// <para>The account sealing time in UNIX seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SealedAtUtc")]
        [Validation(Required=false)]
        public long? SealedAtUtc { get; set; }

        /// <summary>
        /// <para>The total physical bytes of data. This field is empty when data collection is pending.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("StorageBytes")]
        [Validation(Required=false)]
        public long? StorageBytes { get; set; }

        /// <summary>
        /// <para>PENDING/CURRENT/STALE</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("UsageStatus")]
        [Validation(Required=false)]
        public string UsageStatus { get; set; }

    }

}
