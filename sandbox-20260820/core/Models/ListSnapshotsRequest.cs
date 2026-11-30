// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sandbox20260820.Models
{
    public class ListSnapshotsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of entries to return per page. Default value: 20. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The snapshot name filter. The matching rules are the same as the name parameter of the E2B list API, which is applied as a post-query filter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>deps-ready</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Omit this parameter for the first query. For subsequent queries, use the nextToken returned from the previous page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAV3MpHK1AP0oL2eJ2pK6</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The resource group ID. This parameter is active only when teamID is also specified. It performs an exact match on the resource group projection written during creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzabcdefg</para>
        /// </summary>
        [NameInMap("resourceGroupID")]
        [Validation(Required=false)]
        public string ResourceGroupID { get; set; }

        /// <summary>
        /// <para>The resource tag filter conditions. Pass a single JSON array string to match user tag keys and values.</para>
        /// </summary>
        [NameInMap("resourceTags")]
        [Validation(Required=false)]
        public List<ListSnapshotsRequestResourceTags> ResourceTags { get; set; }
        public class ListSnapshotsRequestResourceTags : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env</para>
            /// </summary>
            [NameInMap("key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>prod</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The source sandbox ID. Performs an exact match on the source sandbox from which the snapshot was created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sbx-0123456789abcdef</para>
        /// </summary>
        [NameInMap("sandboxID")]
        [Validation(Required=false)]
        public string SandboxID { get; set; }

        /// <summary>
        /// <para>The team ID. If specified, only snapshots under this team are returned. If omitted, snapshots are listed within the account scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>team-0123456789abcdef</para>
        /// </summary>
        [NameInMap("teamID")]
        [Validation(Required=false)]
        public string TeamID { get; set; }

    }

}
