// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class LeadsDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed information about the access denial when RAM permissions are missing.</para>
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
        public LeadsDetailResponseBodyData Data { get; set; }
        public class LeadsDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the assigned employee.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12231</para>
            /// </summary>
            [NameInMap("AssignedEmpId")]
            [Validation(Required=false)]
            public string AssignedEmpId { get; set; }

            /// <summary>
            /// <para>The name of the assigned employee.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhang San</para>
            /// </summary>
            [NameInMap("AssignedEmpName")]
            [Validation(Required=false)]
            public string AssignedEmpName { get; set; }

            /// <summary>
            /// <para>The customer CID.</para>
            /// </summary>
            [NameInMap("Cid")]
            [Validation(Required=false)]
            public long? Cid { get; set; }

            /// <summary>
            /// <para>The customer name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>XXXX Co., Ltd</para>
            /// </summary>
            [NameInMap("CustomerName")]
            [Validation(Required=false)]
            public string CustomerName { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a millisecond timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1556529050000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The time of the last operation. The value is a millisecond timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1556529050000</para>
            /// </summary>
            [NameInMap("GmtLastOperate")]
            [Validation(Required=false)]
            public long? GmtLastOperate { get; set; }

            /// <summary>
            /// <para>The end time of the protection period. The value is a millisecond timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1556529050000</para>
            /// </summary>
            [NameInMap("GmtProtectionEnd")]
            [Validation(Required=false)]
            public long? GmtProtectionEnd { get; set; }

            /// <summary>
            /// <para>The lead ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1231</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The lead name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MaaS-Customers who called Qwen series models on Model Studio in the last 30 days-Enterprise</para>
            /// </summary>
            [NameInMap("LeadsName")]
            [Validation(Required=false)]
            public string LeadsName { get; set; }

            /// <summary>
            /// <para>The lead status. Valid values: 1: Pending. 2: Following up. 3: No interest. 4: Interested. 5: Expired.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("LeadsStatus")]
            [Validation(Required=false)]
            public int? LeadsStatus { get; set; }

            /// <summary>
            /// <para>The lead tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>maas</para>
            /// </summary>
            [NameInMap("LeadsTag")]
            [Validation(Required=false)]
            public string LeadsTag { get; set; }

            /// <summary>
            /// <para>The lead type.</para>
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
            /// <para>Zhang San</para>
            /// </summary>
            [NameInMap("OperatorName")]
            [Validation(Required=false)]
            public string OperatorName { get; set; }

            /// <summary>
            /// <para>The recommendation reason.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The customer is an unassociated enterprise in the public pool and has called Qwen series models on the Model Studio platform in the last 30 days. Follow up on the customer&quot;s MaaS-related requirements</para>
            /// </summary>
            [NameInMap("RecommendReason")]
            [Validation(Required=false)]
            public string RecommendReason { get; set; }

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
        /// <para>The message. This parameter is the same as Message.</para>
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
        /// <para>01A0FA67-A598-54F4-95F5-F57AE19E6D5C</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
