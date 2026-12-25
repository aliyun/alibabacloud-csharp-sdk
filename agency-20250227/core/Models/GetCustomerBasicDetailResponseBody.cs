// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class GetCustomerBasicDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the RAM permission denial.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The result code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The basic details of the customer.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetCustomerBasicDetailResponseBodyData Data { get; set; }
        public class GetCustomerBasicDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The association date. The value is a millisecond timestamp and is returned only for strong associations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1727789348000</para>
            /// </summary>
            [NameInMap("AssociationTime")]
            [Validation(Required=false)]
            public long? AssociationTime { get; set; }

            /// <summary>
            /// <para>The account association type. Valid values: 1: Cloud association. 2: MaaS association.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("BusinessRelationType")]
            [Validation(Required=false)]
            public int? BusinessRelationType { get; set; }

            /// <summary>
            /// <para>The logon name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_123</para>
            /// </summary>
            [NameInMap("CustomerAccount")]
            [Validation(Required=false)]
            public string CustomerAccount { get; set; }

            /// <summary>
            /// <para>The customer classification. Valid values: 1: Domestic channel. 2: Partner customer. 3: Customer associated after public pool open reporting. 4: International customer. 5: Domestic direct sales. 6: Telesales. 7: Other. 8: Public pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("CustomerClassification")]
            [Validation(Required=false)]
            public string CustomerClassification { get; set; }

            /// <summary>
            /// <para>The account ID (customer UID).</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("CustomerPk")]
            [Validation(Required=false)]
            public long? CustomerPk { get; set; }

            /// <summary>
            /// <para>The transaction mode. Valid values: 1: Domestic agency. 2: Domestic payment delegation. This parameter is returned only for strong associations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CustomerRebateType")]
            [Validation(Required=false)]
            public int? CustomerRebateType { get; set; }

            /// <summary>
            /// <para>The email address. This parameter is returned only when the association is strong and the account has a value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test****@example.com</para>
            /// </summary>
            [NameInMap("Email")]
            [Validation(Required=false)]
            public string Email { get; set; }

            /// <summary>
            /// <para>The global consumption tag. Valid values: Top customer, Key customer, Mid-tier customer, and Other customer. This parameter is returned only for cloud associations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Top customer</para>
            /// </summary>
            [NameInMap("GlobalConsumptionTag")]
            [Validation(Required=false)]
            public string GlobalConsumptionTag { get; set; }

            /// <summary>
            /// <para>The MaaS consumption tag. Valid values: MaaS key customer and MaaS other customer. This parameter is returned only for MaaS associations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MaaS key customer</para>
            /// </summary>
            [NameInMap("MaasConsumptionTag")]
            [Validation(Required=false)]
            public string MaasConsumptionTag { get; set; }

            /// <summary>
            /// <para>The payment delegation notification status. Valid values: 0: Not pushed. 1: Pending effectiveness. 2: Effective. 3: Voided. This parameter is returned only for cloud associations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("PaymentNotificationStatus")]
            [Validation(Required=false)]
            public int? PaymentNotificationStatus { get; set; }

            /// <summary>
            /// <para>The secure phone number. This parameter is returned only when the association is strong and the account has a value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>138****0000</para>
            /// </summary>
            [NameInMap("Phone")]
            [Validation(Required=false)]
            public string Phone { get; set; }

            /// <summary>
            /// <para>The real-name verification name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhang San</para>
            /// </summary>
            [NameInMap("RealName")]
            [Validation(Required=false)]
            public string RealName { get; set; }

            /// <summary>
            /// <para>The remark. This field is not exposed externally.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Key follow-up customer</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The report type. Valid values for cloud association: 1: Purely new. 2: Public pool without consumption. 3: Opportunity report. 4: Public pool with consumption. Valid values for MaaS association: 1: Purely new. 2: Existing account customer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ReportType")]
            [Validation(Required=false)]
            public int? ReportType { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code. This parameter is returned when permission verification fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result message.</para>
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
        /// <para>2103a30617045934095083027d88c5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
