// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRCSUpRecordsResponseBody : TeaModel {
        /// <summary>
        /// <para>The system parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NONE</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;PageNo&quot;: 1,
        ///     &quot;PageSize&quot;: 20,
        ///     &quot;Total&quot;: 1,
        ///     &quot;List&quot;: [
        ///       {
        ///         &quot;PhoneNumber&quot;: &quot;13500012345&quot;,
        ///         &quot;SignName&quot;: &quot;[Test signature]&quot;,
        ///         &quot;TemplateCode&quot;: &quot;SMS_123456789&quot;,
        ///         &quot;SendTime&quot;: &quot;2026-11-01 10:00:10&quot;,
        ///         &quot;UpType&quot;: &quot;INPUT&quot;,
        ///         &quot;Content&quot;: &quot;Hello&quot;,
        ///         &quot;RcsId&quot;: &quot;8f3a1c2e-5b7d-4e9a-9c1f-2d3e4f5a6b7c&quot;,
        ///         &quot;InReplyToRcsId&quot;: &quot;8f3a1c2e-5b7d-4e9a-9c1f-2d3e4f5a6b7c&quot;
        ///       }
        ///     ]
        ///   }</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public QueryRCSUpRecordsResponseBodyData Data { get; set; }
        public class QueryRCSUpRecordsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[
            ///       {
            ///         &quot;PhoneNumber&quot;: &quot;13500012345&quot;,
            ///         &quot;SignName&quot;: &quot;[Test signature]&quot;,
            ///         &quot;TemplateCode&quot;: &quot;SMS_123456789&quot;,
            ///         &quot;SendTime&quot;: &quot;2026-11-01 10:00:10&quot;,
            ///         &quot;UpType&quot;: &quot;INPUT&quot;,
            ///         &quot;Content&quot;: &quot;Hello&quot;,
            ///         &quot;RcsId&quot;: &quot;8f3a1c2e-5b7d-4e9a-9c1f-2d3e4f5a6b7c&quot;,
            ///         &quot;InReplyToRcsId&quot;: &quot;8f3a1c2e-5b7d-4e9a-9c1f-2d3e4f5a6b7c&quot;
            ///       }
            ///     ]</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<QueryRCSUpRecordsResponseBodyDataList> List { get; set; }
            public class QueryRCSUpRecordsResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The message content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hello</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The ID of the replied 5G message. The value is null for proactively sent messages.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8f3a1c2e-5b7d-4e9a-9c1f-2d3e4f5a6b7c</para>
                /// </summary>
                [NameInMap("InReplyToRcsId")]
                [Validation(Required=false)]
                public string InReplyToRcsId { get; set; }

                /// <summary>
                /// <para>The phone number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>13500012345</para>
                /// </summary>
                [NameInMap("PhoneNumber")]
                [Validation(Required=false)]
                public string PhoneNumber { get; set; }

                /// <summary>
                /// <para>The globally unique ID of the 5G message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8f3a1c2e-5b7d-4e9a-9c1f-2d3e4f5a6b7c</para>
                /// </summary>
                [NameInMap("RcsId")]
                [Validation(Required=false)]
                public string RcsId { get; set; }

                /// <summary>
                /// <para>The time when the upstream message is sent from the terminal.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-01 10:00:10</para>
                /// </summary>
                [NameInMap("SendTime")]
                [Validation(Required=false)]
                public string SendTime { get; set; }

                /// <summary>
                /// <para>The signature content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[Test signature]</para>
                /// </summary>
                [NameInMap("SignName")]
                [Validation(Required=false)]
                public string SignName { get; set; }

                /// <summary>
                /// <para>The template code corresponding to the InReplyToRcsId of the upstream record, if applicable.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SMS_123456789</para>
                /// </summary>
                [NameInMap("TemplateCode")]
                [Validation(Required=false)]
                public string TemplateCode { get; set; }

                /// <summary>
                /// <para>The upstream type. Valid values: INPUT (user-initiated input), REPLY (quick reply by the user), and ACTION (user click interaction).</para>
                /// 
                /// <b>Example:</b>
                /// <para>INPUT</para>
                /// </summary>
                [NameInMap("UpType")]
                [Validation(Required=false)]
                public string UpType { get; set; }

            }

            /// <summary>
            /// <para>The current page number, starting from 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public long? PageNo { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

        }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7d3f9c2a-1b2c-4d5e-8f90-123456789abc</para>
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

    }

}
