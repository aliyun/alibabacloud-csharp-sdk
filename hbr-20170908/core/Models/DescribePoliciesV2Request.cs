// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribePoliciesV2Request : TeaModel {
        /// <summary>
        /// <para>The scope of accounts to which the policy applies.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SPECIFIED_ACCOUNT</para>
        /// </summary>
        [NameInMap("AccountScope")]
        [Validation(Required=false)]
        public string AccountScope { get; set; }

        /// <summary>
        /// <para>The list of account information specified when querying policies.</para>
        /// </summary>
        [NameInMap("Accounts")]
        [Validation(Required=false)]
        public List<DescribePoliciesV2RequestAccounts> Accounts { get; set; }
        public class DescribePoliciesV2RequestAccounts : TeaModel {
            /// <summary>
            /// <para>The name of the RAM role created in the account whose resources need to be backed up.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hbrcrossrole</para>
            /// </summary>
            [NameInMap("CrossAccountRoleName")]
            [Validation(Required=false)]
            public string CrossAccountRoleName { get; set; }

            /// <summary>
            /// <para>The account association type, which is used to distinguish between the current account and cross-account scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CROSS_ACCOUNT_BY_RD</para>
            /// </summary>
            [NameInMap("CrossAccountType")]
            [Validation(Required=false)]
            public string CrossAccountType { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account ID of the account whose resources need to be backed up.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("CrossAccountUserId")]
            [Validation(Required=false)]
            public long? CrossAccountUserId { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries to return for a single request.</para>
        /// <para>Valid values: 10 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of policies.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>po-000************2l6</para>
        /// </summary>
        [NameInMap("PolicyId")]
        [Validation(Required=false)]
        public string PolicyId { get; set; }

        /// <summary>
        /// <para>The scope used to filter rules when querying policies.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BACKUP</para>
        /// </summary>
        [NameInMap("RuleScope")]
        [Validation(Required=false)]
        public string RuleScope { get; set; }

    }

}
