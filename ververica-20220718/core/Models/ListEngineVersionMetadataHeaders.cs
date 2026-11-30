// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class ListEngineVersionMetadataHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        /// <summary>
        /// <para>The workspace ID. You can view the ID by clicking <b>More</b> &gt; <b>Workspace Details</b> for the target workspace in the Realtime Compute for Apache Flink console, or call the ListEditableNamespace operation to query the workspace for which you have edit permissions. The returned value is WorkspaceId.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a14bd5d90a****</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
