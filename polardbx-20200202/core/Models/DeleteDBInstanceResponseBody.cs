// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardbx20200202.Models
{
    public class DeleteDBInstanceResponseBody : TeaModel {
        /// <summary>
        /// <para>The operation result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DeleteDBInstanceResponseBodyData Data { get; set; }
        public class DeleteDBInstanceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the submitted resource deletion task. This ID is used only to associate the task and does not indicate that the resource deletion is complete or that the billing contract is terminated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3797497</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public long? TaskId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9B2F3840-5C98-475C-B269-2D5C3A31797C</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
