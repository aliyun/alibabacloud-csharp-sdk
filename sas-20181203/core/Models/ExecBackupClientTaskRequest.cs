// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ExecBackupClientTaskRequest : TeaModel {
        /// <summary>
        /// <para>The execution type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ExecuteBackupPlan</b>: Executes a backup.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ExecuteBackupPlan</para>
        /// </summary>
        [NameInMap("ExecType")]
        [Validation(Required=false)]
        public string ExecType { get; set; }

        /// <summary>
        /// <para>The ID of the policy for which you want to execute the task.</para>
        /// <remarks>
        /// <para>Call the <a href="~~DescribeBackupPolicies~~">DescribeBackupPolicies</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("PolicyId")]
        [Validation(Required=false)]
        public long? PolicyId { get; set; }

        /// <summary>
        /// <para>The list of UUIDs of the servers on which you want to execute the task.</para>
        /// <remarks>
        /// <para>Call the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("UuidList")]
        [Validation(Required=false)]
        public List<string> UuidList { get; set; }

    }

}
