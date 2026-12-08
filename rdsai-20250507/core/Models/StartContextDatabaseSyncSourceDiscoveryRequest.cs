// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class StartContextDatabaseSyncSourceDiscoveryRequest : TeaModel {
        /// <summary>
        /// <para>The idempotency token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sync-connection-20260923-001</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The discovery scope. A value of full discovers the entire data source, and the expansion depth is determined by the datasource config. A value of children discovers only the direct child nodes of the node specified by ParentKey, with a fixed depth of 1. Default value: full.</para>
        /// 
        /// <b>Example:</b>
        /// <para>children</para>
        /// </summary>
        [NameInMap("DiscoveryScope")]
        [Validation(Required=false)]
        public string DiscoveryScope { get; set; }

        /// <summary>
        /// <para>The parent node identifier. This parameter is valid only when DiscoveryScope is set to children. The value is the NodeKey of the target node, and the format varies depending on the plug-in. For example, the format for Lark is feishu:folder:<token>. If this parameter is omitted or an empty string is passed, the root level is used. If this parameter is passed when DiscoveryScope is set to full, a 400 error (InvalidParameter) is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>feishu:folder:abc</para>
        /// </summary>
        [NameInMap("ParentKey")]
        [Validation(Required=false)]
        public string ParentKey { get; set; }

        /// <summary>
        /// <para>The data source ID, which is a system-generated UUID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>550e8400-e29b-41d4-a716-446655440000</para>
        /// </summary>
        [NameInMap("SourceId")]
        [Validation(Required=false)]
        public string SourceId { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ws-as1llqmkol****</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
