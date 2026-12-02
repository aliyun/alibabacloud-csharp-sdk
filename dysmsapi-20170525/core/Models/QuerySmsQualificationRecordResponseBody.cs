// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QuerySmsQualificationRecordResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The request status code.</para>
        /// <list type="bullet">
        /// <item><description>A return value of OK indicates that the request is successful.</description></item>
        /// <item><description>For other error codes, see the error code list in this topic or the <a href="https://help.aliyun.com/document_detail/101346.html">API error codes</a> of the service.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The qualification verification list.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public QuerySmsQualificationRecordResponseBodyData Data { get; set; }
        public class QuerySmsQualificationRecordResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of data that meets the filter conditions.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<QuerySmsQualificationRecordResponseBodyDataList> List { get; set; }
            public class QuerySmsQualificationRecordResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The review remark.</para>
                /// 
                /// <b>Example:</b>
                /// <para>None</para>
                /// </summary>
                [NameInMap("AuditRemark")]
                [Validation(Required=false)]
                public string AuditRemark { get; set; }

                /// <summary>
                /// <para>The review time. The format is YYYY-MM-DD HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-12-26 17:29:04</para>
                /// </summary>
                [NameInMap("AuditTime")]
                [Validation(Required=false)]
                public string AuditTime { get; set; }

                /// <summary>
                /// <para>The enterprise name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Alibaba Cloud Communication Co., Ltd</para>
                /// </summary>
                [NameInMap("CompanyName")]
                [Validation(Required=false)]
                public string CompanyName { get; set; }

                /// <summary>
                /// <para>The time when the qualification was created. The format is YYYY-MM-DD HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-02-20 11:59:30</para>
                /// </summary>
                [NameInMap("CreateDate")]
                [Validation(Required=false)]
                public string CreateDate { get; set; }

                /// <summary>
                /// <para>The qualification ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10000****</para>
                /// </summary>
                [NameInMap("GroupId")]
                [Validation(Required=false)]
                public long? GroupId { get; set; }

                /// <summary>
                /// <para>The name of the legal representative.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Li Hua</para>
                /// </summary>
                [NameInMap("LegalPersonName")]
                [Validation(Required=false)]
                public string LegalPersonName { get; set; }

                /// <summary>
                /// <para>The qualification name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Alibaba Cloud Communication Co., Ltd. Li Hua</para>
                /// </summary>
                [NameInMap("QualificationGroupName")]
                [Validation(Required=false)]
                public string QualificationGroupName { get; set; }

                /// <summary>
                /// <para>The review status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>INIT: Under review.</description></item>
                /// <item><description>NOT_PASS: Review failed. </description></item>
                /// <item><description>PASS: Review passed.</description></item>
                /// <item><description>NOT_FINISH: Information to be supplemented.</description></item>
                /// <item><description>CANCEL: Withdrawn.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>INIT</para>
                /// </summary>
                [NameInMap("StateName")]
                [Validation(Required=false)]
                public string StateName { get; set; }

                /// <summary>
                /// <para>The purpose of the qualification application. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Self-use.</description></item>
                /// <item><description><b>false</b>: Use by others.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("UseBySelf")]
                [Validation(Required=false)]
                public string UseBySelf { get; set; }

                /// <summary>
                /// <para>The review ticket ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2001****</para>
                /// </summary>
                [NameInMap("WorkOrderId")]
                [Validation(Required=false)]
                public long? WorkOrderId { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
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
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>25</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

        }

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
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25D5AFDE-8EBC-132E-8909-1FDC071DA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the operation was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The operation was successful.</description></item>
        /// <item><description><b>false</b>: The operation failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
