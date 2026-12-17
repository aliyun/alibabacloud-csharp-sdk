// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class UpdateAppDatabaseRecordResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code returned if the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SITE_ACCESS_DENIED</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The result of updating the site content record.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public UpdateAppDatabaseRecordResponseBodyData Data { get; set; }
        public class UpdateAppDatabaseRecordResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The record returned by the operation. The fields depend on the destination table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;id&quot;:&quot;c45ac3e8-e885-4b8f-91c9-b5b9a3103c21&quot;,&quot;title&quot;:&quot;Recycled paper bags&quot;,&quot;slug&quot;:&quot;paper-bag&quot;,&quot;status&quot;:&quot;draft&quot;,&quot;revision&quot;:3}</para>
            /// </summary>
            [NameInMap("Record")]
            [Validation(Required=false)]
            public Dictionary<string, object> Record { get; set; }

            /// <summary>
            /// <para>Indicates whether the record was updated by the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Updated")]
            [Validation(Required=false)]
            public bool? Updated { get; set; }

        }

        /// <summary>
        /// <para>The error message returned if the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You are not authorized to access the destination site</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2BF206B1-8ACB-48D1-9578-3BEF56881FC9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. For batch operations, you must also check the processing result of each record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
