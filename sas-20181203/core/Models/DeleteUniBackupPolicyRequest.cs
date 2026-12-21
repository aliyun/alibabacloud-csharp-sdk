// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteUniBackupPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the database anti-ransomware backup policy. You can call the <a href="~~DescribeUniBackupPolicies~~">DescribeUniBackupPolicies</a> operation to query the value of this parameter. This parameter and the <b>PolicyIds</b> parameter cannot both be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("PolicyId")]
        [Validation(Required=false)]
        public long? PolicyId { get; set; }

        /// <summary>
        /// <para>The IDs of the database anti-ransomware backup policies. You can call the <a href="~~DescribeUniBackupPolicies~~">DescribeUniBackupPolicies</a> operation to query the value of this parameter. This parameter and the <b>PolicyId</b> parameter cannot both be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123,124</para>
        /// </summary>
        [NameInMap("PolicyIds")]
        [Validation(Required=false)]
        public string PolicyIds { get; set; }

    }

}
