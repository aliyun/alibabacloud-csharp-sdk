// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class UpdateRecoveryPlanRequest : TeaModel {
        /// <summary>
        /// <para>The details of the recovery plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;groups&quot;: [
        ///         {
        ///             &quot;name&quot;: &quot;Group-1&quot;,
        ///             &quot;id&quot;: &quot;Group-1&quot;,
        ///             &quot;servers&quot;: [
        ///                 {
        ///                     &quot;name&quot;: &quot;sr-xxxxxxxxxxxxxxxxxx&quot;,
        ///                     &quot;serverId&quot;: &quot;sr-xxxxxxxxxxxxxxxxxx&quot;,
        ///                     &quot;testFailoverAction&quot;: {
        ///                         &quot;eipAddressId&quot;: &quot;&quot;,
        ///                         &quot;recoveryPostScriptContent&quot;: &quot;&quot;,
        ///                         &quot;recoveryPostScriptType&quot;: &quot;POWERSHELL&quot;,
        ///                         &quot;recoveryInstanceName&quot;: &quot;HDR_Recovery-sr-xxxxxxxxxxxxxxxxxx-tfo&quot;,
        ///                         &quot;recoveryCpu&quot;: 2,
        ///                         &quot;recoveryMemory&quot;: 4294967296,
        ///                         &quot;recoveryUseEssd&quot;: false,
        ///                         &quot;recoveryUseSsd&quot;: false,
        ///                         &quot;recoveryReserveIp&quot;: false,
        ///                         &quot;recoveryUseDhcp&quot;: true,
        ///                         &quot;recoveryIpAddress&quot;: &quot;&quot;,
        ///                         &quot;recoveryNetwork&quot;: &quot;vsw-xxxxxxxxxxxxxxxxxx&quot;
        ///                     },
        ///                     &quot;testCleanupAction&quot;: {},
        ///                     &quot;changeRecoveryPointAction&quot;: {
        ///                         &quot;eipAddressId&quot;: &quot;&quot;,
        ///                         &quot;recoveryPostScriptContent&quot;: &quot;&quot;,
        ///                         &quot;recoveryPostScriptType&quot;: &quot;POWERSHELL&quot;,
        ///                         &quot;recoveryInstanceName&quot;: &quot;HDR_Recovery-sr-xxxxxxxxxxxxxxxxxx-cpr&quot;,
        ///                         &quot;recoveryCpu&quot;: 2,
        ///                         &quot;recoveryMemory&quot;: 4294967296,
        ///                         &quot;recoveryUseEssd&quot;: false,
        ///                         &quot;recoveryUseSsd&quot;: false,
        ///                         &quot;recoveryReserveIp&quot;: false,
        ///                         &quot;recoveryUseDhcp&quot;: true,
        ///                         &quot;recoveryIpAddress&quot;: &quot;&quot;,
        ///                         &quot;recoveryNetwork&quot;: &quot;vsw-xxxxxxxxxxxxxxxxxx&quot;
        ///                     },
        ///                     &quot;forcedFailoverAction&quot;: {
        ///                         &quot;eipAddressId&quot;: &quot;&quot;,
        ///                         &quot;recoveryPostScriptContent&quot;: &quot;&quot;,
        ///                         &quot;recoveryPostScriptType&quot;: &quot;POWERSHELL&quot;,
        ///                         &quot;recoveryInstanceName&quot;: &quot;HDR_Recovery-sr-xxxxxxxxxxxxxxxxxx-ffo&quot;,
        ///                         &quot;recoveryCpu&quot;: 2,
        ///                         &quot;recoveryMemory&quot;: 4294967296,
        ///                         &quot;recoveryUseEssd&quot;: false,
        ///                         &quot;recoveryUseSsd&quot;: false,
        ///                         &quot;recoveryReserveIp&quot;: false,
        ///                         &quot;recoveryUseDhcp&quot;: true,
        ///                         &quot;recoveryIpAddress&quot;: &quot;&quot;,
        ///                         &quot;recoveryNetwork&quot;: &quot;vsw-xxxxxxxxxxxxxxxxxx&quot;
        ///                     }
        ///                 }
        ///             ]
        ///         }
        ///     ]
        /// }</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The name of the recovery plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the recovery plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rp-xxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("RecoveryPlanId")]
        [Validation(Required=false)]
        public string RecoveryPlanId { get; set; }

    }

}
