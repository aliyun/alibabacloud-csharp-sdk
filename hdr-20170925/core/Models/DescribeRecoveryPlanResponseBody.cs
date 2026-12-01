// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeRecoveryPlanResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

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
        /// <para>The direction of the recovery plan. Valid value: <b>forward</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>forward</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The name of the recovery plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the recovery plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rp-xxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("RecoveryPlanId")]
        [Validation(Required=false)]
        public string RecoveryPlanId { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6F3884EC-AECB-52EF-AFE3-BC13A9688DEB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status of the recovery plan. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>creating</b>: Creating.</description></item>
        /// <item><description><b>updating</b>: Updating.</description></item>
        /// <item><description><b>deleting</b>: Deleting.</description></item>
        /// <item><description><b>failed</b>: Failed.</description></item>
        /// <item><description><b>init</b>: Initialized.</description></item>
        /// <item><description><b>running</b>: Running.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>init</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
