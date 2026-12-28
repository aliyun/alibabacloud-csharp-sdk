// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class InitializeSyntheticsResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The name of the CloudMonitor 2.0 workspace where you want to initialize the synthetic monitoring resources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>synthetics-demo-workspace</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud region where the destination workspace resides.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspaceRegion")]
        [Validation(Required=false)]
        public string WorkspaceRegion { get; set; }

    }

}
