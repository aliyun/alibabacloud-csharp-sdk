// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetLastOnceTaskInfoRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The source from which the task is added.</para>
        /// 
        /// <b>Example:</b>
        /// <para>console_batch</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The node name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CLIENT_PROBLEM_CHECK</b>: client troubleshooting node</description></item>
        /// <item><description><b>CLIENT_DEV_OPS</b>: cloud O&amp;M node</description></item>
        /// <item><description><b>ASSET_SECURITY_CHECK</b>: asset collection node</description></item>
        /// <item><description><b>ASSETS_COLLECTION</b>: Asset Fingerprints collection node</description></item>
        /// <item><description><b>IMAGE_SCAN</b>: container image scan node</description></item>
        /// <item><description><b>AI_SECURITY_CHECK</b>: AI asset synchronization node</description></item>
        /// <item><description><b>IDC_PROBE_SCAN</b>: IDC probe scan node</description></item>
        /// <item><description><b>ATTACK_SURFACE_SCAN</b>: attack surface border asset scan node</description></item>
        /// <item><description><b>ASSET_EXPOSURE_SCAN</b>: asset exposure scan node</description></item>
        /// <item><description><b>VUL_CHECK_TASK</b>: vulnerability scanning node</description></item>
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
        /// <item><description><b>CLIENT_PROBLEM_CHECK</b>: client troubleshooting node</description></item>
        /// <item><description><b>CLIENT_DEV_OPS</b>: cloud O&amp;M node</description></item>
        /// <item><description><b>ASSET_SECURITY_CHECK</b>: asset collection node</description></item>
        /// <item><description><b>ASSETS_COLLECTION</b>: Asset Fingerprints collection node</description></item>
        /// <item><description><b>IMAGE_SCAN</b>: container image scan node</description></item>
        /// <item><description><b>AI_SECURITY_CHECK</b>: AI asset synchronization node</description></item>
        /// <item><description><b>IDC_PROBE_SCAN</b>: IDC probe scan node</description></item>
        /// <item><description><b>ATTACK_SURFACE_SCAN</b>: attack surface border asset scan node</description></item>
        /// <item><description><b>ASSET_EXPOSURE_SCAN</b>: asset exposure scan node</description></item>
        /// <item><description><b>VUL_CHECK_TASK</b>: vulnerability scanning node</description></item>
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
