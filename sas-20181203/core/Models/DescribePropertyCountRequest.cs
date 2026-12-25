// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribePropertyCountRequest : TeaModel {
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The fingerprint type. Separate multiple values with commas. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>port</b>: Port.</description></item>
        /// <item><description><b>process</b>: Process.</description></item>
        /// <item><description><b>software</b>: Software.</description></item>
        /// <item><description><b>user</b>: Account.</description></item>
        /// <item><description><b>cron</b>: Scheduled task.</description></item>
        /// <item><description><b>sca</b>: Middleware.</description></item>
        /// <item><description><b>web</b>: Website.</description></item>
        /// <item><description><b>database</b>: Database.</description></item>
        /// <item><description><b>lkm</b>: Kernel module.</description></item>
        /// <item><description><b>autorun</b>: Startup item.</description></item>
        /// <item><description><b>web_server</b>: Web service.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>port,process</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The UUIDs of the assets to query. Separate multiple UUIDs with commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9658314a-7609-4426-afc4-2c924072****,
        /// 9658314a-7609-4426-afc4-2c924072****</para>
        /// </summary>
        [NameInMap("UuidList")]
        [Validation(Required=false)]
        public string UuidList { get; set; }

    }

}
