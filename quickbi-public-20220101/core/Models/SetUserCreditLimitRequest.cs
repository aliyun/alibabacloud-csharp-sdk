// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Quickbi_public20220101.Models
{
    public class SetUserCreditLimitRequest : TeaModel {
        /// <summary>
        /// <para>The individual credit limit. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Not specified: No limit is set for the individual.</description></item>
        /// <item><description>0: The account is locked.</description></item>
        /// <item><description>Greater than 0: A specific limit that does not exceed the total quota of the organization. Negative values are invalid.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("CreditLimit")]
        [Validation(Required=false)]
        public double? CreditLimit { get; set; }

        /// <summary>
        /// <para>The list of target user group IDs, separated by commas. Members of child user groups are recursively included.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asdasa</para>
        /// </summary>
        [NameInMap("UserGroupIds")]
        [Validation(Required=false)]
        public string UserGroupIds { get; set; }

        /// <summary>
        /// <para>The list of target user IDs, separated by commas. You must specify at least one of UserIds and UserGroupIds. If both are specified, the union of the two is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sasdasda</para>
        /// </summary>
        [NameInMap("UserIds")]
        [Validation(Required=false)]
        public string UserIds { get; set; }

    }

}
