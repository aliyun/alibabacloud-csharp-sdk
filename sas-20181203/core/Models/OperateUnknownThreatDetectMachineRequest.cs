// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class OperateUnknownThreatDetectMachineRequest : TeaModel {
        /// <summary>
        /// <para>The operation type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>restart_study</b>: Restarts learning.</description></item>
        /// <item><description><b>increment_study</b>: Performs incremental learning.</description></item>
        /// <item><description><b>change_status</b>: Changes the status.</description></item>
        /// </list>
        /// <para>This parameter is required. If it is not provided, the service returns an InvalidOperateType fault (HTTP 400) with the error message &quot;operateType must not be null!&quot;.</para>
        /// 
        /// <b>Example:</b>
        /// <para>restart_study</para>
        /// </summary>
        [NameInMap("OperateType")]
        [Validation(Required=false)]
        public string OperateType { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account). You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The target status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>monitoring</b>: Monitoring.</description></item>
        /// <item><description><b>blocking</b>: Blocking.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>monitoring</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The list of server UUIDs. This parameter is required. If it is not provided, the service returns an InvalidUuid fault (HTTP 400) with the error message &quot;uuid must not be null!&quot;. The UUIDs must belong to registered server assets under the current account. You can obtain the UUIDs by invoking the DescribeCloudCenterInstances operation. The assets must be connected to intelligent behavior analytics (unknown threat detection). The server verifies that each UUID has a corresponding server record under the current account. You cannot perform operations on assets that are not connected.</para>
        /// </summary>
        [NameInMap("UuidList")]
        [Validation(Required=false)]
        public List<string> UuidList { get; set; }

    }

}
