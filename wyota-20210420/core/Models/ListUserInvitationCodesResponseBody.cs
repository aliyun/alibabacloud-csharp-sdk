// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class ListUserInvitationCodesResponseBody : TeaModel {
        /// <summary>
        /// <para>The business error code. This field can be empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARAM_ERROR</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The current page number. Pages start from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The matched invitation code records on the current page, returned in descending order of record ID.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListUserInvitationCodesResponseBodyData> Data { get; set; }
        public class ListUserInvitationCodesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The enterprise AD domain name. This field is empty for convenience accounts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>corp.example.com</para>
            /// </summary>
            [NameInMap("AdDomain")]
            [Validation(Required=false)]
            public string AdDomain { get; set; }

            /// <summary>
            /// <para>The time when the binding of the code is completed, including the time zone offset. This field is empty if the binding is not completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-15T08:05:00.000+00:00</para>
            /// </summary>
            [NameInMap("BindTime")]
            [Validation(Required=false)]
            public string BindTime { get; set; }

            /// <summary>
            /// <para>The user logon name corresponding to the code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user-001</para>
            /// </summary>
            [NameInMap("EndUserId")]
            [Validation(Required=false)]
            public string EndUserId { get; set; }

            /// <summary>
            /// <para>The expiration time of the invitation code, including the time zone offset. This field is empty if the code is permanently valid.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-16T08:00:00.000+00:00</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public string ExpireTime { get; set; }

            /// <summary>
            /// <para>The expiration flag determined by the server. true indicates that the code has expired. false indicates that the code has not expired or is permanently valid. To determine the binding result, you must also read Status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Expired")]
            [Validation(Required=false)]
            public bool? Expired { get; set; }

            /// <summary>
            /// <para>The creation time of the invitation code, including the time zone offset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-15T08:00:00.000+00:00</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The user-specific eight-digit management invitation code, which may contain leading zeros.</para>
            /// 
            /// <b>Example:</b>
            /// <para>01234567</para>
            /// </summary>
            [NameInMap("InvitationCode")]
            [Validation(Required=false)]
            public string InvitationCode { get; set; }

            /// <summary>
            /// <para>The client platform of the terminal. This field can be empty if platform information is not obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Windows</para>
            /// </summary>
            [NameInMap("Platform")]
            [Validation(Required=false)]
            public string Platform { get; set; }

            /// <summary>
            /// <para>The usage status of the invitation code. USED indicates that the binding is completed. ACTIVE indicates that the binding is not completed. If the status is ACTIVE and Uuid has a value, it indicates that the device has occupied the code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>USED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the terminal group corresponding to the code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tg-example</para>
            /// </summary>
            [NameInMap("TerminalGroupId")]
            [Validation(Required=false)]
            public string TerminalGroupId { get; set; }

            /// <summary>
            /// <para>The name of the terminal group. This field can be empty if group information is not obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>R&amp;D terminal</para>
            /// </summary>
            [NameInMap("TerminalGroupName")]
            [Validation(Required=false)]
            public string TerminalGroupName { get; set; }

            /// <summary>
            /// <para>The display name of the user. If the user has a different nickname, both the logon name and the nickname are returned. This field can be empty if user details are not obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user-001 (Xiaoyun)</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

            /// <summary>
            /// <para>The account type. Valid values: SIMPLE (convenience account) and AD (enterprise AD domain account).</para>
            /// 
            /// <b>Example:</b>
            /// <para>AD</para>
            /// </summary>
            [NameInMap("UserType")]
            [Validation(Required=false)]
            public string UserType { get; set; }

            /// <summary>
            /// <para>The UUID of the terminal that occupies or has redeemed the code. An empty value indicates that no device currently occupies the code. If a value is present, check Status to determine whether the binding is completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00000000-0000-4000-8000-000000000002</para>
            /// </summary>
            [NameInMap("Uuid")]
            [Validation(Required=false)]
            public string Uuid { get; set; }

            /// <summary>
            /// <para>The validity period of the invitation code, in minutes. A value of -1 indicates that the code is permanently valid.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1440</para>
            /// </summary>
            [NameInMap("ValidityMinutes")]
            [Validation(Required=false)]
            public int? ValidityMinutes { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>A reserved field in the paginated response. This value is not set in this operation. Use Status, Expired, and Uuid to determine the invitation code status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("IsVip")]
        [Validation(Required=false)]
        public int? IsVip { get; set; }

        /// <summary>
        /// <para>The business error message. This field can be empty if the query is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Parameter error</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to locate call logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the query is successful. true indicates success. false indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of records that meet the filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
