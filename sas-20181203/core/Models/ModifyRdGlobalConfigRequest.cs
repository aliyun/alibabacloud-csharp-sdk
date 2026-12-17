// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyRdGlobalConfigRequest : TeaModel {
        /// <summary>
        /// <para>The code of the global configuration item. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PropertyScheduleConfig</b>: the scheduled collection configuration for Asset Fingerprints.</description></item>
        /// <item><description><b>AssetRefreshConfig</b>: the custom refresh cycle configuration for assets.</description></item>
        /// <item><description><b>SuspiciousOverallConfig</b>: the proactive defense switch configuration.</description></item>
        /// <item><description><b>CommonOverallConfig</b>: the general global switch configuration.</description></item>
        /// <item><description><b>ClientConfSetup</b>: the client resource configuration.</description></item>
        /// <item><description><b>ServiceTrailStatus</b>: the switch for ActionTrail data delivery (service trail).</description></item>
        /// <item><description><b>PostPaidAutoBindConfig</b>: the automatic version binding for pay-as-you-go servers.
        /// This parameter is required. If you leave this parameter empty, an invalid parameter error is returned.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ServiceTrailStatus</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The value of the configuration item. The format varies based on the Code parameter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PropertyScheduleConfig</b> and <b>AssetRefreshConfig</b>: a JSON array string.</description></item>
        /// <item><description><b>SuspiciousOverallConfig</b> and <b>CommonOverallConfig</b>: a JSON object string that contains Type, Config, and NoTargetAsOn.</description></item>
        /// <item><description><b>ClientConfSetup</b>: a JSON object string that contains StrategyTag, StrategyConfig, and StrategyTagValue.</description></item>
        /// <item><description><b>ServiceTrailStatus</b>: a JSON object string that contains Config. Valid values for Config: on and off.</description></item>
        /// <item><description><b>PostPaidAutoBindConfig</b>: an integer string.
        /// This parameter is required. If you leave this parameter empty, an invalid parameter error is returned.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Config&quot;:&quot;on&quot;}</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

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
        /// <para>The code of the child configuration item. This parameter is optional and is used together with the Code parameter to locate a global configuration record. The valid values are determined by the invoke convention.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sub-config-demo</para>
        /// </summary>
        [NameInMap("SubCode")]
        [Validation(Required=false)]
        public string SubCode { get; set; }

    }

}
