// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class SearchWorkspaceRolesResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the workspace was deleted successfully.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<SearchWorkspaceRolesResponseBodyData> Data { get; set; }
        public class SearchWorkspaceRolesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The role ID.</para>
            /// <remarks>
            /// <para>Required when the IdentityType parameter is set to ROLE.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>MANAGER</para>
            /// </summary>
            [NameInMap("RoleId")]
            [Validation(Required=false)]
            public long? RoleId { get; set; }

            /// <summary>
            /// <para>The role name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SLBLogDefaultRole</para>
            /// </summary>
            [NameInMap("RoleName")]
            [Validation(Required=false)]
            public string RoleName { get; set; }

            /// <summary>
            /// <para>The source of the role.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INNER</para>
            /// </summary>
            [NameInMap("RoleSource")]
            [Validation(Required=false)]
            public string RoleSource { get; set; }

            /// <summary>
            /// <para>The name of the source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>inner</para>
            /// </summary>
            [NameInMap("RoleSourceName")]
            [Validation(Required=false)]
            public string RoleSourceName { get; set; }

        }

        /// <summary>
        /// <para>The total number of workspaces that meet the specified conditions. This parameter is the same as TotalCount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The next token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NesLoKLEdIZrKhDT7I2gS****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>0C1CB646-1DE4-4AD0-B4A4-7D47DD52E931</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of entries returned for the request. This parameter is optional and is not returned by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public string TotalCount { get; set; }

    }

}
