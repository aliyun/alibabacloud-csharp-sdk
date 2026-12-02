// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QuerySmsSignListResponseBody : TeaModel {
        /// <summary>
        /// <para>The request status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>OK: The request was successful.</para>
        /// </description></item>
        /// <item><description><para>For other error codes, see <a href="https://help.aliyun.com/document_detail/101346.html">Error codes</a>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The current page number. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The number of signatures displayed per page. Default value: <b>10</b>. Valid values: <b>1 to 50</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F655A8D5-B967-440B-8683-DAD6FF8DE990</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The result list.</para>
        /// </summary>
        [NameInMap("SmsSignList")]
        [Validation(Required=false)]
        public List<QuerySmsSignListResponseBodySmsSignList> SmsSignList { get; set; }
        public class QuerySmsSignListResponseBodySmsSignList : TeaModel {
            /// <summary>
            /// <para>The ID of the APP-ICP filing entity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000001***123</para>
            /// </summary>
            [NameInMap("AppIcpRecordId")]
            [Validation(Required=false)]
            public long? AppIcpRecordId { get; set; }

            /// <summary>
            /// <para>The signature approval status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>AUDIT_STATE_INIT</b>: Under review.</para>
            /// </description></item>
            /// <item><description><para><b>AUDIT_STATE_PASS</b>: Approved.</para>
            /// </description></item>
            /// <item><description><para><b>AUDIT_STATE_NOT_PASS</b>: Rejected. Check the Reason response parameter for the rejection reason.</para>
            /// </description></item>
            /// <item><description><para><b>AUDIT_STATE_CANCEL</b>: Review canceled.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AUDIT_STATE_NOT_PASS</para>
            /// </summary>
            [NameInMap("AuditStatus")]
            [Validation(Required=false)]
            public string AuditStatus { get; set; }

            /// <summary>
            /// <para>The ID of the authorization letter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000********1234</para>
            /// </summary>
            [NameInMap("AuthorizationLetterId")]
            [Validation(Required=false)]
            public long? AuthorizationLetterId { get; set; }

            /// <summary>
            /// <para>The signature scenario type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>Verification code type.</para>
            /// </description></item>
            /// <item><description><para>General type.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Verification code type.</para>
            /// </summary>
            [NameInMap("BusinessType")]
            [Validation(Required=false)]
            public string BusinessType { get; set; }

            /// <summary>
            /// <para>The date and time when the SMS signature was created, in the format of yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-06-04 11:42:17</para>
            /// </summary>
            [NameInMap("CreateDate")]
            [Validation(Required=false)]
            public string CreateDate { get; set; }

            /// <summary>
            /// <para>The ticket number.</para>
            /// <para>Reviewers use this parameter when querying reviews. Provide this ticket number if you need to expedite the review.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2005098****</para>
            /// </summary>
            [NameInMap("OrderId")]
            [Validation(Required=false)]
            public string OrderId { get; set; }

            /// <summary>
            /// <para>The review remarks.</para>
            /// <list type="bullet">
            /// <item><description><para>If the review status is <b>Approved</b> or <b>Under review</b>, the Reason parameter displays &quot;No review remarks&quot;.</para>
            /// </description></item>
            /// <item><description><para>If the review status is <b>Rejected</b>, the Reason parameter displays the specific reason for rejection.</para>
            /// </description></item>
            /// </list>
            /// </summary>
            [NameInMap("Reason")]
            [Validation(Required=false)]
            public QuerySmsSignListResponseBodySmsSignListReason Reason { get; set; }
            public class QuerySmsSignListResponseBodySmsSignListReason : TeaModel {
                /// <summary>
                /// <para>The time when the signature was rejected, in the format of yyyy-MM-dd HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2020-06-04 13:35:10</para>
                /// </summary>
                [NameInMap("RejectDate")]
                [Validation(Required=false)]
                public string RejectDate { get; set; }

                /// <summary>
                /// <para>The reason for the rejection.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The file cannot prove the authenticity of the information. Upload a new file.</para>
                /// </summary>
                [NameInMap("RejectInfo")]
                [Validation(Required=false)]
                public string RejectInfo { get; set; }

                /// <summary>
                /// <para>The remarks for the rejection.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The file cannot prove the authenticity of the information. Upload a new file.</para>
                /// </summary>
                [NameInMap("RejectSubInfo")]
                [Validation(Required=false)]
                public string RejectSubInfo { get; set; }

            }

            /// <summary>
            /// <para>The signature name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Alibaba Cloud.</para>
            /// </summary>
            [NameInMap("SignName")]
            [Validation(Required=false)]
            public string SignName { get; set; }

            /// <summary>
            /// <para>The ID of the trademark entity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000009081***</para>
            /// </summary>
            [NameInMap("TrademarkId")]
            [Validation(Required=false)]
            public long? TrademarkId { get; set; }

            /// <summary>
            /// <para>The review status of the authorization letter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Approved.</description></item>
            /// <item><description>false: Not approved (includes all statuses other than approved).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("authorizationLetterAuditPass")]
            [Validation(Required=false)]
            public bool? AuthorizationLetterAuditPass { get; set; }

        }

        /// <summary>
        /// <para>The total number of signatures.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
