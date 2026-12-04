// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRCSSendRecordsResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial. This field is returned only when RAM authentication fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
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
        /// <para>The returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;PageNo&quot;: 1,
        ///     &quot;PageSize&quot;: 20,
        ///     &quot;Total&quot;: 6,
        ///     &quot;List&quot;: [
        ///       {
        ///         &quot;SendTime&quot;: &quot;2026-11-25 13:25:00&quot;,
        ///         &quot;SendStatus&quot;: &quot;SEND_FAILED&quot;,
        ///         &quot;RcsTemplateCode&quot;: &quot;SMS_467355424&quot;,
        ///         &quot;RcsSize&quot;: 2,
        ///         &quot;RcsTemplateFormat&quot;: &quot;PLAIN_TEXT&quot;,
        ///         &quot;SignName&quot;: &quot;[Alibaba Cloud Communications]&quot;,
        ///         &quot;ErrCode&quot;: &quot;MK:0005&quot;,
        ///         &quot;RcsId&quot;: &quot;110000001738186_1530887_TEST_RCS_MT_013&quot;,
        ///         &quot;FallbackStatus&quot;: &quot;IN_PROGRESS&quot;,
        ///         &quot;ReportTime&quot;: &quot;2026-11-25 13:25:20&quot;,
        ///         &quot;ReadStatus&quot;: &quot;UNKNOWN&quot;,
        ///         &quot;Content&quot;: &quot;5G message test-M-failed-falling back to digital SMS&quot;,
        ///         &quot;SendType&quot;: &quot;REPLY&quot;,
        ///         &quot;PhoneNumber&quot;: &quot;13612345678&quot;,
        ///         &quot;OutId&quot;: &quot;TEST_RCS_M_20261125&quot;,
        ///         &quot;FallbackType&quot;: &quot;DIGITAL_SMS&quot;,
        ///         &quot;BizId&quot;: 811720287291026913,
        ///         &quot;FallbackBizId&quot;: &quot;20261125DIGI0001&quot;,
        ///         &quot;InReplyToRcsId&quot;: &quot;110000001738186_1530887_TEST_RCS_MT_011&quot;
        ///       },
        ///       {
        ///         &quot;SendTime&quot;: &quot;2026-11-25 13:05:00&quot;,
        ///         &quot;ReadTime&quot;: &quot;2026-11-25 13:06:00&quot;,
        ///         &quot;SendStatus&quot;: &quot;SEND_SUCCESS&quot;,
        ///         &quot;RcsTemplateCode&quot;: &quot;SMS_467355422&quot;,
        ///         &quot;RcsSize&quot;: 1,
        ///         &quot;RcsTemplateFormat&quot;: &quot;RCS&quot;,
        ///         &quot;SignName&quot;: &quot;[Journey Ride-hailing]&quot;,
        ///         &quot;ErrCode&quot;: &quot;DELIVERED&quot;,
        ///         &quot;RcsId&quot;: &quot;110000001738186_1530887_TEST_RCS_MT_011&quot;,
        ///         &quot;FallbackStatus&quot;: &quot;NO_NEED&quot;,
        ///         &quot;ReportTime&quot;: &quot;2026-11-25 13:05:20&quot;,
        ///         &quot;ReadStatus&quot;: &quot;READ&quot;,
        ///         &quot;Content&quot;: &quot;5G message test-K-success-no fallback needed-read&quot;,
        ///         &quot;SendType&quot;: &quot;INPUT&quot;,
        ///         &quot;PhoneNumber&quot;: &quot;13800138000&quot;,
        ///         &quot;OutId&quot;: &quot;TEST_RCS_K_20261125&quot;,
        ///         &quot;BizId&quot;: 811720287291026911
        ///       }
        ///     ]
        ///   }</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public QueryRCSSendRecordsResponseBodyData Data { get; set; }
        public class QueryRCSSendRecordsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[
            ///       {
            ///         &quot;SendTime&quot;: &quot;2026-11-25 13:25:00&quot;,
            ///         &quot;SendStatus&quot;: &quot;SEND_FAILED&quot;,
            ///         &quot;RcsTemplateCode&quot;: &quot;SMS_467355424&quot;,
            ///         &quot;RcsSize&quot;: 2,
            ///         &quot;RcsTemplateFormat&quot;: &quot;PLAIN_TEXT&quot;,
            ///         &quot;SignName&quot;: &quot;[Alibaba Cloud Communications]&quot;,
            ///         &quot;ErrCode&quot;: &quot;MK:0005&quot;,
            ///         &quot;RcsId&quot;: &quot;110000001738186_1530887_TEST_RCS_MT_013&quot;,
            ///         &quot;FallbackStatus&quot;: &quot;IN_PROGRESS&quot;,
            ///         &quot;ReportTime&quot;: &quot;2026-11-25 13:25:20&quot;,
            ///         &quot;ReadStatus&quot;: &quot;UNKNOWN&quot;,
            ///         &quot;Content&quot;: &quot;5G message test-M-failed-falling back to digital SMS&quot;,
            ///         &quot;SendType&quot;: &quot;REPLY&quot;,
            ///         &quot;PhoneNumber&quot;: &quot;13612345678&quot;,
            ///         &quot;OutId&quot;: &quot;TEST_RCS_M_20261125&quot;,
            ///         &quot;FallbackType&quot;: &quot;DIGITAL_SMS&quot;,
            ///         &quot;BizId&quot;: 811720287291026913,
            ///         &quot;FallbackBizId&quot;: &quot;20261125DIGI0001&quot;,
            ///         &quot;InReplyToRcsId&quot;: &quot;110000001738186_1530887_TEST_RCS_MT_011&quot;
            ///       },
            ///       {
            ///         &quot;SendTime&quot;: &quot;2026-11-25 13:05:00&quot;,
            ///         &quot;ReadTime&quot;: &quot;2026-11-25 13:06:00&quot;,
            ///         &quot;SendStatus&quot;: &quot;SEND_SUCCESS&quot;,
            ///         &quot;RcsTemplateCode&quot;: &quot;SMS_467355422&quot;,
            ///         &quot;RcsSize&quot;: 1,
            ///         &quot;RcsTemplateFormat&quot;: &quot;RCS&quot;,
            ///         &quot;SignName&quot;: &quot;[Journey Ride-hailing]&quot;,
            ///         &quot;ErrCode&quot;: &quot;DELIVERED&quot;,
            ///         &quot;RcsId&quot;: &quot;110000001738186_1530887_TEST_RCS_MT_011&quot;,
            ///         &quot;FallbackStatus&quot;: &quot;NO_NEED&quot;,
            ///         &quot;ReportTime&quot;: &quot;2026-11-25 13:05:20&quot;,
            ///         &quot;ReadStatus&quot;: &quot;READ&quot;,
            ///         &quot;Content&quot;: &quot;5G message test-K-success-no fallback needed-read&quot;,
            ///         &quot;SendType&quot;: &quot;INPUT&quot;,
            ///         &quot;PhoneNumber&quot;: &quot;13800138000&quot;,
            ///         &quot;OutId&quot;: &quot;TEST_RCS_K_20261125&quot;,
            ///         &quot;BizId&quot;: 811720287291026911
            ///       }
            ///     ]</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<QueryRCSSendRecordsResponseBodyDataList> List { get; set; }
            public class QueryRCSSendRecordsResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The ID of the send receipt, which is the send serial number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000000001</para>
                /// </summary>
                [NameInMap("BizId")]
                [Validation(Required=false)]
                public long? BizId { get; set; }

                /// <summary>
                /// <para>The content of the message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Your verification code is 123456</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The error code for send exceptions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OK</para>
                /// </summary>
                [NameInMap("ErrCode")]
                [Validation(Required=false)]
                public string ErrCode { get; set; }

                /// <summary>
                /// <para>The serial number of the fallback SMS product.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000000002</para>
                /// </summary>
                [NameInMap("FallbackBizId")]
                [Validation(Required=false)]
                public string FallbackBizId { get; set; }

                /// <summary>
                /// <para>The fallback status. Valid values: NOT_SET, NOT_ENTERED, NO_NEED, SPECIFIC_EXCEPTION, TIMEOUT, SUCCESS, FAILED, and IN_PROGRESS.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUCCESS</para>
                /// </summary>
                [NameInMap("FallbackStatus")]
                [Validation(Required=false)]
                public string FallbackStatus { get; set; }

                /// <summary>
                /// <para>The type of the fallback SMS product. Valid values: CARD, DIGITAL_SMS, and SMS.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SMS</para>
                /// </summary>
                [NameInMap("FallbackType")]
                [Validation(Required=false)]
                public string FallbackType { get; set; }

                /// <summary>
                /// <para>The ID of the 5G message being replied to. This value is NULL for proactively sent messages.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8f3a1c2e-5b7d-4e9a-9c1f-2d3e4f5a6b7c</para>
                /// </summary>
                [NameInMap("InReplyToRcsId")]
                [Validation(Required=false)]
                public string InReplyToRcsId { get; set; }

                /// <summary>
                /// <para>The custom serial number passed during sending.</para>
                /// 
                /// <b>Example:</b>
                /// <para>out-20261101-001</para>
                /// </summary>
                [NameInMap("OutId")]
                [Validation(Required=false)]
                public string OutId { get; set; }

                /// <summary>
                /// <para>The mobile phone number.</para>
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
                /// <para>The number of messages. For text messages, every 210 bytes are counted as one message. For rich media messages, each request is counted as one message regardless of the content size.</para>
                /// 
                /// <b>Example:</b>
                /// <para>90</para>
                /// </summary>
                [NameInMap("RcsSize")]
                [Validation(Required=false)]
                public long? RcsSize { get; set; }

                /// <summary>
                /// <para>The code of the template used for the message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SMS_123456789</para>
                /// </summary>
                [NameInMap("RcsTemplateCode")]
                [Validation(Required=false)]
                public string RcsTemplateCode { get; set; }

                /// <summary>
                /// <para>The format of the template used for the message. Valid values: PLAIN_TEXT and MULTIMEDIA.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PLAIN_TEXT</para>
                /// </summary>
                [NameInMap("RcsTemplateFormat")]
                [Validation(Required=false)]
                public string RcsTemplateFormat { get; set; }

                /// <summary>
                /// <para>The read status. Valid values: UNKNOWN and READ.</para>
                /// 
                /// <b>Example:</b>
                /// <para>READ</para>
                /// </summary>
                [NameInMap("ReadStatus")]
                [Validation(Required=false)]
                public string ReadStatus { get; set; }

                /// <summary>
                /// <para>The time when the message was read.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-01 10:05:00</para>
                /// </summary>
                [NameInMap("ReadTime")]
                [Validation(Required=false)]
                public string ReadTime { get; set; }

                /// <summary>
                /// <para>The time when the delivery report was received.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-01 10:00:10</para>
                /// </summary>
                [NameInMap("ReportTime")]
                [Validation(Required=false)]
                public string ReportTime { get; set; }

                /// <summary>
                /// <para>The send status. Valid values: SENDING, SEND_SUCCESS, and SEND_FAILED.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SEND_SUCCESS</para>
                /// </summary>
                [NameInMap("SendStatus")]
                [Validation(Required=false)]
                public string SendStatus { get; set; }

                /// <summary>
                /// <para>The time when the message was sent.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-01 10:00:00</para>
                /// </summary>
                [NameInMap("SendTime")]
                [Validation(Required=false)]
                public string SendTime { get; set; }

                /// <summary>
                /// <para>The type of the sent message. Valid values: INPUT and REPLY.</para>
                /// 
                /// <b>Example:</b>
                /// <para>INPUT</para>
                /// </summary>
                [NameInMap("SendType")]
                [Validation(Required=false)]
                public string SendType { get; set; }

                /// <summary>
                /// <para>The message signature.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[Test Signature]</para>
                /// </summary>
                [NameInMap("SignName")]
                [Validation(Required=false)]
                public string SignName { get; set; }

            }

            /// <summary>
            /// <para>The current page number. Pages start from 1.</para>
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
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
