// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class GetUdfArtifactsHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        /// <summary>
        /// <para>The workspace ID. You can view the ID by choosing <b>More</b> &gt; <b>Workspace Details</b> for the target workspace in the Realtime Compute for Apache Flink console, or call the ListEditableNamespace operation to query the project workspaces on which you have edit permissions (the returned WorkspaceId).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>710d6a64d8c34d</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
