// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class DescribeUsersRequest : TeaModel {
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public string BizType { get; set; }

        /// <summary>
        /// <para>The channel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENTERPRISE</para>
        /// </summary>
        [NameInMap("BusinessChannel")]
        [Validation(Required=false)]
        public string BusinessChannel { get; set; }

        /// <summary>
        /// <para>The list of usernames (EndUserId) for exact match.</para>
        /// </summary>
        [NameInMap("EndUserIds")]
        [Validation(Required=false)]
        public List<string> EndUserIds { get; set; }

        /// <summary>
        /// <para>The list of usernames (EndUserId) to be exactly excluded.</para>
        /// </summary>
        [NameInMap("ExcludeEndUserIds")]
        [Validation(Required=false)]
        public List<string> ExcludeEndUserIds { get; set; }

        /// <summary>
        /// <para>The ID of the user group used to exclude convenience users.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ug-12341234****</para>
        /// </summary>
        [NameInMap("ExcludeGroupId")]
        [Validation(Required=false)]
        public string ExcludeGroupId { get; set; }

        /// <summary>
        /// <para>The fuzzy search string, which supports matching usernames (EndUserId) and email addresses (Email). This field supports wildcards (*). For example, if you set this field to <c>a*m</c>, all results whose username or email address starts with <c>a</c> and ends with <c>m</c> are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a*m</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public string Filter { get; set; }

        /// <summary>
        /// <para>The fuzzy match condition map for user information, which supports usernames, nicknames, mobile phone numbers, email addresses, remarks, and employee IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;nameFilter&quot;:&quot;alice&quot;}</para>
        /// </summary>
        [NameInMap("FilterMap")]
        [Validation(Required=false)]
        public Dictionary<string, string> FilterMap { get; set; }

        /// <summary>
        /// <para>Filters users based on the assignment relationships of specified resources. The map key is the resource type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;App&quot;:&quot;aig-example123456****&quot;}</para>
        /// </summary>
        [NameInMap("FilterWithAssignedResource")]
        [Validation(Required=false)]
        public Dictionary<string, string> FilterWithAssignedResource { get; set; }

        /// <summary>
        /// <para>Filters users based on whether cloud resources are assigned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;DesktopGroup&quot;:true}</para>
        /// </summary>
        [NameInMap("FilterWithAssignedResources")]
        [Validation(Required=false)]
        public Dictionary<string, bool?> FilterWithAssignedResources { get; set; }

        /// <summary>
        /// <para>The user group ID for exact match.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ug-12341234****</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to query users in sub-organizations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsQueryAllSubOrgs")]
        [Validation(Required=false)]
        public bool? IsQueryAllSubOrgs { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page in a paging query.</para>
        /// <list type="bullet">
        /// <item><description>Valid values: 1 to 500.</description></item>
        /// <item><description>Default value: 200.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next query. You do not need to specify this parameter for the first call. If a query does not return all results, a non-empty NextToken is returned. You can use the returned NextToken to continue the query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The organization ID for exact match.</para>
        /// 
        /// <b>Example:</b>
        /// <para>org-4mdgc1cocc59z****</para>
        /// </summary>
        [NameInMap("OrgId")]
        [Validation(Required=false)]
        public string OrgId { get; set; }

        /// <summary>
        /// <para>The extended user information to query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ResourcesCount&quot;:true}</para>
        /// </summary>
        [NameInMap("ShowExtras")]
        [Validation(Required=false)]
        public Dictionary<string, object> ShowExtras { get; set; }

        [NameInMap("SolutionId")]
        [Validation(Required=false)]
        public string SolutionId { get; set; }

        /// <summary>
        /// <para>The status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

    }

}
