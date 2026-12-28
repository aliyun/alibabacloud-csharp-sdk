// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class BatchSaveDataPermissionCustomerIdentitiesResponseBody : TeaModel {
        /// <summary>
        /// <para>The cleared count. The number of records for which the existing binding relationship was cleared in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ClearedCount")]
        [Validation(Required=false)]
        public int? ClearedCount { get; set; }

        /// <summary>
        /// <para>The request ID. The unique identifier of the request, used to correlate the request with server logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The database synchronization result. The execution receipt for synchronizing the data to the managed identity mapping table of the current database after writing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Synced&quot;:true,&quot;EngineUser&quot;:&quot;ada_u_01j8example001&quot;,&quot;Error&quot;:&quot;&quot;}</para>
        /// </summary>
        [NameInMap("SyncResult")]
        [Validation(Required=false)]
        public BatchSaveDataPermissionCustomerIdentitiesResponseBodySyncResult SyncResult { get; set; }
        public class BatchSaveDataPermissionCustomerIdentitiesResponseBodySyncResult : TeaModel {
            /// <summary>
            /// <para>The database execution account. The name of the database execution account involved in this synchronization. This can be an empty string during batch synchronization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ada_u_01j8example001</para>
            /// </summary>
            [NameInMap("EngineUser")]
            [Validation(Required=false)]
            public string EngineUser { get; set; }

            /// <summary>
            /// <para>The synchronization failure summary. The desensitized diagnostic summary when synchronization fails. This is an empty string when synchronization is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>connection timeout</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public string Error { get; set; }

            /// <summary>
            /// <para>Indicates whether the data was successfully synchronized to the managed identity mapping table of the current database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Synced")]
            [Validation(Required=false)]
            public bool? Synced { get; set; }

        }

        /// <summary>
        /// <para>The unchanged count. The number of records that were skipped because the target value was the same as the original value in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("UnchangedCount")]
        [Validation(Required=false)]
        public int? UnchangedCount { get; set; }

        /// <summary>
        /// <para>The updated count. The number of records for which the business system user ID was added or updated in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("UpdatedCount")]
        [Validation(Required=false)]
        public int? UpdatedCount { get; set; }

    }

}
