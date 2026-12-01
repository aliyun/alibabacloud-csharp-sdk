// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class ListIpamMembersResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries returned in the paginated query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public long? Count { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return for a paginated query. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The information about the members managed by the IPAM trusted service.</para>
        /// </summary>
        [NameInMap("MemberInfos")]
        [Validation(Required=false)]
        public List<ListIpamMembersResponseBodyMemberInfos> MemberInfos { get; set; }
        public class ListIpamMembersResponseBodyMemberInfos : TeaModel {
            /// <summary>
            /// <para>The time when the member was added. The time is in the ISO 8601 format and the UTC time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-07-11T07:18:07Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The ID of the member.</para>
            /// <list type="bullet">
            /// <item><description><para><b>Folder ID</b>: the ID of the folder.</para>
            /// </description></item>
            /// <item><description><para><b>Account UID</b>: the UID of member accounts in the resource directory.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>fd-ccccncASqa</para>
            /// </summary>
            [NameInMap("MemberId")]
            [Validation(Required=false)]
            public string MemberId { get; set; }

            /// <summary>
            /// <para>The type of the member. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Folder</b>: folder.</para>
            /// </description></item>
            /// <item><description><para><b>Account</b>: member accounts in the resource directory.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Folder</para>
            /// </summary>
            [NameInMap("MemberType")]
            [Validation(Required=false)]
            public string MemberType { get; set; }

            /// <summary>
            /// <para>The status of the member managed by the IPAM trusted service. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Created</b>: The member is managed.</description></item>
            /// <item><description><b>Deleted</b>: The member is removed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no subsequent query is available.</description></item>
        /// <item><description>If <b>NextToken</b> returns a value, the value is the token used to start the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B90776C8-F703-51D5-893A-AD1CA699D535</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
