// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Quickbi_public20220101.Models
{
    public class SetUserCreditLimitResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D787E*****05DF8D885</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The response result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public SetUserCreditLimitResponseBodyResult Result { get; set; }
        public class SetUserCreditLimitResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The list of details for members whose settings failed. An empty array is returned if all settings succeed or the group is empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("FailedList")]
            [Validation(Required=false)]
            public List<SetUserCreditLimitResponseBodyResultFailedList> FailedList { get; set; }
            public class SetUserCreditLimitResponseBodyResultFailedList : TeaModel {
                /// <summary>
                /// <para>The reason for the failure. Examples: the user is not in the organization or has expired, or a system exception occurred. Retry the operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>some ip in cidr has been allocated</para>
                /// </summary>
                [NameInMap("FailReason")]
                [Validation(Required=false)]
                public string FailReason { get; set; }

                /// <summary>
                /// <para>The nickname of the failed user. This value is null if the user record is not found.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("Nick")]
                [Validation(Required=false)]
                public string Nick { get; set; }

                /// <summary>
                /// <para>The Quick BI user ID of the failed user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>asdasfa</para>
                /// </summary>
                [NameInMap("UserId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

            }

            /// <summary>
            /// <para>The number of members for whom the individual limit was successfully set. Returns 0 for a valid empty user group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SuccessCount")]
            [Validation(Required=false)]
            public int? SuccessCount { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request is successful.</description></item>
        /// <item><description>false: The request fails.</description></item>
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
