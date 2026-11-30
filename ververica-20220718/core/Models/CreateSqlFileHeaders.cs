// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class CreateSqlFileHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        /// <summary>
        /// <para>The workspace ID. You can view the ID by choosing More &gt; Workspace Details for the target workspace in the Realtime Compute console, or call the ListEditableNamespace operation to query the workspaces on which you have edit permissions. The returned parameter is WorkspaceId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a14bda1c4a****</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
