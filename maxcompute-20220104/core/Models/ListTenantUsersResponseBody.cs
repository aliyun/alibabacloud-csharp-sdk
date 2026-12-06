// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListTenantUsersResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of tenant users.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListTenantUsersResponseBodyData Data { get; set; }
        public class ListTenantUsersResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The users and roles in the tenant.</para>
            /// </summary>
            [NameInMap("users")]
            [Validation(Required=false)]
            public List<ListTenantUsersResponseBodyDataUsers> Users { get; set; }
            public class ListTenantUsersResponseBodyDataUsers : TeaModel {
                /// <summary>
                /// <para>The account ID of the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890123457</para>
                /// </summary>
                [NameInMap("accountId")]
                [Validation(Required=false)]
                public string AccountId { get; set; }

                /// <summary>
                /// <para>The full account name used in MaxCompute.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RAM$<a href="mailto:example-owner@example.com">example-owner@example.com</a>:analyst</para>
                /// </summary>
                [NameInMap("accountName")]
                [Validation(Required=false)]
                public string AccountName { get; set; }

                /// <summary>
                /// <para>The account type, which is determined by the prefix before the first dollar sign in the account name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RAM</para>
                /// </summary>
                [NameInMap("accountType")]
                [Validation(Required=false)]
                public string AccountType { get; set; }

                /// <summary>
                /// <para>The display name of the user in the console.</para>
                /// 
                /// <b>Example:</b>
                /// <para>analyst</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The list of tenant role names granted to the user.</para>
                /// </summary>
                [NameInMap("roles")]
                [Validation(Required=false)]
                public List<string> Roles { get; set; }

                /// <summary>
                /// <para>The MaxCompute tenant ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890123456</para>
                /// </summary>
                [NameInMap("tenantId")]
                [Validation(Required=false)]
                public string TenantId { get; set; }

            }

        }

        /// <summary>
        /// <para>The unique identifier of the API request. Provide this identifier when troubleshooting API call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
