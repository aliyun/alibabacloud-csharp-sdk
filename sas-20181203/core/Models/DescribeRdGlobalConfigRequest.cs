// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeRdGlobalConfigRequest : TeaModel {
        /// <summary>
        /// <para>The code of the global configuration item. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PropertyScheduleConfig</b>: the scheduled collection configuration for Asset Fingerprints.</description></item>
        /// <item><description><b>AssetRefreshConfig</b>: the custom cycle configuration for asset refresh.</description></item>
        /// <item><description><b>SuspiciousOverallConfig</b>: the proactive defense switch configuration.</description></item>
        /// <item><description><b>CommonOverallConfig</b>: the general global switch configuration.</description></item>
        /// <item><description><b>ClientConfSetup</b>: the client resource configuration.</description></item>
        /// <item><description><b>ServiceTrailStatus</b>: the ActionTrail data delivery (service trail) switch.</description></item>
        /// <item><description><b>PostPaidAutoBindConfig</b>: the automatic edition binding configuration for pay-as-you-go servers.
        /// This parameter is required. If this parameter is left empty, an invalid parameter error is returned.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CommonOverallConfig</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The source IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39.161.XX.XX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

        /// <summary>
        /// <para>The code of the child configuration item. This parameter is optional and is used together with Code to locate a global configuration record. The valid values are determined by the convention when you invoke the API.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sub-config-demo</para>
        /// </summary>
        [NameInMap("SubCode")]
        [Validation(Required=false)]
        public string SubCode { get; set; }

    }

}
