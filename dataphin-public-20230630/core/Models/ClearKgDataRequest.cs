// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ClearKgDataRequest : TeaModel {
        /// <summary>
        /// <para>The command to clear the knowledge graph data.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ClearCommand")]
        [Validation(Required=false)]
        public ClearKgDataRequestClearCommand ClearCommand { get; set; }
        public class ClearKgDataRequestClearCommand : TeaModel {
            /// <summary>
            /// <para>The selected entity type codes.</para>
            /// </summary>
            [NameInMap("EntityTypeCodes")]
            [Validation(Required=false)]
            public List<string> EntityTypeCodes { get; set; }

            /// <summary>
            /// <para>Specifies whether to resume the failed original tasks in the current workspace.</para>
            /// </summary>
            [NameInMap("IsRetry")]
            [Validation(Required=false)]
            public bool? IsRetry { get; set; }

            /// <summary>
            /// <para>The selected relation type codes.</para>
            /// </summary>
            [NameInMap("RelationTypeCodes")]
            [Validation(Required=false)]
            public List<string> RelationTypeCodes { get; set; }

            /// <summary>
            /// <para>The workspace ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wk01</para>
            /// </summary>
            [NameInMap("WorkspaceId")]
            [Validation(Required=false)]
            public string WorkspaceId { get; set; }

        }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

    }

}
