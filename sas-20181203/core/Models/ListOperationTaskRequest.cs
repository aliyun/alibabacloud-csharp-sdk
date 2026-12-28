// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListOperationTaskRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the check item.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListCheckResult~~">ListCheckResult</a> operation to obtain the check item ID.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>76</para>
        /// </summary>
        [NameInMap("CheckId")]
        [Validation(Required=false)]
        public long? CheckId { get; set; }

        /// <summary>
        /// <para>The page number of the current page returned in a paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The instance information of the operation task to query.</para>
        /// </summary>
        [NameInMap("OperationTaskInstances")]
        [Validation(Required=false)]
        public List<ListOperationTaskRequestOperationTaskInstances> OperationTaskInstances { get; set; }
        public class ListOperationTaskRequestOperationTaskInstances : TeaModel {
            /// <summary>
            /// <para>The instance ID of the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>am-bp1vy2yaj1nvx****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The region ID of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The cloud asset vendor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALIYUN</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public string Vendor { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries to return on each page in a paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The list of task statuses. Separate multiple statuses with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>INIT</b>: initialized</description></item>
        /// <item><description><b>FAIL</b>: failed</description></item>
        /// <item><description><b>THROTTLING</b>: throttled</description></item>
        /// <item><description><b>IN_BACKUP</b>: backing up</description></item>
        /// <item><description><b>BACKED_UP</b>: backed up</description></item>
        /// <item><description><b>BACKUP_FAIL</b>: backup failed</description></item>
        /// <item><description><b>REPAIRING</b>: repairing</description></item>
        /// <item><description><b>REPAIR_SUCCESS</b>: repair succeeded</description></item>
        /// <item><description><b>REPAIR_FAIL</b>: repair failed</description></item>
        /// <item><description><b>REPAIR_SUCCESS_VERIFYING</b>: verifying repair success</description></item>
        /// <item><description><b>REPAIR_SUCCESS_UNVERIFIED</b>: repair success verification failed</description></item>
        /// <item><description><b>REPAIR_SUCCESS_VERIFIED</b>: repair success verified</description></item>
        /// <item><description><b>REPAIR_RE_EXECUTE</b>: re-executing repair</description></item>
        /// <item><description><b>ROLL_BACKING</b>: rolling back</description></item>
        /// <item><description><b>ROLL_BACKED</b>: rolled back</description></item>
        /// <item><description><b>ROLL_BACK_FAIL</b>: rollback failed</description></item>
        /// <item><description><b>ROLL_BACK_INIT</b>: rollback initiated</description></item>
        /// <item><description><b>ROLL_BACK_VERIFYING</b>: verifying rollback success</description></item>
        /// <item><description><b>ROLL_BACK_UNVERIFIED</b>: rollback success verification failed</description></item>
        /// <item><description><b>ROLL_BACK_VERIFIED</b>: rollback success verified</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Statuses")]
        [Validation(Required=false)]
        public List<string> Statuses { get; set; }

        /// <summary>
        /// <para>The ID of the task to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d7b2acf8d362742123e4a84e1bf8****</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The type of the operation task to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>REPAIR: repair</description></item>
        /// <item><description>ROLLBACK: rollback</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>REPAIR</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
