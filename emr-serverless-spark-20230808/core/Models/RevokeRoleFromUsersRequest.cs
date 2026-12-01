// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr_serverless_spark20230808.Models
{
    public class RevokeRoleFromUsersRequest : TeaModel {
        /// <summary>
        /// <para>The ARN of the role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:emr::w-7e0fdfd197728bfe:role/Owner</para>
        /// </summary>
        [NameInMap("roleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>The list of user ARNs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;acs:emr::w-7e0fdfd197728bfe:member/300890999414063773&quot;,&quot;acs:emr::w-7e0fdfd197728bfe:member/200447151544399331&quot;]</para>
        /// </summary>
        [NameInMap("userArns")]
        [Validation(Required=false)]
        public List<string> UserArns { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
