// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class LeadsListResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed information about access denial returned by the POP API when RAM permissions are insufficient.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public LeadsListResponseBodyData Data { get; set; }
        public class LeadsListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The detailed information about access denial returned by the POP API when RAM permissions are insufficient.</para>
            /// 
            /// <b>Example:</b>
            /// <para>None</para>
            /// </summary>
            [NameInMap("AccessDeniedDetail")]
            [Validation(Required=false)]
            public string AccessDeniedDetail { get; set; }

            /// <summary>
            /// <para>The status code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The returned data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<LeadsListResponseBodyDataData> Data { get; set; }
            public class LeadsListResponseBodyDataData : TeaModel {
                /// <summary>
                /// <para>The ID of the assigned employee.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123231</para>
                /// </summary>
                [NameInMap("AssignedEmpId")]
                [Validation(Required=false)]
                public string AssignedEmpId { get; set; }

                /// <summary>
                /// <para>The name of the assigned employee.</para>
                /// 
                /// <b>Example:</b>
                /// <para>张三</para>
                /// </summary>
                [NameInMap("AssignedEmpName")]
                [Validation(Required=false)]
                public string AssignedEmpName { get; set; }

                /// <summary>
                /// <para>The account association type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("BusinessRelationType")]
                [Validation(Required=false)]
                public int? BusinessRelationType { get; set; }

                /// <summary>
                /// <para>The name of the customer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>XXX科技有限公司</para>
                /// </summary>
                [NameInMap("CustomerName")]
                [Validation(Required=false)]
                public string CustomerName { get; set; }

                /// <summary>
                /// <para>The creation time. The value is a timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1556529050000</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public long? GmtCreate { get; set; }

                /// <summary>
                /// <para>The last operation time. The value is a timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1556529050000</para>
                /// </summary>
                [NameInMap("GmtLastOperate")]
                [Validation(Required=false)]
                public long? GmtLastOperate { get; set; }

                /// <summary>
                /// <para>The protection period expiration time. The value is a timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1556529050000</para>
                /// </summary>
                [NameInMap("GmtProtectionEnd")]
                [Validation(Required=false)]
                public long? GmtProtectionEnd { get; set; }

                /// <summary>
                /// <para>The primary key ID of the lead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>45</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The name of the lead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MaaS-近30天在百炼有较多调用次数-企业</para>
                /// </summary>
                [NameInMap("LeadsName")]
                [Validation(Required=false)]
                public string LeadsName { get; set; }

                /// <summary>
                /// <para>The lead status. Valid values: 1 = Pending, 2 = Following up, 3 = Not interested, 4 = Interested, 5 = Expired.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("LeadsStatus")]
                [Validation(Required=false)]
                public int? LeadsStatus { get; set; }

                /// <summary>
                /// <para>The tag of the lead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>maas</para>
                /// </summary>
                [NameInMap("LeadsTag")]
                [Validation(Required=false)]
                public string LeadsTag { get; set; }

                /// <summary>
                /// <para>The type of the lead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("LeadsType")]
                [Validation(Required=false)]
                public int? LeadsType { get; set; }

                /// <summary>
                /// <para>The name of the last operator.</para>
                /// 
                /// <b>Example:</b>
                /// <para>张三</para>
                /// </summary>
                [NameInMap("OperatorName")]
                [Validation(Required=false)]
                public string OperatorName { get; set; }

                /// <summary>
                /// <para>The reason for recommendation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>客户为公海未关联企业，近30天有百炼平Qwen系列模型调用，请跟进客户MaaS相关需求</para>
                /// </summary>
                [NameInMap("RecommendReason")]
                [Validation(Required=false)]
                public string RecommendReason { get; set; }

                /// <summary>
                /// <para>The number of reports.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ReportCount")]
                [Validation(Required=false)]
                public int? ReportCount { get; set; }

                /// <summary>
                /// <para>The number of successful reports.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ReportSuccessCount")]
                [Validation(Required=false)]
                public int? ReportSuccessCount { get; set; }

            }

            /// <summary>
            /// <para>The HTTP status code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("HttpStatusCode")]
            [Validation(Required=false)]
            public int? HttpStatusCode { get; set; }

            /// <summary>
            /// <para>The message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The message, same as Message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Msg")]
            [Validation(Required=false)]
            public string Msg { get; set; }

            /// <summary>
            /// <para>The next page cursor for cursor-based pagination. An empty value indicates that all data has been retrieved.</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

            /// <summary>
            /// <para>The pagination information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("PageInfo")]
            [Validation(Required=false)]
            public LeadsListResponseBodyDataPageInfo PageInfo { get; set; }
            public class LeadsListResponseBodyDataPageInfo : TeaModel {
                /// <summary>
                /// <para>The current page number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Page")]
                [Validation(Required=false)]
                public int? Page { get; set; }

                /// <summary>
                /// <para>The number of entries per page.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("PageSize")]
                [Validation(Required=false)]
                public int? PageSize { get; set; }

                /// <summary>
                /// <para>The total number of entries.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("Total")]
                [Validation(Required=false)]
                public int? Total { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public int? PageNo { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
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
            /// <para>9C14ADFE-DF0A-54D4-8BD5-45D0839246B4</para>
            /// </summary>
            [NameInMap("RequestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The message, same as Message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A1239A-7A52-5746-B35C-5A1AD304F2D7</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
