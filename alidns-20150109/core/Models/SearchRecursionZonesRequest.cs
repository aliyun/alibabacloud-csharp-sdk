// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class SearchRecursionZonesRequest : TeaModel {
        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>asc: ascending order.</description></item>
        /// <item><description>desc: descending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>asc</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The list of effective scopes.</para>
        /// </summary>
        [NameInMap("EffectiveScopes")]
        [Validation(Required=false)]
        public List<SearchRecursionZonesRequestEffectiveScopes> EffectiveScopes { get; set; }
        public class SearchRecursionZonesRequestEffectiveScopes : TeaModel {
            /// <summary>
            /// <para>The effective scope type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>account: account.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("EffectiveType")]
            [Validation(Required=false)]
            public string EffectiveType { get; set; }

            /// <summary>
            /// <para>The list of effective scopes, which corresponds to the effective type. For the account type, this parameter corresponds to the list of account IDs of users who use recursive resolution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[20003]</para>
            /// </summary>
            [NameInMap("Scope")]
            [Validation(Required=false)]
            public List<string> Scope { get; set; }

        }

        /// <summary>
        /// <para>The number of entries to return per query. Valid values: <b>1</b> to <b>100</b>. Default value: <b>20</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4698691</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The field by which to sort the results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>UpdateTime: update time.</description></item>
        /// <item><description>RecordCount: number of DNS records.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from <b>1</b>. Default value: <b>1</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page in the paging Settings for a paged query. Maximum value: 100. Default value: 20.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The description of the address pool. Fuzzy search is supported for the description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The domain name (zone name).</para>
        /// 
        /// <b>Example:</b>
        /// <para>cheng.suow.cc</para>
        /// </summary>
        [NameInMap("ZoneName")]
        [Validation(Required=false)]
        public string ZoneName { get; set; }

    }

}
