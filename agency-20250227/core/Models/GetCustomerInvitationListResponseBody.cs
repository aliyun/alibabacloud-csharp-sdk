// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class GetCustomerInvitationListResponseBody : TeaModel {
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
        /// <para>The list of invitation records.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<GetCustomerInvitationListResponseBodyData> Data { get; set; }
        public class GetCustomerInvitationListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The time when the invitation was canceled. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1741008566000</para>
            /// </summary>
            [NameInMap("CancellationTime")]
            [Validation(Required=false)]
            public long? CancellationTime { get; set; }

            /// <summary>
            /// <para>The user who canceled the invitation. The value can be the logon name of the Alibaba Cloud account or the name of a RAM user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_123</para>
            /// </summary>
            [NameInMap("CancelledBy")]
            [Validation(Required=false)]
            public string CancelledBy { get; set; }

            /// <summary>
            /// <para>The transaction mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: Domestic agency.</description></item>
            /// <item><description>2: Domestic payment on behalf.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CustomerRebateType")]
            [Validation(Required=false)]
            public int? CustomerRebateType { get; set; }

            /// <summary>
            /// <para>The invitation email address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test****@example.com</para>
            /// </summary>
            [NameInMap("InvitationEmail")]
            [Validation(Required=false)]
            public string InvitationEmail { get; set; }

            /// <summary>
            /// <para>The ID of the invitation record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20001</para>
            /// </summary>
            [NameInMap("InvitationId")]
            [Validation(Required=false)]
            public long? InvitationId { get; set; }

            /// <summary>
            /// <para>The invitation status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Pending registration.</description></item>
            /// <item><description>2: Registered.</description></item>
            /// <item><description>5: Canceled.</description></item>
            /// <item><description>9: Associated.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>9</para>
            /// </summary>
            [NameInMap("InvitationStatus")]
            [Validation(Required=false)]
            public int? InvitationStatus { get; set; }

            /// <summary>
            /// <para>The nickname.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhang San</para>
            /// </summary>
            [NameInMap("Nickname")]
            [Validation(Required=false)]
            public string Nickname { get; set; }

            /// <summary>
            /// <para>The ID of the registration record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("RecordId")]
            [Validation(Required=false)]
            public long? RecordId { get; set; }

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
        /// <para>The ID of the request.</para>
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
