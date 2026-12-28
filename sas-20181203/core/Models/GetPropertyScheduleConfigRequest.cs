// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetPropertyScheduleConfigRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The ID is an Alibaba Cloud account ID.</para>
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
        /// <para>The type of the Asset Fingerprints for which the automatic collection frequency is configured. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>scheduler_port_period</b>: listening ports</description></item>
        /// <item><description><b>scheduler_process_period</b>: running processes</description></item>
        /// <item><description><b>scheduler_account_period</b>: account assets</description></item>
        /// <item><description><b>scheduler_software_period</b>: software assets</description></item>
        /// <item><description><b>scheduler_cron_period</b>: scheduled nodes</description></item>
        /// <item><description><b>scheduler_sca_period</b>: middleware</description></item>
        /// <item><description><b>scheduler_autorun_period</b>: startup items</description></item>
        /// <item><description><b>scheduler_lkm_period</b>: kernel modules</description></item>
        /// <item><description><b>scheduler_sca_proxy_period</b>: web sites</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>scheduler_sca_period</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The UUID of the server to query.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>50d213b4-3a35-427a-b8a5-04b0c7e1****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
