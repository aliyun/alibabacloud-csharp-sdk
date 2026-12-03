// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Privatelink20200415.Models
{
    public class ListVpcEndpointServiceUsersResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no next query is required.</description></item>
        /// <item><description>If <b>NextToken</b> has a return value, the value indicates the token for the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a4883</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0ED8D006-F706-4D23-88ED-E11ED28DCAC0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public string TotalCount { get; set; }

        /// <summary>
        /// <para>The list of service whitelist entries in the Alibaba Cloud account ARN format. This parameter is returned only when UserListType is set to UserARNs.</para>
        /// </summary>
        [NameInMap("UserARNs")]
        [Validation(Required=false)]
        public List<ListVpcEndpointServiceUsersResponseBodyUserARNs> UserARNs { get; set; }
        public class ListVpcEndpointServiceUsersResponseBodyUserARNs : TeaModel {
            /// <summary>
            /// <para>The user whitelist entry in the ARN format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ram:<em>::</em></para>
            /// </summary>
            [NameInMap("UserARN")]
            [Validation(Required=false)]
            public string UserARN { get; set; }

        }

        /// <summary>
        /// <para>The type of the service whitelist. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Users: Returns only the Users list.</description></item>
        /// <item><description>UserARNs: Returns only the UserARNs list.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Users</para>
        /// </summary>
        [NameInMap("UserListType")]
        [Validation(Required=false)]
        public string UserListType { get; set; }

        /// <summary>
        /// <para>The list of service whitelist entries in the Alibaba Cloud account UID format. This parameter is returned only when UserListType is set to Users or left empty.</para>
        /// </summary>
        [NameInMap("Users")]
        [Validation(Required=false)]
        public List<ListVpcEndpointServiceUsersResponseBodyUsers> Users { get; set; }
        public class ListVpcEndpointServiceUsersResponseBodyUsers : TeaModel {
            /// <summary>
            /// <para>The Alibaba Cloud account ID in the service whitelist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345678</para>
            /// </summary>
            [NameInMap("UserId")]
            [Validation(Required=false)]
            public long? UserId { get; set; }

        }

    }

}
