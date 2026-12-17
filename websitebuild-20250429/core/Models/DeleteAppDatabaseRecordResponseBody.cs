// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class DeleteAppDatabaseRecordResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SITE_ACCESS_DENIED</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The result of soft deleting the site content record.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DeleteAppDatabaseRecordResponseBodyData Data { get; set; }
        public class DeleteAppDatabaseRecordResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether the record was already soft-deleted before the request. Repeated deletions do not update the version or deletion time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("AlreadyDeleted")]
            [Validation(Required=false)]
            public bool? AlreadyDeleted { get; set; }

            /// <summary>
            /// <para>Indicates whether the soft delete operation is performed in the current request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Deleted")]
            [Validation(Required=false)]
            public bool? Deleted { get; set; }

            /// <summary>
            /// <para>The time when the record was first soft-deleted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-15T08:30:20Z</para>
            /// </summary>
            [NameInMap("DeletedAt")]
            [Validation(Required=false)]
            public string DeletedAt { get; set; }

            /// <summary>
            /// <para>The UUID of the processed record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c45ac3e8-e885-4b8f-91c9-b5b9a3103c21</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The version number of the record after the operation is completed. You can use this version number for the next version check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

        }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>No permission to access the target site</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2BF206B1-8ACB-48D1-9578-3BEF56881FC9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. For batch operations, also check the processing result of each record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
