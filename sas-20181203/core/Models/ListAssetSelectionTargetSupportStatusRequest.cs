// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListAssetSelectionTargetSupportStatusRequest : TeaModel {
        /// <summary>
        /// <para>The business type of asset selection. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>TEST</b>: Testing.</description></item>
        /// <item><description><b>AGENTLESS_CYCLE_CONFIG</b>: Agentless periodic scan configuration.</description></item>
        /// <item><description><b>VIRUS_SCAN_CYCLE_CONFIG</b>: Periodic virus scan configuration.</description></item>
        /// <item><description><b>VIRUS_SCAN_CYCLE_SYSTEM_CONFIG</b>: Periodic virus scan configuration for system paths.</description></item>
        /// <item><description><b>VIRUS_SCAN_CYCLE_CUSTOM_CONFIG</b>: Periodic virus scan configuration for custom paths.</description></item>
        /// <item><description><b>VIRUS_SCAN_ONCE_TASK</b>: One-time virus scan task.</description></item>
        /// <item><description><b>COMMON_GT_BASIC_ONCE_SELECTION</b>: General paid asset selection.</description></item>
        /// <item><description><b>FILE_PROTECT_RULE_SWITCH_TYPE_[ID]</b>: Core file monitoring.</description></item>
        /// <item><description><b>AGENTLESS_SCAN_CYCLE_CONFIG_INSTANCE</b>: Agentless detection configuration.</description></item>
        /// <item><description><b>CSPM_CHECK_SCOPE_CONFIG</b>: Cloud Security Posture Management (CSPM) check scope configuration.</description></item>
        /// <item><description><b>AGENTLESS_SCAN_ONCE_TASK_[ID]</b>: One-time agentless detection task.</description></item>
        /// <item><description><b>UNKNOWN_THREAT_DETECT_CONFIG_[ID]</b>: Unknown threat detection (EDR) configuration.
        /// For values with [ID], append the specific configuration ID. Currently, support verification applies only to the UNKNOWN_THREAT_DETECT_CONFIG_ prefix. All other types are supported by default.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>VIRUS_SCAN_CYCLE_CONFIG</para>
        /// </summary>
        [NameInMap("BusinessType")]
        [Validation(Required=false)]
        public string BusinessType { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The list of assets to query. You can specify up to 100 assets. If this parameter is empty, an empty list is returned. The assets must belong to the current account.</para>
        /// </summary>
        [NameInMap("TargetList")]
        [Validation(Required=false)]
        public List<string> TargetList { get; set; }

    }

}
