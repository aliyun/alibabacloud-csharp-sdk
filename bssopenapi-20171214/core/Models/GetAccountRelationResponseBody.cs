// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20171214.Models
{
    public class GetAccountRelationResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>data</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetAccountRelationResponseBodyData Data { get; set; }
        public class GetAccountRelationResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The UID of the child account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123457</para>
            /// </summary>
            [NameInMap("ChildUserId")]
            [Validation(Required=false)]
            public long? ChildUserId { get; set; }

            /// <summary>
            /// <para>The end time of the account linking. Format: YYYY-MM-DD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-12-01</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public long? EndTime { get; set; }

            /// <summary>
            /// <para>The time when the account linking was updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-12-01</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public long? GmtModified { get; set; }

            /// <summary>
            /// <para>The account linking ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456789</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The UID of the parent account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("ParentUserId")]
            [Validation(Required=false)]
            public long? ParentUserId { get; set; }

            /// <summary>
            /// <para>The start time of the account linking. Format: YYYY-MM-DD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-11-01</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public long? StartTime { get; set; }

            /// <summary>
            /// <para>The status of the account linking. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>RELATED: The account linking is established.</description></item>
            /// <item><description>CONFIRMING: The account linking is pending confirmation from the other party.</description></item>
            /// <item><description>REJECTED: The account linking is rejected by the other party.</description></item>
            /// <item><description>CONNECTION_CANCELED: The application is canceled by the child account.</description></item>
            /// <item><description>CONNECTION_MASTER_CANCEL: The invitation is canceled by the parent account.</description></item>
            /// <item><description>CHANGE_CONFIRMING: The relationship change is pending confirmation.</description></item>
            /// <item><description>INITIAL: The account linking is in the initial state.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RELATED [Established]</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The type of the account linking.</para>
            /// 
            /// <b>Example:</b>
            /// <para>enterprise_group</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Message</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RequestId</para>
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
