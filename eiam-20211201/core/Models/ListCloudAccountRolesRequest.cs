// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam20211201.Models
{
    public class ListCloudAccountRolesRequest : TeaModel {
        /// <summary>
        /// <para>The cloud account ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ca_01kmegjc11qa1txxxxx</para>
        /// </summary>
        [NameInMap("CloudAccountId")]
        [Validation(Required=false)]
        public string CloudAccountId { get; set; }

        /// <summary>
        /// <para>The health status of the cloud role. Valid values: healthy, unhealthy, and unknown. If omitted, this condition is not applied and is intersected with other conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>healthy</para>
        /// </summary>
        [NameInMap("CloudAccountRoleHealth")]
        [Validation(Required=false)]
        public string CloudAccountRoleHealth { get; set; }

        /// <summary>
        /// <para>The prefix of the cloud role name. Matches by name prefix. Wildcards are treated as literal characters. If omitted, this condition is not applied and is intersected with other conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod</para>
        /// </summary>
        [NameInMap("CloudAccountRoleNameStartsWith")]
        [Validation(Required=false)]
        public string CloudAccountRoleNameStartsWith { get; set; }

        /// <summary>
        /// <para>The filter conditions.</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public List<ListCloudAccountRolesRequestFilter> Filter { get; set; }
        public class ListCloudAccountRolesRequestFilter : TeaModel {
            /// <summary>
            /// <para>The name of the filter field. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>CloudAccountRoleId: the cloud role ID.</description></item>
            /// <item><description>CloudAccountRoleName: the cloud role name.</description></item>
            /// <item><description>CloudAccountRoleExternalId: the business identifier of the cloud role.</description></item>
            /// <item><description>CloudAccountRoleUsageType: the usage type of the cloud role.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CloudAccountRoleId</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of filter field values.</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public List<string> Value { get; set; }

        }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>idaas_ue2jvisn35ea5lmthk267xxxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page.</para>
        /// <list type="bullet">
        /// <item><description><para>If you do not specify this parameter, the default value is 20.</para>
        /// </description></item>
        /// <item><description><para>The maximum value is 100.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token that specifies the starting position of the next page.</para>
        /// <list type="bullet">
        /// <item><description>If you do not specify this parameter, the query starts from the first page by default.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NTxxxxxexample</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The status of the cloud role. Valid values: enabled and disabled. If omitted, this condition is not applied and is intersected with other conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enabled</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
