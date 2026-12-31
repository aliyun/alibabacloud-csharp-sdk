// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class HandleApprovalTaskRequest : TeaModel {
        /// <summary>
        /// <para>The approval task processing request.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("HandleCommand")]
        [Validation(Required=false)]
        public HandleApprovalTaskRequestHandleCommand HandleCommand { get; set; }
        public class HandleApprovalTaskRequestHandleCommand : TeaModel {
            /// <summary>
            /// <para>The approval comment.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Approved</para>
            /// </summary>
            [NameInMap("Comment")]
            [Validation(Required=false)]
            public string Comment { get; set; }

            /// <summary>
            /// <para>The ID of the approval flow. This value must be the same as the FlowId returned by GetApprovalTaskDetail.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("FlowId")]
            [Validation(Required=false)]
            public long? FlowId { get; set; }

            /// <summary>
            /// <para>The processing operation. Valid values: APPROVE and REJECT.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>APPROVE</para>
            /// </summary>
            [NameInMap("Operation")]
            [Validation(Required=false)]
            public string Operation { get; set; }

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
