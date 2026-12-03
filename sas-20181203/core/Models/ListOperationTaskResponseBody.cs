// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListOperationTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of detailed instance information for the operation tasks.</para>
        /// </summary>
        [NameInMap("OperationTasks")]
        [Validation(Required=false)]
        public List<ListOperationTaskResponseBodyOperationTasks> OperationTasks { get; set; }
        public class ListOperationTaskResponseBodyOperationTasks : TeaModel {
            /// <summary>
            /// <para>The ID of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("CheckId")]
            [Validation(Required=false)]
            public long? CheckId { get; set; }

            /// <summary>
            /// <para>The name of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enable malicious host behavior defense</para>
            /// </summary>
            [NameInMap("CheckShowName")]
            [Validation(Required=false)]
            public string CheckShowName { get; set; }

            /// <summary>
            /// <para>The processing time of the task. The value is a UNIX timestamp. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1723173101010</para>
            /// </summary>
            [NameInMap("DealTime")]
            [Validation(Required=false)]
            public long? DealTime { get; set; }

            /// <summary>
            /// <para>The error code returned when the operation task fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BackUpScriptError</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>backUp script error</para>
            /// </summary>
            [NameInMap("ErrorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>Specifies whether the instance is released. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Released.</description></item>
            /// <item><description>false: Not released.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("InstanceFreed")]
            [Validation(Required=false)]
            public bool? InstanceFreed { get; set; }

            /// <summary>
            /// <para>The ID of the server instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-wz9abo6wgjmh4yep****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The timestamp of the latest check. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1723173101000</para>
            /// </summary>
            [NameInMap("LastCheckTime")]
            [Validation(Required=false)]
            public long? LastCheckTime { get; set; }

            /// <summary>
            /// <para>The region ID of the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shenzhen</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The repair type supported by the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Supports repair and rollback.</description></item>
            /// <item><description><b>2</b>: Supports repair but does not support rollback.</description></item>
            /// <item><description><b>3</b>: Redirects to a third-party platform for operations.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RepairSupportType")]
            [Validation(Required=false)]
            public int? RepairSupportType { get; set; }

            /// <summary>
            /// <para>The risk level of the scanned alert. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>high</b>: High risk.</description></item>
            /// <item><description><b>medium</b>: Medium risk.</description></item>
            /// <item><description><b>low</b>: Low risk.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>high</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The ID of the root task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>01db51b0e5307bb703a22611c86f****</para>
            /// </summary>
            [NameInMap("RootTaskId")]
            [Validation(Required=false)]
            public string RootTaskId { get; set; }

            /// <summary>
            /// <para>The status of the task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>INIT</b>: Initialized.</description></item>
            /// <item><description><b>FAIL</b>: Processing failed.</description></item>
            /// <item><description><b>THROTTLING</b>: Repairing concurrently.</description></item>
            /// <item><description><b>IN_BACKUP</b>: Backing up.</description></item>
            /// <item><description><b>BACKED_UP</b>: Backed up.</description></item>
            /// <item><description><b>BACKUP_FAIL</b>: Backup failed.</description></item>
            /// <item><description><b>REPAIRING</b>: Repairing.</description></item>
            /// <item><description><b>REPAIR_SUCCESS</b>: Repair succeeded.</description></item>
            /// <item><description><b>REPAIR_FAIL</b>: Repair failed.</description></item>
            /// <item><description><b>REPAIR_SUCCESS_VERIFYING</b>: Verifying repair success.</description></item>
            /// <item><description><b>REPAIR_SUCCESS_UNVERIFIED</b>: Verification of repair success failed.</description></item>
            /// <item><description><b>REPAIR_SUCCESS_VERIFIED</b>: Verification of repair success succeeded.</description></item>
            /// <item><description><b>REPAIR_RE_EXECUTE</b>: Re-executing repair.</description></item>
            /// <item><description><b>ROLL_BACKING</b>: Rolling back.</description></item>
            /// <item><description><b>ROLL_BACKED</b>: Rolled back.</description></item>
            /// <item><description><b>ROLL_BACK_FAIL</b>: Rollback failed.</description></item>
            /// <item><description><b>ROLL_BACK_INIT</b>: Rollback initiated.</description></item>
            /// <item><description><b>ROLL_BACK_VERIFYING</b>: Verifying rollback success.</description></item>
            /// <item><description><b>ROLL_BACK_UNVERIFIED</b>: Verification of rollback success failed.</description></item>
            /// <item><description><b>ROLL_BACK_VERIFIED</b>: Rollback success verified.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>REPAIRING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The display status of the repair task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Rollback verified</para>
            /// </summary>
            [NameInMap("StatusShowName")]
            [Validation(Required=false)]
            public string StatusShowName { get; set; }

            /// <summary>
            /// <para>Specifies whether rollback is supported. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Supported.</description></item>
            /// <item><description>false: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("SupportRollBack")]
            [Validation(Required=false)]
            public bool? SupportRollBack { get; set; }

            /// <summary>
            /// <para>The ID of the operation task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5bb1a313f9924b728b3c12e007c1****</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The type of the operation task to query. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>REPAIR: Repair.</description></item>
            /// <item><description>ROLLBACK: Rollback.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>REPAIR</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The paging information for a paging query.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListOperationTaskResponseBodyPageInfo PageInfo { get; set; }
        public class ListOperationTaskResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries returned on the current page in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The maximum number of entries to return on each page in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>149</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3956048F-9D73-5EDB-834B-4827BB48****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
