// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BatchUpdateAppDatabaseRecordsResponseBody : TeaModel {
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
        /// <para>The result of batch updating site content records.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public BatchUpdateAppDatabaseRecordsResponseBodyData Data { get; set; }
        public class BatchUpdateAppDatabaseRecordsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of records that are successfully updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AffectedCount")]
            [Validation(Required=false)]
            public int? AffectedCount { get; set; }

            /// <summary>
            /// <para>The list of records that fail to be updated, including the original index, record identifier, and cause of failure.</para>
            /// </summary>
            [NameInMap("FailedItems")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> FailedItems { get; set; }

            /// <summary>
            /// <para>The UUIDs of the records that are successfully updated.</para>
            /// </summary>
            [NameInMap("UpdatedIds")]
            [Validation(Required=false)]
            public List<string> UpdatedIds { get; set; }

        }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>No permissions to access the target site</para>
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
