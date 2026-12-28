// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyPropertyScheduleConfigRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the resource folder member accounts (Alibaba Cloud account).</para>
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
        /// <para>The collection frequency of Asset Fingerprints. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disabled. No periodic automatic collection of Asset Fingerprints is performed.</description></item>
        /// <item><description><b>1</b>: collected once every hour</description></item>
        /// <item><description><b>3</b>: collected once every 3 hours</description></item>
        /// <item><description><b>12</b>: collected once every 12 hours</description></item>
        /// <item><description><b>24</b>: collected once a day</description></item>
        /// <item><description><b>168</b>: collected once every 7 days</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("ScheduleTime")]
        [Validation(Required=false)]
        public string ScheduleTime { get; set; }

        /// <summary>
        /// <para>The type of Asset Fingerprints for which the automatic collection frequency is to be modified. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>scheduler_port_period</b>: listening ports</description></item>
        /// <item><description><b>scheduler_process_period</b>: running processes</description></item>
        /// <item><description><b>scheduler_account_period</b>: account assets</description></item>
        /// <item><description><b>scheduler_software_period</b>: software assets</description></item>
        /// <item><description><b>scheduler_cron_period</b>: scheduled tasks</description></item>
        /// <item><description><b>scheduler_sca_period</b>: middleware, databases, and web services</description></item>
        /// <item><description><b>scheduler_autorun_period</b>: startup items</description></item>
        /// <item><description><b>scheduler_lkm_period</b>: kernel modules</description></item>
        /// <item><description><b>scheduler_sca_proxy_period</b>: web sites</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>scheduler_port_period</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
