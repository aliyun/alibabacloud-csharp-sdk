// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Quickbi_public20220101.Models
{
    public class QueryUserCreditUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DC4E1E63-B337-44F8-8C22-6F00DF67E2C3</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The actual result returned by the service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public QueryUserCreditUsageResponseBodyResult Result { get; set; }
        public class QueryUserCreditUsageResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>Indicates whether more pages exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("HasMore")]
            [Validation(Required=false)]
            public bool? HasMore { get; set; }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNum")]
            [Validation(Required=false)]
            public int? PageNum { get; set; }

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
            /// <para>The list of credit usage details for members on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("Records")]
            [Validation(Required=false)]
            public List<QueryUserCreditUsageResponseBodyResultRecords> Records { get; set; }
            public class QueryUserCreditUsageResponseBodyResultRecords : TeaModel {
                /// <summary>
                /// <para>The current consumption progress, represented as a decimal ratio without a cap. If a limit exists, the value is the used credit divided by the limit, rounded to four decimal places. If there is no limit, the value is null. If the account is locked, the value is 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11</para>
                /// </summary>
                [NameInMap("ConsumeProgress")]
                [Validation(Required=false)]
                public double? ConsumeProgress { get; set; }

                /// <summary>
                /// <para>The current effective credit consumption limit for the user. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>null: No limit.</description></item>
                /// <item><description>0: Locked (consumption is prohibited).</description></item>
                /// <item><description>Greater than 0: The specific limit value.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("CreditLimit")]
                [Validation(Required=false)]
                public double? CreditLimit { get; set; }

                /// <summary>
                /// <para>The username, which is the nickname of the organization member.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("Nick")]
                [Validation(Required=false)]
                public string Nick { get; set; }

                /// <summary>
                /// <para>The remaining available credit within the current usage cycle. If there is no limit, the value is null.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11</para>
                /// </summary>
                [NameInMap("RemainingCredit")]
                [Validation(Required=false)]
                public double? RemainingCredit { get; set; }

                /// <summary>
                /// <para>The credit actually consumed within the current usage cycle.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11</para>
                /// </summary>
                [NameInMap("UsedCredit")]
                [Validation(Required=false)]
                public double? UsedCredit { get; set; }

                /// <summary>
                /// <para>The Quick BI user ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>asdasf</para>
                /// </summary>
                [NameInMap("UserId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

                /// <summary>
                /// <para>The user account name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("YunAccount")]
                [Validation(Required=false)]
                public string YunAccount { get; set; }

            }

            /// <summary>
            /// <para>The total number of members that meet the filter conditions. If no valid credit cycle pool exists, 0 is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>492</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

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
