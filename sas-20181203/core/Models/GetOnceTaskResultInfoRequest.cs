// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetOnceTaskResultInfoRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The member accounts are Alibaba Cloud accounts.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>176618589410****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The ID of the scan task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9dfa3a7eb9547781632785b49003****</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The node name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CLIENT_PROBLEM_CHECK</b>: Client troubleshooting node.</description></item>
        /// <item><description><b>CLIENT_DEV_OPS</b>: Cloud O&amp;M node.</description></item>
        /// <item><description><b>ASSET_SECURITY_CHECK</b>: Asset collection node.</description></item>
        /// <item><description><b>ASSETS_COLLECTION</b>: Asset Fingerprints collection node.</description></item>
        /// <item><description><b>IMAGE_SCAN</b>: Container image scan node.</description></item>
        /// <item><description><b>AI_SECURITY_CHECK</b>: AI asset synchronization node.</description></item>
        /// <item><description><b>IDC_PROBE_SCAN</b>: IDC probe scan node.</description></item>
        /// <item><description><b>ATTACK_SURFACE_SCAN</b>: Attack surface border asset scan node.</description></item>
        /// <item><description><b>ASSET_EXPOSURE_SCAN</b>: Asset exposure scan node.</description></item>
        /// <item><description><b>VUL_CHECK_TASK</b>: Vulnerability scanning node.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ASSETS_COLLECTION</para>
        /// </summary>
        [NameInMap("TaskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

        /// <summary>
        /// <para>The node type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CLIENT_PROBLEM_CHECK</b>: Client troubleshooting node.</description></item>
        /// <item><description><b>CLIENT_DEV_OPS</b>: Cloud O&amp;M node.</description></item>
        /// <item><description><b>ASSET_SECURITY_CHECK</b>: Asset collection node.</description></item>
        /// <item><description><b>ASSETS_COLLECTION</b>: Asset Fingerprints collection node.</description></item>
        /// <item><description><b>IMAGE_SCAN</b>: Container image scan node.</description></item>
        /// <item><description><b>AI_SECURITY_CHECK</b>: AI asset synchronization node.</description></item>
        /// <item><description><b>IDC_PROBE_SCAN</b>: IDC probe scan node.</description></item>
        /// <item><description><b>ATTACK_SURFACE_SCAN</b>: Attack surface border asset scan node.</description></item>
        /// <item><description><b>ASSET_EXPOSURE_SCAN</b>: Asset exposure scan node.</description></item>
        /// <item><description><b>VUL_CHECK_TASK</b>: Vulnerability scanning node.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ASSETS_COLLECTION</para>
        /// </summary>
        [NameInMap("TaskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

    }

}
